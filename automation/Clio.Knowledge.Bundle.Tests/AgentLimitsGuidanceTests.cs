using System.Text.Json;
using System.Text.RegularExpressions;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Keeps agent-limits usable while planning: an entry without its kind or its alternative leaves the agent free to
/// promise the feature or to improvise it, which is what the article exists to stop.
/// </summary>
[TestFixture]
public sealed class AgentLimitsGuidanceTests
{
    private const string GuidePath = "guidance/mcp/guides/operations/agent-limits.md";

    private const string RoutingPath = "guidance/mcp/guides/routing.md";

    private static readonly string[] Entries = ["Shared list folders (saved views)", "Stopping process runs"];

    private static readonly Regex Kind = new(@"^- Kind: (platform limit|missing agent tool)\. ",
        RegexOptions.Compiled | RegexOptions.Multiline);

    private static readonly Regex CitedGuide = new(@"(?<!\[)`([a-z0-9][a-z0-9-]*[a-z0-9])`", RegexOptions.Compiled);

    private static string Root()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "bundle-source.json")))
        {
            directory = directory.Parent;
        }
        return directory?.FullName ?? throw new DirectoryNotFoundException("Repository root not found.");
    }

    private static string Normalized(string text) =>
        string.Join(" ", text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private static string Read(string relativePath) => File.ReadAllText(Path.Combine(Root(), relativePath));

    private static string Section(string guide, string heading)
    {
        int start = guide.IndexOf("\n" + heading + "\n", StringComparison.Ordinal);
        start.Should().BeGreaterThan(0, because: $"the entry '{heading}' is a section of its own");
        int end = Entries.Append("Evidence")
            .Select(next => guide.IndexOf("\n" + next + "\n", start + heading.Length + 2, StringComparison.Ordinal))
            .Where(index => index > 0)
            .DefaultIfEmpty(guide.Length)
            .Min();
        return guide[start..end];
    }

    [TestCaseSource(nameof(Entries))]
    [Description("Every entry names its kind and what the plan offers instead, so a plan never promises it as built.")]
    public void AgentLimits_EveryEntryShouldNameItsKindAndAlternative(string entry)
    {
        // Act
        string section = Section(Read(GuidePath).ReplaceLineEndings("\n"), entry);

        // Assert
        Kind.IsMatch(section).Should().BeTrue(because: "the planner says whether Creatio or the agent's tools are short");
        section.Should().Contain("\n- Instead:", because: "an entry without an alternative only says no");
    }

    [TestCase("A feature that matches MUST appear in the plan as what it is",
        TestName = "AgentLimits_ShouldRequireThePlanToNameTheLimit")]
    [TestCase("look for it in `get-tool-contract` before you plan the hand-off",
        TestName = "AgentLimits_ShouldCheckANewerClioFirst")]
    [TestCase("A feature missing from it is not proof that you can build it",
        TestName = "AgentLimits_ShouldNotReadTheListAsComplete")]
    [TestCase("You MUST NOT build a folder from data rows",
        TestName = "AgentLimits_ShouldForbidBuildingAFolderFromRows")]
    [TestCase("You MUST NOT cancel runs through a raw service call (`call-service`) or through a data write",
        TestName = "AgentLimits_ShouldForbidAnImprovisedCancel")]
    [TestCase("When a sub-process holds the record, they cancel its root run, which stops the sub-process too",
        TestName = "AgentLimits_ShouldSayTheRootRunIsCancelledForASubProcess")]
    [TestCase("only a clio after 8.1.0.182 does, and only when the `cleanup` description of `trigger-smoke` in `get-tool-contract` says `with all its sub-processes`",
        TestName = "AgentLimits_ShouldBoundTheRootCancelByClioVersion")]
    [TestCase("for a sub-process name its root run, because Creatio ignores a cancel of a sub-process's own run",
        TestName = "AgentLimits_ShouldHandTheRootRunToTheUser")]
    [Description("agent-limits keeps the rules that stop an agent from promising or improvising what it cannot do.")]
    public void AgentLimits_ShouldStateTheRule(string rule)
    {
        // Act
        string normalized = Normalized(Read(GuidePath));

        // Assert
        normalized.Should().Contain(rule, because: "the owning article must keep every planning rule");
    }

    [Test]
    [Description("Every backticked name in agent-limits is a guide in the manifest or a known clio tool or option, so a dead guide citation fails.")]
    public void AgentLimits_CitedGuidesShouldExist()
    {
        // Arrange
        using JsonDocument manifest = JsonDocument.Parse(Read("bundle-source.json"));
        HashSet<string> guides = manifest.RootElement.GetProperty("resources").EnumerateArray()
            .Select(resource => resource.GetProperty("itemId").GetString()!)
            .ToHashSet(StringComparer.Ordinal);
        string[] notGuides = ["get-tool-contract", "call-service", "run-process", "trigger-smoke", "cleanup"];

        // Act
        string[] unknown = CitedGuide.Matches(Read(GuidePath)).Select(match => match.Groups[1].Value)
            .Where(name => !guides.Contains(name) && !notGuides.Contains(name)).Distinct().ToArray();

        // Assert
        unknown.Should().BeEmpty(because: "a backticked name that is neither a guide nor a known tool is a dead pointer");
    }

    [Test]
    [Description("The routing map sends planning to agent-limits, so the planner reads it before promising a feature.")]
    public void AgentLimits_ShouldBeRoutedFromPlanning()
    {
        // Act
        string routing = Read(RoutingPath);

        // Assert
        routing.Should().MatchRegex(@"(?m)^- Planning: .*-> name=agent-limits$",
            because: "an unrouted article is never read while planning");
    }
}
