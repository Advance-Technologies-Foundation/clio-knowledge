using System.Text.Json;
using System.Text.RegularExpressions;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Pins the page-modification-fields-and-lists guide and its -details continuation: both are declared and served
/// inline, the design card routes to the guide, every guide and section they point to exists and carries the named
/// section, the rules keep their strength and thresholds, the card's own rules are not restated, and the mechanics
/// the guide points to live in page-modification-field-contract, page-modification-containers and related-list.
/// </summary>
[TestFixture]
public sealed class PageModificationFieldsAndListsGuidanceTests
{
    private const string GuideId = "page-modification-fields-and-lists";
    private const string DetailsId = "page-modification-fields-and-lists-details";
    private const string Folder = "guidance/mcp/guides/pages/modification/";
    private const string GuidePath = Folder + "fields-and-lists.md";
    private const string DetailsPath = Folder + "fields-and-lists-details.md";
    private const string CardPath = Folder + "design.md";
    private const string FieldContractPath = Folder + "field-contract.md";
    private const string ContainersPath = Folder + "containers.md";
    private const string LayoutPath = Folder + "layout.md";
    private const string RelatedListPath = "guidance/mcp/guides/related-data/list.md";

    // Backticked kebab-case tokens in the two articles that are not guide names: values, icons, tools and options.
    private static readonly string[] NonGuideTokens =
    [
        "get-component-info", "get-request-info", "edit-row-action",
    ];

    // Every "(*Section*)" pointer the two articles make into another guide: the guide must hold that section heading.
    private static readonly (string Guide, string Section)[] SectionPointers =
    [
        (LayoutPath, "Islands"),
        (LayoutPath, "Balance the page"),
        (LayoutPath, "What the page must do"),
        (LayoutPath, "Expansion panels on a page"),
        (FieldContractPath, "Lookup: dropdown or selection window"),
        (ContainersPath, "List page slots"),
        (GuidePath, "List columns"),
    ];

    private static string ReadRaw(string path) => ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), path);

    private static string Flat(string path) => Regex.Replace(ReadRaw(path), @"\s+", " ");

    [TestCase(GuideId, GuidePath)]
    [TestCase(DetailsId, DetailsPath)]
    [Description("Each guide is declared as guidance at its canonical uri and required by the manifest, so get-guidance resolves it by name.")]
    public void Guide_ShouldBeDeclaredInTheManifest(string itemId, string sourcePath)
    {
        // Arrange
        using JsonDocument source = JsonDocument.Parse(
            File.ReadAllBytes(Path.Combine(ProcessGuideSet.FindRepositoryRoot(), "bundle-source.json")));
        JsonElement root = source.RootElement;

        // Act
        JsonElement resource = root.GetProperty("resources").EnumerateArray()
            .Single(item => item.GetProperty("itemId").GetString() == itemId);
        string[] itemIds = [.. root.GetProperty("requirements").GetProperty("itemIds").EnumerateArray()
            .Select(item => item.GetString()!)];
        string[] resourceUris = [.. root.GetProperty("requirements").GetProperty("resourceUris").EnumerateArray()
            .Select(item => item.GetString()!)];

        // Assert
        resource.GetProperty("role").GetString().Should().Be("guidance");
        resource.GetProperty("sourcePath").GetString().Should().Be(sourcePath);
        resource.GetProperty("uri").GetString().Should().Be($"docs://knowledge/com.creatio.clio/{itemId}");
        itemIds.Should().Contain(itemId);
        resourceUris.Should().Contain($"docs://knowledge/com.creatio.clio/{itemId}");
    }

    [TestCase(GuideId, GuidePath)]
    [TestCase(DetailsId, DetailsPath)]
    [Description("Each guide answers get-guidance inline, within the reply budget.")]
    public void Guide_ShouldFitTheInlineReplyBudget(string itemId, string sourcePath)
    {
        // Act
        int replyBytes = GuidanceInlineReplyBudgetTests.ReplyBytes(ReadRaw(sourcePath));
        TestContext.WriteLine($"{itemId} reply: {replyBytes:N0} bytes");

        // Assert
        replyBytes.Should().BeLessThanOrEqualTo(GuidanceInlineReplyBudgetTests.InlineReplyBudgetBytes,
            because: "a larger reply is spilled to a file; move a whole section to the -details guide instead of trimming a rule");
    }

    [Test]
    [Description("The design card routes fields, lists, related-list defaults and the section list page to the guide, and keeps related-list for the wiring.")]
    public void Card_ShouldRouteToTheGuide()
    {
        // Arrange
        string[] rows = ReadRaw(CardPath).Split('\n');

        // Act
        string row = rows.Single(line => line.EndsWith($"| `{GuideId}` |", StringComparison.Ordinal));
        string wiring = rows.Single(line => line.EndsWith("| `related-list` |", StringComparison.Ordinal));

        // Assert
        row.Should().Contain("fields, field groups, required fields, lookups")
            .And.Contain("which related lists a record gets and how they add records")
            .And.Contain("a section list page");
        wiring.Should().Contain("built and wired",
            because: "a related-list change reads one row: the defaults row for what the list gets, the wiring row for how it is built");
    }

    [Test]
    [Description("The main guide hands the section list page to -details, which points back.")]
    public void Guides_ShouldPointToEachOther()
    {
        // Assert
        Flat(GuidePath).Should().Contain($"where its filters, actions and dashboards go: `{DetailsId}`.");
        Flat(DetailsPath).Should().Contain($"This guide continues `{GuideId}`; read that guide first.");
    }

    [TestCase(GuidePath)]
    [TestCase(DetailsPath)]
    [Description("Every backticked kebab-case token that is not a known value is a guide the library serves: a renamed or misspelled guide fails here.")]
    public void GuideNames_ShouldResolveToDeclaredGuides(string sourcePath)
    {
        // Arrange
        HashSet<string> declared = ProcessGuideSet.DeclaredItemIds(ProcessGuideSet.FindRepositoryRoot());

        // Act
        string[] unresolved = [.. Regex.Matches(ReadRaw(sourcePath), "`([a-z][a-z0-9]*(?:-[a-z0-9]+)+)`")
            .Select(match => match.Groups[1].Value)
            .Distinct()
            .Where(name => !declared.Contains(name) && !NonGuideTokens.Contains(name))];

        // Assert
        unresolved.Should().BeEmpty(because: "a pointer to a guide the library does not serve sends the agent to a not-found reply");
    }

    [Test]
    [Description("Every section the two guides cite in another guide exists there as a section heading.")]
    public void SectionPointers_ShouldNameExistingSections()
    {
        // Arrange
        string articles = Flat(GuidePath) + " " + Flat(DetailsPath);

        foreach ((string guide, string section) in SectionPointers)
        {
            // Act
            string[] headings = ReadRaw(guide).Split('\n');

            // Assert
            articles.Should().Contain($"*{section}*", because: $"the pointer list must match what the articles cite ({section})");
            headings.Should().Contain(line => line == section || line.StartsWith(section + " (", StringComparison.Ordinal),
                because: $"the articles send the agent to *{section}* in {guide}; a heading may carry its strength label");
        }
    }

    [Test]
    [Description("Field, group, required-field and lookup rules keep their strength labels and thresholds.")]
    public void Guide_ShouldKeepFieldRules()
    {
        // Act
        string guide = Flat(GuidePath);

        // Assert
        guide.Should().Contain("**Standard record fields take two columns (default).**")
            .And.Contain("**A field's width follows the length of its value (default).**")
            .And.Contain("A group of short fields each on a full-width row, with the values using less than half of it, fails.")
            .And.Contain("**A checkbox comes after the inputs it relates to (default)**")
            .And.Contain("**Groups nest at most two levels deep (default).**")
            .And.Contain("A group with one data-entry field fails (pass/fail), one with two is a warning: merge it with a related group or pull in the rest of its block; two fields may stay if you tell the user why.")
            .And.Contain("The same holds for an island, a profile island included (`page-modification-layout`, *Balance the page*): a side island with one field or a single component fails (pass/fail).")
            .And.Contain("A group of more than ten fields, or one taller than the first screen")
            .And.Contain("**A group caption names its content and never repeats its tab's name (pass/fail);** a tab that holds one group drops the group caption.")
            .And.Contain("not `Name` alone")
            .And.Contain("The rule and the first screen: `page-modification-design` principle 5.")
            .And.Contain("**A required field on a later tab needs a reason (default):**")
            .And.Contain("20 values or fewer")
            .And.Contain("keeps the selection window. Which setting wins: `get-component-info` for `crt.ComboBox` (`mode`); the column flag through clio: `page-modification-field-contract`")
            .And.Contain("Which lookups are status-like, their colours, how to write them and what to confirm with the user first: `lookup-colors`.");
        guide.Should().NotContain("except a related-record profile island", "a profile island is no exception to the one-field rule (decision of 2026-12-11)");
        guide.Should().NotContain("call-to-action placeholder (", "a placeholder is a format or a sample, with no call-to-action exception (decision of 2026-12-11)");
    }

    [Test]
    [Description("Field guidance and the special and choice controls keep their strength labels and examples.")]
    public void Guide_ShouldKeepGuidanceAndControlRules()
    {
        // Act
        string guide = Flat(GuidePath);

        // Assert
        guide.Should().Contain("**A field that is not self-explanatory gets guidance (default).**")
            .And.Contain("**A placeholder is a format or a sample value, never a sentence (pass/fail)**")
            .And.Contain("Two channels only when format and meaning both need it, never three.")
            .And.Contain("**The text is specific and localizable (pass/fail).**")
            .And.Contain("**A read-only or calculated field gets a tooltip (default)**")
            .And.Contain("**An ordered process state is the stage progress bar (default)** (`crt.EntityStageProgressBar`)")
            .And.Contain("**A value with no time of day (a birthday, a due date, a contract start) gets a date-only picker (pass/fail):**")
            .And.Contain("**A bounded number the user sets by feel is a slider (heuristic)**")
            .And.Contain("Swapping one for the other to change the look is a restyle (`page-modification-design` principle 2).")
            .And.Contain("**A consequential choice of two or three options is a radio group, not a dropdown (heuristic):**")
            .And.Contain("(`crt.AdvancedRadioGroup`), or plain radio buttons (`crt.RadioGroup`); tell the user which and why.");
    }

    [Test]
    [Description("List columns and related lists keep their rules, the default widths with their source, and the related-list defaults.")]
    public void Guide_ShouldKeepListRules()
    {
        // Act
        string guide = Flat(GuidePath);

        // Assert
        guide.Should().Contain("**Nothing is cut (pass/fail).**")
            .And.Contain("text 250 px, lookup and date-time 200, number and time 120, date 100, boolean 76")
            .And.Contain("**The columns fill the list's width (pass/fail):** measured, not judged by eye")
            .And.Contain("`fitContent: false` on `crt.DataGrid`")
            .And.Contain("**A horizontal scroll is the last resort (default).**")
            .And.Contain("**The record's name and its status come first, visible without scrolling (pass/fail)**")
            .And.Contain("**Height follows the rows (pass/fail):**")
            .And.Contain("**Every 1:M child object of this record gets a related list on the record page, with a working add flow (default).**")
            .And.Contain("**Inline adding and editing, always on (default).**")
            .And.Contain("**Plus a page for adding and editing (default).**")
            .And.Contain("**Only a small list skips the pages (heuristic):** three columns or fewer")
            .And.Contain("**The list's panel looks like the one the Designer drops (pass/fail on the rendered page):**")
            .And.Contain("adds columns to the list, not records")
            .And.Contain("bound to the list's data source, never `PDS`")
            .And.Contain("**A read-only detail is read-only on its rows too, not only without its add button (pass/fail).**");
    }

    [Test]
    [Description("The read-only recipe and its trap, marked unverified, sit in the main guide only; -details keeps the section list page rules.")]
    public void ReadOnlyRecipe_ShouldBeInTheMainGuideAndTheListPageInDetails()
    {
        // Act
        string guide = Flat(GuidePath);
        string details = Flat(DetailsPath);

        // Assert
        guide.Should().Contain("2. Set `features.editable` to `{ enable: false, itemsCreation: false }`.")
            .And.Contain("`icon: \"edit-row-action\"`")
            .And.Contain("`\"$<Items>.PrimaryModelMode | crt.IsEqual : 'create'\"`")
            .And.Contain("The trap (unverified: read from out-of-the-box pages, not measured on a named version;");
        details.Should().NotContain("A read-only detail is read-only", "one rule has one owner: the main guide")
            .And.NotContain("features.editable", "the read-only recipe lives in the main guide");
        details.Should().Contain("**One list fills the work area (default)**")
            .And.Contain("A list of 200 records or more gets a default folder")
            .And.Contain("**Each quick filter has its own icon (pass/fail)**")
            .And.Contain("**Dropdown filters first, then checkbox filters, then the search (default):**")
            .And.Contain("one to three words");
    }

    [TestCase(GuidePath)]
    [TestCase(DetailsPath)]
    [Description("Checks on the rendered page follow the core-rules browser preference, and the card's rules are pointed to, not restated.")]
    public void Guide_ShouldFollowCoreRulesAndNotRestateTheCard(string sourcePath)
    {
        // Act
        string guide = Flat(sourcePath);

        // Assert
        guide.Should().Contain("A check \"on the rendered page\" follows `core-rules` (\"Verification in browser preference\"): on automatic, run it in the browser; on manual, tell the user what to check, and never report it as passed.");
        guide.Should().NotContainAny(["1470", "4.5:1", "pass/fail: checkable", "A field is required only when", "extraStyles"],
            because: "the first screen, the contrast threshold, the legend, principle 5 and the custom CSS rule belong to page-modification-design");
    }

    [TestCase(GuidePath)]
    [TestCase(DetailsPath)]
    [Description("Decisions are dated, no vague measure or left-column assumption is left, and no toolkit, skill or skill-only helper is named.")]
    public void Guide_ShouldBeDatedPreciseAndIndependentOfTheToolkit(string sourcePath)
    {
        // Act
        string guide = ReadRaw(sourcePath);

        // Assert
        guide.Should().Contain("Product decisions of 2026-11-28, except");
        foreach (string forbidden in new[] { "toolkit", "skill", "creatio-ui-guidelines", "__vc", "a few", "longer ones", "left column", "in the plan" })
        {
            guide.Should().NotContainEquivalentOf(forbidden,
                because: "a clio-knowledge article states testable criteria any method can check, says 'tell the user', and assumes no template shape");
        }
    }

    [Test]
    [Description("page-modification-field-contract carries only the clio side of the lookup mode; how the mode works is the crt.ComboBox registry entry, not restated here.")]
    public void FieldContract_ShouldPointToTheRegistryForTheLookupMode()
    {
        // Act
        string contract = Flat(FieldContractPath);
        string section = contract[contract.IndexOf("Lookup: dropdown or selection window", StringComparison.Ordinal)..];

        // Assert
        section.Should().Contain("`get-component-info` for `crt.ComboBox`, its `mode` input")
            .And.Contain("`simple-lookup: true` (or `false`) on the column's `add` or `modify` operation (`update-entity-schema`, `update-entity` in `sync-schemas`, or `modify-entity-schema-column`)")
            .And.Contain($"`{GuideId}` (*Lookups*)");
        section.Should().NotContain("wins over the column", "the precedence is owned by the crt.ComboBox registry entry")
            .And.NotContain("ComboboxPreprocessor", "the platform source is the registry entry's evidence, not this guide's")
            .And.NotContain("inherited", "where the Designer writes mode is owned by the crt.ComboBox registry entry");
    }

    [Test]
    [Description("page-modification-containers carries the field-group containers, flex or grid, grid coordinates, the insert index and the list page slots.")]
    public void Containers_ShouldOwnPlacementMechanics()
    {
        // Act
        string containers = Flat(ContainersPath);

        // Assert
        containers.Should().Contain("A field group goes in a `crt.ExpansionPanel` or in the profile island.")
            .And.Contain("Flex or grid (default)")
            .And.Contain("the length of its `columns` track list")
            .And.Contain("Rows are numbered per container")
            .And.Contain("The registry's default is `\"minmax(max-content, 32px)\"`")
            .And.Contain("An insert's `index` counts the children the parent already has, the template's included")
            .And.Contain("an island inserted into it at `row: 2` gets `index: 1`")
            .And.Contain("Example: template children at rows 1 and 3 and a new element at row 2 give it `index: 1`, not 2.")
            .And.Contain("`ActionButtonsContainer`")
            .And.Contain("`DashboardsTabContainer`")
            .And.Contain("Additional filters go in the filter row `LeftFilterContainerInner` (inside `LeftFilterContainer`)")
            .And.Contain("Insert ahead of `SearchFilter`")
            .And.Contain("`RightFilterContainer` holds the list's own tools (summaries, refresh, view switch), not filters.");
    }

    [Test]
    [Description("related-list keeps only the add mechanics: the defaults moved to the guide, and no rule there contradicts 'inline always on plus a page'.")]
    public void RelatedList_ShouldPointToTheGuideForDefaults()
    {
        // Act
        string relatedList = Flat(RelatedListPath);

        // Assert
        relatedList.Should().Contain($"WHICH ones a list gets is a design default owned by `{GuideId}` (*Related lists*).");
        relatedList.Should().NotContainAny(
            ["creatio-ui-guidelines", "page-based add/edit is the primary one", "Use inline editing only for simple line-item lists",
                "Mechanism A (default)", "(for simple line-item lists)", "only when the plan calls for a simple line-item list"],
            because: "the defaults have one owner, page-modification-fields-and-lists, and they keep inline editing on for every related list");
    }
}
