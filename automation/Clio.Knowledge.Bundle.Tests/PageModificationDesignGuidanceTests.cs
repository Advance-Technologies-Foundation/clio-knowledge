using System.Text.Json;
using System.Text.RegularExpressions;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Pins the page design entry card: it is declared and fits one inline reply, the page-modification GATE and both
/// routing rows (create/edit and review) lead to it, and every guide its "Change -> sub-guide" table names is a
/// guidance article the library serves.
/// </summary>
[TestFixture]
public sealed class PageModificationDesignGuidanceTests
{
    private const string GuideId = "page-modification-design";
    private const string GuidePath = "guidance/mcp/guides/pages/modification/design.md";
    private const string EntryPath = "guidance/mcp/guides/pages/modification/index.md";

    [Test]
    [Description("The card is a declared guidance resource, listed in the requirements, and its source file exists.")]
    public void Manifest_ShouldDeclareTheCard_AsGuidance()
    {
        // Arrange
        string root = ProcessGuideSet.FindRepositoryRoot();
        using JsonDocument manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root, "bundle-source.json")));
        JsonElement manifestRoot = manifest.RootElement;

        // Act
        JsonElement resource = manifestRoot.GetProperty("resources").EnumerateArray()
            .Single(item => item.GetProperty("itemId").GetString() == GuideId);
        string[] itemIds = [.. manifestRoot.GetProperty("requirements").GetProperty("itemIds").EnumerateArray()
            .Select(item => item.GetString()!)];
        string[] resourceUris = [.. manifestRoot.GetProperty("requirements").GetProperty("resourceUris").EnumerateArray()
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
    [Description("The card answers get-guidance inline: well inside the reply budget, as a routing card should be.")]
    public void Card_ShouldFitTheInlineReplyBudget()
    {
        // Arrange
        string guide = ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), GuidePath);

        // Act
        int replyBytes = GuidanceInlineReplyBudgetTests.ReplyBytes(guide);

        // Assert
        replyBytes.Should().BeLessThan(GuidanceInlineReplyBudgetTests.InlineReplyBudgetBytes / 2,
            because: "the card holds principles, rule strength and a routing table only; detailed rules belong to its sub-guides");
    }

    [Test]
    [Description("page-modification has exactly one GATE row naming the card, matching a visible change and a review of how a page looks.")]
    public void PageModificationGate_ShouldHaveOneRow_LeadingToTheCard()
    {
        // Arrange
        string entry = ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), EntryPath);

        // Act
        string[] rows = [.. entry.Split('\n')
            .Where(line => line.StartsWith("| ", StringComparison.Ordinal)
                && line.Contains($"`{GuideId}`", StringComparison.Ordinal))];

        // Assert
        rows.Should().ContainSingle(because: "one GATE row leads to the card; the card's own table picks the sub-guide");
        rows[0].Should().Contain("adding, moving or restyling anything the user sees on a page")
            .And.Contain("reviewing how a page looks");
    }

    [Test]
    [Description("routing names the card on the Pages create/edit row and on a row of its own for review, audit or design judgement.")]
    public void Routing_ShouldNameTheCard_ForChangesAndForReviews()
    {
        // Arrange
        string[] lines = ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), ProcessGuideSet.RoutingPath).Split('\n');

        // Act
        string createEdit = lines.Single(line => line.StartsWith("- Pages (Freedom UI): create/edit", StringComparison.Ordinal));
        string review = lines.Single(line => line.Contains("review, audit or judge the design of a page", StringComparison.Ordinal));

        // Assert
        createEdit.Should().Contain("+ name=page-modification + name=page-modification-design",
            because: "a page change reads the entry with its GATE and the design card");
        review.Should().StartWith("- Pages (Freedom UI):")
            .And.EndWith($"-> name={GuideId}",
                because: "a review changes nothing, so it never passes the GATE of page-modification and must be routed to the card directly");
    }

    [Test]
    [Description("Every guide the card's 'Change -> sub-guide' section names is declared guidance, and no table row repeats a guide page-modification already lists.")]
    public void ChangeTable_ShouldNameDeclaredGuides_AndNotRepeatPageModification()
    {
        // Arrange
        string root = ProcessGuideSet.FindRepositoryRoot();
        string guide = ProcessGuideSet.Read(root, GuidePath);
        string entry = ProcessGuideSet.Read(root, EntryPath);
        HashSet<string> declared = ProcessGuideSet.DeclaredItemIds(root);
        string section = guide[guide.IndexOf("Change -> sub-guide\n", StringComparison.Ordinal)..];

        // Act
        string[] named = [.. GuideNames(section)];
        string[] rowTargets = [.. section.Split('\n')
            .Where(line => line.StartsWith("| ", StringComparison.Ordinal) && !line.StartsWith("| ---", StringComparison.Ordinal))
            .Skip(1)
            .SelectMany(line => GuideNames(line.Split('|', StringSplitOptions.RemoveEmptyEntries)[^1]))
            .Where(name => name != "page-modification")];
        string[] listedByEntry = [.. GuideNames(entry).Where(name => name != GuideId)];

        // Assert
        named.Should().Contain(["page-modification-layout", "related-list", "page-schema-resources", "page-modal-size",
            "lookup-colors", "dashboard-and-home-page-layout"]);
        named.Except(declared).Should().BeEmpty(
            because: "a guide the library does not serve sends the agent to a not-found reply; rows for future guides are added with those guides");
        rowTargets.Intersect(listedByEntry).Should().BeEmpty(
            because: "a row that page-modification already carries as a GATE row or sub-guide is read twice; the card routes only what the entry does not");
    }

    [Test]
    [Description("The card defines the first screen, owns the custom CSS rule, dates its principles, and defers the browser check to core-rules.")]
    public void Card_ShouldOwnFamilyWideRules()
    {
        // Arrange
        string guide = ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), GuidePath);

        // Assert
        guide.Should().Contain("First screen: what a browser window of about 1470 × 830 px (`window.innerWidth` 1440–1600, `innerHeight` 780–880) shows before any scroll.")
            .And.Contain("Product decisions of 2026-12-09")
            .And.Contain("The user may override a product decision")
            .And.Contain("The user cannot override a platform fact")
            .And.Contain("platform rule, clio 8.1.0.101 or later; the `update-page` / `sync-pages` descriptions carry its summary")
            .And.Contain("\"Just apply\" from the user waives the question, never the one-line upgrade-risk warning.")
            .And.Contain("A field is required only when the record cannot be saved or processed without it")
            .And.Contain("compute the ratio from the rendered colours (`getComputedStyle`)")
            .And.Contain("When the saved verification preference (`core-rules`, \"Verification in browser preference\") is automatic")
            .And.Contain("on manual, tell the user what to compare");
        guide.Should().NotContain("which own it",
            because: "the tool summary points to an article without the CSS rule, so the card is the owner, not the tool descriptions");
        guide.Should().NotContainAny(["toolkit", "skill", "SKILL.md"]);
    }

    [Test]
    [Description("page-modification-layout points to the card for rule strengths, the first screen, the native look and custom CSS instead of restating them.")]
    public void LayoutGuide_ShouldPointToTheCard_ForFamilyWideRules()
    {
        // Arrange
        string layout = Regex.Replace(
            ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), "guidance/mcp/guides/pages/modification/layout.md"), @"\s+", " ");

        // Assert
        layout.Should().Contain("Rule strengths and what a product decision means: `page-modification-design`.")
            .And.Contain("The first screen is defined in `page-modification-design`")
            .And.Contain("A spacing in `styles` is custom CSS, governed by principle 3 of `page-modification-design`.");
        layout.Should().NotContainAny(["Native appearance", "A dense or overloaded layout", "Rule strength. Where it is not obvious"],
            because: "the card owns these; a second copy in the sub-guide drifts");
    }

    private static IEnumerable<string> GuideNames(string text) =>
        Regex.Matches(text, "`([a-z][a-z0-9-]+)`")
            .Select(match => match.Groups[1].Value)
            .Where(name => name != "get-component-info")
            .Distinct();
}
