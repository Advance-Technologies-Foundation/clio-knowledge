using System.Text.RegularExpressions;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Guards the answer to "recalculate a stored total when a row of the list changes". A page does
/// not see the reload of its list, so a handler of it leaves the total stale. The guide must name the request of every
/// user action, because the platform sends no event for three of them.
/// </summary>
[TestFixture]
public sealed class ListRowChangesGuidanceTests
{
    private const string Guide = "guidance/mcp/guides/page-schema/list-row-changes.md";
    private const string GuideName = "`page-schema-list-row-changes`";

    [Test]
    [Description("Names the request that tells the page for each way a user changes a row, and how to match it to the list.")]
    public void Guide_ShouldNameARequestForEveryUserAction()
    {
        // Arrange
        string guide = ReadNormalized(Guide);

        // Act
        string[] rows = Regex.Matches(guide, @"\| (?:saves|deletes|edits) (?:a )?rows? [^|]+\| [^|]+\|")
            .Select(match => match.Value)
            .ToArray();

        // Assert
        rows.Should().Contain(row => row.Contains("mini page") && row.Contains("`crt.HandleModelEventRequest`"),
            because: "a row saved on its page, added or deleted alone sends the model event");
        rows.Should().Contain(row => row.Contains("toolbar") && row.Contains("`crt.DeleteRecordsRequest`"),
            because: "the list's toolbar deletes rows without a model event");
        rows.Should().Contain(row => row.Contains("Save all") && row.Contains("`crt.SaveRecordsRequest`"),
            because: "rows edited in the list are saved without a model event");
        rows.Should().Contain(row => row.Contains("saves the page") && row.Contains("`crt.SaveRecordRequest`"),
            because: "the page's own save also saves the rows edited in the list");
    }

    [Test]
    [Description("Rules out the two approaches that lost changes, and keeps the limits an agent cannot guess.")]
    public void Guide_ShouldRuleOutReloadAndComparisonAndKeepTheLimits()
    {
        // Arrange
        string guide = ReadNormalized(Guide);

        // Act
        bool ownsTopic = guide.Contains("a row of one of its lists was changed, added or deleted");

        // Assert
        ownsTopic.Should().BeTrue(because: "the guide owns this decision");
        guide.Should().ContainAll(
            new[] {
                "Do NOT react to `crt.LoadDataRequest`",
                "Do NOT compare the list with what the page remembers",
                "Always check `modelName`",
                "`request.modelEvent.modelId` is NOT the row's `Id`",
                "False for an added row of another order: its event comes too",
                "`undocumented-platform-api`",
                "calculate it on the server",
                "do not remember the deleted rows",
                "`DefaultNumberItemsReturned`",
                "Record permissions hide some of the rows",
                "Not verified, so do not report them as working:"
            },
            because: "each of these cost a wrong total or an endless loop, and the guide must not claim more than was tried");
    }

    [Test]
    [Description("The code reads the total from the database and writes it to the record and to the page without making it unsaved.")]
    public void Guide_ShouldRecalculateFromTheDatabaseInItsCode()
    {
        // Arrange
        string guide = ReadNormalized(Guide);

        // Act
        string code = string.Join(" ", Regex.Matches(guide, "```javascript (.*?)```").Select(match => match.Groups[1].Value));

        // Assert
        code.Should().ContainAll(
            new[] {
                "aggregation: sdk.AggregationFunction.Sum",
                "await orders.update({ UsrTotal: total }",
                "await request.$context.set(\"PDS_UsrTotal\", total, { silent: true })"
            },
            because: "a total summed from the loaded rows, or shown without being stored, is wrong");
        code.Should().ContainAll(
            new[] {
                "if (request.modelName === \"OrderLinesDS\" && await orderTotals.changesTotal(request))",
                "if (deleted && request.dataSourceName === \"OrderLinesDS\")",
                "if (request.itemsAttributeName === \"OrderLines\")",
                "const edited = await orderTotals.hasEditedRows(request); const saved = await next?.handle(request); if (edited)"
            },
            because: "each handler answers only the list, and a save that failed for one row still saved the others");
        Regex.Matches(code, Regex.Escape("await orderTotals.recalculate(request);")).Should().HaveCount(4,
            because: "each of the four requests recalculates");
    }

    [TestCase("guidance/mcp/guides/page-schema/handlers.md")]
    [TestCase("guidance/mcp/guides/page-schema/handlers-requests.md")]
    [Description("The handler guides an agent reads first lead to this guide.")]
    public void HandlerGuides_ShouldLeadToTheGuide(string path)
    {
        // Arrange
        string guide = ReadNormalized(path);

        // Act
        bool leads = guide.Contains(GuideName);

        // Assert
        leads.Should().BeTrue(because: "routing sends handler work to the handler guides, not to this one");
    }

    private static string ReadNormalized(string path) =>
        Regex.Replace(ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), path), @"\s+", " ");
}
