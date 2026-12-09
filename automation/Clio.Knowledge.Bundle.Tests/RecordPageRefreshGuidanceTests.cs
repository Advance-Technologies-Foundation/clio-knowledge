using System.Text.RegularExpressions;
using FluentAssertions;
using FluentAssertions.Execution;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Guards ENG-108403: when a business process or an integration changes the record open on a Freedom UI
/// page, an agent must reach for the object's "Enable live data update" or the standard Refresh data
/// action (<c>crt.LoadDataRequest</c> with <c>refreshDataConfig.mode = RefreshAll</c>) instead of writing
/// custom reload code. Field feedback showed agents building a custom refresh request because no guide
/// named either answer.
/// </summary>
[TestFixture]
public sealed class RecordPageRefreshGuidanceTests
{
    private const string RequestGuide = "guidance/mcp/guides/page-schema/handlers-requests.md";
    private const string ObjectGuide = "guidance/mcp/guides/applications/app-modeling-details.md";

    [Test]
    [Description("Keeps the record-page refresh decision: live data update or the standard Refresh data binding, never custom reload code.")]
    public void RequestGuide_ShouldPreferStandardRefreshForServerSideChanges()
    {
        // Arrange
        string guide = ReadNormalized(RequestGuide);

        // Act
        bool ownsSection = guide.Contains("Server-side changes to an open record page");

        // Assert
        ownsSection.Should().BeTrue(because: "the request guide owns the refresh decision for an open record page");
        guide.Should().ContainAll(
            new[] {
                "enable live data update on the object for automatic refresh",
                "use the Designer's **Refresh data** action",
                """{"request":"crt.LoadDataRequest","params":{"refreshDataConfig":{"mode":"RefreshAll"}}}""",
                "through the entity layer",
                "A write below the entity layer",
                "Do NOT add a custom reload request or handler",
                "get-guidance name=page-schema-handlers"
            },
            because: "an agent must find both standard answers, the exact binding and the ban on custom reload code");
    }

    [Test]
    [Description("Keeps the object setting gated on the installed clio contract, points verification at the merged effective value, keeps the layer readback distinct from it, and states that a dependent package layer can switch the setting off, with the versions and date it was observed on.")]
    public void ObjectGuide_ShouldGateTheClioOptionAndDistinguishLayerReadbackFromTheEffectiveSetting()
    {
        // Arrange
        string guide = ReadNormalized(ObjectGuide);

        // Act
        bool namesSetting = guide.Contains("**Enable live data update** (`UseLiveEditing`)");

        // Assert
        namesSetting.Should().BeTrue(because: "the object guide owns the live data update setting");
        guide.Should().ContainAll(
            new[] {
                "`set-entity-schema-properties --use-live-editing true` only if `get-tool-contract`",
                "If the option is absent, use the designer.",
                "Verify the effective setting with the merged read",
                "that depends on the package where the setting is `true` switches it off when it saves `false`",
                "a layer that does not depend on that package does not switch it off",
                "On Creatio 10.2.1166 and 10.3.1314 (2026-12-09)",
                "A merged `null` means the value is unknown",
                "so a `false` there does not mean live data update is off."
            },
            because: "older clio builds lack the option, the merged read is the effective value, a dependent package layer can switch the setting off, the rule carries the versions and date it was observed on, and a package-layer read is not the effective value");
        guide.Should().NotContain("but never off",
            because: "a package layer that depends on the package holding the setting does switch it off");
    }

    [Test]
    [Description("Keeps the stale-record-page symptom routed to the guide that owns the refresh decision.")]
    public void Routing_ShouldSendStaleRecordPageSymptomsToTheRefreshGuide()
    {
        // Arrange
        string routing = ReadNormalized(ProcessGuideSet.RoutingPath);

        // Act
        int symptomRow = routing.IndexOf(
            "(\"the page does not show what the process changed\") -> name=page-schema-handlers-requests",
            StringComparison.Ordinal);
        int dcmRow = routing.IndexOf("Stages of an object, a stage bar on its page", StringComparison.Ordinal);

        // Assert
        using (new AssertionScope())
        {
            symptomRow.Should().BeGreaterThanOrEqualTo(0,
                because: "the user's own words for the symptom must route to the refresh rule");
            dcmRow.Should().BeGreaterThanOrEqualTo(0, because: "the DCM stage-bar row is the anchor for the order check");
            symptomRow.Should().BeLessThan(dcmRow,
                because: "a stale stage bar must reach the refresh rule ahead of the DCM rows");
        }
    }

    private static string ReadNormalized(string path) =>
        Regex.Replace(ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), path), @"\s+", " ");
}
