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

    private const string Name = @"`[a-z][a-z0-9]*(?:-[a-z0-9]+)+`";

    /// <summary>Joins command names into one list: "`a`, `b`", "`a` / `b`", "`a` and the `b`", "`a`, or `b`".</summary>
    private const string Joiner = @"\s*(?:,\s*(?:and|or)\b|,|/|\band\b|\bor\b)\s*(?:the\s+)?";

    /// <summary>One command name or a list of them.</summary>
    private const string NameList = "(?<list>" + Name + "(?:" + Joiner + Name + ")*)";

    /// <summary>"tool" after the names, in any form a guide uses: tool, tools, tool's, tools', any case.</summary>
    private const string ToolWord = @"(?i:tool(?:s'|'s|s)?)(?![a-z])";

    /// <summary>
    /// "tool" before the names: tool or tools, any case. A possessive is left out: "the tool's `next-step`" names a
    /// field of the tool's answer, not a command.
    /// </summary>
    private const string LeadingToolWord = @"(?i:tools?)(?![a-z'])";

    /// <summary>The same sentence says to call it through clio-run, so the naming is not a call.</summary>
    private const string SendsThroughClioRun = @"(?![^.]{0,80}clio-run)";

    /// <summary>
    /// Commands named as tools to call, with "tool" after the names ("the `X` tool", "`X` MCP tool",
    /// "the `X` / `Y` tools", "`X`, `Y` and `Z` tools") or before them ("these MCP tools: `X`, `Y`",
    /// "tools such as `X`"). A statement that there is no such tool ("has no generic `call-service` MCP tool") is
    /// not a call, and neither is a naming that says in the same sentence to call it through clio-run.
    /// </summary>
    internal static readonly Regex NamedAsTool = new(
        @"(?<!\bno (?:generic )?)" + NameList + @"\s+(?:MCP\s+)?" + ToolWord + SendsThroughClioRun
        + "|" + @"\b(?:MCP\s+)?" + LeadingToolWord + @"(?:\s+(?:such as|like|named|called))?\s*:?\s+" + NameList
        + SendsThroughClioRun,
        RegexOptions.Compiled);

    private static readonly Regex CommandName = new(@"`(?<name>[a-z][a-z0-9]*(?:-[a-z0-9]+)+)`", RegexOptions.Compiled);

    /// <summary>The non-resident commands one guide text names as tools to call.</summary>
    internal static IEnumerable<string> NonResidentNamedAsTools(string text) =>
        NamedAsTool.Matches(Collapse(text))
            .SelectMany(match => CommandName.Matches(match.Groups["list"].Value)
                .Select(name => name.Groups["name"].Value)
                .Where(name => !Resident.Contains(name))
                .Select(name => $"{name} in \"{match.Value}\""));

    [Test]
    [Description("No guide calls a non-resident clio command \"the `X` tool\": the agent would call it by its own name and fail.")]
    public void Guides_ShouldNotNameANonResidentCommandAsATool()
    {
        string guides = Path.Combine(ProcessGuideSet.FindRepositoryRoot(), "guidance", "mcp", "guides");
        List<string> offenders = [];
        foreach (string path in Directory.EnumerateFiles(guides, "*.md", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
        {
            string file = Path.GetRelativePath(guides, path).Replace('\\', '/');
            offenders.AddRange(NonResidentNamedAsTools(File.ReadAllText(path)).Select(offender => $"{file}: {offender}"));
        }

        offenders.Should().BeEquivalentTo(Array.Empty<string>(),
            because: "a non-resident command is called through clio-run; naming it a tool sends the agent to a name its client does not list");
    }

    [TestCase("Call the `execute-esq` tool.", "execute-esq")]
    [TestCase("Use the `execute-esq` MCP tool.", "execute-esq")]
    [TestCase("The `get-page-modal-size` and `set-page-modal-size` tools read and write it.", "get-page-modal-size,set-page-modal-size")]
    [TestCase("The same `create-page-business-rules` / `create-entity-business-rules` tools produce rules.", "create-page-business-rules,create-entity-business-rules")]
    [TestCase("Prefer the `a-b`, `c-d`, and `e-f` tools here.", "a-b,c-d,e-f")]
    [TestCase("Read the `execute-esq` tool's answer.", "execute-esq")]
    [TestCase("Sys-settings expose these MCP tools: `list-sys-settings`, `get-sys-setting`.", "list-sys-settings,get-sys-setting")]
    [TestCase("- Tool: `create-entity-business-rules`", "create-entity-business-rules")]
    [TestCase("The TOOLS such as `execute-esq` run queries.", "execute-esq")]
    [Description("Every form a guide uses to name commands as tools is caught: singular, plural, a list joined by commas, a slash, \"and\" or \"or\", a possessive, \"tool\" before the names, any case.")]
    public void NamedAsTool_ShouldCatchEveryCommandNamedAsATool(string text, string expected)
    {
        NonResidentNamedAsTools(text).Select(offender => offender.Split(' ')[0])
            .Should().Equal(expected.Split(','), because: $"\"{text}\" names each of them as a tool to call");
    }

    [TestCase("The server has no generic `call-service` MCP tool.")]
    [TestCase("Call the `execute-esq` tool through `clio-run` with `command: \"execute-esq\"`.")]
    [TestCase("The `get-page-modal-size` and `set-page-modal-size` tools, both called through `clio-run`, read and write it.")]
    [TestCase("Call the `get-page` tool.")]
    [TestCase("Read the tool's `next-step` field.")]
    [TestCase("The `execute-esq` command goes through `clio-run`.")]
    [Description("A sentence that says there is no such tool, sends the call through clio-run, names a resident tool, names a field of a tool's answer, or calls the name a command is not an offender.")]
    public void NamedAsTool_ShouldNotFlag_WhenTheNameIsNotACallByItsOwnName(string text)
    {
        NonResidentNamedAsTools(text).Should().BeEmpty(because: $"\"{text}\" does not send the agent to call a non-resident name");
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

    internal static string Collapse(string text) => Regex.Replace(text, @"\s+", " ").Trim();
}
