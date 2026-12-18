using System.Text.Json;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Keeps the Classic UI articles in shape. `classic-ui` owns finding the surface of a Classic section and states the
/// clio boundary of its two tools; `classic-ui-page-layers` owns the layer model; `classic-ui-patterns` owns the
/// platform idioms and the hand-offs. The business rule enums are pinned to the values `BusinessRuleModule` declares,
/// because the earlier skill text named a `VISIBILITY` rule type that does not exist.
/// </summary>
[TestFixture]
public sealed class ClassicUiGuidanceTests
{
    private const string IndexPath = "guidance/mcp/guides/platform/classic-ui/index.md";
    private const string LayersPath = "guidance/mcp/guides/platform/classic-ui/page-layers.md";
    private const string PatternsPath = "guidance/mcp/guides/platform/classic-ui/patterns.md";
    private const string Boundary = "clio 8.1.0.101 or later";

    private static readonly string[] ItemIds = ["classic-ui", "classic-ui-page-layers", "classic-ui-patterns"];

    private static string Root()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "bundle-source.json")))
        {
            directory = directory.Parent;
        }
        return directory?.FullName ?? throw new DirectoryNotFoundException("Repository root not found.");
    }

    // Line breaks and indentation are layout, not content: a rule wrapped across lines is still the rule.
    private static string Normalized(string text) =>
        string.Join(" ", text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private static string Read(string relativePath) => File.ReadAllText(Path.Combine(Root(), relativePath));

    [Test]
    [Description("The boundary comes right after the Scope paragraph, before any tool shape.")]
    public void ClassicUi_ShouldStateTheBoundaryAfterTheScope()
    {
        // Arrange
        string[] paragraphs = Read(IndexPath).Split("\n\n", StringSplitOptions.RemoveEmptyEntries);

        // Act
        int scope = Array.FindIndex(paragraphs, paragraph => paragraph.StartsWith("Scope:", StringComparison.Ordinal));

        // Assert
        scope.Should().BeGreaterThan(0, because: "the article opens with its title, then its Scope paragraph");
        paragraphs[scope + 1].Should().StartWith("Boundary:").And.Contain(Boundary)
            .And.Contain("stop and tell the user to update clio")
            .And.Contain("its `childPageSchemas` is always empty",
                because: "the tools exist from 8.1.0.94, so the boundary must say why that version is not enough");
    }

    [Test]
    [Description("The display value of a per-type edit page names its own, later clio version.")]
    public void ClassicUi_ShouldStateTheVersionOfTheTypeDisplayValue()
    {
        // Act
        string index = Read(IndexPath);

        // Assert
        index.Should().Contain("`typeColumnDisplayValue` (clio 8.1.0.123 or later");
    }

    [Test]
    [Description("Every Classic UI catalog entry starts with the boundary, so get-guidance list shows it before the article is opened.")]
    public void BundleSource_ShouldStartEveryClassicUiDescriptionWithTheBoundary()
    {
        // Arrange
        using JsonDocument source = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(Root(), "bundle-source.json")));

        // Act
        string[] descriptions = [.. source.RootElement.GetProperty("resources").EnumerateArray()
            .Where(resource => ItemIds.Contains(resource.GetProperty("itemId").GetString()))
            .Select(resource => resource.GetProperty("description").GetString()!)];

        // Assert
        descriptions.Should().HaveCount(ItemIds.Length, because: "each Classic UI article is declared once");
        descriptions.Should().OnlyContain(description => description.StartsWith($"Needs {Boundary}.", StringComparison.Ordinal));
    }

    [TestCase(IndexPath, "`classic-ui-page-layers`", TestName = "ClassicUi_ShouldPointToTheLayersArticle")]
    [TestCase(IndexPath, "`classic-ui-patterns`", TestName = "ClassicUi_ShouldPointToThePatternsArticle")]
    [TestCase(IndexPath, "a census row related to the entity that your walk did not reach is a missed attachment",
        TestName = "ClassicUi_ShouldUseTheCensusAsTheCompletenessCheck")]
    [TestCase(IndexPath, "Read `warnings` first.", TestName = "ClassicUi_ShouldReadTheManifestWarningsFirst")]
    [TestCase(IndexPath, "A detail's edit page is never named in the master page's body.",
        TestName = "ClassicUi_ShouldStateThatChildEditPagesAreRegistryRows")]
    [TestCase(LayersPath, "Never from a page payload's `packageName`",
        TestName = "ClassicUiPageLayers_ShouldWarnAboutThePayloadPackageName")]
    [TestCase(LayersPath, "An absence is a customization",
        TestName = "ClassicUiPageLayers_ShouldCountARemoveAsACustomization")]
    [TestCase(LayersPath, "the layer itself, the lower layers of the same chain, the parent-template chain, then the platform base schemas",
        TestName = "ClassicUiPageLayers_ShouldStateTheResolutionOrder")]
    [TestCase(PatternsPath, "`RuleType` `DISABLED` -1, `BINDPARAMETER` 0, `FILTRATION` 1, `AUTOCOMPLETE` 2, `POPULATE_ATTRIBUTE` 3; `Property` `VISIBLE` 0, `ENABLED` 1, `REQUIRED` 2, `READONLY` 3",
        TestName = "ClassicUiPatterns_ShouldPinTheBusinessRuleEnums")]
    [TestCase(PatternsPath, "There is no visibility rule type",
        TestName = "ClassicUiPatterns_ShouldStateThatVisibilityIsABindParameterRule")]
    [TestCase(PatternsPath, "The tag is the name of the method to run on the record page's view model.",
        TestName = "ClassicUiPatterns_ShouldExplainTheCardActionTag")]
    [TestCase(PatternsPath, "Say \"the implementation is not a configuration schema on this stand\", not \"not found\".",
        TestName = "ClassicUiPatterns_ShouldNotCallAMissingSchemaNotFound")]
    [Description("Each Classic UI article keeps the fact it owns.")]
    public void ClassicUiArticle_ShouldStateTheFact(string path, string fact)
    {
        // Act
        string normalized = Normalized(Read(path));

        // Assert
        normalized.Should().Contain(fact, because: "the owning article must keep the fact it owns");
    }

    [Test]
    [Description("The routing map sends Classic UI reading to classic-ui.")]
    public void Routing_ShouldRouteClassicUiToTheEntryArticle()
    {
        // Act
        string routing = Read("guidance/mcp/guides/routing.md");

        // Assert
        routing.Should().Contain("-> name=classic-ui\n", because: "an agent asked about a Classic page must find the entry article");
    }
}
