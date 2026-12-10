using FluentAssertions;
using NUnit.Framework;
using System.Text.Json;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Pins the lookup-colors guide: the palette, the meaning colors of status-like lookups and the pick order, the write path that works for a
/// <c>Color</c> column, the confirmation before a schema change and the whole-article clio boundary.
/// </summary>
[TestFixture]
public sealed class LookupColorsGuidanceTests
{
    private static string Read(params string[] path) =>
        File.ReadAllText(Path.Combine([ProcessGuideSet.FindRepositoryRoot(), .. path]));

    private static string Guide() =>
        System.Text.RegularExpressions.Regex.Replace(
            Read("guidance", "mcp", "guides", "applications", "lookup-colors.md"), @"\s+", " ");

    [Test]
    [Description("The guide keeps both Academy palette sequences in their published order.")]
    public void LookupColorsGuide_ShouldKeepThePaletteInOrder()
    {
        // Arrange
        const string recommended = "Recommended, in order: `#EDF9CC`, `#CCF4DC`, `#D2EED0`, `#FFEECD`, `#FFE7CC`, "
            + "`#FED6E5`, `#FFE0D6`, `#FFD9D0`, `#F1E5F5`, `#E4DAFC`, `#CCE9FB`, `#CCDEFC`, `#CDEEFD`, `#DCD9F3`, "
            + "`#CCEAE7`, `#CCF2ED`.";
        const string auxiliary = "Auxiliary, in order: `#A6DE00`, `#00C853`, `#22AC14`, `#FFAC07`, `#FF8800`, "
            + "`#F9307F`, `#FF6534`, `#FF4013`, `#B87CCF`, `#7848EE`, `#0091EA`, `#0058EF`, `#03A9F4`, `#4F43C2`, "
            + "`#009688`, `#00BFA5`.";

        // Act
        string guide = Guide();

        // Assert
        guide.Should().Contain(recommended,
            because: "the recommended colors are picked in this order, copied verbatim from Creatio Academy");
        guide.Should().Contain(auxiliary,
            because: "the auxiliary colors continue the pick order after the recommended ones");
    }

    [Test]
    [Description("The guide keeps the rules that make the color choice deterministic and collision-free.")]
    public void LookupColorsGuide_ShouldKeepThePickRules()
    {
        // Arrange
        string[] requiredFacts =
        [
            "Read EVERY record of the lookup with `execute-esq`",
            "otherwise by `Name` ascending",
            "the first palette color, recommended in their order and then auxiliary in their order, that no record of the lookup uses yet",
            "All 32 palette colors are in use: stop and ask the user",
            "Keep a value's existing color unless the user asks to recolor it",
            "Each MUST match `#RRGGBB`"
        ];

        // Act
        string guide = Guide();

        // Assert
        guide.Should().ContainAll(requiredFacts,
            because: "without the full value set and the first-unused rule two values get the same color");
        Read("guidance", "mcp", "guides", "applications", "lookup-colors.md").ReplaceLineEndings("\n")
            .Should().Contain("rerun keeps the colors already written.\n       - All 32 palette colors are in use",
                because: "the stop rule is nested under the palette-order branch; status-like values share meaning colors");
        guide.Should().NotContain("Find the record `Id`s with `dataforge-find-lookups`",
            because: "dataforge-find-lookups is a scored search and cannot list every value of a lookup");
    }

    [Test]
    [Description("Status-like lookups take a recommended color by the value's meaning, on every value.")]
    public void LookupColorsGuide_ShouldColorStatusValuesByMeaning()
    {
        // Arrange
        string[] requiredFacts =
        [
            "A status-like lookup is one with a small catalog whose values are a state or a level the user scans for: status, stage, priority, health, risk, result",
            "color its values as part of the build, without waiting for the user to ask",
            "A lookup without state (country, product line, category, tag) stays plain unless the user asks to color it",
            "the color follows the value's meaning, never the palette order",
            "During a build, or when the user asks to color the lookup, color EVERY value of the lookup, the neutral ones included",
            "When the user named only some values, color only those and offer to color the rest",
            "when they already color by meaning, reuse their color for the same meaning instead of the table's when it is a recommended color",
            "An existing color that contradicts its value's meaning (green on a problem value) stays: tell the user and offer to recolor it",
            "| positive, done, resolved, on track | `#CCF4DC` | `#D2EED0` |",
            "| needs attention, waiting, paused | `#FFEECD` | `#FFE7CC` |",
            "| a problem that needs action: stopped, overdue, failed, at risk | `#FFD9D0` | `#FFE0D6` |",
            "| in progress, active, not yet judged | `#CCDEFC` | `#CCE9FB` |",
            "| neutral: draft, inactive, not started, closed without a judged outcome, a routine outcome such as Lost or Rejected, which must not look like a failure | `#F1E5F5` | `#DCD9F3` |",
            "Status-like lookups do not take auxiliary colors",
            "Any other lookup (category, type, tag: values with no state)",
            "The form field, its dropdown and list columns then show them as colored chips with no page change (Evidence)",
            "A list column, a form `crt.ComboBox` field and its dropdown showed colored chips"
        ];

        // Act
        string guide = Guide();

        // Assert
        guide.Should().ContainAll(requiredFacts,
            because: "a status chip colored by palette order can show a problem value in green");
    }

    [Test]
    [Description("A meaning color whose chip text is under 4.5:1 stays prescribed; the user hears the ratio and the more contrasting option.")]
    public void LookupColorsGuide_ShouldLeaveLowContrastMeaningColorsToTheUser()
    {
        // Arrange
        string[] requiredFacts =
        [
            "Chip contrast, a product decision of 2026-12-10: chip text is under 4.5:1 for `#CCF4DC`, `#FFEECD`, `#FFE7CC`, `#F1E5F5` (Evidence)",
            "Before writing one of them, picked or reused, tell the user the ratio",
            "and the more contrasting option, then write their choice, or the picked color if they choose none; keep it across the app",
            "Then apply Chip contrast (Palette) before step 4",
            "Positive: the second shade `#D2EED0`",
            "Neutral: the second shade `#DCD9F3`",
            "Needs attention: none, both its shades are under 4.5:1",
            "under 4.5:1 for `#FFEECD`, `#CCF4DC`, `#FFE7CC`, `#F1E5F5`"
        ];

        // Act
        string guide = Guide();

        // Assert
        guide.Should().ContainAll(requiredFacts,
            because: "page-modification-design leaves a prescribed color under 4.5:1 to the user, and lookup-colors must agree");
        guide.Should().NotContain("need replacing; the platform draws the chip",
            because: "the 2026-12-10 decision answers the open check");
    }

    [Test]
    [Description("The guide reads and sets the object's Color setting through clio instead of sending the user to the Object Designer.")]
    public void LookupColorsGuide_ShouldSetTheColorColumnWithClio()
    {
        // Arrange
        string[] requiredFacts =
        [
            "read `primary-color-column-name`, the column the object's Color setting points to",
            "Set the color column: `set-entity-schema-properties` with the confirmed `package-name`, the `schema-name` and `primary-color-column` = the column",
            "`primary-color-column` needs clio 8.1.0.159 or later: check that `get-tool-contract` for `set-entity-schema-properties` lists it",
            "A clio older than 8.1.0.159 does not return the name: treat the setting as empty",
            "The setting is empty or names a column that is not of type `Color`: with one `Color` column, take it; with several, ask the user which one the lookup should show",
            "run only its \"Set the color column\" bullet",
            "Before setting, read `get-entity-schema-properties` with that `package-name`: the column must be listed there as `Color`, own or inherited",
            "When it is not, another package adds it: ask for a package that depends on that one and set it on a replacing object there (step 2)"
        ];

        // Act
        string guide = Guide();

        // Assert
        guide.Should().ContainAll(requiredFacts,
            because: "clio 8.1.0.159 sets the color column itself, so the Object Designer step is only the fallback for an older clio");
        guide.Should().NotContain("clio has no tool that reads or sets the object's Color setting",
            because: "set-entity-schema-properties sets the color column since clio 8.1.0.159");
    }

    [Test]
    [Description("The guide keeps the write path, the confirmation and the version gate.")]
    public void LookupColorsGuide_ShouldKeepTheWritePathAndGates()
    {
        // Arrange
        string[] requiredFacts =
        [
            "Version boundary: writing the color needs clio 8.1.0.118 or later",
            "stop before any schema change and tell the user to update clio",
            "EXPERIMENTAL:",
            "MUST ask the user for the target package and get explicit confirmation before any schema change",
            "add the column to that schema with `modify-entity-schema-column`",
            "Write each value with `upsert-data-binding-row-db`",
            "MUST NOT use `odata-update` or `odata-create`",
            "MUST NOT use `execute-dataservice-batch`",
            "does NOT write the color into a record that already exists on the target"
        ];

        // Act
        string guide = Guide();

        // Assert
        guide.Should().ContainAll(requiredFacts,
            because: "each rule keeps the agent on the only write path that stores a Color value and away from a half-done schema change");
    }

    [Test]
    [Description("Routing, the sibling guides and the manifest point to the lookup-colors guide.")]
    public void LookupColorsGuide_ShouldBeReachableAndPublished()
    {
        // Arrange
        string routing = Read("guidance", "mcp", "guides", "routing.md");
        string modeling = Read("guidance", "mcp", "guides", "applications", "app-modeling-details.md");
        string bindings = Read("guidance", "mcp", "guides", "pages", "data-bindings.md");
        using JsonDocument manifest = JsonDocument.Parse(Read("bundle-source.json"));

        // Act
        JsonElement resource = manifest.RootElement.GetProperty("resources").EnumerateArray()
            .Single(item => item.GetProperty("itemId").GetString() == "lookup-colors");

        // Assert
        routing.Should().Contain("-> name=lookup-colors",
            because: "agents find a guide only through its routing row");
        modeling.Should().Contain("`get-guidance name=lookup-colors`",
            because: "the owner of the Color column type points to the coloring rules");
        bindings.Should().Contain("`get-guidance name=lookup-colors`",
            because: "the owner of the binding rules points to the coloring rules");
        resource.GetProperty("uri").GetString().Should().Be("docs://knowledge/com.creatio.clio/lookup-colors",
            because: "clio resolves the guide by this URI");
        resource.GetProperty("sourcePath").GetString().Should().Be("guidance/mcp/guides/applications/lookup-colors.md",
            because: "the manifest must publish the reviewed file");
        resource.GetProperty("description").GetString().Should().StartWith("Needs clio 8.1.0.118 or later.",
            because: "a whole-article boundary leads the catalog description");
    }
}
