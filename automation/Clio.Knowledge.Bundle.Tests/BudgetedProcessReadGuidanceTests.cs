using System.Text.RegularExpressions;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// The process guides read two replies that clio holds to one inline reply: a <c>get-tool-contract</c> named lookup
/// and <c>describe-business-process</c>. On a clio whose contract reply carries <c>part</c> and <c>notice</c>, a
/// contract too large alone (create-, modify- and describe-business-process) answers <c>detail=full</c> with its short
/// form and the note <c>detail=full part=1..N has all</c>, and an explicit <c>mode=full</c> over 18,000 bytes answers
/// with the summary flagged <c>fullOverBudget</c>. A guide that gates a feature on the FULL contract without paging, or
/// sends the agent to <c>mode=full</c> with no way past the summary, makes the agent decide on a reply that does not
/// hold what it looks for.
/// </summary>
[TestFixture]
public sealed class BudgetedProcessReadGuidanceTests
{
    private const string ProcessGuidesFolder = "guidance/mcp/guides/processes";
    private const string ModelingPath = "guidance/mcp/guides/processes/process-modeling.md";

    /// <summary>
    /// The guides that gate a feature on the full create-business-process contract and must say to read every page.
    /// Named here, outside the scan, so a gate that drops its call to the contract cannot leave the scan unnoticed.
    /// </summary>
    private static readonly string[] FullContractGates =
    [
        "multi-start.md", "files.md", "send-email-attachments.md", "web-service.md", "data-source-filters.md"
    ];

    /// <summary>
    /// Guides that ask for <c>detail=full</c> yet need not page, each with why. Matched by file name.
    /// </summary>
    private static readonly (string File, string Why)[] FullContractCallExemptions =
    [
        ("timer-start.md", "it reads detail=full only when the short reply's SHAPE line lacks timerStart, which every "
            + "clio that pages a contract already lists there")
    ];

    private static readonly Regex FullContractCall = new(
        @"detail(?:=|:\s*"")full", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    private static readonly Regex ModeFull = new(@"mode=full", RegexOptions.Compiled);

    private static readonly string[] WaysPastTheSummary = ["element=", "mode=process", "fullOverBudget"];

    [Test]
    [Description("Every process guide that asks for the full contract says to read every page part=1..N, so a paged contract's short form is never taken for the whole one.")]
    public void GuidesThatAskForTheFullContract_ShouldReadEveryPage()
    {
        // Arrange
        (string File, string Text)[] guides = [.. ProcessGuides()];

        // Act
        string[] asking = [.. guides.Where(guide => FullContractCall.IsMatch(guide.Text)).Select(guide => guide.File)];
        string[] unpaged = [.. guides
            .Where(guide => FullContractCall.IsMatch(guide.Text))
            .Where(guide => !guide.Text.Contains("part=1..N", StringComparison.Ordinal))
            .Where(guide => FullContractCallExemptions.All(exemption => exemption.File != guide.File))
            .Select(guide => guide.File)];

        // Assert
        asking.Should().Contain(FullContractGates,
            because: "anti-vacuity: the scan must select every guide that gates a feature on the full contract");
        unpaged.Should().BeEmpty(
            because: "from the clio that pages large contracts, detail=full of create-business-process returns the short "
                + "form and a note naming part=1..N; an agent that does not page concludes the feature is unsupported");
        FullContractCallExemptions.Select(exemption => exemption.File).Should().BeSubsetOf(asking,
            because: "an exemption that matches no guide asking for the full contract could later hide a real one");
    }

    [Test]
    [Description("Each full-contract gate names the field it looks for and reads every page of the full contract.")]
    public void FullContractGates_ShouldNameTheFieldAndEveryPage()
    {
        // Arrange
        string root = ProcessGuideSet.FindRepositoryRoot();
        (string File, string Clause)[] gates =
        [
            ("multi-start.md", "(`get-tool-contract`, `detail=full`, every `part=1..N`) names `mergeFrom`"),
            ("files.md", "(`get-tool-contract`, `detail=full`, every `part=1..N`) names type File in `parameters[]`"),
            ("send-email-attachments.md", "(`get-tool-contract`, `detail=full`, every `part=1..N`) names `attachments` in the `email` block"),
            ("web-service.md", "(`get-tool-contract`, `detail=full`, every `part=1..N`) names `webService`"),
            ("data-source-filters.md", "so read the full form before you fall back (every `part=1..N`)")
        ];

        // Act
        string[] missing = [.. gates
            .Where(gate => !Collapse(ProcessGuideSet.Read(root, $"{ProcessGuidesFolder}/{gate.File}"))
                .Contains(gate.Clause, StringComparison.Ordinal))
            .Select(gate => $"{gate.File}: {gate.Clause}")];

        // Assert
        missing.Should().BeEmpty(
            because: "the gate must name the exact field to look for and read the full contract complete");
        gates.Select(gate => gate.File).Should().BeEquivalentTo(FullContractGates,
            because: "every gate the scan requires is pinned here");
    }

    [Test]
    [Description("No process guide sends the agent to describe-business-process mode=full without a way past the summary that an over-budget graph returns.")]
    public void ModeFull_ShouldAlwaysCarryAWayPastTheSummary()
    {
        // Arrange
        (string File, string Text)[] guides = [.. ProcessGuides()];

        // Act
        string[] mentions = [.. guides.SelectMany(guide => ModeFull.Matches(guide.Text)
            .Select(match => (guide.File, Context: Window(guide.Text, match.Index, 200))))
            .Select(mention => $"{mention.File}: ...{mention.Context}...")];
        string[] unconditional = [.. mentions
            .Where(mention => !WaysPastTheSummary.Any(way => mention.Contains(way, StringComparison.Ordinal)))];

        // Assert
        mentions.Should().NotBeEmpty(because: "anti-vacuity: the process guides read processes back with mode=full");
        unconditional.Should().BeEmpty(
            because: "from the clio that budgets describe-business-process, mode=full of a graph over 18,000 bytes "
                + "returns the summary flagged fullOverBudget; next to every mode=full the guide must name element=<name> "
                + "or mode=process, which read that graph complete");
    }

    [Test]
    [Description("process-modeling owns how to read past a budgeted reply: the fullOverBudget summary, element=<name> and mode=process, the pre-8.1.0.141 fallback, and paging the full contract.")]
    public void ProcessModeling_ShouldOwnTheBudgetedReads()
    {
        // Arrange
        string modeling = Collapse(ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), ModelingPath));

        // Assert
        modeling.Should().Contain("A reply flagged `fullOverBudget: true` is the SUMMARY, not the graph: read on with `element=<name>` per element, or `mode=process` (parameters, usings, methods) where its `more` names it.",
            because: "the owner says what an over-budget mode=full returns and how to read the graph complete; mode=process "
                + "exists only on the clio whose summary names it");
        modeling.Should().Contain("On that clio read an `element=<name>` from the whole graph instead.",
            because: "a clio older than 8.1.0.141 has no element argument, and the guides now name it in place of mode=full");
        modeling.Should().Contain("where the reply's `notice` or note says `detail=full part=1..N has all`, it comes in pages; read EVERY `part=1..N` (that one tool, `detail=full`) before you decide it lacks a field.",
            because: "the paging rule is conditioned on the reply itself, so it holds on a clio that does not page as well");
        modeling.Should().Contain("ALWAYS `describe-business-process mode=full` first, plus `element=<name>` for each element you change when it answers with the summary",
            because: "a modify reads the blocks it changes, which the summary does not carry");
    }

    private static IEnumerable<(string File, string Text)> ProcessGuides()
    {
        string root = ProcessGuideSet.FindRepositoryRoot();
        foreach (string path in Directory.EnumerateFiles(Path.Combine(root, ProcessGuidesFolder), "*.md")
                     .Order(StringComparer.Ordinal))
        {
            yield return (Path.GetFileName(path), Collapse(File.ReadAllText(path)));
        }
        yield return (Path.GetFileName(ProcessGuideSet.ProcessRoutingPath),
            Collapse(ProcessGuideSet.Read(root, ProcessGuideSet.ProcessRoutingPath)));
    }

    private static string Window(string text, int index, int radius) =>
        text[Math.Max(0, index - radius)..Math.Min(text.Length, index + radius)];

    private static string Collapse(string text) => Regex.Replace(text, @"\s+", " ");
}
