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
    [Description("The guide keeps one palette, the saturated Academy colors in their published order, and names no other color.")]
    public void LookupColorsGuide_ShouldKeepThePaletteInOrder()
    {
        // Arrange
        string[] palette =
        [
            "#A6DE00", "#00C853", "#22AC14", "#FFAC07", "#FF8800", "#F9307F", "#FF6534", "#FF4013",
            "#B87CCF", "#7848EE", "#0091EA", "#0058EF", "#03A9F4", "#4F43C2", "#009688", "#00BFA5"
        ];

        // Act
        string guide = Guide();

        // Assert
        guide.Should().Contain($"in their order. This is not the section icon palette; do not mix the two. `{string.Join("`, `", palette)}`.",
            because: "the colors are copied verbatim from Creatio Academy and picked in this order");
        NamedColors(guide).Should().BeSubsetOf(palette,
            because: "an agent stores the colors it reads here, and a light one would show almost white");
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
            "the first palette color, in order, that no record of the lookup uses yet",
            "All 16 palette colors are in use: stop and ask the user",
            "Keep a value's existing color unless the user asks to recolor it",
            "Each MUST match `#RRGGBB`"
        ];

        // Act
        string guide = Guide();

        // Assert
        guide.Should().ContainAll(requiredFacts,
            because: "without the full value set and the first-unused rule two values get the same color");
        Read("guidance", "mcp", "guides", "applications", "lookup-colors.md").ReplaceLineEndings("\n")
            .Should().Contain("rerun keeps the colors already written.\n       - All 16 palette colors are in use",
                because: "the stop rule is nested under the palette-order branch; status-like values share meaning colors");
        guide.Should().NotContain("Find the record `Id`s with `dataforge-find-lookups`",
            because: "dataforge-find-lookups is a scored search and cannot list every value of a lookup");
    }

    [Test]
    [Description("Status-like lookups take a color by the value's meaning or level, on every value.")]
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
            "the app's colors come first (product decision of 2026-12-28): reuse its color for the same meaning, for a new lookup too",
            "take the table's only where the app's says the opposite or fails Chip contrast (Palette); tell the user.",
            "An existing color that contradicts its value's meaning (green on a problem value) stays: tell the user and offer to recolor it",
            "the second shade is only for two values of one lookup that share a meaning and that the user wants told apart, and for cold and low (Palette)",
            "| positive, done, resolved, on track | `#00C853` | `#22AC14` |",
            "| needs attention, waiting, paused; warm, medium | `#FFAC07` | `#FF8800` |",
            "| a problem that needs action: stopped, overdue, failed, at risk; hot, high | `#FF4013` | `#FF6534` |",
            "| in progress, active, not yet judged; cold, low (takes the second shade) | `#0058EF` | `#0091EA` |",
            "| neutral: draft, inactive, not started, closed without a judged outcome, a routine outcome such as Lost or Rejected, which must not look like a failure | `#B87CCF` | `#4F43C2` |",
            "With more levels, ask which hues",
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
    [Description("The guide stores saturated colors, because the chip shows the stored color at 20% opacity, and handles a light one.")]
    public void LookupColorsGuide_ShouldStoreSaturatedColors()
    {
        // Arrange
        string[] requiredFacts =
        [
            "The chip shows the stored color at 20% opacity, so never store a light color (every channel `CC` or above): it shows almost white",
            "When one is already stored or named by the user, say so and offer a palette color, by meaning for a status-like lookup; the user decides",
            "Then apply the light color and contrast rules (Palette)",
            "Then apply Chip contrast (Palette) before step 4",
            "chip text is 5.2:1 or more on white for every palette color",
            "background = 204 plus 0.2 x channel, text = channel / 2",
            "Under 4.5:1 tell the user the ratio and a more contrasting option, then write their choice, or the picked color if they choose none; keep it across the app"
        ];

        // Act
        string guide = Guide();

        // Assert
        guide.Should().ContainAll(requiredFacts,
            because: "a light color stored as is loses its hue on the page, and page-modification-design leaves a color under 4.5:1 to the user");
        guide.Should().NotContain("Status-like lookups do not take auxiliary colors",
            because: "the auxiliary colors are the only ones the guide stores");
    }

    [Test]
    [Description("The chip text of every color the guide stores has the contrast the guide states.")]
    public void LookupColorsGuide_ShouldStoreReadableColors()
    {
        // Arrange
        string[] colors = NamedColors(Guide());

        // Act
        string[] lowContrast = [.. colors.Where(color => ChipContrast(color) < 5.2)];

        // Assert
        colors.Should().HaveCount(16, because: "the palette holds every color the guide stores");
        lowContrast.Should().BeEmpty(because: "a color the guide prescribes needs no question to the user about contrast");
    }

    private static string[] NamedColors(string guide) =>
        [.. System.Text.RegularExpressions.Regex.Matches(guide, "#[0-9A-Fa-f]{6}\\b").Select(match => match.Value).Distinct()];

    private static double ChipContrast(string color)
    {
        int[] channels = [.. Enumerable.Range(0, 3).Select(index => Convert.ToInt32(color.Substring(1 + index * 2, 2), 16))];
        double background = Luminance(channels.Select(channel => 204 + 0.2 * channel));
        double text = Luminance(channels.Select(channel => channel / 2.0));
        return (background + 0.05) / (text + 0.05);
    }

    private static double Luminance(IEnumerable<double> channels)
    {
        double[] linear = [.. channels.Select(channel => channel / 255)
            .Select(value => value <= 0.03928 ? value / 12.92 : Math.Pow((value + 0.055) / 1.055, 2.4))];
        return 0.2126 * linear[0] + 0.7152 * linear[1] + 0.0722 * linear[2];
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
