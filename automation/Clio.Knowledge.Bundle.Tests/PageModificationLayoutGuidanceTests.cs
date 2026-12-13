using System.Text.Json;
using System.Text.RegularExpressions;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Pins the page-modification-layout guide: it is declared and reachable from the page-modification entry, it is
/// served inline, and it keeps the layout rules of a record page with their strength, their measured values and
/// the Creatio version they were measured on.
/// </summary>
[TestFixture]
public sealed class PageModificationLayoutGuidanceTests
{
    private const string GuideId = "page-modification-layout";
    private const string GuidePath = "guidance/mcp/guides/pages/modification/layout.md";
    private const string EntryPath = "guidance/mcp/guides/pages/modification/index.md";

    private static string ReadRaw(string path) =>
        ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), path);

    private static string Guide() => Regex.Replace(ReadRaw(GuidePath), @"\s+", " ");

    private const string DetailsPath = "guidance/mcp/guides/pages/modification/layout-details.md";

    private static string Details() => Regex.Replace(ReadRaw(DetailsPath), @"\s+", " ");

    [Test]
    [Description("The guide is declared as guidance at its canonical uri and required by the manifest, so get-guidance name=page-modification-layout resolves on every consumer.")]
    public void Guide_ShouldBeDeclaredInTheManifest()
    {
        // Arrange
        using JsonDocument source = JsonDocument.Parse(
            File.ReadAllBytes(Path.Combine(ProcessGuideSet.FindRepositoryRoot(), "bundle-source.json")));
        JsonElement root = source.RootElement;

        // Act
        JsonElement resource = root.GetProperty("resources").EnumerateArray()
            .Single(item => item.GetProperty("itemId").GetString() == GuideId);
        string[] itemIds = [.. root.GetProperty("requirements").GetProperty("itemIds").EnumerateArray()
            .Select(item => item.GetString()!)];
        string[] resourceUris = [.. root.GetProperty("requirements").GetProperty("resourceUris").EnumerateArray()
            .Select(item => item.GetString()!)];

        // Assert
        resource.GetProperty("role").GetString().Should().Be("guidance");
        resource.GetProperty("sourcePath").GetString().Should().Be(GuidePath);
        resource.GetProperty("uri").GetString().Should().Be("docs://knowledge/com.creatio.clio/page-modification-layout");
        itemIds.Should().Contain(GuideId);
        resourceUris.Should().Contain("docs://knowledge/com.creatio.clio/page-modification-layout");
    }

    [Test]
    [Description("The page-modification entry lists the guide among its sub-guides.")]
    public void EntryGuide_ShouldListTheGuide()
    {
        // Act
        string entry = ReadRaw(EntryPath);

        // Assert
        entry.Should().Contain("-> `page-modification-layout`",
            because: "the entry is read before every page write and is how an agent finds its sub-guides");
    }

    [Test]
    [Description("The guide answers get-guidance inline: within the reply budget, and not on the exemption list.")]
    public void Guide_ShouldFitTheInlineReplyBudget()
    {
        // Act
        int replyBytes = GuidanceInlineReplyBudgetTests.ReplyBytes(ReadRaw(GuidePath));
        TestContext.WriteLine($"{GuideId} reply: {replyBytes:N0} bytes");

        // Assert
        replyBytes.Should().BeLessThanOrEqualTo(GuidanceInlineReplyBudgetTests.InlineReplyBudgetBytes,
            because: "a larger reply is spilled to a file; split Creatio colours and the evidence into a -details article instead");
    }

    [Test]
    [Description("The island recipe, the plain grid and the collapsible island keep their values and strength.")]
    public void Guide_ShouldKeepTheIslandRecipes()
    {
        // Act
        string guide = Guide();

        // Assert
        guide.Should().Contain("**A new island takes the island recipe, not the Designer defaults.**")
            .And.Contain("- Column spacing Large, Row spacing None: `gap: { columnGap: \"large\", rowGap: \"none\" }`")
            .And.Contain("`padding: { top: \"medium\", bottom: \"medium\", left: \"large\", right: \"large\" }`")
            .And.Contain("- Color White (the card background): `color: \"primary\"`")
            .And.Contain("on the panel: the same `borderRadius` and `padding`, and no `color` (a panel has no colour setting and renders white)")
            .And.Contain("**A collapsible island takes the same recipe on the panel itself, in keywords only (pass/fail).**")
            .And.Contain("the `crt.ExpansionPanel` is the island, with no container around it")
            .And.Contain("`get-component-info crt.ExpansionPanel`")
            .And.Contain("How the panel renders each value: `get-component-info crt.ExpansionPanel`.")
            .And.Contain("Border radius None (`borderRadius: \"none\"`), no padding (`padding` `\"none\"` on every side), Color Transparent (`color: \"transparent\"`, the parent shows through).");
    }

    [Test]
    [Description("The balance rules keep the test, the fill order, the collapse rule and the measured template gap with its version.")]
    public void Guide_ShouldKeepTheBalanceRules()
    {
        // Act
        string guide = Guide();

        // Assert
        guide.Should().Contain("**The side column and the main area are proportional in length (default, checked on the rendered page).**")
            .And.Contain("it fails when it ends above the main area's middle")
            .And.Contain("**Fill the side column with more islands, not one or two extra fields (default).**")
            .And.Contain("the key fields move into one island above the tab panel")
            .And.Contain("Every block passes the subtract check")
            .And.Contain("collapse the longer ones under the profile until every island's title is on the first screen (default).")
            .And.Contain("usually stay open (heuristic): collapse one only when the user does not need it every time on this page")
            .And.Contain("A Contact or Account field gets that record's profile island in the side column (default)")
            .And.Contain("Everything you add takes a product size, a step of the scale: the step nearest the stand's own value where the stand shows one")
            .And.Contain("bind its `visible` to the lookup (`page-schema-converters`).")
            .And.Contain("The registry does not show what the stand has installed: before choosing, check `CrtCustomer360App` on the target with `list-packages`.")
            .And.Contain("When the package is not installed, build the island by hand with the island recipe (*Islands*)")
            .And.Contain("This way is not yet checked on a stand: say so when you offer it.")
            .And.Contain("if not, fix the placement; when it cannot be fixed, offer the other way;")
            .And.Contain("on another template measure the gap first")
            .And.Contain("an island whose padding is off the scale is the defect.")
            .And.Contain("otherwise `toggleType: \"default\"` and `togglePosition: \"before\"`.")
            .And.Contain("The order is the profile island first, the metrics island directly under it")
            .And.Contain("`small`, 8 px, measured between the three side islands of the shipped `Tasks_FormPage` on `PageWithTabsFreedomTemplate` (Creatio 10.3.1281)")
            .And.Contain("**An empty side column is filled first; only then does it go (default).**");
    }

    [Test]
    [Description("A related-record profile island holds the profile component and three or more key fields of the linked record, and the island built by hand without CrtCustomer360App follows the same rule.")]
    public void Guide_ShouldFillTheRelatedRecordProfileIsland()
    {
        // Act
        string guide = Guide();

        // Assert
        guide.Should().Contain("holds the profile component and the linked record's key fields; the component alone is never the island.")
            .And.Contain("captioned for the relationship (*Customer*, *Supplier*)")
            .And.Contain("**Under it, three or more key fields of the linked record, read-only (default):** for a contact, mobile phone, email, account and job title; for an account, phone, web, type and primary contact.")
            .And.Contain("One field or none fails (pass/fail); two may stay if you tell the user why.")
            .And.Contain("the linked record's name in place of the profile component, then the same key fields under the same rules and the same visibility, and tell the user.")
            .And.Contain("- A profile island holds only `crt.ContactCompactProfile` -> its key fields in *Balance the page*.")
            .And.NotContain("the person's name and key contact fields (phone, email)",
                because: "the fallback island takes the same key fields as the component island, not a smaller set of its own");
    }

    [Test]
    [Description("The spacing grid keeps the scale, the keyword table measured on 10.3.1281, the 12/32 px rule and the ban on spacing in styles.")]
    public void Guide_ShouldKeepTheSpacingGrid()
    {
        // Act
        string guide = Guide();

        // Assert
        guide.Should().Contain("every spacing is a step of one scale: 8, 12, 16, 24 or 32 px, on a base of 8 (pass/fail, measured on the rendered page)")
            .And.Contain("**Islands, tabs and template containers take their native recipe (pass/fail).**")
            .And.Contain("**One rule for all spacing: objects on one level of nesting have the same space around them (pass/fail on the rendered page).**")
            .And.Contain("never a value off the scale, and never a spacing in `styles` (pass/fail).")
            .And.Contain("**A grid of fields takes Row spacing None and Column spacing Large (pass/fail).** Nothing else spaces fields.")
            .And.NotContain("a field from its label", because: "the field component draws its own label spacing; nothing on the page sets it")
            .And.Contain("measured on Creatio 10.3.1281")
            .And.Contain("| `small` | 8 px | yes |")
            .And.Contain("| `medium` | 16 px | yes |")
            .And.Contain("| `large` | 24 px | yes |")
            .And.Contain("The steps of 12 and 32 px have no keyword.");
    }

    [Test]
    [Description("Panels, alignment and the colour contrast check are present with their strength labels, and colour values are left to their owners; the native look is page-modification-design principle 2.")]
    public void Guide_ShouldKeepPanelAppearanceAlignmentAndColourRules()
    {
        // Act
        string guide = Guide();

        // Assert
        guide.Should().Contain("**Expansion panels stack vertically at full width (pass/fail).**")
            .And.Contain("**Every `crt.ExpansionPanel` sets `toggleType` explicitly, and all panels on a page share one chevron (pass/fail).**")
            .And.Contain("`page-modification-design` principle 2")
            .And.Contain("**A component among fields aligns with them on both axes (pass/fail, checked on the rendered page).**")
            .And.Contain("text top and left edge within 2px of the neighbouring fields")
            .And.Contain("**State is in the first screenful (default)**")
            .And.Contain("Moved to `page-modification-layout-details`: read it before you set or review any colour behind text");
        Details().Should().Contain("**Every colour behind text or a data mark is checked as a pair (pass/fail):** text as principle 7 of")
            .And.Contain("a non-text mark (a stage, a chart segment, a chevron) 3:1 against what is next to")
            .And.Contain("`get-component-info crt.TabPanel`")
            .And.Contain("palette to pick them from: `widget-color-and-icon`")
            .And.Contain("lookup value chips: `lookup-colors`")
            .And.NotContain("#BE1B5A", because: "colour values belong to the component registry and the widget palette guide, not to this guide");
    }

    [Test]
    [Description("The step-by-step page keeps its scope, its three default rules and its two typical mistakes, and its evidence and decision date stay in the details article.")]
    public void Guide_ShouldKeepTheStepByStepPageRules()
    {
        // Act
        string guide = Guide();

        // Assert
        guide.Should().Contain("before you lay out a step-by-step page")
            .And.Contain("**Applies to** a page that leads the user through the ordered stages of one task")
            .And.Contain("A record's ordered process state is the DCM stage progress bar (`process-dynamic-case`; its template: `page-creation`), not a stepper; areas the user switches freely are tabs.")
            .And.Contain("**The frame stays the same on every step (default).**")
            .And.Contain("The stepper island fills the page area's height, so a short step does not end halfway down an empty page (checked on the rendered page).")
            .And.Contain("**Each step is page content inside the ordinary shell (default)**, not a modal.")
            .And.Contain("A consequential either/or choice inside a step is card options (`crt.AdvancedRadioGroup`).")
            .And.Contain("**A wizard configures; pages maintain (default).**")
            .And.Contain("stays changeable on the record or settings page without re-running the wizard")
            .And.Contain("Three steps whose fields fit one form on the first screen, or a step with one field: merge them")
            .And.Contain("each step validates its own input, and going back keeps it (*Step-by-step page*)")
            .And.NotContain("crt.Stepper", because: "every component is resolved with get-component-info; the guide names only the component a rule chooses");
        Details().Should().Contain("`crt.AdvancedRadioGroup` in the component registry, read on 2026-12-10")
            .And.Contain("the 2px alignment tolerance and the step-by-step page (one frame on every step");
    }

    [Test]
    [Description("The details article is in the catalog, fits the budget and keeps the evidence with versions and decision dates.")]
    public void Details_ShouldResolveFitAndKeepTheEvidence()
    {
        // Arrange
        using JsonDocument source = JsonDocument.Parse(
            File.ReadAllBytes(Path.Combine(ProcessGuideSet.FindRepositoryRoot(), "bundle-source.json")));

        // Act
        JsonElement resource = source.RootElement.GetProperty("resources").EnumerateArray()
            .Single(item => item.GetProperty("itemId").GetString() == "page-modification-layout-details");
        int replyBytes = GuidanceInlineReplyBudgetTests.ReplyBytes(ReadRaw(DetailsPath));

        // Assert
        resource.GetProperty("sourcePath").GetString().Should().Be(DetailsPath);
        replyBytes.Should().BeLessThanOrEqualTo(GuidanceInlineReplyBudgetTests.InlineReplyBudgetBytes);
        Details().Should().Contain("Creatio 10.3.1281, and again on 10.3.1404 (2026-12-10)")
            .And.Contain("a number in `padding` and `gap` rendered as pixels (12 and 32 px)")
            .And.Contain("write `color: \"primary\"`, rendered white on Creatio 10.3.1404")
            .And.Contain("confirm on the target with `environment-name`")
            .And.Contain("Product decisions of 2026-12-07:")
            .And.Contain("Product decisions of 2026-12-10:")
            .And.Contain("Product decisions of 2026-12-11: a related-record profile island holds the profile component and three or more key fields of the linked record")
            .And.Contain("read on 2026-12-11 from the catalog that is not tied to a version");
    }

    [Test]
    [Description("Design rules are marked as product decisions with a date, and the guide names no toolkit, skill or skill-only helper.")]
    public void Guide_ShouldMarkDecisionsAndStayIndependentOfTheToolkit()
    {
        // Act
        string guide = ReadRaw(GuidePath);

        // Assert
        guide.Should().Contain("Rule strengths and what a product decision means: `page-modification-design`.")
            .And.Contain("date from 2026-12-07, except those of 2026-12-10 and 2026-12-11 that `page-modification-layout-details` (Evidence)");
        foreach (string article in new[] { guide, ReadRaw(DetailsPath) })
        {
            foreach (string forbidden in new[] { "toolkit", "skill", "creatio-ui-guidelines", "__vc" })
            {
                article.Should().NotContainEquivalentOf(forbidden,
                    because: "a clio-knowledge article, the details piece included, states criteria any method can check, without naming another product's helpers");
            }
        }
    }
}
