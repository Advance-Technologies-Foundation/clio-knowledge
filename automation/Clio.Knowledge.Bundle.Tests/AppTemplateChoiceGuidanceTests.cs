using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Pins the choice of the <c>create-app</c> template: an app without a section of its own is created with
/// <c>EmptyApp</c>, never by creating a starter section and deleting it.
/// </summary>
[TestFixture]
public sealed class AppTemplateChoiceGuidanceTests
{
    private static string Read(string guide) =>
        NonResidentToolCallGuidanceTests.Collapse(
            ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), $"guidance/mcp/guides/{guide}"));

    [Test]
    [Description("app-modeling owns the template choice, including what to do when the request is unclear or nobody can answer.")]
    public void AppModeling_ShouldOwnTheTemplateChoice()
    {
        // Act
        string guide = Read("applications/app-modeling.md");

        // Assert
        guide.Should().Contain("`template-code` choice, BEFORE `create-app`. Users manage records in the app: `AppFreedomUI`.",
            because: "an ordinary app must keep its starter section");
        guide.Should().Contain("Only a home page: `AppWithHomePage`. Neither (shared schemas, a library, an integration package): `EmptyApp`; never create a starter section to delete it.",
            because: "an agent that does not know the empty template creates a section and then deletes it");
        guide.Should().Contain("Unclear: ask the user. Cannot ask: `EmptyApp`, and say so in the final summary",
            because: "a section can be added later, but removing an unwanted one leaves a table behind");
    }

    [Test]
    [Description("app-modeling says what EmptyApp leaves out, and allows adding the first section later.")]
    public void AppModeling_ShouldSayWhatEmptyAppLeavesOut()
    {
        // Act
        string guide = Read("applications/app-modeling.md");

        // Assert
        guide.Should().Contain("no section, schemas or package dependencies, and no `canonical-main-entity-name`.",
            because: "an agent must not wait for a main entity that is never created");
        guide.Should().Contain("Before its first schema run `add-package-dependency` (at least `CrtCore`",
            because: "a package that depends on nothing refuses BaseEntity as a parent");
        guide.Should().Contain("`create-app` -> (`EmptyApp` only: `add-package-dependency`) -> `sync-schemas`",
            because: "an agent that follows the canonical flow must not reach the first schema without a dependency");
        guide.Should().Contain("`AppFreedomUI` and `AppFreedomUIv2` create: a package named after `code`",
            because: "the list of generated artifacts holds for the section templates only");
        guide.Should().Contain("`create-app-section` is only for a section the app lacks: its first",
            because: "an app created with EmptyApp may get its first section later");
    }

    [Test]
    [Description("The dependency guide recognizes the error an empty dependency list causes.")]
    public void PackageDependencies_ShouldRecognizeAnUnavailableParent()
    {
        // Act
        string guide = Read("backend/package-dependencies.md");

        // Assert
        guide.Should().Contain("`Parent schema '<X>' is not available for package '<P>'`",
            because: "an agent looks the error up in the guide that owns dependencies");
        guide.Should().Contain("`app-modeling` owns what to add before its first schema",
            because: "the EmptyApp rule has one owner, and this guide cites it");
        guide.Should().Contain("add one only for the missing-dependency symptoms above",
            because: "the guide must not forbid the dependency this error asks for");
    }

    [Test]
    [Description("The placement guide does not promise a section for a template that creates none.")]
    public void Workplaces_ShouldLimitTheDefaultPlacementToTemplatesWithASection()
    {
        // Act
        string guide = Read("applications/workplaces.md");

        // Assert
        guide.Should().Contain("When its template creates a section, `create-app` registers it in `My applications`",
            because: "an agent must not search for the section and bindings of an EmptyApp app");
    }

    [Test]
    [Description("The navigation gate does not ask where to place an app that adds nothing to navigation.")]
    public void CoreRules_ShouldNotAskForThePlacementOfAnEmptyApp()
    {
        // Act
        string coreRules = Read("core-rules.md");

        // Assert
        coreRules.Should().Contain("with `template-code` `EmptyApp` it adds nothing to navigation, so there is nothing to ask",
            because: "the question has no meaning for an app without a section or a home page");
    }

    [Test]
    [Description("The guide that owns the section flows covers the first section of an app that has none.")]
    public void ExistingAppMaintenance_ShouldCoverTheFirstSection()
    {
        // Act
        string guide = Read("applications/existing-app-maintenance.md");

        // Assert
        guide.Should().Contain("\"add a new section to this existing app\" (the first one too)",
            because: "an app created with EmptyApp gets its first section this way");
    }
}
