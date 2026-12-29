using System.Text.Json;
using System.Text.RegularExpressions;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Pins the page-modification-metric-tiles guide: it is declared and served inline, it is reached through the design
/// card and the guides that send metrics to it, it keeps the stand-verified recipes (composed tile, open button,
/// comparison chip, queue island) with what the platform cannot do, and every guide it points to exists.
/// </summary>
[TestFixture]
public sealed class PageModificationMetricTilesGuidanceTests
{
    private const string GuideId = "page-modification-metric-tiles";
    private const string GuidePath = "guidance/mcp/guides/pages/modification/metric-tiles.md";
    private const string EntryPath = "guidance/mcp/guides/pages/modification/index.md";
    private const string CardPath = "guidance/mcp/guides/pages/modification/design.md";

    // Backticked kebab tokens in the guide that are values, keywords, icons or tools, not guide names.
    private static readonly string[] NonGuideTokens =
    [
        "body", "body-large", "caption", "headline-1", "headline-2", "headline-3", "default", "only-icon", "left-icon", "outline", "small", "medium",
        "large", "none", "extra-small", "percent", "absolute", "bottom", "right", "green", "red", "forest-green",
        "burnt-coral", "coins-icon", "calendar-icon", "work-icon", "goal-icon", "flag-icon", "open-button-icon",
        "check-list-icon", "clicked", "config", "attribute", "aggregation", "color", "down", "filters", "parameters",
        "position", "rows", "text", "type", "up", "get-component-info", "get-page", "update-page",
    ];

    private static string ReadRaw(string path) => ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), path);

    private static string Flat(string path) => Regex.Replace(ReadRaw(path), @"\s+", " ");

    [Test]
    [Description("The guide is declared as guidance at its canonical uri and required by the manifest, so get-guidance resolves it by name.")]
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
    [Description("The guide answers get-guidance inline, within the reply budget, without an exemption.")]
    public void Guide_ShouldFitTheInlineReplyBudget()
    {
        // Act
        int replyBytes = GuidanceInlineReplyBudgetTests.ReplyBytes(ReadRaw(GuidePath));
        TestContext.WriteLine($"{GuidePath} reply: {replyBytes:N0} bytes");

        // Assert
        replyBytes.Should().BeLessThanOrEqualTo(GuidanceInlineReplyBudgetTests.InlineReplyBudgetBytes,
            because: "a larger reply is spilled to a file; move a whole section into a details article instead of trimming a rule");
    }

    [Test]
    [Description("The guide is reached through its one row in the design card and from the widget, home page and indicator guides; page-modification does not name it.")]
    public void Guide_ShouldBeReachedThroughTheCard_AndTheMetricGuides()
    {
        // Act
        string[] cardRows = [.. ReadRaw(CardPath).Split('\n')
            .Where(line => line.StartsWith("| ", StringComparison.Ordinal) && line.Contains($"`{GuideId}`", StringComparison.Ordinal))];

        // Assert
        cardRows.Should().ContainSingle(because: "the card is the one map of design guides, one row per guide");
        cardRows[0].Should().Contain("composed tile").And.Contain("queue island");
        ReadRaw(EntryPath).Should().NotContain(GuideId,
            because: "page-modification reaches design sub-guides through its one GATE row to the card");
        foreach (string pointer in new[]
                 {
                     "guidance/mcp/guides/pages/modification/widgets.md",
                     "guidance/mcp/guides/dashboards/home-page.md",
                     "guidance/mcp/guides/dashboards/indicator-widget.md",
                     "guidance/mcp/guides/dashboards/widget-color-and-icon.md",
                 })
        {
            ReadRaw(pointer).Should().Contain($"`{GuideId}`", because: $"{pointer} sends the agent here for a tile the widget cannot draw");
        }
    }

    [Test]
    [Description("Every backticked guide name in the guide is a declared guidance item; a renamed or missing guide fails here, not in front of an agent.")]
    public void EveryGuidePointer_ShouldResolve()
    {
        // Arrange
        HashSet<string> declared = ProcessGuideSet.DeclaredItemIds(ProcessGuideSet.FindRepositoryRoot());

        // Act
        string[] pointers = [.. Regex.Matches(ReadRaw(GuidePath), "`([a-z][a-z0-9-]+)`").Select(match => match.Groups[1].Value)
            .Distinct()
            .Except(NonGuideTokens)];

        // Assert
        pointers.Should().NotBeEmpty();
        pointers.Except(declared).Should().BeEmpty(
            because: "a pointer to a guide the library does not serve sends the agent to a not-found reply; a new value or tool token goes to NonGuideTokens");
    }

    [Test]
    [Description("The recipes keep the stand-verified bodies: native containers and crt.Icon, the value converters, the open request, the comparison providing and the queue island.")]
    public void Guide_ShouldKeepTheVerifiedRecipes()
    {
        // Act
        string guide = Flat(GuidePath);

        // Assert
        guide.Should().Contain("No custom CSS.")
            .And.Contain("backgroundType \"circle\"")
            .And.Contain("**`crt.Icon` is a mark, not a button:** it has no `clicked` output.")
            .And.Contain("**Bind the value through a converter (pass/fail).**")
            .And.Contain("`\"caption\": \"$PDS_DueDate | crt.FormatValue : $Tile2_Format\"`")
            .And.Contain("`\"caption\": \"$PDS_Account | crt.ToDisplayValue\"`")
            .And.Contain("\"request\": \"crt.UpdateRecordRequest\"")
            .And.Contain("`icon: \"open-button-icon\"`, `iconPosition: \"only-icon\"`")
            .And.Contain("**The comparison is the indicator widget's own (platform fact).**")
            .And.Contain("`comparisonProviding`")
            .And.Contain("**The earlier period is the comparison's own filter:** there is no period-shift setting.")
            .And.Contain("**`trendColor` follows what is good for this measure (default):**")
            .And.Contain("**The filtered list opens from the count (platform fact):**")
            .And.Contain("**No request opens a section list with a filter (platform fact, UNSUPPORTED):**");
    }

    [Test]
    [Description("A composed tile is compact: headline-3 and small padding, its height from its content, the measured heights in Evidence.")]
    public void Guide_ShouldKeepTheCompactTile()
    {
        // Act
        string guide = Flat(GuidePath);

        // Assert
        guide.Should().Contain("Value crt.Label labelType \"headline-3\"")
            .And.Contain("padding {top \"small\", right \"medium\", bottom \"small\", left \"medium\"}")
            .And.Contain("Its height comes from its content")
            .And.NotContain("never more than 90 px")
            .And.Contain("**The label and the context line look the same on every tile (default):**")
            .And.Contain("the tree above is 77 px high")
            .And.NotContain("labelType \"headline-1\"");
    }

    [Test]
    [Description("A number is always the indicator widget, the record's own field included; a composed tile is for a date, a timer, a lookup or a related record, with platform converters only.")]
    public void Guide_ShouldMakeTheIndicatorWidgetTheBuildForEveryNumber()
    {
        // Act
        string guide = Flat(GuidePath);

        // Assert
        guide.Should().Contain("**A number is always `crt.IndicatorWidget` (pass/fail; product decision of 2026-12-29)**")
            .And.Contain("the record's own field too")
            .And.Contain("**A date, a timer, a lookup value or a related record to open:** a composed tile")
            .And.Contain("\"dependencies\": [{ \"attributePath\": \"Id\", \"relationPath\": \"PDS.Id\" }]")
            .And.Contain("Sum (aggregationType 2) of the column")
            .And.Contain("**Only platform converters (pass/fail):** `crt.FormatValue` and `crt.ToDisplayValue`.")
            .And.Contain("**One build per row (pass/fail):** a row is all indicator widgets, or all composed tiles")
            .And.Contain("goes to the profile island or the stage bar")
            .And.Contain("NOT VERIFIED")
            .And.NotContain("a value of the record or of a related record");
        Flat("guidance/mcp/guides/pages/modification/widgets.md").Should()
            .Contain("Every number, the record's own field included, is a `crt.IndicatorWidget`");
    }

    [Test]
    [Description("A tile row lines up with the islands around it: their edges, their gap, the MainContainer padding, never large.")]
    public void Guide_ShouldLineUpTheTileRowWithTheIslands()
    {
        // Act
        string guide = Flat(GuidePath);

        // Assert
        guide.Should().Contain("**The row lines up with the islands above and below it (default; product decision of 2026-12-28):**")
            .And.Contain("columnGap: the gap of the islands beside it")
            .And.Contain("takes `padding {left \"small\", right \"small\", bottom \"none\"}` and `columnGap` `small`")
            .And.Contain("a row inside one column (`CardContentContainer`) takes no side padding")
            .And.Contain("spanned 282-1601 px over islands at 266-1617 px")
            .And.NotContain("columnGap: \"large\"");
    }

    [Test]
    [Description("The stage island is one island with a borderless indicator per stage, dividers between them and no arrows, measured with the navigation panel open and closed.")]
    public void Guide_ShouldKeepTheStageIsland()
    {
        // Act
        string guide = Flat(GuidePath);

        // Assert
        guide.Should().Contain("Records counted per stage of one process, in order, on a home page: ONE island across its row")
            .And.Contain("No arrows or chevrons")
            .And.Contain("crt.IndicatorWidget theme \"transparent\", layoutConfig {grow 1, shrink 1, basis \"0px\"}")
            .And.Contain("crt.Divider between two stages")
            .And.Contain("**The divider turns vertical by itself in a row container (platform fact):**")
            .And.Contain("305 px wide each with the navigation panel open and 353 px with it closed");
    }

    [Test]
    [Description("The Evidence section names the version, the date and what was observed on the rendered page.")]
    public void Guide_ShouldKeepTheEvidence()
    {
        // Act
        string guide = Flat(GuidePath);

        // Assert
        guide.Should().Contain("Creatio 10.3.1313 (Sales and Service Enterprise, Freedom UI), 2026-12-22")
            .And.Contain("*-100 % ↓ vs last year*")
            .And.Contain("the queue button opened the list page unfiltered")
            .And.Contain("`check-list-icon` rendered nothing on that version");
    }

    [Test]
    [Description("The guide leaves rule strengths and contrast thresholds to the card and names no other product's helpers.")]
    public void Guide_ShouldPointToTheCard_AndStayIndependentOfTheToolkit()
    {
        // Arrange
        string guide = ReadRaw(GuidePath);

        // Assert
        guide.Should().Contain("`page-modification-design`");
        guide.Should().NotContainAny(["pass/fail: checkable", "First screen: what a browser window", "4.5:1", "3:1"],
            because: "the card owns the rule strengths, the first screen and the contrast thresholds");
        foreach (string forbidden in new[] { "toolkit", "skill", "creatio-ui-guidelines", "ENG-" })
        {
            guide.Should().NotContainEquivalentOf(forbidden,
                because: "a clio-knowledge rule is checkable by any method and names no task or other product's helpers");
        }
    }
}
