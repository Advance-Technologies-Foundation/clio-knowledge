using System.Text.RegularExpressions;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// The process guides read two replies that clio holds to one inline reply: a <c>get-tool-contract</c> named lookup
/// and <c>describe-business-process</c>. On a clio that pages them, a <c>detail=full</c> contract too large alone
/// (create-, modify- and describe-business-process) arrives as part 1 of N (<c>part: "1/N"</c> and a notice naming the
/// next call), and a describe reply over 18,000 bytes, <c>mode=full</c> included, arrives as a <c>PART k/N</c> marker
/// message and a slice. A guide that gates a feature on the FULL contract without reading every part makes the agent
/// decide on part 1 alone. An older clio refuses an unknown <c>part</c>, so the guides send it only when a reply asks.
/// </summary>
[TestFixture]
public sealed class BudgetedProcessReadGuidanceTests
{
    private const string ProcessGuidesFolder = "guidance/mcp/guides/processes";
    private const string ModelingPath = "guidance/mcp/guides/processes/process-modeling.md";
    private const string DigestPath = "guidance/mcp/guides/processes/digest.md";

    /// <summary>
    /// The guides that gate a feature on the full create-business-process contract and must say to read every part.
    /// Named here, outside the scan, so a gate that drops its call to the contract cannot leave the scan unnoticed.
    /// </summary>
    private static readonly string[] FullContractGates =
    [
        "multi-start.md", "files.md", "send-email-attachments.md", "web-service.md", "data-source-filters.md"
    ];

    /// <summary>Guides that ask for <c>detail=full</c> yet need not read parts, each with why. Matched by file name.</summary>
    private static readonly (string File, string Why)[] FullContractCallExemptions =
    [
        ("timer-start.md", "it reads detail=full only when the short reply's SHAPE line lacks timerStart, which every "
            + "clio that pages a contract already lists there")
    ];

    private static readonly Regex FullContractCall = new(
        @"detail(?:=|:\s*"")full", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    /// <summary>
    /// The summary-degrade design clio replaced with paging; no guide may still describe it. <c>mode=process</c> is
    /// not on the list: it is a live mode (the process-level part - parameters in full, version facts, no elements or
    /// flows), paged like the others, so a guide may name it; only the "read past a summary" use of it is retired.
    /// </summary>
    private static readonly string[] RetiredSummaryDesign = ["fullOverBudget", "past its summary"];

    [Test]
    [Description("Every process guide that asks for the full contract reads all its parts when the reply says part 1/N, so part 1 of a paged contract is never taken for the whole one.")]
    public void GuidesThatAskForTheFullContract_ShouldReadEveryPart()
    {
        // Arrange
        (string File, string Text)[] guides = [.. ProcessGuides()];

        // Act
        string[] asking = [.. guides.Where(guide => FullContractCall.IsMatch(guide.Text)).Select(guide => guide.File)];
        string[] unpaged = [.. guides
            .Where(guide => FullContractCall.IsMatch(guide.Text))
            .Where(guide => !guide.Text.Contains("part 1/N", StringComparison.Ordinal)
                && !guide.Text.Contains("part: \"1/N\"", StringComparison.Ordinal))
            .Where(guide => FullContractCallExemptions.All(exemption => exemption.File != guide.File))
            .Select(guide => guide.File)];

        // Assert
        asking.Should().Contain(FullContractGates,
            because: "anti-vacuity: the scan must select every guide that gates a feature on the full contract");
        unpaged.Should().BeEmpty(
            because: "from the clio that pages large contracts, detail=full of create-business-process returns part 1 "
                + "of N; an agent that stops there concludes the feature is unsupported");
        FullContractCallExemptions.Select(exemption => exemption.File).Should().BeSubsetOf(asking,
            because: "an exemption that matches no guide asking for the full contract could later hide a real one");
    }

    [Test]
    [Description("Each full-contract gate names the field it looks for and reads all parts only when the reply says part 1/N, so an older clio is never sent a part argument it refuses.")]
    public void FullContractGates_ShouldNameTheFieldAndReadAllParts()
    {
        // Arrange
        string root = ProcessGuideSet.FindRepositoryRoot();
        const string Paged = "(`get-tool-contract`, `detail=full`; all parts if it says part 1/N)";
        (string File, string Clause)[] gates =
        [
            ("multi-start.md", $"{Paged} names `mergeFrom`"),
            ("files.md", $"{Paged} names type File in `parameters[]`"),
            ("send-email-attachments.md", $"{Paged} names `attachments` in the `email` block"),
            ("web-service.md", $"{Paged} names `webService`"),
            ("data-source-filters.md", "so read the full form before you fall back (all parts if it says part 1/N)")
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
    [Description("No process guide describes the retired summary-for-mode=full design (fullOverBudget, reading past a summary): mode=full is always the whole graph, paged when large.")]
    public void ProcessGuides_ShouldNotDescribeTheRetiredSummaryDesign()
    {
        // Act
        string[] retired = [.. ProcessGuides()
            .SelectMany(guide => RetiredSummaryDesign
                .Where(token => guide.Text.Contains(token, StringComparison.Ordinal))
                .Select(token => $"{guide.File}: {token}"))];

        // Assert
        retired.Should().BeEmpty(
            because: "clio answers an explicit mode=full with the whole graph, in parts when it is over the line, and never "
                + "flags a summary fullOverBudget; a guide that still sends the agent past a summary describes a reply "
                + "that no longer exists");
    }

    [Test]
    [Description("process-modeling owns reading a paged reply - describe PART k/N and a part 1/N contract - and the digest's verify step reads every part.")]
    public void ProcessModeling_ShouldOwnThePagedReads()
    {
        // Arrange
        string root = ProcessGuideSet.FindRepositoryRoot();
        string modeling = Collapse(ProcessGuideSet.Read(root, ModelingPath));
        string digest = Collapse(ProcessGuideSet.Read(root, DigestPath));

        // Assert
        modeling.Should().Contain("A reply that starts `PART k/N` is one slice: make the next call its marker names up to N, append the slices, then parse; a new checksum: restart at part=1.",
            because: "a sliced describe reply is not JSON alone; only the appended slices of one checksum are the graph");
        modeling.Should().Contain("a `detail=full` contract marked `part: \"1/N\"` is part 1; read parts 2..N as its `notice` says before you decide it lacks a field.",
            because: "the paging rule is conditioned on the reply itself, so an older clio is never sent a part it refuses");
        modeling.Should().Contain("On that clio read an `element=<name>` from the whole graph instead.",
            because: "a clio older than 8.1.0.141 has no element argument, and the guides name it for one-element reads");
        digest.Should().Contain("5. `describe-business-process mode=full` (`PART 1/N`: read all parts);",
            because: "a build reads the card instead of process-modeling, so its verify step must read a large graph whole");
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

    private static string Collapse(string text) => Regex.Replace(text, @"\s+", " ");
}
