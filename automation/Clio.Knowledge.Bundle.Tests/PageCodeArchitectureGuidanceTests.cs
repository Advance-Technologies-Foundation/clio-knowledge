using System.Text.Json;
using System.Text.RegularExpressions;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Pins the Freedom UI page code architecture guide and the facts it moved into their owners: every handler
/// example returns the result of <c>next.handle</c> (clio's <c>handler-without-next</c> page lint warns on one
/// that does not), the guide is cataloged and routed, the platform facts for dashboards and process pages sit in
/// their owning guides, and the less common <c>@creatio-devkit/common</c> names are written in the form a consumer
/// extracts from the <c>creatio-devkit-common*</c> guides (<c>sdk.Name</c>, <c>.addSchemaColumn...(</c>).
/// </summary>
[TestFixture]
public sealed class PageCodeArchitectureGuidanceTests
{
    private const string GuideId = "page-schema-code-architecture";

    // A statement that calls next and drops what it returns.
    private static readonly Regex BareNextCall =
        new(@"^\s*await\s+next\??\.handle\([^)]*\)\s*;", RegexOptions.Compiled);

    // A statement that keeps the result of next in a local; the same handler must return that local.
    private static readonly Regex StoredNextCall =
        new(@"^\s*(?:const|let|var)\s+(\w+)\s*=\s*await\s+next\??\.handle\([^)]*\)\s*;", RegexOptions.Compiled);

    private static readonly Regex HandlerStart = new(@"^\s*(?:request:|handler:)", RegexOptions.Compiled);
    private static readonly Regex BareReturn = new(@"^\s*return\s*;", RegexOptions.Compiled);

    [Test]
    [Description("No handler example under guidance/ calls next.handle without returning its result (handler-without-next).")]
    public void HandlerExamples_ShouldReturnTheResultOfNext()
    {
        // Arrange
        string guidanceRoot = Path.Combine(FindRepositoryRoot(), "guidance");
        List<string> violations = [];

        // Act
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
                string[] rest = HandlerRest(lines, i + 1);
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

        // Assert
        violations.Should().BeEmpty(
            because: "clio's handler-without-next lint warns on a handler that runs next and does not return its result, so an example that does teaches the warning");
    }

    [Test]
    [Description("The page code architecture guide is declared in the catalog and named by routing and by the handlers guide.")]
    public void CodeArchitectureGuide_ShouldBeCatalogedAndRouted()
    {
        // Arrange
        string root = FindRepositoryRoot();
        using JsonDocument source = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "bundle-source.json")));
        string routing = ReadGuide(root, "routing.md");
        string handlers = ReadGuide(root, "page-schema", "handlers.md");

        // Act
        string[] itemIds = source.RootElement.GetProperty("requirements").GetProperty("itemIds")
            .EnumerateArray().Select(item => item.GetString()!).ToArray();
        JsonElement resource = source.RootElement.GetProperty("resources").EnumerateArray()
            .Single(item => item.GetProperty("itemId").GetString() == GuideId);

        // Assert
        itemIds.Should().Contain(GuideId);
        resource.GetProperty("sourcePath").GetString().Should().Be("guidance/mcp/guides/page-schema/code-architecture.md");
        routing.Should().Contain($"name={GuideId}", because: "an agent writing page code must discover the guide from routing");
        handlers.Should().Contain($"`{GuideId}`", because: "the handlers guide is where an agent writing a handler already is");
    }

    [Test]
    [Description("The guide owns its rules and cites the owners of the rules it depends on instead of restating them.")]
    public void CodeArchitectureGuide_ShouldOwnItsRulesAndCiteTheRest()
    {
        // Arrange
        string guide = ReadGuide(FindRepositoryRoot(), "page-schema", "code-architecture.md");

        // Act
        string[] ownedFacts =
        [
            "SCHEMA_DEPS",
            "Promise.all",
            "getCanExecuteOperations",
            "sdk.AggregationFunction.Sum",
            "fail closed",
            "catch-log-only",
            "catch-discards-error",
            "rights-read-not-batched",
            "sequential-independent-awaits",
            "handler-without-next",
            "designer-readonly-binding"
        ];
        string[] citedOwners =
        [
            "`page-schema-handlers`",
            "`shared-client-logic`",
            "`page-modification-overview`",
            "`esq`",
            "`page-schema-handlers-dispatch`"
        ];

        // Assert
        guide.Should().ContainAll(ownedFacts);
        guide.Should().ContainAll(citedOwners, because: "a rule another guide owns is cited by name, never restated");
    }

    [Test]
    [Description("The dashboard and process-page platform facts sit in their owning guides.")]
    public void PlatformFacts_ShouldSitInTheirOwners()
    {
        // Arrange
        string root = FindRepositoryRoot();
        string design = ReadGuide(root, "dashboards", "design.md");
        string rights = ReadGuide(root, "dashboards", "rights.md");
        string processPage = ReadGuide(root, "processes", "preconfigured-page.md");
        string requests = ReadGuide(root, "page-schema", "handlers-requests.md");

        // Assert
        design.Should().ContainAll("\"relationPath\": \"PDS.Id\"", "crypto.randomUUID()");
        rights.Should().ContainAll("SysDashboard", "no audience of its own");
        processPage.Should().ContainAll("crt.CompleteProcessElementRequest", "no primary data source",
            "features.editable.floatingEditPanel");
        requests.Should().Contain("crt.CompleteProcessElementRequest");
    }

    [TestCase("sdk.AggregationEvalType")]
    [TestCase("sdk.AggregationType")]
    [TestCase("sdk.FilterType")]
    [TestCase("sdk.LicenseService")]
    [TestCase("sdk.LogicalOperatorType")]
    [TestCase("sdk.SchemaModalService")]
    [TestCase("sdk.SysValuesService")]
    [TestCase(".addSchemaColumnBetweenFilterWithParameters(")]
    [TestCase(".addSchemaColumnInFilterWithParameters(")]
    [TestCase(".addSchemaColumnIsNotNullFilter(")]
    [TestCase(".addSchemaColumnIsNullFilter(")]
    [Description("Each less common public SDK name is written in a creatio-devkit-common* guide in the form a consumer extracts.")]
    public void LessCommonSdkName_ShouldBeDocumentedInExtractableForm(string name)
    {
        // Arrange
        string pageSchema = Path.Combine(FindRepositoryRoot(), "guidance", "mcp", "guides", "page-schema");

        // Act
        string sdkGuides = string.Concat(Directory.EnumerateFiles(pageSchema, "creatio-devkit-common*.md")
            .Select(File.ReadAllText));

        // Assert
        sdkGuides.Should().Contain(name);
    }

    // The lines after a next call up to the start of the next handler entry.
    private static string[] HandlerRest(string[] lines, int from) =>
        lines.Skip(from).TakeWhile(line => !HandlerStart.IsMatch(line)).ToArray();

    private static string ReadGuide(string root, params string[] path) =>
        File.ReadAllText(Path.Combine([root, "guidance", "mcp", "guides", .. path]));

    private static string FindRepositoryRoot()
    {
        DirectoryInfo? current = new(TestContext.CurrentContext.TestDirectory);
        while (current is not null && !File.Exists(Path.Combine(current.FullName, "bundle-source.json")))
        {
            current = current.Parent;
        }
        return current?.FullName
            ?? throw new DirectoryNotFoundException("Could not locate the clio-knowledge repository root.");
    }
}
