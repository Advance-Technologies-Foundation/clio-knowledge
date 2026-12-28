using System.Text.Json;
using System.Text.RegularExpressions;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Pins the page-modification-actions guide: it is declared and reachable from the design card, it is served inline,
/// it keeps the placement rules for buttons, menu items and panel-header actions with their strength and their
/// measured values, and every guide and section it points to exists.
/// </summary>
[TestFixture]
public sealed class PageModificationActionsGuidanceTests
{
    private const string GuideId = "page-modification-actions";
    private const string GuidePath = "guidance/mcp/guides/pages/modification/actions.md";
    private const string CardPath = "guidance/mcp/guides/pages/modification/design.md";
    private const string LayoutPath = "guidance/mcp/guides/pages/modification/layout.md";
    private const string PrintablePath = "guidance/mcp/guides/backend/word-printable.md";
    private const string LabelsPath = "guidance/mcp/guides/pages/modification/labels-and-text.md";
    private const string FieldsPath = "guidance/mcp/guides/pages/modification/fields-and-lists.md";
    private const string DetailsPath = "guidance/mcp/guides/pages/modification/actions-details.md";
    private const string FieldsDetailsPath = "guidance/mcp/guides/pages/modification/fields-and-lists-details.md";
    private const string EntryPath = "guidance/mcp/guides/pages/modification/index.md";

    private static string ReadRaw(string path) =>
        ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), path);

    private static string Guide() => Regex.Replace(ReadRaw(GuidePath), @"\s+", " ");

    [Test]
    [Description("The guide is declared as guidance at its canonical uri and required by the manifest, so get-guidance name=page-modification-actions resolves on every consumer.")]
    public void Guide_ShouldBeDeclaredInTheManifest()
    {
        // Arrange
        string root = ProcessGuideSet.FindRepositoryRoot();
        using JsonDocument source = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root, "bundle-source.json")));
        JsonElement manifest = source.RootElement;

        // Act
        JsonElement resource = manifest.GetProperty("resources").EnumerateArray()
            .Single(item => item.GetProperty("itemId").GetString() == GuideId);
        string[] itemIds = [.. manifest.GetProperty("requirements").GetProperty("itemIds").EnumerateArray()
            .Select(item => item.GetString()!)];
        string[] resourceUris = [.. manifest.GetProperty("requirements").GetProperty("resourceUris").EnumerateArray()
            .Select(item => item.GetString()!)];

        // Assert
        resource.GetProperty("role").GetString().Should().Be("guidance",
            because: "get-guidance resolves a bare name only for the guidance role");
        resource.GetProperty("sourcePath").GetString().Should().Be(GuidePath);
        resource.GetProperty("uri").GetString().Should().Be($"docs://knowledge/com.creatio.clio/{GuideId}");
        File.Exists(Path.Combine(root, GuidePath)).Should().BeTrue();
        itemIds.Should().Contain(GuideId);
        resourceUris.Should().Contain($"docs://knowledge/com.creatio.clio/{GuideId}");
    }

    [Test]
    [Description("The design card's table sends a button, menu item or panel-header action to the guide; page-modification does not list it, so the entry does not grow.")]
    public void Card_ShouldRouteActionsToTheGuide_AndTheEntryShouldNot()
    {
        // Arrange
        string card = ReadRaw(CardPath);
        string entry = ReadRaw(EntryPath);

        // Act
        string[] rows = [.. card.Split('\n')
            .Where(line => line.StartsWith("| ", StringComparison.Ordinal) && line.Contains($"`{GuideId}`", StringComparison.Ordinal))];

        // Assert
        rows.Should().ContainSingle(because: "the card is the one map of design guides, one row per guide");
        rows[0].Should().Contain("a button, a menu item or a panel-header action");
        entry.Should().NotContain(GuideId,
            because: "the agent reaches the guide through the GATE row of page-modification and the card, not a second entry line");
    }

    [Test]
    [Description("The guide answers get-guidance inline: within the reply budget, and not on the exemption list.")]
    public void Guide_ShouldFitTheInlineReplyBudget()
    {
        // Act
        int replyBytes = GuidanceInlineReplyBudgetTests.ReplyBytes(ReadRaw(GuidePath));
        TestContext.WriteLine($"{GuideId} reply: {replyBytes:N0} bytes");

        // Assert
        replyBytes.Should().BeLessThanOrEqualTo(GuidanceInlineReplyBudgetTests.InlineReplyBudgetBytes,
            because: "a larger reply is spilled to a file; move whole sections into page-modification-actions-details instead of trimming a rule");
    }

    [Test]
    [Description("Where an action goes keeps its three places, the button and field rules with their strength, and trimming the header never removes an action.")]
    public void Guide_ShouldKeepPlacementRules()
    {
        // Act
        string guide = Guide();

        // Assert
        guide.Should().Contain("The three places decide the rest:")
            .And.Contain("**Page-level actions go in the header's `ActionButtonsContainer` (pass/fail)**")
            .And.Contain("**A context-specific action goes next to the component that shows its result (default)**")
            .And.Contain("**An action on the record a profile island shows may sit in that island instead of the header (heuristic)**")
            .And.Contain("Either place, never both")
            .And.Contain("**The island holds one or two such buttons (default)**")
            .And.Contain("communication actions (*Call*, *Send email*) are not more buttons")
            .And.Contain("**An action that changes one field is that field (default)**")
            .And.Contain("**Buttons go in a `crt.FlexContainer`, never directly on a grid (pass/fail).**")
            .And.Contain("A button beside an input (*Calculate* beside a value) shares one flex container with it.")
            .And.Contain("**A button is visible and active only when it can be used (default)**")
            .And.Contain("**Every action has its place, chosen by what it belongs to (default).**")
            .And.Contain("**Trimming the header moves actions, it never removes them (pass/fail).**")
            .And.Contain("Removing an action is a separate decision for the user to make")
            .And.Contain("tell the user where each moved action went")
            .And.Contain("**A yes/no fact about the record that runs no process is a checkbox field, not an action (default):**");
        guide.Should().Contain("**In an existing app, the app's own place comes first (default; product decision of 2026-12-28):**")
            .And.Contain("goes where the app puts it. The three places decide the rest:");
    }

    [Test]
    [Description("The record page header keeps its two groups and every limit with its strength, the Actions menu mechanics and the Print rule.")]
    public void Guide_ShouldKeepTheRecordPageHeaderLimits()
    {
        // Act
        string guide = Guide();

        // Assert
        guide.Should().Contain("**The header's first row holds two groups of buttons, left to right (default):**")
            .And.Contain("**The content group: text buttons, exactly one of them primary when the state has an action (pass/fail):**")
            .And.Contain("Save in edit mode counts toward none of the content group's limits.")
            .And.Contain("A state with nothing to do has none.")
            .And.Contain("**At most one coloured second action, and only of the same decision (pass/fail)**")
            .And.Contain("**The other content actions are Plain buttons, like Close, at most three (pass/fail).**")
            .And.Contain("When there are more than three, all of them go into the text button *Actions*")
            .And.Contain("**At most one `⋯` in the header, and only in the page group (pass/fail);**")
            .And.Contain("When the first row cannot hold both groups on one line in the first-screen window")
            .And.Contain("**Reports print through one Print button with the platform's *Print report* action (pass/fail):**")
            .And.Contain("A new report is a new printable, not another button or menu item: *Offer it to users* in `word-printable`.")
            .And.Contain("never hidden in a menu")
            .And.Contain("they count toward no limit, and no action goes into that row")
            .And.Contain("`clickMode: \"menu\"`, so the whole button opens the menu")
            .And.Contain("a stand whose pages carry more header buttons does not override them")
            .And.Contain("not a stepper's footer with its own Next and Finish");
    }

    [Test]
    [Description("Panel-header actions keep the side-column limit, both main-area options with the measured right-end recipe, and the padded group action.")]
    public void Guide_ShouldKeepPanelHeaderRecipes()
    {
        // Act
        string guide = Guide();

        // Assert
        guide.Should().Contain("**In the side column: icon buttons only, and only when they fit (default).**")
            .And.Contain("a text button never goes there")
            .And.Contain("takes one of two places (heuristic):**")
            .And.Contain("`fullWidthHeader: true` and a numeric `titleWidth`")
            .And.Contain("`columns: [\"minmax(32px, 1fr)\", \"max-content\"]`")
            .And.Contain("`justifyContent: \"end\"`, `gap: \"small\"`")
            .And.Contain("`color: \"outline\"`")
            .And.Contain("**A panel-header button takes its look from its neighbours (default):**")
            .And.Contain("Take it only for a title that fits its share uncut in the first-screen window.")
            .And.Contain("a Plain button among the standard icons, before search")
            .And.Contain("**A group's action in the main area goes into its header tools, set apart from the title by a padding (default).**")
            .And.Contain("`padding: { left: \"medium\" }`")
            .And.Contain("Do not switch the header to `fullWidthHeader: true`:")
            .And.Contain("`SysSettings_FormPage`");
        Regex.Replace(ReadRaw(DetailsPath), @"\s+", " ").Should().Contain("Creatio 10.3.1281 (2026-12-04)",
            because: "the measured panel header keeps its version and date in actions-details");
    }

    [Test]
    [Description("Lists, dialogs, the one-primary and one-Focus rules, the split button and icons keep their strength and mechanics.")]
    public void Guide_ShouldKeepListDialogAndIconRules()
    {
        // Act
        string guide = Guide();

        // Assert
        guide.Should().Contain("**The list's main per-record action is one selection away (default).**")
            .And.Contain("the first item of the grid's `bulkActions`")
            .And.Contain("**An important action is visible without a selection (heuristic):**")
            .And.Contain("names as important")
            .And.Contain("**One primary button per context (pass/fail)**")
            .And.Contain("**At most one Focus button per context, and a dialog's buttons follow the header's colour logic (pass/fail):**")
            .And.Contain("a dialog's close and cancel, are Plain")
            .And.Contain("**A primary action with close variants is a split button (default)**")
            .And.Contain("`clickMode: \"default\"`. It counts as the single primary.")
            .And.Contain("**An icon matches its action unambiguously (default); every icon button has a tooltip and an accessible name (pass/fail).**")
            .And.Contain("shows its `caption` as the tooltip and the accessible name")
            .And.Contain("**A set of related actions or menu items gets distinct, fitting icons (default)**");
    }

    [Test]
    [Description("The Actions menu button takes no icon, an icon name is never invented, and the standard list icons copy the Expanded list recipe (ENG-110929).")]
    public void Guide_ShouldKeepActionsButtonIconAndStandardListIconRules()
    {
        // Act
        string guide = Guide();
        string details = Regex.Replace(ReadRaw(DetailsPath), @"\s+", " ");

        // Assert
        guide.Should().Contain("It takes no `icon` and no `iconPosition`: the platform draws the menu's caret for `clickMode: \"menu\"`")
            .And.Contain("**An icon name is taken, never invented (pass/fail):** from the `ButtonIcon` list of `get-component-info crt.Button` or from a native page (`get-page`).")
            .And.Contain("An unregistered name renders an empty area")
            .And.Contain("**The standard icons (`+`, refresh, `⋮`, search) are written exactly as the *Expanded list* recipe writes them (pass/fail):** `get-component-info composite='Expanded list'`")
            .And.Contain("`iconPosition: \"only-icon\"` and `color: \"default\"`. A button among them takes the same `color: \"default\"`;")
            .And.Contain("as an icon it is `iconPosition: \"only-icon\"` like them.")
            .And.Contain("- Standard list icons with `displayType: \"text\"` -> *Actions in a panel header*.");
        guide.Should().NotContain("styled like them (`displayType: \"text\"`",
            because: "the standard list icons are written as the Expanded list recipe writes them; the displayType copied from the ExpansionPanel doc example glued them together (run 1221b)");
        guide.Should().NotContain("as the `tools` example of `get-component-info crt.ExpansionPanel` writes its icon button",
            because: "that doc example differs from the Expanded list recipe");
        details.Should().Contain("writes add, refresh and settings as `crt.Button` with `icon`, `iconPosition: \"only-icon\"`, `color: \"default\"` and no `displayType`");
    }

    [Test]
    [Description("The guide points to the card, labels-and-text and fields-and-lists for what they own instead of restating it, dates its product decisions, and names no toolkit, skill or vague measure.")]
    public void Guide_ShouldUseTheCard_DateDecisions_AndStayIndependentOfTheToolkit()
    {
        // Arrange
        string raw = ReadRaw(GuidePath);
        string guide = Guide();

        // Assert
        guide.Should().Contain("Rule strengths, the first screen and principles 1-8: `page-modification-design`.")
            .And.Contain("follows *How a check runs* in `page-modification-design`")
            .And.Contain("*Evidence*, in `page-modification-actions-details`.");
        Regex.Matches(guide, @"\(\*Evidence\*\)").Should().BeEmpty(
            because: "the evidence lives in page-modification-actions-details, so every citation names that article");
        guide.Should().Contain("(*Evidence* in `page-modification-actions-details`)")
            .And.Contain("What a button or menu item caption says, and how short it is: *Buttons and actions* in `page-modification-labels-and-text`.")
            .And.Contain("Checkbox or switch: *Special and choice controls* in `page-modification-fields-and-lists`.")
            .And.Contain("when the panel shows one (*Related lists* in `page-modification-fields-and-lists`)")
            .And.Contain("A list page's quick filters: *Section list page* in `page-modification-fields-and-lists-details`.");
        string details = Regex.Replace(ReadRaw(DetailsPath), @"\s+", " ");
        details.Should().Contain("Product decisions (sections of `page-modification-actions`) of 2026-11-28:")
            .And.Contain("Of 2026-12-17: a button beside an existing one takes its `size`")
            .And.Contain("Of 2026-12-03: *The record page header*")
            .And.StartWith("clio MCP page modification actions details guide");
        guide.Should().Contain("**A button you add beside an existing one takes that button's `size` (default)**")
            .And.Contain("Read the neighbour's `size` before writing yours (`get-page`, the template's `bundle.json`)")
            .And.Contain("so give yours the same value or none. Never a size of your own choosing")
            .And.Contain("in the page header, a panel toolbar or a dialog alike")
            .And.Contain("list panel's toolbar too: copy the neighbour's `size` when it has one, and set none when it has none.");
        guide.Should().NotContain("no button sets `size`",
            because: "shipped list toolbars carry a size (AttachmentAddButton: medium), so the list toolbar follows the neighbour rule");
        guide.Should().NotContain("only where the page needs a count or a total",
            because: "fields-and-lists owns when a list panel shows a summary; the actions guide points to it");
        guide.Should().NotContainAny(["pass/fail: checkable by", "First screen: what a browser window", "Principles every page follows"],
            because: "the card owns the legend, the first screen and the principles; a second copy drifts");
        foreach (string forbidden in new[] { "toolkit", "skill", "creatio-ui-guidelines", "__vc", "a few", "longer ones", "left column" })
        {
            raw.Should().NotContainEquivalentOf(forbidden,
                because: "a clio-knowledge rule names a measure any method can check, holds for every record template, and names no other product's helpers");
        }
    }

    [Test]
    [Description("Every guide the article names in backticks is a declared guide, and every section it cites in another guide exists there, so a renamed guide or section fails here instead of in an agent's not-found reply.")]
    public void Pointers_ShouldResolve()
    {
        // Arrange
        string root = ProcessGuideSet.FindRepositoryRoot();
        HashSet<string> declared = ProcessGuideSet.DeclaredItemIds(root);
        string raw = ReadRaw(GuidePath);
        string[] notGuides = ["get-component-info", "get-page", "get-request-info"];

        // Act
        string[] cited = [.. Regex.Matches(raw, "`([a-z][a-z0-9]*(?:-[a-z0-9]+)+)`")
            .Select(match => match.Groups[1].Value).Distinct().Except(notGuides)];
        string card = Regex.Replace(ReadRaw(CardPath), @"\s+", " ");
        string layout = Regex.Replace(ReadRaw(LayoutPath), @"\s+", " ");
        string printable = ReadRaw(PrintablePath);

        // Assert
        cited.Should().Contain(["page-modification-design", "page-modification-layout", "run-process-button"]);
        cited.Except(declared).Should().BeEmpty(
            because: "a cited guide that is not served reads as a complete instruction while withholding the rule");
        card.Should().Contain("How a check runs:");
        printable.Should().Contain("== 4. Offer it to users ==");
        ReadRaw(LabelsPath).Should().Contain("\nButtons and actions\n");
        ReadRaw(FieldsPath).Should().Contain("\nSpecial and choice controls\n").And.Contain("\nRelated lists\n");
        ReadRaw(FieldsDetailsPath).Should().Contain("\nSection list page\n");
        layout.Should().Contain("Balance the page This section applies to a template with a side column")
            .And.Contain("Precedence. Before the first write")
            .And.Contain("**The header carries the decision (default).**");
    }
}
