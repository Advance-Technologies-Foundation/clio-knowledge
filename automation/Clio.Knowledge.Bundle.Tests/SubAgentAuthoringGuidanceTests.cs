using System.Text.Json;
using System.Text.RegularExpressions;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Pins the <c>sub-agent-authoring</c> guide: <c>create-sub-agent</c> and <c>modify-sub-agent</c> for a Workflows
/// Creatio.ai Sub-agent. Each clause is a refusal an agent has to recognise or a rule whose violation saves green and
/// fails later: a parameter list sent as a patch removes the parameters left out, a duplicate caption breaks the Call
/// Creatio.ai element's list for every user, a replacement silently changes every caller of a product Sub-agent, and a
/// repeated save of a product Sub-agent writes another rights row.
/// </summary>
[TestFixture]
public sealed class SubAgentAuthoringGuidanceTests
{
    private const string ItemId = "sub-agent-authoring";

    private const string ArticlePath = "guidance/mcp/guides/integration/sub-agent-authoring.md";

    private const string CallCreatioAiPath = "guidance/mcp/guides/processes/call-creatio-ai.md";

    /// <summary>The first clio with both tools: a released four-part version, or the placeholder while none is cut.</summary>
    private const string FloorPattern = @"(?:<[A-Z][A-Z0-9-]*TBD>|\d+(?:\.\d+){3})";

    [Test]
    [Description("The guide is registered and required, states its clio boundary first in the article and in the description, and routing, the process routing map and process-call-creatio-ai send the reader to it.")]
    public void Guide_ShouldBeRegistered_AndRoutedTo()
    {
        // Arrange
        string root = ProcessGuideSet.FindRepositoryRoot();
        using JsonDocument source = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root, "bundle-source.json")));
        JsonElement requirements = source.RootElement.GetProperty("requirements");

        // Act
        JsonElement resource = source.RootElement.GetProperty("resources").EnumerateArray()
            .Single(item => item.GetProperty("itemId").GetString() == ItemId);
        string[] requiredItems = [.. requirements.GetProperty("itemIds").EnumerateArray().Select(item => item.GetString()!)];
        string[] requiredUris = [.. requirements.GetProperty("resourceUris").EnumerateArray().Select(uri => uri.GetString()!)];
        string guide = Collapse(ProcessGuideSet.Read(root, ArticlePath));
        string routing = Collapse(ProcessGuideSet.ReadRoutingMap(root));
        string callCreatioAi = Collapse(ProcessGuideSet.Read(root, CallCreatioAiPath));
        string description = resource.GetProperty("description").GetString()!;

        // Assert
        resource.GetProperty("sourcePath").GetString().Should().Be(ArticlePath,
            because: "the manifest must publish this article under the item id the routing rows name");
        requiredItems.Should().Contain(ItemId,
            because: "a library without the article must not satisfy a consumer that routes to it");
        requiredUris.Should().Contain($"docs://knowledge/com.creatio.clio/{ItemId}",
            because: "the item id and its uri are required together, as for every guidance article");
        Regex.IsMatch(description, $@"^Needs clio {FloorPattern} or later\.").Should().BeTrue(
            because: "the catalog line must show the clio boundary before the article is opened");
        Regex.IsMatch(guide, $@"Boundary: the three tools need clio {FloorPattern} or later\. If `get-tool-contract` has none of them, or `clio-run` answers `unknown tool` for one, stop and tell the user to update clio\.")
            .Should().BeTrue(because: "an agent on an older clio must stop before it calls a tool that is not there");
        guide.IndexOf("Boundary:", StringComparison.Ordinal).Should().BeLessThan(guide.IndexOf("== Calling the tools ==", StringComparison.Ordinal),
            because: "a boundary that gates the whole article comes right after its Scope");
        routing.Should().Contain("-> name=sub-agent-authoring; calling it from a process -> name=process-call-creatio-ai",
            because: "a request to create or change a Sub-agent must reach this article from the routing map");
        routing.Should().Contain("no Sub-agent fits, or the Sub-agent itself must change (prompt, parameters, status) -> name=sub-agent-authoring",
            because: "a process build that finds no fitting Sub-agent must learn that clio can create one");
        callCreatioAi.Should().Contain("`sub-agent-authoring`",
            because: "the element article must hand the creation of a Sub-agent to its owner, not to the user alone");
    }

    [Test]
    [Description("The guide states the create rules: the required fields, the writable package, the prefixed unused code, caption uniqueness across active cultures, the active culture and the page's parameter types.")]
    public void Guide_ShouldStateTheCreateRules()
    {
        // Arrange
        string guide = ReadCollapsed(ArticlePath);

        // Act
        string[] clauses =
        [
            "`environment-name`, `package-name`, `code`, `caption`, `prompt`, `description`.",
            "an existing WRITABLE package",
            "A Creatio-maintained package is refused. Never pick one for the user: ask when the task names none.",
            "starts with the environment's schema-name prefix, case-sensitive",
            "No schema may use it, in any package and of any type",
            "never invent a second code to get round that refusal for the same job.",
            "REFUSED: a caption equal, trimmed and ignoring case, to that of another Active or In development Workflows Sub-agent in ANY active culture",
            "the Call Creatio.ai element's Sub-agent list fails for EVERY user.",
            "an ACTIVE culture of the environment; default `en-US`.",
            "`Date`, `Time`, `DateTime`, `Guid`, `Boolean`, `LongText` (text up to 500 characters), `MaxSizeText` (unlimited text), `Integer`, `Float2`, `Money`, `CompositeObjectList` (a collection: INPUTS ONLY, never an output).",
            "A bare `Text` is REFUSED as ambiguous",
            "must be distinct among ALL inputs and outputs, ignoring case."
        ];
        string[] missing = [.. clauses.Where(clause => !guide.Contains(clause, StringComparison.Ordinal))];

        // Assert
        missing.Should().BeEmpty(
            because: "each is a refusal the agent must recognise or a rule the platform does not enforce. Missing: "
                + string.Join(" | ", missing));
    }

    [Test]
    [Description("The guide states full-replace semantics, the user's yes before a change that affects callers, the product replacement with its dependency, undo by UId and package and its state after a product update, the access-rights binding for another environment, the caller re-check and the notices that keep success.")]
    public void Guide_ShouldStateTheModifyRules()
    {
        // Arrange
        string guide = ReadCollapsed(ArticlePath);

        // Act
        string[] clauses =
        [
            "`inputs` and `outputs` are COMPLETE lists, not patches: a stored parameter you leave out is REMOVED, `[]` removes all, an omitted list keeps them.",
            "Without `type` it keeps its stored type, `Text` included",
            "MUST: before removing or retyping a parameter, changing the status, or changing a Sub-agent you did not create in this task, read it with `get-sub-agent` (`code`), show the user its `callers`, and get a yes.",
            "Every process that calls the product Sub-agent then runs the replacement, product processes included.",
            "The save makes `package-name` depend on the package of the schema the replacement extends: the product package, or, when a replacement already exists in another package, THAT package.",
            "Tell the user the values shown are the replacement's.",
            "MUST: get the user's yes for the replacement and the package before the call; name both.",
            "then remove the dependency with `remove-package-dependency`.",
            "For each caller: `describe-business-process`",
            "A notice that the callers are UNKNOWN (the scan failed, or a read by code outlasted 60 seconds) is not \"none\"",
            "Every notice comes with `success: true`. Relay each one; never repeat the call because of one",
            "only users with the `CanDevelopAISkills` operation can select it in the Call Creatio.ai element",
            "A process that already calls it still runs it, unless the process runs with the permissions of a user without the operation",
            "An empty `callers` is \"no process element calls it\", never \"nothing calls it\"",
            "delete the replacement by its UId and package, never by code alone",
            "A notice names every stored parameter the list removed",
            "the replacement keeps its own full copy",
            "until its access rights are bound to that package by hand",
            "the outcome is reported as UNKNOWN, not refused",
            "in ALL packages (yours, other writable ones and Creatio-maintained ones) and every version, not only the active one",
            "`prompt` and `description` replace the whole stored text.",
            "read it with `get-sub-agent` and send the whole text with your change; never send only the new sentence."
        ];
        string[] missing = [.. clauses.Where(clause => !guide.Contains(clause, StringComparison.Ordinal))];

        // Assert
        missing.Should().BeEmpty(
            because: "a patch-style list removes parameters, a silent replacement changes every caller, and a repeated save writes another rights row. Missing: "
                + string.Join(" | ", missing));
    }

    [Test]
    [Description("The guide reads a Sub-agent with get-sub-agent: read-only, never through ESQ or OData on CopilotIntent, the list and its filters, one Sub-agent with the values in effect, the refusals; and it reads before a prompt or parameter change and skips the pre-checks create makes itself.")]
    public void Guide_ShouldReadASubAgentWithGetSubAgent()
    {
        // Arrange
        string guide = ReadCollapsed(ArticlePath);

        // Act
        string[] clauses =
        [
            "Read-only: it reads through DataService and writes nothing",
            "Never read a Sub-agent through `execute-esq` or `odata-read` on `CopilotIntent` instead: a filter on `Code` there is silently ignored.",
            "Narrow it with `search` (text in the code or in a caption in any culture, case ignored), `package-name`",
            "narrow it, never conclude that a Sub-agent left out does not exist.",
            "with the values IN EFFECT: for a replaced product Sub-agent, the replacement's caption",
            "`writable: false`: a Creatio-maintained package, so `modify-sub-agent` needs a writable `package-name`",
            "Refused, nothing read: list filters sent together with `code`",
            "MUST: read the Sub-agent with `get-sub-agent` (`code`) first, and send every stored parameter you keep plus the new one.",
            "do NOT call `get-schema-name-prefix` or `get-target-package` first."
        ];
        string[] missing = [.. clauses.Where(clause => !guide.Contains(clause, StringComparison.Ordinal))];

        // Assert
        missing.Should().BeEmpty(
            because: "measured agent runs without a read tool spent a fifth of their calls guessing CopilotIntent columns, and a prompt or list sent without reading replaces the stored one. Missing: "
                + string.Join(" | ", missing));
    }

    private static string ReadCollapsed(string relativePath) =>
        Collapse(ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), relativePath));

    private static string Collapse(string text) => Regex.Replace(text, @"\s+", " ");
}
