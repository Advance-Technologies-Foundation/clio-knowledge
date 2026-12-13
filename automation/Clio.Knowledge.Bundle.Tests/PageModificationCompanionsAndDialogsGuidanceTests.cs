using System.Text.Json;
using System.Text.RegularExpressions;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Pins the page-modification-companions-and-dialogs guide: it is declared and served inline, it has no details
/// article, it is reached through the design card and not through page-modification, it keeps the companion,
/// mini page, label position, dialog and step-by-step rules with their strength, and every guide and section it points
/// to exists and carries what the pointer names.
/// </summary>
[TestFixture]
public sealed class PageModificationCompanionsAndDialogsGuidanceTests
{
    private const string GuideId = "page-modification-companions-and-dialogs";
    private const string GuidePath = "guidance/mcp/guides/pages/modification/companions-and-dialogs.md";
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
        File.Exists(Path.Combine(root, "guidance/mcp/guides/pages/modification/companions-and-dialogs-details.md")).Should().BeFalse();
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
        cardRows[0].Should().Contain("what goes beside a deadline or amount field;")
            .And.Contain("mini page, modal or message dialog")
            .And.Contain("step-by-step page");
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
    [Description("The sections and rules the guide points to in other guides exist there, so no pointer leads to a guide that lacks the fact.")]
    public void PointedSections_ShouldExistInTheirOwners()
    {
        // Arrange
        string layout = Flat(LayoutPath);
        string card = Flat(CardPath);

        // Assert
        foreach (string section in new[] { "Balance the page", "Component alignment", "Spacing grid", "Contextual side panel", "Precedence." })
        {
            layout.Should().Contain(section, because: "the guide sends the agent to this section of page-modification-layout");
        }

        layout.Should().Contain("A Contact or Account field gets that record's profile island")
            .And.Contain("The lookup stays in the form; the island shows only when it is filled (pass/fail)",
                because: "the guide leaves the placement and both pass/fail rules of the profile island to layout");
        card.Should().Contain("1. Before you create a page, or add, move or regroup its fields")
            .And.Contain("6. Colour is never the only signal (pass/fail)")
            .And.Contain("islands (its metrics and charts too)",
                because: "the amount rule places its metric through the card's row for a record page's metrics and charts");
        Flat("guidance/mcp/guides/pages/modal-size.md").Should().Contain("A page with no size opens `small`.");
        Flat("guidance/mcp/guides/processes/run-process-button.md").Should().Contain("showNotification");
        Flat("guidance/mcp/guides/page-schema/handlers-dispatch.md").Should().Contain("crt.ShowDialogRequest")
            .And.Contain("dialogConfig.data");
    }

    [Test]
    [Description("The field-driven companions keep their scope, placement, fallback and strength; the profile island is left to layout.")]
    public void Guide_ShouldKeepTheCompanionRules()
    {
        // Act
        string guide = Flat(GuidePath);

        // Assert
        guide.Should().Contain("**A deadline field gets a timer beside it (default).**")
            .And.Contain("the span in which users act on a record from this page (name it in the plan)")
            .And.Contain("A date beyond the horizon (a project's planned end months away) gets no timer.")
            .And.Contain("on its own row under it, aligned with the fields (*Component alignment* in `page-modification-layout`), bound to the date column (`control`); keep the date visible")
            .And.Contain("`get-component-info crt.Timer`")
            .And.Contain("say so and offer the closest native alternative.")
            .And.NotContain("kept current by")
            .And.Contain("The profile island of a Contact or Account field: *Balance the page* in `page-modification-layout`.")
            .And.NotContain("Audit lookups", because: "layout's *Balance the page* owns the profile island; restating it here duplicates the rule")
            .And.NotContain("profile island (default)")
            .And.Contain("**An amount field gets analytics only when the page asks a question about it (heuristic).**")
            .And.Contain("Name it in the plan.")
            .And.Contain("A metric that answers it says something the field does not (heuristic):")
            .And.Contain("Which block passes: the subtract check in *Balance the page* of `page-modification-layout`.")
            .And.NotContain("Anti-patterns:", because: "each anti-pattern restated a rule of this guide or of layout's *Balance the page*")
            .And.NotContain("principle 6", because: "where a deadline's state shows is layout's *What the page must do*; colour alone is the card's");
    }

    [Test]
    [Description("Mini pages, label position, dialogs, text-heavy modals and the step-by-step page keep their values and strength labels.")]
    public void Guide_ShouldKeepTheMiniPageDialogAndStepperRules()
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
            .And.Contain("not a stepper; areas the user switches freely are tabs")
            .And.NotContain("crt.Stepper", because: "the stepper's parts are its component doc, which every component is resolved from anyway")
            .And.Contain("**The frame stays the same on every step (default).**")
            .And.Contain("**Each step is page content inside the ordinary shell (default)**, not a modal.")
            .And.Contain("**A wizard configures; pages maintain (default).**")
            .And.NotContain("A mini page grown into a full record form", because: "a typical mistake that only restated a rule of this guide is gone")
            .And.NotContain("lack the verb", because: "the words of a dialog's title and buttons are not this guide's")
            .And.NotContain("Adding and editing data", because: "choosing the add or edit page and guiding its input is card principle 9");
        Flat(CardPath).Should().Contain("9. A page that adds or edits a record fits the task: a mini page when the task fills the fields of one step")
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
            .And.Contain("every default and heuristic rule of this guide not listed below");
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
