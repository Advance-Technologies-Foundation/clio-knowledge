using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Pins the rules of `agent-execution` on how an agent reaches clio. Consumers such as the Creatio AI App
/// Development Toolkit point at this article instead of restating them, so this article is their only copy: an edit
/// that drops the developer-owned fixes, the unresponsive-server stop, the session reload, MCP before the CLI or the
/// single clio binary would remove the rule from every consumer at once.
/// </summary>
[TestFixture]
public sealed class AgentExecutionPrerequisitesGuidanceTests
{
    private const string ArticlePath = "guidance/mcp/guides/operations/agent-execution.md";

    private static string Root()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "bundle-source.json")))
        {
            directory = directory.Parent;
        }
        return directory?.FullName ?? throw new DirectoryNotFoundException("Repository root not found.");
    }

    // Line breaks and indentation are layout, not content: a rule wrapped across lines is still the rule.
    private static string Normalized(string text) =>
        string.Join(" ", text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    [TestCase("Check that clio MCP is usable once, before the first clio operation, instead of finding a missing or dead server mid-run.",
        TestName = "AgentExecution_ShouldCheckAvailabilityOnceUpFront")]
    [TestCase("the .NET runtime clio requires; clio itself (`dotnet tool install clio -g`, or the installed binary on PATH or named in the host's MCP server entry); and clio connected to the coding agent as a native stdio MCP server that runs `clio mcp-server`",
        TestName = "AgentExecution_ShouldNameTheDevelopersPrerequisites")]
    [TestCase("When a prerequisite is missing, or the server is configured but does not answer, report the missing prerequisite to the developer and stop.",
        TestName = "AgentExecution_ShouldStopOnAMissingOrUnresponsiveServer")]
    [TestCase("The agent MUST NOT install .NET or clio, change the PowerShell execution policy, edit the host's MCP configuration, register environments without being asked, or start its own `clio mcp-server` to work around a missing native connection",
        TestName = "AgentExecution_ShouldForbidSelfBootstrap")]
    [TestCase("On most hosts a newly connected MCP server becomes available only after the session reloads",
        TestName = "AgentExecution_ShouldStateTheSessionReload")]
    [TestCase("Prefer a clio MCP tool for any operation that has one; run the local `clio` CLI through a shell only for an operation with no MCP equivalent, and return to MCP on the next call.",
        TestName = "AgentExecution_ShouldPreferMcpOverTheCli")]
    [TestCase("the native clio MCP and every local `clio` CLI call MUST resolve the same clio binary",
        TestName = "AgentExecution_ShouldRequireOneClioContext")]
    [TestCase("do not register a duplicate environment to work around it.",
        TestName = "AgentExecution_ShouldForbidADuplicateEnvironment")]
    [Description("agent-execution keeps each rule that consumers delegate to it instead of restating.")]
    public void AgentExecution_ShouldStateTheRule(string rule)
    {
        // Act
        string normalized = Normalized(File.ReadAllText(Path.Combine(Root(), ArticlePath)));

        // Assert
        normalized.Should().Contain(rule, because: "consumers point at this article as the only copy of the rule");
    }
}
