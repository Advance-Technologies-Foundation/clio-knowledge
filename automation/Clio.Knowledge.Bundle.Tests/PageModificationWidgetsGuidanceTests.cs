using System.Text.Json;
using System.Text.RegularExpressions;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Pins the page-modification-widgets guide: it is declared and served inline, the design card routes widgets on a
/// record page to it, every guide and section it points to exists, its rules keep their strength, caps and the values
/// an agent writes, the card's own rules are pointed to rather than restated, and it names no toolkit helper.
/// </summary>
[TestFixture]
public sealed class PageModificationWidgetsGuidanceTests
{
    private const string GuideId = "page-modification-widgets";
    private const string Folder = "guidance/mcp/guides/pages/modification/";
    private const string GuidePath = Folder + "widgets.md";
    private const string CardPath = Folder + "design.md";
    private const string LayoutPath = Folder + "layout.md";
    private const string DashboardLayoutPath = "guidance/mcp/guides/dashboards/layout.md";
    private const string IndicatorWidgetPath = "guidance/mcp/guides/dashboards/indicator-widget.md";
    private const string ChartWidgetPath = "guidance/mcp/guides/dashboards/chart-widget.md";

    // Backticked kebab-case tokens in the guide that are not guide names: values, tools and options.
    private static readonly string[] NonGuideTokens = ["get-component-info", "get-page", "extra-small", "environment-name"];

    // Every "(*Section*)" pointer the guide makes into another guide: that guide must hold the section.
    private static readonly (string Guide, string Section)[] SectionPointers =
    [
        (LayoutPath, "Balance the page"),
        (LayoutPath, "Islands"),
        (LayoutPath, "Precedence"),
        (LayoutPath, "Expansion panels on a page"),
        (LayoutPath, "Spacing grid"),
        (DashboardLayoutPath, "Concept -> widget map"),
        (DashboardLayoutPath, "Widget catalog: type, when to use, default size"),
        (DashboardLayoutPath, "Row widths"),
        (IndicatorWidgetPath, "Metric title and text"),
        (ChartWidgetPath, "Filters"),
    ];

    private static string ReadRaw(string path) => ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), path);

    private static string Guide() => Regex.Replace(ReadRaw(GuidePath), @"\s+", " ");

    [Test]
    [Description("The guide is declared as guidance at its canonical uri and required by the manifest, so get-guidance resolves it by name.")]
    public void Guide_ShouldBeDeclaredInTheManifest()
    {
        // Arrange
        using JsonDocument source = JsonDocument.Parse(
            File.ReadAllBytes(Path.Combine(ProcessGuideSet.FindRepositoryRoot(), "bundle-source.json")));
        JsonElement root = source.RootElement;

        // Act
        JsonElement resource = root.GetProperty("resources").EnumerateArray()
            .Single(item => item.GetProperty("itemId").GetString() == GuideId);
        string[] itemIds = [.. root.GetProperty("requirements").GetProperty("itemIds").EnumerateArray()
            .Select(item => item.GetString()!)];
        string[] resourceUris = [.. root.GetProperty("requirements").GetProperty("resourceUris").EnumerateArray()
            .Select(item => item.GetString()!)];

        // Assert
        resource.GetProperty("role").GetString().Should().Be("guidance");
        resource.GetProperty("sourcePath").GetString().Should().Be(GuidePath);
        resource.GetProperty("uri").GetString().Should().Be($"docs://knowledge/com.creatio.clio/{GuideId}");
        itemIds.Should().Contain(GuideId);
        resourceUris.Should().Contain($"docs://knowledge/com.creatio.clio/{GuideId}");
    }

    [Test]
    [Description("The guide answers get-guidance inline, within the reply budget and off the exemption list.")]
    public void Guide_ShouldFitTheInlineReplyBudget()
    {
        // Act
        int replyBytes = GuidanceInlineReplyBudgetTests.ReplyBytes(ReadRaw(GuidePath));
        TestContext.WriteLine($"{GuideId} reply: {replyBytes:N0} bytes");

        // Assert
        replyBytes.Should().BeLessThanOrEqualTo(GuidanceInlineReplyBudgetTests.InlineReplyBudgetBytes,
            because: "a larger reply is spilled to a file; move a whole section to a -details guide instead of trimming a rule");
    }

    [Test]
    [Description("The design card has one row that sends a widget on a record page to the guide, next to the dashboard row.")]
    public void Card_ShouldRouteWidgetsOnARecordPageToTheGuide()
    {
        // Arrange
        string[] rows = ReadRaw(CardPath).Split('\n');

        // Act
        string row = rows.Single(line => line.EndsWith($"| `{GuideId}` |", StringComparison.Ordinal));

        // Assert
        row.Should().StartWith("| a metric, gauge, chart or list widget on a record page")
            .And.Contain("the side column, charts on a data tab, metric rows");
        rows.Should().ContainSingle(line => line.EndsWith("| `dashboard-and-home-page-layout` |", StringComparison.Ordinal),
            because: "a dashboard or home page keeps its own row; the record page is the surface this guide adds");
    }

    [Test]
    [Description("Every backticked kebab-case token that is not a known value is a guide the library serves: a renamed or misspelled guide fails here.")]
    public void GuideNames_ShouldResolveToDeclaredGuides()
    {
        // Arrange
        HashSet<string> declared = ProcessGuideSet.DeclaredItemIds(ProcessGuideSet.FindRepositoryRoot());

        // Act
        string[] names = [.. Regex.Matches(ReadRaw(GuidePath), "`([a-z][a-z0-9]*(?:-[a-z0-9]+)+)`")
            .Select(match => match.Groups[1].Value)
            .Distinct()];
        string[] unresolved = [.. names.Where(name => !declared.Contains(name) && !NonGuideTokens.Contains(name))];

        // Assert
        names.Should().Contain(["page-modification-design", "page-modification-layout", "dashboard-and-home-page-layout",
            "widget-color-and-icon", "indicator-widget", "chart-widget", "core-rules"]);
        unresolved.Should().BeEmpty(because: "a pointer to a guide the library does not serve sends the agent to a not-found reply");
    }

    [Test]
    [Description("Every section the guide cites in another guide exists there, as a heading or as the lead word of a paragraph.")]
    public void SectionPointers_ShouldNameExistingSections()
    {
        // Arrange
        string guide = Guide();

        foreach ((string path, string section) in SectionPointers)
        {
            // Act
            string[] lines = ReadRaw(path).Split('\n');

            // Assert
            guide.Should().Contain($"*{section}*", because: $"the pointer list must match what the guide cites ({section})");
            lines.Should().Contain(line => line == section || line == "## " + section
                    || line.StartsWith(section + ".", StringComparison.Ordinal)
                    || line.StartsWith(section + " (", StringComparison.Ordinal),
                because: $"the guide sends the agent to *{section}* in {path}");
        }
    }

    [Test]
    [Description("An amount field gets analytics only for the page's question, the metric says what the field does not, and placement stays in this guide.")]
    public void Guide_ShouldKeepTheAmountFieldRule()
    {
        // Act
        string guide = Guide();

        // Assert
        guide.Should().Contain("**An amount field gets analytics only when the page asks a question about it (heuristic).**")
            .And.Contain("Applies to any money or quantity field (total, amount, price, cost, budget, revenue, hours, quantity), entered or calculated.")
            .And.Contain("The question is the page's one question (`page-modification-design` principle 1)")
            .And.Contain("With no such question (a line amount on an add mini page, a price the user only reads), the field stays alone.")
            .And.Contain("the subtract check in *Balance the page* of `page-modification-layout`")
            .And.Contain("**A metric that answers it says something the field does not (heuristic):**")
            .And.Contain("It goes where *Placement* puts it.")
            .And.Contain("its aggregate on the section page's dashboard (`dashboards`)")
            .And.Contain("A calculated amount also gets a tooltip saying how and when it is calculated.")
            .And.Contain("2026-12-07 (an amount field's analytics)");
        guide.Should().NotContain("row of the `page-modification-design` table",
            because: "this guide owns where a metric goes, so the amount rule points to *Placement*, not back to the card");
    }

    [Test]
    [Description("Placement and the side column keep their strength, the field-grid exception and the gauge height with its source.")]
    public void Guide_ShouldKeepPlacementAndSideColumnRules()
    {
        // Act
        string guide = Guide();

        // Assert
        guide.Should().Contain("**Widgets go where they are seen first (default):**")
            .And.Contain("On a template without a side column (`PageWithTopAreaAndTabsFreedomTemplate`), the metrics island goes in the area above the tabs (default):**")
            .And.Contain("Charts stay on their data tabs on every template")
            .And.Contain("**A widget gets its own island (default).**")
            .And.Contain("a field joins it only when it explains that metric.")
            .And.Contain("`layoutConfig` `column: 1` in the first row of that grid")
            .And.Contain("**The side column holds only small metrics, except for a gauge when its percentage is the page's answer (pass/fail).**")
            .And.Contain("value size S or XS (`text.fontSizeMode` `\"small\"` or `\"extra-small\"`), each with an icon")
            .And.Contain("at the lowest `rowSpan` at which every tile's title and value show whole on the rendered page")
            .And.Contain("A chart (`crt.ChartWidget`) goes in the main area (the wide part of the page beside the side column, where the tabs are), never in the side column.")
            .And.Contain("**A gauge belongs there only when its percentage is the page's answer**")
            .And.Contain("the lowest `rowSpan` whose rendered height reaches 172 px")
            .And.Contain("5 rows at `small` (192 px) and 4 rows at `medium` or `large` (176 or 200 px)")
            .And.Contain("Unverified: the 172 px were measured on a dashboard grid")
            .And.Contain("**The whole metrics block takes at most a third of the first screen's height (pass/fail on the rendered page)**, on every template");
        guide.Should().NotContain("rowSpan: 2", because: "a side-column tile's height is what renders its title and value whole, not a row count from another grid");
    }

    [Test]
    [Description("The side column holds at most four tiles, sends more to a metric row or their data tab, and fixes a cut value without stacking every tile on its own row (ENG-110929).")]
    public void Guide_ShouldLimitSideColumnTiles()
    {
        // Act
        string guide = Guide();

        // Assert
        guide.Should().Contain("**At most four tiles in the side column (pass/fail).**")
            .And.Contain("Tiles go two per row, except three tiles, which stack one per row")
            .And.Contain("More metrics go to a metric row at the top of the main area or of the first tab (*Metric rows*), or to the tab that holds their data.")
            .And.Contain("A cut value is fixed by the steps of *A metric value is never cut* in *Metric rows*, with fewer tiles in place of its last step: never by giving every tile its own row")
            .And.Contain("- Six tiles in the side column, or every side tile on its own row to fit a cut value -> *Side column*.");
        guide.Should().NotContain("A long value may need wider tiles or its own row",
            because: "that sentence let a builder stack six side tiles one per row (run 1221b)");
    }

    [Test]
    [Description("Chart rules keep their strength, the 6-row cap with its pixel height and grid, the Analytics-tab threshold and the values an agent writes.")]
    public void Guide_ShouldKeepChartRules()
    {
        // Act
        string guide = Guide();

        // Assert
        guide.Should().Contain("**Every chart answers a question you name to the user before the write, and shows all the data it compares (pass/fail on the rendered page).**")
            .And.Contain("**The chart tells its values apart on the stand's data (pass/fail on the rendered page).**")
            .And.Contain("an is-not-null condition on that column in each series' static filter")
            .And.Contain("**Numbers on a chart read like the field they come from (default):**")
            .And.Contain("`data.formatting` (`thousandSeparator`, `decimalPrecision`)")
            .And.Contain("**A chart goes beside the data it sums up (default):** at the top of the tab that holds its records")
            .And.Contain("**Sizes and arrangement follow `dashboard-and-home-page-layout` (default):**")
            .And.Contain("A row of charts takes at most a third of the first screen's height")
            .And.Contain("**Charts stay on their data tabs; an Analytics tab only for four or more (pass/fail).**")
            .And.Contain("panels on the data tabs or one Analytics tab, one choice per page")
            .And.Contain("**On a data tab a chart is supporting information, so it is low (pass/fail on the rendered page).**")
            .And.Contain("is at most 6 grid rows: `rowSpan` 6 in a `crt.GridContainer`")
            .And.Contain("192 px plus the 5 row gaps of that grid (232 px at `small`, 272 px at `medium`)")
            .And.Contain("never its default 9, and never taller to make room for a legend")
            .And.Contain("the chart takes the fewest rows in which it shows whole")
            .And.Contain("where `chart-widget` requires an explicit `height`")
            .And.NotContain("at least 350 px")
            .And.Contain("the list the charts sum up starts on the first screen of the tab")
            .And.Contain("**Each chart series represents one measure from an object (default).**")
            .And.Contain("use a separate series for each field")
            .And.Contain("A chart with one numeric measure grouped by a category, such as payments by month, can use one series.")
            .And.Contain("goes into its own expansion panel on the data tab (default):**")
            .And.Contain("The panel starts collapsed (`expanded: false`");
    }

    [Test]
    [Description("Metric-row rules keep their strength, the full-row example and the ordered steps for a cut value.")]
    public void Guide_ShouldKeepMetricRowRules()
    {
        // Act
        string guide = Guide();

        // Assert
        guide.Should().Contain("**Tiles in one metric row are one size and read on one line (pass/fail on the rendered page).**")
            .And.Contain("tiles in a row have the same `rowSpan` and `colSpan`")
            .And.Contain("widen every tile in that row equally, with fewer tiles in the row if needed, or give the long value its own row across the island")
            .And.Contain("The metric that answers the page's question is the first tile in its row.")
            .And.Contain("A title cut by an ellipsis or wrapped to two lines while its neighbour has one fails.")
            .And.Contain("`wrapTitle: false` cuts it with an ellipsis")
            .And.Contain("**A metric row is full (pass/fail on the rendered page).**")
            .And.Contain("six tiles are one row of six or two rows of three, never four and two")
            .And.Contain("**A metric value is never cut (pass/fail on the rendered page).**")
            .And.Contain("first fewer decimals (`decimalPrecision` in `data.formatting`")
            .And.Contain("only if the value is still cut, widen every tile in the row equally, with fewer tiles in the row if needed, or place the long value in its own row across the island")
            .And.Contain("`\"small\"` is S, then `\"extra-small\"` is XS")
            .And.Contain("on manual, take the first step and tell the user to check whether the value is still cut")
            .And.NotContain("(unverified)");
    }

    [Test]
    [Description("Checks on the rendered page follow the core-rules browser preference, and the card's rules are pointed to, not restated.")]
    public void Guide_ShouldFollowCoreRulesAndNotRestateTheCard()
    {
        // Act
        string guide = Guide();

        // Assert
        guide.Should().Contain("A check \"on the rendered page\" runs as *How a check runs* in `page-modification-design` says.")
            .And.Contain("Rule strengths, the first screen and principles 1-8: `page-modification-design`.");
        guide.Should().NotContainAny(["1470", "4.5:1", "pass/fail: checkable", "A field is required only when", "extraStyles"],
            because: "the first screen, the contrast threshold, the legend, principle 5 and the custom CSS rule belong to page-modification-design");
    }

    [Test]
    [Description("Decisions are dated, no vague measure or left-column assumption is left, and no toolkit, skill or skill-only helper is named.")]
    public void Guide_ShouldBeDatedPreciseAndIndependentOfTheToolkit()
    {
        // Act
        string guide = Guide();

        // Assert
        guide.Should().Contain("read on 2026-12-10 from the catalog not tied to a Creatio version (version: unknown)")
            .And.Contain("read on 2026-12-10, Creatio version unknown")
            .And.Contain("Product decisions of 2026-12-06, except those of 2026-11-28 (a widget gets its own island)")
            .And.Contain("2026-11-29 (values told apart, numbers formatted like the field)")
            .And.Contain("2026-12-01 (a chart answers a named question, a chart beside its data, a low chart on a data tab)")
            .And.Contain("2026-12-02 (where widgets go, a full metric row)")
            .And.Contain("2026-12-07 (an amount field's analytics)")
            .And.Contain("2026-12-10 (the gauge at the lowest height its component allows, a chart on a data tab in a `crt.GridContainer`)")
            .And.Contain("2026-12-13 (the metrics island on a template without a side column, the metrics block on every template, the side-column tile height)")
            .And.Contain("2026-12-14 (a record page's chart sizes from `dashboard-and-home-page-layout`)");
        foreach (string forbidden in new[]
                 {
                     "toolkit", "skill", "creatio-ui-guidelines", "__vc", "a few", "longer ones", "left column",
                     "in the plan", "content area", "demo data", "large chart", "at an 8 px gap",
                 })
        {
            guide.Should().NotContainEquivalentOf(forbidden,
                because: "a clio-knowledge article states testable criteria any method can check, says 'tell the user', and assumes no template shape");
        }
    }
}
