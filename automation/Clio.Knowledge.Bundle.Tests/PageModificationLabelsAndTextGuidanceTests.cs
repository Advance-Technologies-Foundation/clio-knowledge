using System.Text.Json;
using System.Text.RegularExpressions;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Pins the page-modification-labels-and-text guide and its -details continuation: both are declared and served
/// inline, the design card routes to the guide on a row of its own next to page-schema-resources, every guide they
/// name exists and carries what the articles send the agent there for, the rules keep their strength and examples,
/// and the card's own rules are not restated.
/// </summary>
[TestFixture]
public sealed class PageModificationLabelsAndTextGuidanceTests
{
    private const string GuideId = "page-modification-labels-and-text";
    private const string DetailsId = "page-modification-labels-and-text-details";
    private const string Folder = "guidance/mcp/guides/pages/modification/";
    private const string GuidePath = Folder + "labels-and-text.md";
    private const string DetailsPath = Folder + "labels-and-text-details.md";
    private const string CardPath = Folder + "design.md";

    // Backticked kebab-case tokens in the two articles that are not guide names: tools and tool inputs.
    private static readonly string[] NonGuideTokens =
    [
        "get-component-info", "get-page", "update-page", "title-localizations", "aria-label",
    ];

    // What the articles send the agent to another guide for: the guide must carry it.
    private static readonly (string Path, string Fact)[] PointedFacts =
    [
        ("guidance/mcp/guides/applications/app-modeling.md", "captions in `title-localizations`"),
        ("guidance/mcp/guides/page-schema/translation.md", "list those labels and ASK the user before editing them"),
        ("guidance/mcp/guides/core-rules.md", "Captions use the connected user's profile culture"),
        ("guidance/mcp/guides/page-schema/resources.md", "preserve omitted `localizableStrings` entries (platform entries like `SaveButton`, `CancelButton`"),
        (CardPath, "How a check runs:"),
        (CardPath, "5. A field is required only when"),
        (CardPath, "7. Text contrast is at least 4.5:1"),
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
        resource.GetProperty("role").GetString().Should().Be("guidance",
            because: "get-guidance resolves a bare name only for the guidance role");
        resource.GetProperty("sourcePath").GetString().Should().Be(sourcePath);
        resource.GetProperty("uri").GetString().Should().Be($"docs://knowledge/com.creatio.clio/{itemId}");
        itemIds.Should().Contain(itemId);
        resourceUris.Should().Contain($"docs://knowledge/com.creatio.clio/{itemId}");
    }

    [TestCase(GuidePath)]
    [TestCase(DetailsPath)]
    [Description("Each guide answers get-guidance inline: within the reply budget, without an exemption.")]
    public void Guide_ShouldFitTheInlineReplyBudget(string sourcePath)
    {
        // Act
        int replyBytes = GuidanceInlineReplyBudgetTests.ReplyBytes(ReadRaw(sourcePath));
        TestContext.WriteLine($"{sourcePath} reply: {replyBytes:N0} bytes");

        // Assert
        replyBytes.Should().BeLessThanOrEqualTo(GuidanceInlineReplyBudgetTests.InlineReplyBudgetBytes,
            because: "a larger reply is spilled to a file; move a whole section to the -details article instead of trimming a rule");
    }

    [Test]
    [Description("The card routes what a string says to the guide and how it is registered to page-schema-resources, one row each.")]
    public void Card_ShouldRouteWordingToTheGuide()
    {
        // Arrange
        string[] rows = ReadRaw(CardPath).Split('\n');

        // Act
        string wording = rows.Single(line => line.EndsWith($"| `{GuideId}` |", StringComparison.Ordinal));
        string resources = rows.Single(line => line.EndsWith("| `page-schema-resources` |", StringComparison.Ordinal));

        // Assert
        wording.Should().StartWith("| what any caption, title, label, placeholder, tooltip or step name says");
        resources.Should().StartWith("| how any caption, title, label, placeholder, tooltip or step name text is bound and registered",
            because: "a caption change reads both rows: the words here, the binding and registration there");
    }

    [Test]
    [Description("The main guide hands the stepper section to -details, which points back.")]
    public void Guides_ShouldPointToEachOther()
    {
        // Assert
        Flat(GuidePath).Should().Contain(
            $"Step header and captions Moved to `{DetailsId}`: read it before you write the step header or a step caption of a page with a `crt.Stepper`.");
        Flat(DetailsPath).Should().Contain($"This guide continues `{GuideId}`; read that guide first.");
    }

    [TestCase(GuidePath)]
    [TestCase(DetailsPath)]
    [Description("Every backticked kebab-case token that is not a tool or input name is a guide the library serves: a renamed or misspelled guide fails here.")]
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
    [Description("Every guide the articles send the agent to carries the fact they send it there for.")]
    public void PointedGuides_ShouldCarryWhatTheArticlesCite()
    {
        foreach ((string path, string fact) in PointedFacts)
        {
            // Act
            string target = Flat(path);

            // Assert
            target.Should().Contain(fact, because: $"the labels-and-text articles send the agent to {path} for it");
        }
    }

    [Test]
    [Description("The button, terminology and field rules keep their strength, test and examples.")]
    public void Guide_ShouldKeepCaptionAndTerminologyRules()
    {
        // Act
        string guide = Flat(GuidePath);

        // Assert
        guide.Should().Contain("**A button caption says what the button does (default).** The test: read the caption with only the page title or the")
            .And.Contain("| invoice page | Delete invoice | Delete | the page already says which invoice |")
            .And.Contain("| account list | Run reconciliation | Reconcile | one verb says it |")
            .And.Contain("| dialog \"Delete 3 invoices?\" | OK | Delete | a destructive act is named; the question says what is deleted |")
            .And.Contain("| message \"Import finished: 240 records added\" | OK | OK (keep) | it only acknowledges; nothing is decided |")
            .And.Contain("a short one (*OK*) is judged by the page or dialog around it.")
            .And.Contain("**Keep it to one or two words (heuristic):**")
            .And.Contain("A caption of three words or more is a sign to cut, not a hard limit.")
            .And.Contain("**Keep the platform's own captions (pass/fail).**")
            .And.Contain("the values of the template's keys (`SaveButton`, `CancelButton`) in `bundle.resources.strings` are the same as before the edit")
            .And.Contain("**Two different acts get two captions (default).**")
            .And.Contain("**A caption that names an act starts with its verb (default); drop the article (pass/fail):**")
            .And.Contain("*Cancel* closes without saving (platform behaviour, not measured for this guide)")
            .And.Contain("the rendered button carries the caption as `title` and `aria-label`")
            .And.Contain("**Set the word on the object (default).**")
            .And.Contain("Before you change a column of another package's object, ask the user")
            .And.Contain("Catch-all captions (*Details*, *Other*, *Misc*, *Info*, *Money*, *Additional*) say nothing")
            .And.Contain("**Delete**: the record is gone.")
            .And.Contain("never a second bare *Cancel*")
            .And.Contain("**Keep configuration words out of end-user copy (default).**")
            .And.Contain("**No colons and no articles in a label (pass/fail):**")
            .And.Contain("principle 7 of `page-modification-design` holds for it.")
            .And.Contain("**A checkbox is captioned with the state it sets, not as a code-style question (default).**")
            .And.Contain("**Mark required the way the platform does (pass/fail).**")
            .And.Contain("| Tax ID, description line | Tax ID of the company | 10 digits, no spaces. Used to match payments on the bank statement |");
    }

    [TestCase(GuidePath, 41)]
    [TestCase(DetailsPath, 3)]
    [Description("Every rule heading keeps its strength label: a rule dropped, merged or relabelled changes the count. Adding a rule updates the count here.")]
    public void Guides_ShouldKeepTheirLabelledRules(string sourcePath, int expected)
    {
        // Act
        int headings = Regex.Matches(Flat(sourcePath), @"\*\*[^*]*\((?:pass/fail|default|heuristic)\)[^*]*\*\*").Count;

        // Assert
        headings.Should().Be(expected,
            because: "a rule without its bold heading and strength label is no longer checkable as pass/fail, default or heuristic");
    }

    [Test]
    [Description("The localisation and style rules keep their strength and the measures that make them testable.")]
    public void Guide_ShouldKeepLocalisationAndStyleRules()
    {
        // Act
        string guide = Flat(GuidePath);

        // Assert
        guide.Should().Contain("**Bind every string you write as `page-schema-resources` requires; it owns which properties take a resource and its exceptions.**")
            .And.Contain("**Never build a sentence by concatenation (pass/fail).**")
            .And.Contain("**Leave room for a translation a third longer than the English (default).**")
            .And.Contain("A date field with the date picker gets no format placeholder;")
            .And.Contain("**Dates, numbers and currency are never written into a string by hand (pass/fail).**")
            .And.Contain("**Sentence case for labels, captions and headings (default):**")
            .And.Contain("A caption the template or the platform provides keeps its text, Title Case included (*Keep the platform's own captions*).")
            .And.Contain("every user-visible property bound as `page-schema-resources` requires,")
            .And.Contain("a `crt.Label` with `labelType: \"body\"` and `labelColor: \"var(--crt-color-text-muted)\"`")
            .And.Contain("the theme defines the variable, `#606060` in the light theme, and the label renders in it")
            .And.Contain("Non-obvious: the title alone does not tell a new user what the area does.")
            .And.Contain("**No emoji (pass/fail)**")
            .And.Contain("a label: no colon, no article; every string: sentence case, no emoji, no concatenated pieces")
            .And.Contain("Read `page-modification` FIRST and follow its pre-edit GATE checklist.")
            .And.Contain("Every rule here is a product decision of 2026-12-10 unless it names a platform fact and its evidence.");
    }

    [Test]
    [Description("The stepper rules keep the registry facts they rest on: the tools slot, the step caption and the done state.")]
    public void Details_ShouldKeepStepperRules()
    {
        // Act
        string details = Flat(DetailsPath);

        // Assert
        details.Should().Contain("**The step header says what to do on this step (default).** The step's `tools` slot is its header")
            .And.Contain("each a `crt.Label` in `tools` after the row with the counter and title, with")
            .And.Contain("never a generic *Fill in the fields*")
            .And.Contain("with `labelType: \"caption\"` and `labelColor: \"var(--crt-color-text-muted)\"`, each with its own localizable string")
            .And.Contain("two `crt.Label`s, both `labelType: \"headline-3\"`, the counter in `var(--crt-color-text-muted)` and the title in `var(--crt-color-text-heading)`")
            .And.Contain("**Step captions are short sentence-case nouns (default)**")
            .And.Contain("the `caption` of each `crt.StepperItem`")
            .And.Contain("only the steps in the generated `<StepperName>_DoneSteps` attribute are")
            .And.Contain("not by writing the attribute bound to `activeStep` from page code")
            .And.Contain("every rule here is a product decision of 2026-12-10");
    }

    [TestCase(GuidePath)]
    [TestCase(DetailsPath)]
    [Description("The card's own rules are pointed to, not restated, and neither article names the toolkit or vague measures.")]
    public void Guide_ShouldNotRestateTheCard(string sourcePath)
    {
        // Act
        string guide = Flat(sourcePath);

        // Assert
        guide.Should().Contain("Rule strengths and what a product decision means: `page-modification-design`");
        guide.Should().NotContainAny(
            ["pass/fail: checkable", "default: do it unless", "First screen:", "1470", "Principles every page follows", "No-code first"],
            because: "the card owns the legend, the first screen and the principles; a second copy drifts");
        foreach (string forbidden in new[] { "toolkit", "skill", "creatio-ui-guidelines", "__vc", "a few", "longer ones", "left column" })
        {
            guide.Should().NotContainEquivalentOf(forbidden,
                because: "the article names no toolkit or skill helper, and every measure is a number or a named condition");
        }
    }
}
