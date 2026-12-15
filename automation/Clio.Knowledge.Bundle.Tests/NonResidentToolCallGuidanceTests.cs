using System.Text.RegularExpressions;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Only the resident clio tools are in an agent's tool list; every other command is called through
/// <c>clio-run</c>. A guide that calls a non-resident command "the `X` tool" sends the agent to call it by its own
/// name, which a client that refuses unlisted names fails before clio sees it ("No such tool available": the
/// <c>esq</c> guide did this for <c>execute-esq</c>, in every run that read it).
/// </summary>
[TestFixture]
public sealed class NonResidentToolCallGuidanceTests
{
    /// <summary>
    /// The resident tool names: clio's <c>McpCoreToolProfile</c> (the <c>resident=true</c> rows of the
    /// <c>get-tool-contract</c> index), plus the always-on entry points. Keep in step with clio.
    /// </summary>
    private static readonly HashSet<string> Resident = new(StringComparer.Ordinal)
    {
        "list-apps", "get-app-info", "find-app", "list-app-sections", "list-pages", "get-page", "validate-page",
        "list-packages", "list-environments", "get-component-info", "get-request-info", "merge-creatio-artifact",
        "find-entity-schema", "get-entity-schema-properties", "get-entity-schema-column-properties", "get-guidance",
        "get-tool-contract", "clio-run", "clio-run-destructive",
    };

    /// <summary>
    /// A command named as a tool to call: "the `X` tool", "`X` MCP tool", "call the `X` tool". A statement that
    /// there is no such tool ("has no generic `call-service` MCP tool") is not a call, and neither is a naming that says
    /// in the same sentence to call it through clio-run.
    /// </summary>
    private static readonly Regex NamedAsTool = new(
        @"(?<!\bno (?:generic )?)`(?<name>[a-z][a-z0-9]*(?:-[a-z0-9]+)+)`\s+(?:MCP\s+)?tool\b(?![^.]{0,80}clio-run)",
        RegexOptions.Compiled);

    [Test]
    [Description("No guide calls a non-resident clio command \"the `X` tool\": the agent would call it by its own name and fail.")]
    public void Guides_ShouldNotNameANonResidentCommandAsATool()
    {
        string guides = Path.Combine(ProcessGuideSet.FindRepositoryRoot(), "guidance", "mcp", "guides");
        List<string> offenders = [];
        foreach (string path in Directory.EnumerateFiles(guides, "*.md", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
        {
            string text = Collapse(File.ReadAllText(path));
            string file = Path.GetRelativePath(guides, path).Replace('\\', '/');
            offenders.AddRange(NamedAsTool.Matches(text)
                .Where(match => !Resident.Contains(match.Groups["name"].Value))
                .Select(match => $"{file}: {match.Value}"));
        }

        offenders.Should().BeEmpty(
            because: "a non-resident command is called through clio-run; naming it a tool sends the agent to a name its client does not list");
    }

    [Test]
    [Description("The esq guide shows the query run through clio-run, and core-rules no longer says a direct call works.")]
    public void EsqAndCoreRules_ShouldSendExecuteEsqThroughClioRun()
    {
        string esq = Collapse(ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), "guidance/mcp/guides/esq.md"));
        string coreRules = Collapse(ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), "guidance/mcp/guides/core-rules.md"));

        esq.Should().Contain("run it through `clio-run` with `command: \"execute-esq\"`",
            because: "a helper that reads only the esq guide must learn the call that works");
        esq.Should().Contain("{\"command\": \"execute-esq\", \"args\": {\"environment-name\":",
            because: "an example call in clio-run's own JSON shape removes the guess");
        coreRules.Should().NotContain("Naming a non-resident tool directly still works",
            because: "a client that refuses unlisted names fails that call before clio sees it");
        coreRules.Should().Contain("Do not call a non-resident tool by its own name",
            because: "the rule every guide relies on must say it");
    }

    private static string Collapse(string text) => Regex.Replace(text, @"\s+", " ").Trim();
}
