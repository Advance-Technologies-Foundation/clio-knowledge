using System.Text.Json;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Pins the guide for custom mobile components: the routes to it, the user's decision before any file is created, the
/// pointer to the AI guides shipped in <c>@creatio/mobile-common</c>, and the clio checks it explains.
/// <c>automation/mobile-view-elements-check</c> builds its example.
/// </summary>
[TestFixture]
public sealed class MobileViewElementsGuidanceTests
{
    private const string GuideId = "mobile-view-elements";
    private const string MobileFolder = "guidance/mcp/guides/platform/mobile/";
    private const string GuidePath = MobileFolder + "view-elements.md";

    [Test]
    [Description("Routing and the mobile guides send work on a custom mobile component to the guide.")]
    public void RelatedGuides_ShouldLinkToTheGuide()
    {
        // Act
        string route = Read("guidance/mcp/guides/routing.md").Split('\n')
            .Single(line => line.Contains("name=" + GuideId, StringComparison.Ordinal));

        // Assert
        route.Should().Contain("MOBILE: custom component (`usr.*`) or no built-in fits",
                because: "a requirement no built-in component meets names no component API and still has to reach the guide");
        foreach (string file in new[] { "page-modification.md", "web-to-mobile-conversion.md", "web-to-mobile-reason-codes.md" })
        {
            Read(MobileFolder + file).Should().Contain($"`{GuideId}`",
                because: $"{file} meets custom components and does not own their rules");
        }
    }

    [Test]
    [Description("The conversion guides offer a view element for a custom web component instead of only dropping it.")]
    public void ConversionGuides_ShouldOfferAViewElement_ForACustomWebComponent()
    {
        // Assert
        Read(MobileFolder + "web-to-mobile-conversion.md").Should().Contain("a mobile view element as an option");
        Read(MobileFolder + "web-to-mobile-reason-codes.md").Should().Contain("offer a mobile view element");
    }

    [Test]
    [Description("The guide is declared in the manifest and its description says when it applies.")]
    public void Guide_ShouldBeDeclaredInTheManifest()
    {
        // Arrange
        using JsonDocument source = JsonDocument.Parse(File.ReadAllBytes(
            Path.Combine(ProcessGuideSet.FindRepositoryRoot(), "bundle-source.json")));

        // Act
        JsonElement resource = source.RootElement.GetProperty("resources").EnumerateArray()
            .Single(item => item.GetProperty("itemId").GetString() == GuideId);

        // Assert
        resource.GetProperty("role").GetString().Should().Be("guidance");
        resource.GetProperty("sourcePath").GetString().Should().Be(GuidePath);
        resource.GetProperty("description").GetString().Should().Contain("built-in components first")
            .And.Contain("Needs Creatio Mobile 10.3 or later",
                because: "the catalog shows the boundary before the article is opened");
    }

    [Test]
    [Description("Built-in components come first, and the user decides before the module is created.")]
    public void Guide_ShouldAskTheUser_BeforeTheModuleIsCreated()
    {
        // Arrange
        string guide = Read(GuidePath);

        // Act
        int decision = guide.IndexOf("A view element MUST be the user's decision", StringComparison.Ordinal);
        int creation = guide.IndexOf("2. Create the module", StringComparison.Ordinal);

        // Assert
        decision.Should().BePositive().And.BeLessThan(creation,
            because: "an agent that reads the steps in order must meet the question before it scaffolds anything");
        guide.Should().Contain("If one does, MUST use it and MUST NOT create a view element")
            .And.Contain("No clear yes: do not scaffold, build, publish or place a view element");
    }

    [Test]
    [Description("The guide explains the arguments and the refusals of clio, and that a confirmation states the user's decision.")]
    public void Guide_ShouldExplainTheChecksOfClio()
    {
        // Assert
        Read(GuidePath).Should().Contain("Always pass `workspace-path`")
            .And.Contain("`custom-component-not-declared`", because: "clio starts the refusal with this marker")
            .And.Contain("`custom-component-confirmation-required`", because: "clio starts the refusal with this marker")
            .And.Contain("MUST NOT pass a type because the refusal names it",
                because: "repeating the call with the type from the refusal would skip the user");
    }

    [Test]
    [Description("The guide sends the agent to the AI guides of the SDK and does not copy the catalog of primitives.")]
    public void Guide_ShouldPointAtTheSdkGuides()
    {
        // Assert
        Read(GuidePath).Should().Contain("node_modules/@creatio/mobile-common/AI_GUIDES_INDEX.md")
            .And.Contain("`catalog/base-types.json` and `catalog/crt-types.json`")
            .And.Contain("they are not repeated here");
    }

    private static string Read(string path) =>
        File.ReadAllText(Path.Combine(ProcessGuideSet.FindRepositoryRoot(), path)).ReplaceLineEndings("\n");
}
