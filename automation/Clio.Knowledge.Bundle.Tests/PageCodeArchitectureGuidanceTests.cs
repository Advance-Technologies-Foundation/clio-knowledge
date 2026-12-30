using System.Text.RegularExpressions;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Pins the Freedom UI page code architecture guide and the facts it placed in their owners: handler examples
/// return the result of <c>next.handle</c>, the guide is cataloged and routed, and the less common
/// <c>@creatio-devkit/common</c> names are written in the form a consumer extracts.
/// </summary>
[TestFixture]
public sealed class PageCodeArchitectureGuidanceTests
{
    private const string GuideId = "page-schema-code-architecture";
    private const string Guides = "guidance/mcp/guides/";

    private static readonly Lazy<string> Root = new(ProcessGuideSet.FindRepositoryRoot);

    // A statement that calls next, awaited or not, and drops what it returns.
    private static readonly Regex BareNextCall =
        new(@"^\s*(?:await\s+)?next\??\.handle\(.*\)\s*;", RegexOptions.Compiled);

    // A statement that keeps the result of next in a local; the same handler must return that local.
    private static readonly Regex StoredNextCall =
        new(@"^\s*(?:const|let|var)\s+(\w+)\s*=\s*await\s+next\??\.handle\(.*\)\s*;", RegexOptions.Compiled);

    private static readonly Regex HandlerStart = new(@"^\s*(?:request:|handler:|```)", RegexOptions.Compiled);
    private static readonly Regex BareReturn = new(@"^\s*return\s*;", RegexOptions.Compiled);

    [Test]
    [Description("No handler example under guidance/ calls next.handle without returning its result (handler-without-next).")]
    public void HandlerExamples_ShouldReturnTheResultOfNext()
    {
        string guidanceRoot = Path.Combine(Root.Value, "guidance");
        List<string> violations = [];

        foreach (string file in Directory.EnumerateFiles(guidanceRoot, "*.md", SearchOption.AllDirectories))
        {
            string[] lines = File.ReadAllLines(file);
            string relative = Path.GetRelativePath(guidanceRoot, file).Replace('\\', '/');
            for (int i = 0; i < lines.Length; i++)
            {
                if (BareNextCall.IsMatch(lines[i]))
                {
                    violations.Add($"{relative}:{i + 1}: the result of next is dropped");
                    continue;
                }
                Match stored = StoredNextCall.Match(lines[i]);
                if (!stored.Success)
                {
                    continue;
                }
                string[] rest = [.. lines.Skip(i + 1).TakeWhile(line => !HandlerStart.IsMatch(line))];
                if (!rest.Any(line => Regex.IsMatch(line, $@"\breturn\s+{stored.Groups[1].Value}\b")))
                {
                    violations.Add($"{relative}:{i + 1}: `{stored.Groups[1].Value}` is never returned");
                }
                if (rest.Any(line => BareReturn.IsMatch(line)))
                {
                    violations.Add($"{relative}:{i + 1}: a bare `return;` after next drops its result");
                }
            }
        }

        violations.Should().BeEmpty(
            because: "clio's handler-without-next lint warns on a handler that runs next and does not return its result, so an example that does teaches the warning");
    }

    [Test]
    [Description("The page code architecture guide is declared in the catalog and named by routing and by the handlers guide.")]
    public void CodeArchitectureGuide_ShouldBeCatalogedAndRouted()
    {
        ProcessGuideSet.DeclaredItemIds(Root.Value).Should().Contain(GuideId);
        ProcessGuideSet.Read(Root.Value, ProcessGuideSet.RoutingPath).Should().Contain($"name={GuideId}",
            because: "an agent writing page code must discover the guide from routing");
        ProcessGuideSet.Read(Root.Value, Guides + "page-schema/handlers.md").Should().Contain($"`{GuideId}`",
            because: "the handlers guide is where an agent writing a handler already is");
    }

    [Test]
    [Description("The guide owns its rules and cites the owners of the rules it depends on instead of restating them.")]
    public void CodeArchitectureGuide_ShouldOwnItsRulesAndCiteTheRest()
    {
        string guide = ProcessGuideSet.Read(Root.Value, Guides + "page-schema/code-architecture.md");

        guide.Should().ContainAll("Promise.all", "getCanExecuteOperations", "sdk.AggregationFunction.Sum",
            "fail closed", "catch-log-only", "catch-discards-error", "rights-read-not-batched",
            "sequential-independent-awaits", "handler-without-next", "designer-readonly-binding");
        guide.Should().ContainAll(
            ["`page-schema-handlers`", "`shared-client-logic`", "`page-modification-overview`", "`esq`",
                "`page-schema-handlers-dispatch`", "`related-list`"],
            because: "a rule another guide owns is cited by name, never restated");
        guide.Should().Contain("Do NOT reload a list after `sdk.Model` updates or inserts",
            because: "the page re-reads each updated row itself, and a list reload that races those reads can empty the list");
        guide.Should().NotContainAny(["crt.LoadDataRequest\"", "reloadLines"],
            because: "the example updates its rows through sdk.Model, so it must not teach a list reload after them");
        guide.Should().ContainAll(["\"UsrOrderReadOnly\"", "?? []"],
            because: "rule 8: a denied or empty rights answer is explained to the user, not only an exception");
        guide.Should().ContainAll(["_SelectionState", "sdk.ComparisonType.Not_equal", "\"UsrNoOpenLinesSelected\""],
            because: "the bulk write is bounded to the user's selection, both selection types, and stops on an empty one");
    }

    [Test]
    [Description("The guide limits the no-reload rule to writes the page is told about and says when a list reload is right.")]
    public void CodeArchitectureGuide_ShouldSayWhenAListReloadIsRight()
    {
        string guide = Regex.Replace(
            ProcessGuideSet.Read(Root.Value, Guides + "page-schema/code-architecture.md"), @"\s+", " ");

        guide.Should().ContainAll(["a process, a service call, direct SQL", "without live data update"],
            because: "nothing re-reads the rows after a server-side write the page is not told about");
        guide.Should().Contain("rows the list does not show yet",
            because: "the page re-reads only the rows it shows, so an updated row that starts to match stays out");
        guide.Should().Contain("`crt.Summaries`",
            because: "a summary element refreshes itself, unlike a total the page code computes");
    }

    [Test]
    [Description("The add-existing example of the related list guide does not reload the list after its sdk.Model inserts.")]
    public void RelatedListGuide_ShouldNotReloadTheListAfterItsInserts()
    {
        string guide = ProcessGuideSet.Read(Root.Value, Guides + "related-data/list.md");
        int start = guide.IndexOf("usr.AddExistingSkillsRequest\",", StringComparison.Ordinal);
        start.Should().BePositive(because: "the add-existing example must be found");
        string example = guide[start..guide.IndexOf("Unlinking is a plain delete", start, StringComparison.Ordinal)];

        example.Should().Contain("linkModel.insert(").And.NotContain("type: \"crt.LoadDataRequest\"",
            because: "the page shows the inserted links itself, and a reload can drop the rows");
        example.Should().Contain($"`{GuideId}`", because: "the rule has one owner and is cited here");
    }

    [Test]
    [Description("The dashboard and process-page platform facts sit in their owning guides.")]
    public void PlatformFacts_ShouldSitInTheirOwners()
    {
        ProcessGuideSet.Read(Root.Value, Guides + "dashboards/design.md")
            .Should().ContainAll("\"relationPath\": \"PDS.Id\"", "crypto.randomUUID()");
        ProcessGuideSet.Read(Root.Value, Guides + "dashboards/rights.md")
            .Should().ContainAll("SysDashboard", "get-record-rights");
        ProcessGuideSet.Read(Root.Value, Guides + "processes/preconfigured-page.md")
            .Should().ContainAll("crt.CompleteProcessElementRequest", "features.editable.floatingEditPanel",
                "features.editable.enable: false");
        ProcessGuideSet.Read(Root.Value, Guides + "page-schema/handlers-requests.md")
            .Should().Contain("crt.CompleteProcessElementRequest");
    }

    [TestCase("sdk.AggregationEvalType")]
    [TestCase("sdk.AggregationType")]
    [TestCase("sdk.FilterType")]
    [TestCase("sdk.LicenseService")]
    [TestCase("sdk.LogicalOperatorType")]
    [TestCase("sdk.SchemaModalService")]
    [TestCase("sdk.SysValuesService")]
    [TestCase("getCanExecuteOperations(")]
    [TestCase(".addSchemaColumnBetweenFilterWithParameters(")]
    [TestCase(".addSchemaColumnInFilterWithParameters(")]
    [TestCase(".addSchemaColumnIsNotNullFilter(")]
    [TestCase(".addSchemaColumnIsNullFilter(")]
    [Description("Each less common public SDK name is written in a creatio-devkit-common* guide in the form a consumer extracts.")]
    public void LessCommonSdkName_ShouldBeDocumentedInExtractableForm(string name) =>
        SdkGuides.Value.Should().Contain(name);

    private static readonly Lazy<string> SdkGuides = new(() => string.Concat(
        Directory.EnumerateFiles(Path.Combine(Root.Value, "guidance", "mcp", "guides", "page-schema"),
            "creatio-devkit-common*.md").Select(File.ReadAllText)));
}
