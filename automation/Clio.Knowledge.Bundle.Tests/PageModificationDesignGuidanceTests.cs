using System.Text.Json;
using System.Text.RegularExpressions;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Pins the page design entry card: it is declared and fits one inline reply, the page-modification GATE and both
/// routing rows (create/edit and review) lead to it, and its "Change -> sub-guide" table is the one map of design
/// guides, kept in step with page-modification by an explicit design / non-design classification.
/// </summary>
[TestFixture]
public sealed class PageModificationDesignGuidanceTests
{
    private const string GuideId = "page-modification-design";
    private const string GuidePath = "guidance/mcp/guides/pages/modification/design.md";
    private const string EntryPath = "guidance/mcp/guides/pages/modification/index.md";

    // Guides that decide how a page looks or where something goes on it: each has one row in the card's table.
    private static readonly string[] DesignGuides =
    [
        "page-modification-layout", "page-modification-containers", "page-modification-fields-and-lists",
        "page-modification-actions", "related-list",
        "page-modification-standard-components", "page-modification-template-supplied-parts",
        "page-modification-labels-and-text", "page-schema-resources",
        "page-modal-size", "lookup-colors", "dashboard-and-home-page-layout", "dashboards", "widget-color-and-icon",
        "page-modification-dialogs",
        "page-modification-widgets",
    ];

    // Guides page-modification names that govern how a write is made, not how the page looks: reached through its GATE only.
    private static readonly string[] NonDesignGuides =
    [
        "page-modification-overview", "page-modification-field-contract", "page-modification-lookup-order",
        "page-modification-components", "list-widget",
        "business-rules", "page-schema-converters", "page-schema-handlers", "page-schema-handlers-dispatch",
        "when-to-use-requests", "page-schema-validators", "page-schema-creatio-devkit-common", "esq-filters-frontend",
    ];

    [Test]
    [Description("The card is a declared guidance resource, listed in the requirements, and its source file exists.")]
    public void Manifest_ShouldDeclareTheCard_AsGuidance()
    {
        // Arrange
        string root = ProcessGuideSet.FindRepositoryRoot();
        using JsonDocument manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root, "bundle-source.json")));
        JsonElement manifestRoot = manifest.RootElement;

        // Act
        JsonElement resource = manifestRoot.GetProperty("resources").EnumerateArray()
            .Single(item => item.GetProperty("itemId").GetString() == GuideId);
        string[] itemIds = [.. manifestRoot.GetProperty("requirements").GetProperty("itemIds").EnumerateArray()
            .Select(item => item.GetString()!)];
        string[] resourceUris = [.. manifestRoot.GetProperty("requirements").GetProperty("resourceUris").EnumerateArray()
            .Select(item => item.GetString()!)];

        // Assert
        resource.GetProperty("role").GetString().Should().Be("guidance",
            because: "get-guidance resolves a bare name only for the guidance role");
        resource.GetProperty("sourcePath").GetString().Should().Be(GuidePath);
        resource.GetProperty("uri").GetString().Should().Be($"docs://knowledge/com.creatio.clio/{GuideId}");
        File.Exists(Path.Combine(root, GuidePath)).Should().BeTrue();
        itemIds.Should().Contain(GuideId);
        resourceUris.Should().Contain($"docs://knowledge/com.creatio.clio/{GuideId}");
    }

    /// <summary>
    /// The size the card is designed for, a little over half of the inline reply budget: principles 2 and 3 carry the
    /// approval and no-code definitions for every page guide. Pay for a new clause with a cut, or move it to a sub-guide.
    /// </summary>
    private const int CardDesignTargetBytes = 10_300;

    [Test]
    [Description("The card answers get-guidance inline: well inside the reply budget, as a routing card should be.")]
    public void Card_ShouldFitTheInlineReplyBudget()
    {
        // Arrange
        string guide = ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), GuidePath);

        // Act
        int replyBytes = GuidanceInlineReplyBudgetTests.ReplyBytes(guide);

        // Assert
        replyBytes.Should().BeLessThan(CardDesignTargetBytes,
            because: "the card holds principles, rule strength and a routing table only; detailed rules belong to its sub-guides");
    }

    [Test]
    [Description("page-modification has exactly one GATE row naming the card, matching a visible change and a review of how a page looks.")]
    public void PageModificationGate_ShouldHaveOneRow_LeadingToTheCard()
    {
        // Arrange
        string entry = ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), EntryPath);

        // Act
        string[] rows = [.. entry.Split('\n')
            .Where(line => line.StartsWith("| ", StringComparison.Ordinal)
                && line.Contains($"`{GuideId}`", StringComparison.Ordinal))];

        // Assert
        rows.Should().ContainSingle(because: "one GATE row leads to the card; the card's own table picks the sub-guide");
        rows[0].Should().Contain("adding, moving or restyling anything the user sees on a page")
            .And.Contain("reviewing how a page looks");
    }

    [Test]
    [Description("routing names the card on the Pages create/edit row and on a row of its own for review, audit or design judgement.")]
    public void Routing_ShouldNameTheCard_ForChangesAndForReviews()
    {
        // Arrange
        string[] lines = ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), ProcessGuideSet.RoutingPath).Split('\n');

        // Act
        string createEdit = lines.Single(line => line.StartsWith("- Pages (Freedom UI): create/edit", StringComparison.Ordinal));
        string review = lines.Single(line => line.Contains("review, audit or judge the design of a page", StringComparison.Ordinal));

        // Assert
        createEdit.Should().Contain("+ name=page-modification + name=page-modification-design",
            because: "a page change reads the entry with its GATE and the design card");
        review.Should().StartWith("- Pages (Freedom UI):")
            .And.EndWith($"-> name={GuideId}",
                because: "a review changes nothing, so it never passes the GATE of page-modification and must be routed to the card directly");
    }

    [Test]
    [Description("The card's 'Change -> sub-guide' table is the one full map of design guides: one row per guide, exactly the DesignGuides list, every one declared.")]
    public void ChangeTable_ShouldListEveryDesignGuide_OneRowEach()
    {
        // Arrange
        string root = ProcessGuideSet.FindRepositoryRoot();
        string guide = ProcessGuideSet.Read(root, GuidePath);
        HashSet<string> declared = ProcessGuideSet.DeclaredItemIds(root);
        string section = guide[guide.IndexOf("Change -> sub-guide\n", StringComparison.Ordinal)..];

        // Act
        string[][] rowTargets = [.. section.Split('\n')
            .Where(line => line.StartsWith("| ", StringComparison.Ordinal) && !line.StartsWith("| ---", StringComparison.Ordinal))
            .Skip(1)
            .Select(line => GuideNames(line.Split('|', StringSplitOptions.RemoveEmptyEntries)[^1])
                .Where(name => name != "page-modification").ToArray())
            .Where(names => names.Length > 0)];
        string[] targets = [.. rowTargets.SelectMany(names => names)];

        // Assert
        rowTargets.Should().OnlyContain(names => names.Length == 1,
            because: "a change reads one row, so a row names one guide");
        targets.Should().OnlyHaveUniqueItems(because: "a guide split across rows sends a change to two rows");
        targets.Should().BeEquivalentTo(DesignGuides,
            because: "the card is the one map of design guides; a guide joins or leaves the table together with the DesignGuides list");
        DesignGuides.Except(declared).Should().BeEmpty(
            because: "a guide the library does not serve sends the agent to a not-found reply");
        GuideNames(section).Except(declared).Should().BeEmpty();
    }

    [Test]
    [Description("Every guide page-modification names in its sub-guide list or GATE table is classified as a design guide or as write mechanics, so a new row forces a decision about the card.")]
    public void PageModificationTargets_ShouldEachBeClassified_AsDesignOrNot()
    {
        // Arrange
        string entry = ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), EntryPath);
        string subGuideList = entry[..entry.IndexOf("PRE-EDIT GUIDANCE CHECKLIST", StringComparison.Ordinal)];

        // Act
        IEnumerable<string> subGuides = subGuideList.Split('\n')
            .Where(line => line.StartsWith("- ", StringComparison.Ordinal) && line.Contains(" -> `", StringComparison.Ordinal))
            .SelectMany(line => GuideNames(line[line.LastIndexOf(" -> ", StringComparison.Ordinal)..]));
        IEnumerable<string> gateTargets = entry.Split('\n')
            .Where(line => line.StartsWith("| ", StringComparison.Ordinal) && !line.StartsWith("| ---", StringComparison.Ordinal)
                && !line.StartsWith("| Requirement pattern", StringComparison.Ordinal))
            .SelectMany(line => GuideNames(line.Split('|')[2]));
        string[] targets = [.. subGuides.Concat(gateTargets).Distinct().Where(name => name != GuideId)];

        // Assert
        targets.Should().NotBeEmpty();
        DesignGuides.Intersect(NonDesignGuides).Should().BeEmpty();
        targets.Except(DesignGuides).Except(NonDesignGuides).Should().BeEmpty(
            because: "a new page-modification target is either a design guide (add a card row) or write mechanics (add it to NonDesignGuides)");
    }

    [Test]
    [Description("The entry guide stops an agent before an unrequested change to an existing component, because an agent can write the page without opening the card.")]
    public void PageModificationEntry_ShouldStopBeforeAnUnrequestedChange()
    {
        // Act
        string entry = ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), EntryPath);

        // Assert
        entry.Should().Contain("STOP in two cases. (1) You change a component that was on the page before this task, and the user did not say which component to change and what to change in it (\"the text is cut, fix it\" does not say it): ask, and write only after a yes, \"just apply\" or \"do not ask\". (2) The user asked for no code or standard components only: write no code and no page-body setting that you do not know to be in the Designer; when the request needs one, say so, offer the nearest standard option and wait. \"Just apply\" and \"do not ask\" do not lift this. Read principles 2 and 3 of `page-modification-design` before the write: they alone hold the definitions, the exceptions (a requested repair, the shifts an addition cannot avoid, a setting an added component does not work without) and what to do when nobody can answer.",
                because: "the entry carries the rule itself, because an agent that met only a pointer here widened a cut list without a question, and an agent told not to ask wrote a setting that the Designer does not have; the exact definitions stay in the card");
        entry.Should().NotContainAny(["counts as named when", "When several places fit", "do the rest and report"],
            because: "a second copy of principles 2 and 3 in the entry drifts from the card");
    }

    [Test]
    [Description("The card defines the first screen, owns the custom CSS rule, dates its principles, and defers the browser check to core-rules.")]
    public void Card_ShouldOwnFamilyWideRules()
    {
        // Arrange
        string guide = ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), GuidePath);

        // Assert
        guide.Should().Contain("First screen: what a browser window of about 1470 × 830 px (`window.innerWidth` 1440–1600, `innerHeight` 780–880) shows before any scroll.")
            .And.Contain("Product decisions of 2026-12-09 (1, 2 and 7: 2026-12-10), unless marked otherwise.")
            .And.Contain("Text contrast is at least 4.5:1, large text at least 3:1 (pass/fail, WCAG 2.2 SC 1.4.3)")
            .And.Contain("The user may override a product decision")
            .And.Contain("The user cannot override a platform fact")
            .And.Contain("clio policy, clio 8.1.0.101 or later")
            .And.Contain("Custom CSS includes `styles`, `classes` and `extraStyles`: apply only after explaining that no native option exists, warning of no upgrade compatibility, naming any JavaScript it needs (a page handler), and getting an explicit yes; on decline offer the nearest native one.", because: "an approval of styling is given without knowing about page code unless the question names it")
            .And.Contain("\"Just apply\" from the user waives the question, never the one-line warning (upgrade risk, JavaScript). A yes to \"custom styling\" does not cover JavaScript: ask again (2026-12-29).", because: "an agent told to use custom styling saved a page handler and named it only after the save")
            .And.Contain("A field is required only when the record cannot be saved or processed without it")
            .And.Contain("otherwise from the rendered colours (`getComputedStyle`) as *How a check runs* allows")
            .And.Contain("A check that needs the rendered page (balance, the first screen, alignment, a colour the platform computes) follows the `core-rules` \"Verification in browser preference\"")
            .And.Contain("on manual, give the user the list of what to check and report each as not checked, never as passed.")
            .And.Contain("When the browser check is automatic (*How a check runs*), compare the rendered page")
            .And.Contain("on manual, tell the user what to compare")
            .And.Contain("tell the user the ratio and a more contrasting option; they decide")
            .And.Contain("default: do it unless you tell the user the reason not to. heuristic: tell the user the reasoning.")
            .And.Contain("Native inputs (`appearance`, colour, font, size, border: `get-component-info`) need no confirmation on what you add or a page this task creates, for a change the user named, or for the shifts and resizes these cannot avoid.")
            .And.Contain("- Named: the request says which component to change and what to change in it. A problem or a result alone (\"show the full text\", \"the text is cut, fix it\") does not name a change. A repair the user asked for, of a component or of the page, counts as named when only one native change makes the broken component work, with the same look: make it and report it.", because: "a complaint is not a named change, a requested repair is, and a repair nobody asked for, such as binding an older widget, still needs a yes")
            .And.Contain("- Place: put an addition where the user or its guide says. When several places fit, take a free one, and only offer a better place that would move other components.", because: "a prescribed place wins, and a nicer place is no reason to move other fields silently")
            .And.Contain("When nobody can answer a question of principle 2 or 3 (a headless or scheduled run), do the rest and report what you left out.", because: "a run with nobody to ask must neither write the change nor stop, in both cases")
            .And.Contain("Any other change to a component already on the page, a standard setting too, needs a yes, \"just apply\" or \"do not ask\" first (pass/fail): one question with component, setting and result; after a no, leave it as it is (2026-12-28). Change only what the task needs.")
            .And.Contain("fix a miss before the page is done (one already there: report it)")
            .And.Contain("\"No code\" or \"standard components only\" holds until the user lifts it (\"just apply\" and \"do not ask\" do not): no custom CSS, JavaScript (handlers, validators and converters included), C# or custom components; business rules are fine. When the request needs code, say so, write nothing for it, offer the nearest standard option and wait.")
            .And.Contain("A page-body setting not known to be in the Designer is code too, unless an added component does not work without it: offer the no-code way")
            .And.Contain("write it only after a yes (2026-12-28).")
            .And.Contain("A change reads every row that matches it, and where two differ, the surface's guide (a dashboard, a lookup, a widget) wins, but principles 2 and 3 decide what needs a yes or is code;")
            .And.Contain("no custom CSS the user did not confirm under principle 3, compared with the page before the edit")
            .And.Contain("Colour is never the only signal (pass/fail): a status, an error or a choice also carries text, an icon or a shape (WCAG 2.2 SC 1.4.1).")
            .And.Contain("A text-only change (a caption, placeholder or tooltip) skips principles 1, 4 and 8.")
            .And.Contain("1. Before you create a page, or add, move or regroup its fields, groups or islands, tell the user")
            .And.Contain("(its caption or `title`, or the accessible-name property `get-component-info` lists)")
            .And.Contain("for every guide that points here for them")
            .And.Contain("A mixed review and change (\"check and fix this page\") is a change:");
        guide.Should().NotContain("which own it",
            because: "the card is the owner of the CSS rule and sends nobody back to the tool descriptions");
        foreach (string forbidden in new[] { "toolkit", "skill", "SKILL.md" })
        {
            guide.Should().NotContainEquivalentOf(forbidden, because: "the card names no toolkit or skill, in any letter case");
        }
    }

    [TestCase("guidance/mcp/guides/dashboards/design.md", "A widget that was unbound before this task: report it and bind it only as `page-modification-design` principle 2 allows, because its numbers change for everyone.")]
    [TestCase("guidance/mcp/guides/dashboards/layout.md", "Both are part of adding the tile: do them without a question and name them in the report.")]
    [TestCase("guidance/mcp/guides/dashboards/design.md", "Treat any unbound data-bound widget you added as a defect — the dashboard is NOT done until every one is bound.")]
    [TestCase("guidance/mcp/guides/dashboards/design.md", "every data-bound widget you added has a")]
    [TestCase("guidance/mcp/guides/dashboards/design.md", "and each older unbound one is reported to the user.")]
    [TestCase("guidance/mcp/guides/platform/mobile/page-modification.md", "| Applies: ask first; re-rowing the siblings of a widget you add is part of the addition; \"no code\" holds until the user lifts it and does not forbid business rules |")]
    [Description("A surface guide points to the card's approval rule or repeats it, so it never orders a silent change to a component that was on the page before the task.")]
    public void SurfaceGuides_ShouldKeepTheApprovalRule(string path, string expected)
    {
        // Act
        string guide = Regex.Replace(ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), path), @"\s+", " ");

        // Assert
        guide.Should().Contain(expected, because: "an agent may open the surface guide without the card");
    }

    [Test]
    [Description("page-modification-layout points to the card for rule strengths, the first screen, the native look and custom CSS instead of restating them.")]
    public void LayoutGuide_ShouldPointToTheCard_ForFamilyWideRules()
    {
        // Arrange
        string layout = Regex.Replace(
            ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), "guidance/mcp/guides/pages/modification/layout.md"), @"\s+", " ");

        // Assert
        layout.Should().Contain("Rule strengths and what a product decision means: `page-modification-design`.")
            .And.Contain("The first screen is defined in `page-modification-design`")
            .And.Contain("A spacing in `styles` is custom CSS, governed by principle 3 of `page-modification-design`.");
        layout.Should().NotContainAny(["Native appearance", "A dense or overloaded layout", "Rule strength. Where it is not obvious"],
            because: "the card owns these; a second copy in the sub-guide drifts");
    }

    private static IEnumerable<string> GuideNames(string text) =>
        Regex.Matches(text, "`([a-z][a-z0-9-]+)`")
            .Select(match => match.Groups[1].Value)
            .Where(name => name != "get-component-info")
            .Distinct();
}
