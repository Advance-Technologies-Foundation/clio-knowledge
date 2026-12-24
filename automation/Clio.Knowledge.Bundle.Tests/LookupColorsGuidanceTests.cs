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
            because: "the recommended colors are what the auxiliary ones show as, pair by pair in this order, copied verbatim from Creatio Academy");
        guide.Should().Contain(auxiliary,
            because: "the auxiliary colors are picked in this order");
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
            "the first auxiliary color, in their order, that no record of the lookup uses yet",
            "a light one counts as its pair",
            "All 16 auxiliary colors are in use: stop and ask the user",
            "Keep a value's existing color unless the user asks to recolor it",
            "Each MUST match `#RRGGBB`"
        ];

        // Act
        string guide = Guide();

        // Assert
        guide.Should().ContainAll(requiredFacts,
            because: "without the full value set and the first-unused rule two values get the same color");
        Read("guidance", "mcp", "guides", "applications", "lookup-colors.md").ReplaceLineEndings("\n")
            .Should().Contain("rerun keeps the colors already written.\n       - All 16 auxiliary colors are in use",
                because: "the stop rule is nested under the palette-order branch; status-like values share meaning colors");
        guide.Should().NotContain("Find the record `Id`s with `dataforge-find-lookups`",
            because: "dataforge-find-lookups is a scored search and cannot list every value of a lookup");
    }

    [Test]
    [Description("Status-like lookups take a saturated color by the value's meaning, or by its level on a scale, on every value.")]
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
            "when they already color by meaning, reuse their color for the same meaning instead of the table's; when it is a light one, use its saturated pair",
            "An existing color that contradicts its value's meaning (green on a problem value) stays: tell the user and offer to recolor it",
            "| positive, done, resolved, on track | `#00C853` | #CCF4DD | `#22AC14` | #D3EED0 |",
            "| needs attention, waiting, paused | `#FFAC07` | #FFEECD | `#FF8800` | #FFE7CC |",
            "| a problem that needs action: stopped, overdue, failed, at risk | `#FF4013` | #FFD9D0 | `#FF6534` | #FFE0D6 |",
            "| in progress, active, not yet judged | `#0058EF` | #CCDEFC | `#0091EA` | #CCE9FB |",
            "| neutral: draft, inactive, not started, closed without a judged outcome, a routine outcome such as Lost or Rejected, which must not look like a failure | `#B87CCF` | #F1E5F5 | `#4F43C2` | #DCD9F3 |",
            "Scale colors, used instead for levels neither good nor bad (temperature, priority, rating): Hot, High `#FF4013` (shows as #FFD9D0); Warm, Medium `#FFAC07` (#FFEECD); Cold, Low `#0091EA` (#CCE9FB)",
            "Any other lookup (category, type, tag: values with no state)",
            "The form field, its dropdown and list columns then show them as colored chips with no page change (Evidence)",
            "in a list column, a form `crt.ComboBox` field and its dropdown: table colors 5.66 to 10.31:1"
        ];

        // Act
        string guide = Guide();

        // Assert
        guide.Should().ContainAll(requiredFacts,
            because: "a status chip colored by palette order can show a problem value in green");
    }

    [Test]
    [Description("The guide stores saturated colors, because the chip shows the stored color at 20% opacity; a light one is asked about.")]
    public void LookupColorsGuide_ShouldStoreSaturatedColors()
    {
        // Arrange
        string[] requiredFacts =
        [
            "Creatio draws the chip in the stored color at 20% opacity, its text at half brightness (Evidence)",
            "Store the auxiliary (saturated) color, never pick a light one: the Nth one shows as the Nth recommended (light) one, its pair",
            "A stored light color is lightened twice, almost to white",
            "an existing light color (Palette) shows almost white: say so and offer its saturated pair",
            "Then apply Chip contrast (Palette)",
            "5.2:1 or more on every auxiliary color, 4.2 to 4.8:1 on a light one",
            "background = 204 plus 0.2 x channel, text = channel / 2",
            "Under 4.5:1 tell the user the ratio and a more contrasting option (a light color's pair), then write their choice, or the picked color if they choose none; keep it across the app"
        ];

        // Act
        string guide = Guide();

        // Assert
        guide.Should().ContainAll(requiredFacts,
            because: "a light color stored as is loses its hue on the page, and page-modification-design leaves a color under 4.5:1 to the user");
        guide.Should().NotContain("Status-like lookups do not take auxiliary colors",
            because: "the auxiliary colors are the ones that show as the light set");
    }

    [Test]
    [Description("The chip arithmetic of the guide holds: every table color shows as the color beside it, with text at 4.5:1 or more.")]
    public void LookupColorsGuide_ShouldShowTheColorsTheTableNames()
    {
        // Arrange
        (string Stored, string Shown)[] pairs = System.Text.RegularExpressions.Regex
            .Matches(Guide(), @"`#(?<stored>[0-9A-F]{6})` (?:\| |\((?:shows as )?)#(?<shown>[0-9A-F]{6})")
            .Select(match => (match.Groups["stored"].Value, match.Groups["shown"].Value))
            .ToArray();

        // Act
        string[] mismatches = [.. pairs.Where(pair => ShownOnWhite(pair.Stored) != pair.Shown).Select(pair => pair.Stored)];
        string[] lowContrast = [.. pairs.Where(pair => ChipContrast(pair.Stored) < 4.5).Select(pair => pair.Stored)];

        // Assert
        pairs.Should().HaveCount(13, because: "five meanings with two shades and three scale levels name what is stored and what shows");
        mismatches.Should().BeEmpty(because: "the second color is the stored one at 20% opacity on white");
        lowContrast.Should().BeEmpty(because: "a color the guide prescribes needs no question to the user about contrast");
    }

    private static int[] Channels(string hex) =>
        [.. Enumerable.Range(0, 3).Select(index => Convert.ToInt32(hex.Substring(index * 2, 2), 16))];

    private static string ShownOnWhite(string hex) =>
        string.Concat(Channels(hex).Select(channel => ((int)Math.Round(204 + 0.2 * channel)).ToString("X2")));

    private static double ChipContrast(string hex)
    {
        double background = Luminance(Channels(hex).Select(channel => 204 + 0.2 * channel));
        double text = Luminance(Channels(hex).Select(channel => channel / 2.0));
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
