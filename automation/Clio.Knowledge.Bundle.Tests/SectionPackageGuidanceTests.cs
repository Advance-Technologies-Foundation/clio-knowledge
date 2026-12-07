using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Pins the section-package rules of the existing-app maintenance guide: where Creatio puts a new
/// section, the <c>package-name</c> refusal, the ban on switching the current package or registering
/// the section by hand, and the pointer to the complete binding set in the details article.
/// </summary>
[TestFixture]
public sealed class SectionPackageGuidanceTests
{
    private static string Read(params string[] path) =>
        System.Text.RegularExpressions.Regex.Replace(
            File.ReadAllText(Path.Combine([ProcessGuideSet.FindRepositoryRoot(), .. path])), @"\s+", " ");

    private static string Guide() =>
        Read("guidance", "mcp", "guides", "applications", "existing-app-maintenance.md");

    private static string Details() =>
        Read("guidance", "mcp", "guides", "applications", "existing-app-maintenance-details.md");

    [Test]
    [Description("The main article keeps the package-name refusal and the no-switch, no-hand-registration rules.")]
    public void ExistingAppMaintenance_ShouldKeepTheSectionPackageRules()
    {
        // Arrange
        string[] requiredFacts =
        [
            "Creatio creates a section in the app's CURRENT package if editable (else see details), never in one the caller picks.",
            "To require a package, pass `package-name`",
            "clio refuses BEFORE any change when Creatio would use another one and names it.",
            "On a refusal do NOT switch the current package or hand-register the section",
            "The `create-app-section` result's `package-name` is where the section landed; read all `warnings`.",
            "Do NOT register a section by hand instead of `create-app-section`",
            "If the user insists, use the full binding set in `existing-app-maintenance-details`."
        ];

        // Act
        string guide = Guide();

        // Assert
        guide.Should().ContainAll(requiredFacts,
            because: "without these rules an agent predicts the wrong package or hand-registers a section that breaks on the next environment");
    }

    [Test]
    [Description("The details article keeps the fallback order and the complete hand-registration binding set.")]
    public void ExistingAppMaintenanceDetails_ShouldKeepTheFallbackOrderAndBindingSet()
    {
        // Arrange
        string[] requiredFacts =
        [
            "the app's editable current package, else its editable primary package, else another editable package of the app, else a NEW package it creates and makes current.",
            "a current or primary package that is not editable is skipped.",
            "find a section's package by `SysModuleEntity_<SectionCode>`.",
            "its `SysModule` row; its OWN `SysModuleEntity` row",
            "one `SysModuleInWorkplace` row per workplace",
            "the object's `EntityEditPagesUITypes` row when the Freedom UI page must open by default."
        ];

        // Act
        string details = Details();

        // Assert
        details.Should().ContainAll(requiredFacts,
            because: "the main article points here for the package fallback order and the full binding set");
    }
}
