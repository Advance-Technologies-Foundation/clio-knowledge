using System.Text.Json;
using System.Text.RegularExpressions;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Pins the page-modification-dialogs guide: it is declared and served inline, it has no details article, it is
/// reached through the design card and not through page-modification, it keeps the mini page, label position, dialog
/// rules with their strength, it leaves field companions to other guides, and every
/// guide and section it points to exists and carries what the pointer names.
/// </summary>
[TestFixture]
public sealed class PageModificationDialogsGuidanceTests
{
    private const string GuideId = "page-modification-dialogs";
    private const string GuidePath = "guidance/mcp/guides/pages/modification/dialogs.md";
    private const string EntryPath = "guidance/mcp/guides/pages/modification/index.md";
    private const string CardPath = "guidance/mcp/guides/pages/modification/design.md";
    private const string LayoutPath = "guidance/mcp/guides/pages/modification/layout.md";

    // Backticked kebab tokens in the guide that are values, keywords or tools, not guide names.
    private static readonly string[] NonGuideTokens =
    [
        "above", "appearance", "auto", "caption", "control", "for", "gap", "hidden", "large", "left", "legacy",
        "medium", "none", "outline", "padding", "right", "small", "environment-name", "get-component-info", "get-page",
        "get-page-modal-size",
    ];

    private static string ReadRaw(string path) => ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), path);

    private static string Flat(string path) => Regex.Replace(ReadRaw(path), @"\s+", " ");

    [Test]
    [Description("A list of points in a dialog puts the bullet in a column of its own, never a typed bullet in a label that wraps.")]
    public void TextHeavyModal_ShouldPutTheBulletInItsOwnColumn()
    {
        // Arrange
        string guide = System.Text.RegularExpressions.Regex.Replace(
            File.ReadAllText(Path.Combine(ProcessGuideSet.FindRepositoryRoot(), "guidance", "mcp", "guides", "pages", "modification", "dialogs.md")), @"\s+", " ");

        // Assert
        guide.Should().Contain("**A list of points puts the bullet in a column of its own (default)**")
            .And.Contain("columns: [\"max-content\", \"minmax(0, 1fr)\"]")
            .And.Contain("Never type `•` at the start of a label that can wrap");
    }

    [Test]
    [Description("The guide is declared as guidance at its canonical uri and required by the manifest, so get-guidance resolves it by name; it has no details article.")]
    public void Guide_ShouldBeDeclaredInTheManifest()
    {
        string itemId = GuideId;
        string sourcePath = GuidePath;
        // Arrange
        string root = ProcessGuideSet.FindRepositoryRoot();
        using JsonDocument source = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root, "bundle-source.json")));
        JsonElement manifest = source.RootElement;

        // Act
        JsonElement resource = manifest.GetProperty("resources").EnumerateArray()
            .Single(item => item.GetProperty("itemId").GetString() == itemId);
        string[] itemIds = [.. manifest.GetProperty("requirements").GetProperty("itemIds").EnumerateArray()
            .Select(item => item.GetString()!)];
        string[] resourceUris = [.. manifest.GetProperty("requirements").GetProperty("resourceUris").EnumerateArray()
            .Select(item => item.GetString()!)];

        // Assert
        resource.GetProperty("role").GetString().Should().Be("guidance",
            because: "get-guidance resolves a bare name only for the guidance role");
        resource.GetProperty("sourcePath").GetString().Should().Be(sourcePath);
        resource.GetProperty("uri").GetString().Should().Be($"docs://knowledge/com.creatio.clio/{itemId}");
        File.Exists(Path.Combine(root, sourcePath)).Should().BeTrue();
        itemIds.Should().Contain(itemId);
        resourceUris.Should().Contain($"docs://knowledge/com.creatio.clio/{itemId}");
        itemIds.Should().NotContain($"{itemId}-details",
            because: "the guide fits the reply budget with its Evidence section, so it is one article");
        File.Exists(Path.Combine(root, "guidance/mcp/guides/pages/modification/dialogs-details.md")).Should().BeFalse();
    }

    [Test]
    [Description("The guide answers get-guidance inline, within the reply budget, without an exemption.")]
    public void Guide_ShouldFitTheInlineReplyBudget()
    {
        string path = GuidePath;
        // Act
        int replyBytes = GuidanceInlineReplyBudgetTests.ReplyBytes(ReadRaw(path));
        TestContext.WriteLine($"{path} reply: {replyBytes:N0} bytes");

        // Assert
        replyBytes.Should().BeLessThanOrEqualTo(GuidanceInlineReplyBudgetTests.InlineReplyBudgetBytes,
            because: "a larger reply is spilled to a file; move a whole section into a details article instead of trimming a rule");
    }

    [Test]
    [Description("The guide is reached through its row in the design card, and page-modification does not name it, so the entry does not grow.")]
    public void Guide_ShouldBeReachedThroughTheCard_NotThroughTheEntry()
    {
        // Act
        string[] cardRows = [.. ReadRaw(CardPath).Split('\n')
            .Where(line => line.StartsWith("| ", StringComparison.Ordinal) && line.Contains($"`{GuideId}`", StringComparison.Ordinal))];

        // Assert
        cardRows.Should().ContainSingle(because: "the card is the one map of design guides, one row per guide");
        cardRows[0].Should().Contain("a mini page, modal or message dialog, its fields' label position and its text")
            .And.NotContain("deadline", because: "a deadline's timer belongs to the fields guide")
            .And.NotContain("amount", because: "an amount's metric belongs to the widgets guide")
            .And.NotContain("step-by-step", because: "step-by-step pages have their own guide");
        ReadRaw(EntryPath).Should().NotContain(GuideId,
            because: "page-modification is over the budget and reaches design sub-guides through its one GATE row to the card");
    }

    [Test]
    [Description("Every backticked guide name in the guide is a declared guidance item; a renamed or missing guide fails here, not in front of an agent.")]
    public void EveryGuidePointer_ShouldResolve()
    {
        // Arrange
        HashSet<string> declared = ProcessGuideSet.DeclaredItemIds(ProcessGuideSet.FindRepositoryRoot());

        // Act
        string[] pointers = [.. new[] { GuidePath }
            .SelectMany(path => Regex.Matches(ReadRaw(path), "`([a-z][a-z0-9-]+)`").Select(match => match.Groups[1].Value))
            .Distinct()
            .Except(NonGuideTokens)];

        // Assert
        pointers.Should().NotBeEmpty();
        pointers.Except(declared).Should().BeEmpty(
            because: "a pointer to a guide the library does not serve sends the agent to a not-found reply; a new value or tool token goes to NonGuideTokens");
    }

    [Test]
    public void PrincipleNine_GuidePointersShouldResolve()
    {
        string principle = ReadRaw(CardPath).Split('\n').Single(line => line.StartsWith("9. ", StringComparison.Ordinal));
        string[] pointers = [.. Regex.Matches(principle, "`([a-z][a-z0-9-]+)`").Select(match => match.Groups[1].Value)];
        pointers.Should().BeEquivalentTo("business-rules", "page-schema-validators");
        pointers.Except(ProcessGuideSet.DeclaredItemIds(ProcessGuideSet.FindRepositoryRoot())).Should().BeEmpty();
    }

    [Test]
    [Description("The sections and rules the guide points to in other guides exist there, so no pointer leads to a guide that lacks the fact.")]
    public void PointedSections_ShouldExistInTheirOwners()
    {
        // Arrange
        string layout = Flat(LayoutPath);
        string card = Flat(CardPath);

        // Assert
        foreach (string section in new[] { "Spacing grid", "Contextual side panel", "Precedence." })
        {
            layout.Should().Contain(section, because: "the guide sends the agent to this section of page-modification-layout");
        }

        card.Should().Contain("2. Native components, the template's containers and spacing (default)")
            .And.Contain("3. No-code first, custom CSS last",
                because: "the dialog shell rule points to card principles 2 and 3");
        Flat("guidance/mcp/guides/pages/modal-size.md").Should().Contain("A page with no size opens `small`.");
        Flat("guidance/mcp/guides/processes/run-process-button.md").Should().Contain("showNotification");
        Flat("guidance/mcp/guides/page-schema/handlers-dispatch.md").Should().Contain("crt.ShowDialogRequest")
            .And.Contain("dialogConfig.data");
    }

    [Test]
    [Description("Field companions are not in this guide: the timer is the fields guide's, the amount metric the widgets guide's.")]
    public void Guide_ShouldLeaveCompanionsToOtherGuides()
    {
        // Act
        string guide = Flat(GuidePath);

        // Assert
        guide.Should().NotContain("timer", because: "a deadline's timer is a field rule")
            .And.NotContain("An amount field gets analytics", because: "an amount's metric is a widget rule")
            .And.NotContain("profile island");
    }

    [Test]
    [Description("Mini pages, label position, dialogs and text-heavy modals keep their values and strength labels.")]
    public void Guide_ShouldKeepTheMiniPageAndDialogRules()
    {
        // Act
        string guide = Flat(GuidePath);

        // Assert
        guide.Should().Contain("**A mini page names what it creates and carries the fields that define the record (pass/fail).**")
            .And.Contain("*New <object>*")
            .And.Contain("**Values filled in for the user are valid (pass/fail)**")
            .And.Contain("**Columns follow the values (default).** One column by default")
            .And.Contain("**Every field on a mini page or a modal sets `labelPosition` explicitly (pass/fail).**")
            .And.Contain("every field of the dialog has a `labelPosition`, none `auto`, all the same value")
            .And.Contain("Prefer `above` or `left`; on a record page `auto` is acceptable when it renders consistently.")
            .And.Contain("**On an S or M page the position is `above` (pass/fail).**")
            .And.Contain("a page with no size set included (`page-modal-size`)")
            .And.Contain("an exception to *Precedence* in `page-modification-layout`")
            .And.Contain("**On an L or XL page the position is your choice (heuristic):**")
            .And.Contain("Never change a component's `appearance` to make a position render: keep the default appearance.")
            .And.NotContain("registry doc advises", because: "a conflict in a registry doc is fixed in the doc, not footnoted in the rule")
            .And.Contain("**Weigh the message before choosing its form: a snackbar or a modal (default).**")
            .And.Contain("**A focused set of action parameters is collected in a modal, not a full page (default).**")
            .And.Contain("**A business rule is explained once, where it changes what the user does (default).**")
            .And.Contain("**A side panel belongs to what it sits beside (heuristic)**")
            .And.Contain("**Text longer than two lines has a visible structure (pass/fail, on the rendered page)**")
            .And.Contain("**The shell comes from the template (pass/fail)**")
            .And.Contain("**Typography through the `labelType` preset (pass/fail)**")
            .And.Contain("`labelColor: \"var(--crt-color-text-muted)\"`, never a hex value: `#757575` is the disabled text colour, not the muted one")
            .And.Contain("**Spacing (default)**: *Spacing grid* in `page-modification-layout`.")
            .And.Contain("**Long or conditional explanations go into a tooltip beside the control (default)**")
            .And.NotContain("A mini page grown into a full record form", because: "a typical mistake that only restated a rule of this guide is gone")
            .And.NotContain("lack the verb", because: "the words of a dialog's title and buttons are not this guide's")
            .And.NotContain("Adding and editing data", because: "choosing the add or edit page and guiding its input is card principle 9");
        Flat(CardPath).Should().Contain("9. A page that adds or edits a record fits the task: a mini page when the task fills the fields of one step")
            .And.Contain("or is role-specific")
            .And.Contain("A field the user fills only after the record exists (a resolution, a close reason) is not on the page that adds it (default).")
            .And.Contain("configure the fields copied with a record. Product decisions of 2026-12-07; the strength of the second sentence named on 2026-12-10.");
    }

    [Test]
    [Description("The guide's Evidence section keeps each source, what is not verified and the decision dates.")]
    public void Guide_ShouldKeepTheEvidence()
    {
        // Act
        string details = Flat(GuidePath);

        // Assert
        details.Should().Contain("`auto` puts the label on the left on a field wider than 320 px")
            .And.Contain("`--crt-color-text-muted` as palette neutral 600 (`#606060`)")
            .And.Contain("`--crt-color-text-disabled` as palette neutral 500 (`#757575`)")
            .And.Contain("`params: { showSuccessMessage: true }`")
            .And.Contain("Not verified: shipped mini pages write `above`")
            .And.Contain("Product decisions of 2026-12-07:")
            .And.Contain("Product decisions of 2026-12-10:")
            .And.Contain("every product decision in this guide not listed below");
    }

    [Test]
    [Description("The guide does not restate what the card owns, names the toolkit, the skill or its helpers, or uses an unmeasured quantity.")]
    public void Articles_ShouldPointToTheCard_AndStayIndependentOfTheToolkit()
    {
        // Arrange
        string guide = ReadRaw(GuidePath);

        // Assert
        guide.Should().Contain("Rule strengths, what a product decision means and how a check runs")
            .And.Contain("`page-modification-design`");
        guide.Should().NotContainAny(["pass/fail: checkable", "First screen: what a browser window", "1470", "4.5:1"],
            because: "the card owns the rule strengths, the first screen and the contrast threshold");
        foreach (string article in new[] { guide })
        {
            foreach (string forbidden in new[] { "toolkit", "skill", "creatio-ui-guidelines", "__vc", "a few", "longer ones" })
            {
                article.Should().NotContainEquivalentOf(forbidden,
                    because: "a clio-knowledge rule is checkable by any method and names no other product's helpers");
            }
        }
    }
}
