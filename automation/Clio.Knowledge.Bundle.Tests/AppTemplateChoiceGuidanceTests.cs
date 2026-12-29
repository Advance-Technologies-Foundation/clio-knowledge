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
    private static string Read(params string[] path) =>
        System.Text.RegularExpressions.Regex.Replace(
            File.ReadAllText(Path.Combine([ProcessGuideSet.FindRepositoryRoot(), "guidance", "mcp", "guides", .. path])),
            @"\s+", " ");

    [Test]
    [Description("app-modeling owns the template choice, including what to do when the request is unclear or nobody can answer.")]
    public void AppModeling_ShouldOwnTheTemplateChoice()
    {
        // Act
        string guide = Read("applications", "app-modeling.md");

        // Assert
        guide.Should().Contain("Users manage records in the app: `AppFreedomUI`.",
            because: "an ordinary app must keep its starter section");
        guide.Should().Contain("The app has no section of its own (shared schemas, a library, an integration package): `EmptyApp`",
            because: "an agent that does not know the empty template creates a section and then deletes it");
        guide.Should().Contain("Unclear: ask the user. Cannot ask: `EmptyApp`, and say so in the final summary",
            because: "a section can be added later, but removing an unwanted one leaves a table behind");
    }

    [Test]
    [Description("app-modeling says what EmptyApp leaves out, and does not claim that every create-app call creates a section.")]
    public void AppModeling_ShouldSayWhatEmptyAppLeavesOut()
    {
        // Act
        string guide = Read("applications", "app-modeling.md");

        // Assert
        guide.Should().Contain("no section, schemas or package dependencies, and no `canonical-main-entity-name`.",
            because: "an agent must not wait for a main entity that is never created");
        guide.Should().Contain("Before its first schema run `add-package-dependency` (at least `CrtCore`",
            because: "a package that depends on nothing refuses BaseEntity as a parent");
        guide.Should().Contain("`AppFreedomUI` creates: a package named after `code`",
            because: "the list of generated artifacts holds for the section template only");
        guide.Should().NotContain("`create-app` creates: a package",
            because: "EmptyApp creates none of the listed section, entity and pages");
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
        string guide = Read("applications", "existing-app-maintenance.md");

        // Assert
        guide.Should().Contain("\"add a new section to this existing app\" (the first one too)",
            because: "an app created with EmptyApp gets its first section this way");
    }
}
