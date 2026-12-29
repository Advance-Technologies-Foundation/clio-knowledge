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
    private const string ComponentsPath = Folder + "components.md";

    // Backticked kebab-case tokens in the two articles that are not guide names: values, icons, tools and options.
    private static readonly string[] NonGuideTokens =
    [
        "get-component-info", "get-request-info", "edit-row-action",
    ];

    // A pointer breaks from either side, so the guides that point into these two are checked as well.
    private static readonly string[] PointingArticles =
        [GuidePath, DetailsPath, FieldContractPath, ContainersPath, RelatedListPath, ComponentsPath];

    // The articles cite a section in four word orders; a pointer in a fifth goes unchecked until it is added here.
    // The last form names no guide: it points into the article it stands in. An example in italics is written
    // "(for example *...*)", so it never reads as a pointer.
    private const string GuideName = "`(?<guide>[a-z][a-z0-9]*(?:-[a-z0-9]+)+)`";
    private static readonly Regex[] PointerForms =
    [
        new(GuideName + @" \(\*(?<section>[^*]+)\*\)"),
        new(@"\(" + GuideName + @", \*(?<section>[^*]+)\*\)"),
        new(@"\*(?<section>[^*]+)\* in " + GuideName),
        new(@"(?<!` )\(\*(?<section>[^*]+)\*\)"),
    ];

    // Pointers the regexes must find, so a change of pointer form cannot leave the check with nothing to check.
    private static readonly (string Guide, string Section)[] ExpectedPointers =
    [
        ("page-modification-layout", "Balance the page"),
        ("page-modification-layout", "Precedence"),
        ("page-modification-design", "How a check runs"),
        ("page-modification-field-contract", "Lookup: dropdown or selection window"),
        ("page-modification-containers", "List page slots"),
        ("page-modification-containers", "Insertion index"),
        ("related-list", "Mechanism A"),
        ("related-list", "Mechanism B"),
        (GuideId, "Field guidance"),
        (GuideId, "Read-only detail"),
        (GuideId, "List columns"),
        (GuideId, "Lookups"),
        (GuideId, "Related lists"),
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
            .And.Contain("a deadline's timer")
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
    [Description("Every section that the two guides, or the guides around them, cite in another guide exists there: as a heading, which may carry its strength label, or as a paragraph that opens with its name.")]
    public void SectionPointers_ShouldNameExistingSections()
    {
        // Arrange
        using JsonDocument source = JsonDocument.Parse(
            File.ReadAllBytes(Path.Combine(ProcessGuideSet.FindRepositoryRoot(), "bundle-source.json")));
        Dictionary<string, string> sourcePaths = source.RootElement.GetProperty("resources").EnumerateArray()
            .ToDictionary(item => item.GetProperty("itemId").GetString()!, item => item.GetProperty("sourcePath").GetString()!);
        Dictionary<string, string> guideOf = sourcePaths.ToDictionary(pair => pair.Value, pair => pair.Key);

        // Act
        (string Guide, string Section)[] pointers = [.. PointingArticles
            .SelectMany(article => PointerForms.SelectMany(form => form.Matches(Flat(article)))
                .Select(match => (match.Groups["guide"].Success ? match.Groups["guide"].Value : guideOf[article],
                    match.Groups["section"].Value)))
            .Distinct()];

        // Assert
        pointers.Should().Contain(ExpectedPointers, because: "the pointer forms must keep finding the pointers the articles make");
        foreach ((string guide, string section) in pointers)
        {
            sourcePaths.Should().ContainKey(guide, because: $"*{section}* is cited in `{guide}`, which the library must serve");
            string[] lines = ReadRaw(sourcePaths[guide]).Split('\n');
            lines.Should().Contain(
                line => line == section || line.StartsWith(section + " (", StringComparison.Ordinal)
                    || line.StartsWith(section + " \u2014 ", StringComparison.Ordinal)
                    || line.StartsWith(section + ".", StringComparison.Ordinal) || line.StartsWith(section + ":", StringComparison.Ordinal),
                because: $"the articles send the agent to *{section}* in `{guide}`");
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
            .And.Contain("A group with one data-entry field fails (pass/fail); one with two is merged (default): merge it with a related group or pull in the rest of its block; two fields may stay if you tell the user why. One business block is never split into groups of one or two fields.")
            .And.Contain("The same holds for a side island: one with one field fails (pass/fail). What a related-record profile island holds: `page-modification-layout` (*Balance the page*).")
            .And.Contain("A group of more than ten fields, or one taller than the first screen")
            .And.Contain("**A group caption names its content and never repeats its tab's name (pass/fail):** a tab *General information* holding a panel *General information* says the same thing twice. A tab that holds one group drops the group caption.")
            .And.Contain("not `Name` alone")
            .And.Contain("The rule and the first screen: `page-modification-design` principle 5.")
            .And.Contain("**A required field on a later tab needs a reason (default):**")
            .And.Contain("20 values or fewer")
            .And.Contain("keeps the selection window. Which setting wins: `get-component-info` for `crt.ComboBox` (`mode`); the column flag through clio: `page-modification-field-contract`")
            .And.Contain("Which lookups are status-like, their colours, how to write them and what to confirm with the user first: `lookup-colors`.");
        guide.Should().NotContain("except a related-record profile island", "a profile island is no exception to the one-field rule (decision of 2026-12-11)");
        guide.Should().NotContainAny(["is a warning", "a single component fails"],
            "a rule has one of the card's strengths, and what a profile island holds is owned by page-modification-layout");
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
    [Description("The deadline timer keeps its strength, scope, placement, registry pointer and fallback in the main guide, and its evidence and decision dates in -details.")]
    public void Guide_ShouldKeepTheDeadlineTimer()
    {
        // Act
        string guide = Flat(GuidePath);
        string details = Flat(DetailsPath);

        // Assert
        guide.Should().Contain("**A deadline field gets a timer beside it (default):**")
            .And.Contain("within the page's working horizon, the span in which users act on a record from this page (tell the user what it is)")
            .And.Contain("A date beyond the horizon (a project's planned end months away) gets no timer.")
            .And.Contain("on its own row under it, aligned with the fields (`page-modification-layout`, *Component alignment*), bound to the date column (`control`); the date stays visible.")
            .And.Contain("`get-component-info crt.Timer`")
            .And.Contain("No timer in the target catalog (`get-component-info search='timer'`): say so and offer the closest native alternative.")
            .And.Contain("Evidence: `page-modification-fields-and-lists-details`.");
        details.Should().Contain("The deadline timer of `page-modification-fields-and-lists` (*Special and choice controls*): `crt.Timer`")
            .And.Contain("Product decisions of 2026-12-07 (the timer rule) and 2026-12-10 (the working horizon).");
    }

    [Test]
    [Description("List columns and related lists keep their rules, the default widths with their source, and the related-list defaults.")]
    public void Guide_ShouldKeepListRules()
    {
        // Act
        string guide = Flat(GuidePath);

        // Assert
        guide.Should().Contain("**Nothing is cut (pass/fail).**")
            .And.Contain("default (unverified: platform UI source, not measured; *Evidence*): text 250 px, lookup and date-time 200, number and time 120, date 100, boolean 76")
            .And.Contain("**The columns fill the list's width (pass/fail):** measured, not judged by eye")
            .And.Contain("`fitContent: false` on `crt.DataGrid`")
            .And.Contain("**A horizontal scroll is the last resort (default).**")
            .And.Contain("remove the least needed ones (in an existing list ask first: principle 2;")
            .And.Contain("**The record's name and its status come first, visible without scrolling (pass/fail)**")
            .And.Contain("**Height follows the rows (pass/fail):**")
            .And.Contain("**Every 1:M child object of this record gets a related list on the record page, with a working add flow (default).**")
            .And.Contain("**Inline adding and editing, always on (default).**")
            .And.Contain("Turn inline off only when the user names that restriction; the page then adds and edits. A list the user asks to be read-only follows *Read-only detail*.")
            .And.Contain("A required column the inline row cannot fill leaves the record unsaved: set the list up so the user can fill every required column, or let the page add. Measured for the master link (`related-list`, *Mechanism B*); for another required column it is unverified: not measured.")
            .And.Contain("**Plus a page for adding and editing (default).**")
            .And.Contain("**Only a small list skips the pages (heuristic):** three columns or fewer")
            .And.Contain("**The list's panel looks like the one the Designer drops (pass/fail on the rendered page):**")
            .And.Contain("adds columns to the list, not records")
            .And.Contain("bound to the list's data source, never `PDS`")
            .And.Contain("is a defect (pass/fail), unless the user asked for a read-only list (*Read-only detail*).")
            .And.Contain("**A read-only detail changes no record from any of its controls (pass/fail on the rendered page).**");
    }

    [Test]
    [Description("The read-only detail states what the user gets on every control and points to the registry for how to set it; -details keeps the section list page rules.")]
    public void ReadOnlyDetail_ShouldStateTheOutcomeAndTheListPageStayInDetails()
    {
        // Act
        string guide = Flat(GuidePath);
        string details = Flat(DetailsPath);

        // Assert
        guide.Should().Contain("A read-only detail has no add (`+`) button and no import, no inline adding or editing, and no bulk action that changes records")
            .And.Contain("**Ask the user whether the records may be opened (default: ask).**")
            .And.Contain("an object without an edit page gets the strict one.")
            .And.Contain("How, both variants: *Read-only detail* in `get-component-info crt.DataGrid` (§ 5.3)")
            .And.Contain("Check on the rendered page that one row, and a selection of several rows, offer nothing that changes a record.");
        guide.Should().NotContainAny(["itemsCreation: false", "edit-row-action", "crt.UpdateRecordRequest", "features.editable", "disableLinks", "rowDoubleClick", "Open only"],
            because: "how each control is set is owned by the crt.DataGrid registry entry; the guide states what the user gets");
        details.Should().NotContain("A read-only detail", "one rule has one owner: the main guide");
        details.Should().Contain("**One list fills the work area (default)**")
            .And.Contain("A list of 200 records or more gets a default folder")
            .And.Contain("**Each quick filter has its own icon (pass/fail)**")
            .And.Contain("**Dropdown filters before checkbox filters (default):**")
            .And.Contain("the search stays last (`page-modification-containers`, *List page slots*).")
            .And.Contain("(*Paid, written off*, not *Show paid and written off*)")
            .And.Contain("one to three words");
    }

    [Test]
    [Description("The details guide owns the row height of a list: the no-code menu comes before the page-code setting, and the design card points to it.")]
    public void Details_ShouldOfferTheNoCodeRowHeightFirst()
    {
        // Act
        string details = Flat(DetailsPath);
        int menu = details.IndexOf("**Row height without code, by the user on the running page:**", StringComparison.Ordinal);
        int code = details.IndexOf("**Row height in the page's code:**", StringComparison.Ordinal);

        // Assert
        menu.Should().BeGreaterThan(-1, because: "a user who asked for no code needs the way that needs none");
        code.Should().BeGreaterThan(menu, because: "the page-code setting is offered only after the menu");
        details.Should().Contain("*Change row height*", because: "the user looks for the menu item by its caption")
            .And.Contain("`features.rows.multiline: { \"enable\": true, \"height\": \"medium\" }`", because: "the setting is native, so nobody writes CSS for it")
            .And.Contain("take the whole object from the page's merged bundle and change only this key", because: "a partial `features` drops the row checkboxes and the inline edit without a warning")
            .And.Contain("has no such setting: say so whenever you offer or write it.", because: "a user who named the row height must still learn that the page now holds a setting the Designer does not show")
            .And.Contain("On a list already on the page, widen columns or raise rows only as `page-modification-design` principle 2 allows.", because: "both ways to show the text change a component already on the page")
            .And.Contain("offer the menu first and write this only after their yes (`page-modification-design`, principle 3)", because: "the page setting is code for a user who asked for none")
            .And.Contain("It changes the list for that user only", because: "a user must not expect the menu to change the list for everyone")
            .And.Contain("up to 3 lines, `large` 7, `extraLarge` 11, and the rest is cut", because: "a longer value stays cut, and the agent must not promise the full text")
            .And.Contain("Up to 10.2 only text and rich text columns wrap; from 10.3 lookup, date and time columns wrap too", because: "a higher row does not help a lookup or a date before 10.3")
            .And.Contain("on 8.3.3 and earlier neither the menu item nor the page setting exists", because: "an older stand ignores the setting without a warning")
            .And.Contain("**Column width is not code:** a user sets it for everyone by dragging the column's edge on the Interface Designer canvas", because: "a no-code task must not refuse the width it can set")
            .And.Contain("act on that folder only", because: "a height saved in a folder does not change the list outside it")
            .And.Contain("Saved list settings win over it", because: "without this an agent reports a page setting that the user never sees")
            .And.Contain("*Restore default settings* clears only the user's own settings; defaults saved for everyone stay", because: "restoring does not help a user who sees a default saved for everyone");
        ReadRaw(DetailsPath).Should().MatchRegex(@"(?m)^Row height\r?$", because: "three guides point to this heading");
        Flat(CardPath).Should().Contain($"`{DetailsId}`, *Row height*", because: "an agent on a no-code task reads the card, not this guide");
        Flat(GuidePath).Should().Contain($"`{DetailsId}`, *Row height*", because: "a request without a no-code limit reaches the list columns rule first");
        Flat("guidance/mcp/guides/dashboards/list-widget.md").Should().Contain($"`{DetailsId}` (*Row height*)", because: "a dashboard list is the surface where the text is cut");
    }

    [TestCase(GuidePath)]
    [TestCase(DetailsPath)]
    [Description("Checks on the rendered page point to the card's *How a check runs*, and the card's rules are pointed to, not restated.")]
    public void Guide_ShouldFollowCoreRulesAndNotRestateTheCard(string sourcePath)
    {
        // Act
        string guide = Flat(sourcePath);

        // Assert
        guide.Should().Contain("A check \"on the rendered page\" runs as *How a check runs* in `page-modification-design` says.");
        guide.Should().NotContain("never report it as passed",
            because: "how a rendered-page check runs, on automatic and on manual, is owned by the card's *How a check runs*");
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
            .And.Contain("with an odd `N` the two spans add up to `N` (for 3: `colSpan: 1` and `colSpan: 2`), never a fractional coordinate.")
            .And.Contain("A `columns` given as one string (implicit tracks) has no count: do not assume one, and check the layout on the rendered page.")
            .And.Contain("Rows are numbered per container")
            .And.Contain("The registry's default is `\"minmax(max-content, 32px)\"`")
            .And.Contain("An insert's `index` counts the children the parent already has, the template's included")
            .And.Contain("an island inserted into it at `row: 2` gets `index: 1`")
            .And.Contain("Example: template children at rows 1 and 3 and a new element at row 2 give it `index: 1`, not 2.")
            .And.Contain("`ActionButtonsContainer`")
            .And.Contain("`DashboardsTabContainer`")
            .And.Contain("Additional filters go in the filter row `LeftFilterContainerInner` (inside `LeftFilterContainer`; unverified: the Page Designer source, not measured)")
            .And.Contain("leaves its slot empty (unverified: follows from the registry's row sizing, not measured)")
            .And.Contain("`row` runs from 1 to the last row with no skips")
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
