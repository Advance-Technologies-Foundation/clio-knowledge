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
    [Description("Every guide named in the card's 'Change -> sub-guide' table is a guidance article the manifest declares.")]
    public void ChangeTable_ShouldNameOnlyDeclaredGuides()
    {
        // Arrange
        string root = ProcessGuideSet.FindRepositoryRoot();
        string guide = ProcessGuideSet.Read(root, GuidePath);
        HashSet<string> declared = ProcessGuideSet.DeclaredItemIds(root);
        string table = guide[guide.IndexOf("Change -> sub-guide\n", StringComparison.Ordinal)..];

        // Act
        string[] named = [.. table.Split('\n')
            .Where(line => line.StartsWith("| ", StringComparison.Ordinal) && !line.StartsWith("| ---", StringComparison.Ordinal))
            .Skip(1)
            .Select(line => line.Split('|', StringSplitOptions.RemoveEmptyEntries)[^1])
            .SelectMany(cell => Regex.Matches(cell, "`([a-z][a-z0-9-]+)`").Select(match => match.Groups[1].Value))
            .Where(name => name != "get-component-info")
            .Distinct()];

        // Assert
        named.Should().Contain(["page-modification-layout", "page-schema-resources", "lookup-colors", "related-list", "dashboard-and-home-page-layout"]);
        named.Except(declared).Should().BeEmpty(
            because: "a row that names a guide the library does not serve sends the agent to a not-found reply; rows for future guides are added with those guides");
    }

    [Test]
    [Description("Principles are dated product decisions, the custom CSS rule is cited as clio's, and the card does not point outside clio.")]
    public void Card_ShouldMarkDecisionsAndPlatformRules()
    {
        // Arrange
        string guide = ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), GuidePath);

        // Assert
        guide.Should().Contain("Product decisions of 2026-12-09")
            .And.Contain("platform rule of clio 8.1.0.101 or later, stated in the `update-page` and `sync-pages` tool descriptions")
            .And.Contain("The user may override a product decision")
            .And.Contain("The user cannot override a platform fact")
            .And.Contain("pass/fail").And.Contain("default").And.Contain("heuristic");
        guide.Should().NotContainAny(["toolkit", "skill", "SKILL.md"]);
    }
}
