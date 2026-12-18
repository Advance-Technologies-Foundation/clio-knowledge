using System.Text.Json;
using System.Text.RegularExpressions;
using FluentAssertions;
using FluentAssertions.Execution;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Pins the <c>process-call-creatio-ai</c> guide: the <c>creatioAi</c> block of the Call Creatio.ai element, the call
/// of one Sub-agent. It is registered as <c>process-send-chat-message</c> is - banner-less, ungated, no legacy route,
/// loaded on demand - and reached from the element catalog, its details, process-modeling, routing, the result-branch
/// article and the Process file article.
/// </summary>
/// <remarks>
/// TRIM ALARMS: every clause below is a rule CrtProcessBuilder enforces, a refusal or notice an agent has to recognise,
/// or a run-time fact an agent cannot see from a green build (an empty single file fails the process; a deleted
/// Sub-agent fails the process instead of taking a branch; a retarget refuses while something reads what it removes).
/// A reword that keeps the rule updates the clause here; a trim that drops it is the failure these tests exist for.
/// </remarks>
[TestFixture]
public sealed class CallCreatioAiGuidanceTests
{
    /// <summary>
    /// The first CrtProcessBuilder that builds and describes the element: a released four-part version, or the
    /// placeholder token while the package cut is not fixed. The same floor is stated in the article, the two catalog
    /// articles and the manifest description.
    /// </summary>
    private const string FloorPattern = @"(?:<[A-Z][A-Z0-9-]*TBD>|\d+(?:\.\d+){3})";

    private const string ClioGate =
        "An older clio refuses the `creatioAi` block (\"is not a key of\"): tell the user to update clio;";

    private const string ItemId = "process-call-creatio-ai";

    private const string ArticlePath = "guidance/mcp/guides/processes/call-creatio-ai.md";

    private const string DetailsArticlePath = "guidance/mcp/guides/processes/call-creatio-ai-details.md";

    private const string CatalogPath = "guidance/mcp/guides/processes/element-catalog.md";

    private const string CatalogDetailsPath = "guidance/mcp/guides/processes/element-catalog-details.md";

    private const string ModelingPath = "guidance/mcp/guides/processes/process-modeling.md";

    private const string ResultBranchesPath = "guidance/mcp/guides/processes/activity-result-branches.md";

    private const string FilesPath = "guidance/mcp/guides/processes/files.md";

    /// <summary>
    /// This guide's design target, in the response characters of <see cref="ProcessGuideResponseSizeTests"/>. The guide
    /// is 21,567 response characters (18,997 of 19,000 reply bytes) after the 1.6.6.269 review, with a literal execute-esq read, so a new clause pays for itself with a
    /// trim, and a larger addition is reviewed, or split, rather than absorbed. The 19,000-byte inline rule is asserted
    /// separately.
    /// </summary>
    private const int DesignTargetResponseCharacters = 22_000;

    [Test]
    [Description("The guide owns the block and states the create-contract gate and the floor; it is registered banner-less, ungated and without a legacy route, required by the library, and the element catalog, its details, process-modeling, routing, the result-branch article and the Process file article send the reader to it, with one floor everywhere.")]
    public void Guide_ShouldOwnTheBlock_AndTheEntryArticlesShouldRouteToIt()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();
        using JsonDocument source = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(repositoryRoot, "bundle-source.json")));
        JsonElement requirements = source.RootElement.GetProperty("requirements");

        // Act
        JsonElement resource = source.RootElement.GetProperty("resources")
            .EnumerateArray()
            .Single(item => item.GetProperty("itemId").GetString() == ItemId);
        string[] requiredItems = [.. requirements.GetProperty("itemIds").EnumerateArray().Select(item => item.GetString()!)];
        string[] requiredUris = [.. requirements.GetProperty("resourceUris").EnumerateArray().Select(uri => uri.GetString()!)];
        string raw = ProcessGuideSet.Read(repositoryRoot, ArticlePath);
        string guide = Collapse(raw);
        string catalog = ReadCollapsed(CatalogPath);
        string details = ReadCollapsed(CatalogDetailsPath);
        string modeling = ReadCollapsed(ModelingPath);
        string resultBranches = ReadCollapsed(ResultBranchesPath);
        string files = ReadCollapsed(FilesPath);
        string routing = ReadCollapsedRoutingMap();
        string description = resource.GetProperty("description").GetString()!;
        Match guideFloor = Regex.Match(guide, $@"Needs CrtProcessBuilder (?<floor>{FloorPattern}) or later on the environment\.");
        Match catalogFloor = Regex.Match(catalog, $@"- `callCreatioAi` \(Call Creatio\.ai\), from CrtProcessBuilder \*\*(?<floor>{FloorPattern})\*\*; the default create contract lists `creatioAi \(callCreatioAi\)`, and a clio without it refuses the block;");
        Match catalogRefusalFloor = Regex.Match(catalog, $@"`ExecuteIntentUserTask`: from CrtProcessBuilder \*\*(?<floor>{FloorPattern})\*\* REFUSED on create: build `callCreatioAi`\.");
        Match detailsFloor = Regex.Match(details, $@"BUILDABLE from CrtProcessBuilder \*\*(?<floor>{FloorPattern})\*\* via `type:""callCreatioAi""` with a `creatioAi` block, which the default create contract lists; `process-call-creatio-ai` owns it");
        Match descriptionFloor = Regex.Match(description, $@"\(CrtProcessBuilder (?<floor>{FloorPattern}) or newer; the default create-business-process contract lists it\)");

        // Assert
        using (new AssertionScope())
        {
            resource.GetProperty("sourcePath").GetString().Should().Be(ArticlePath,
                because: "the manifest must point at the article this fixture pins");
            resource.GetProperty("bundlePath").GetString().Should().Be($"resources/{ItemId}.md",
                because: "the flat resources folder names each article by its itemId");
            resource.GetProperty("topicId").GetString().Should().Be($"creatio.{ItemId}",
                because: "the topic is the stable cross-library identity of the guide");
            resource.GetProperty("role").GetString().Should().Be("guidance",
                because: "get-guidance serves only guidance resources");
            resource.TryGetProperty("requiredFeatures", out _).Should().BeFalse(
                because: "the clio side is gated by the create contract, not by a feature; a gated guide would be hidden while the tool accepts the block");
            resource.TryGetProperty("legacyUris", out _).Should().BeFalse(
                because: "the guide was born after the v0 migration and has no v0 route to preserve");
            requiredItems.Should().Contain(ItemId,
                because: "the library requires every item it publishes for the process tools");
            requiredUris.Should().Contain($"docs://knowledge/com.creatio.clio/{ItemId}",
                because: "the requirement lists the canonical route next to the item id");
            raw.Should().NotContain(ProcessGuideSet.SetBanner,
                because: "the guide is loaded on demand; a banner obliges process-modeling to index it, and that article has no room for it under the inline rule");

            guide.Should().Contain("This guide owns the `creatioAi` block of the Call Creatio.ai element (`ExecuteIntentUserTask`, package CrtCopilot), which the Process Designer palette names \"Sub-agent\".",
                because: "the article is the one owner of the block, and the palette name is what a user says");
            guide.Should().Contain("`creatioAi {agent?, agentUId?, files?, resync?}`, on `create-business-process`, `addElement` and `setElement` (`elementUpdate.creatioAi`)",
                because: "the contract anchor names every member and every route that takes the block");
            guide.Should().Contain(ClioGate,
                because: "an older clio refuses the block in its pre-send key check, so the package floor alone does not make the block usable");
            guideFloor.Success.Should().BeTrue(because: "the package floor gates every instruction in the article");
            catalogFloor.Success.Should().BeTrue(
                because: "the catalog owns what builds today and from which package, with the guide's contract gate");
            catalogRefusalFloor.Success.Should().BeTrue(
                because: "the data-id paragraph maps a task name to a build type, and the generic route refuses this one");
            detailsFloor.Success.Should().BeTrue(
                because: "the element entry carries the floor and names the owner of its block");
            descriptionFloor.Success.Should().BeTrue(
                because: "a client picking guides by description would otherwise build the block on a clio that refuses it");
            new[] { catalogFloor, catalogRefusalFloor, detailsFloor, descriptionFloor }
                .Select(match => match.Groups["floor"].Value)
                .Should().AllBe(guideFloor.Groups["floor"].Value,
                    because: "the floor moves in the article, both catalog articles and the manifest description together");

            catalog.Should().Contain("it is REFUSED. THREE MORE, ten in all: `WebServiceUserTask`",
                because: "the dedicated-type sentence counts SEVEN, and the three tasks refused on the generic route after it must not read as a miscount");
            catalog.Should().NotContain("THREE MORE are refused too",
                because: "of the ten, Approval, Open edit page and Send email are not refused on the generic route");
            catalog.Should().Contain("`process-call-creatio-ai` owns its `creatioAi` block.",
                because: "the catalog names the owner of every block it lists");
            modeling.Should().Contain("* a `creatioAi` block - another Sub-agent retargets the element, `resync` re-reads its Sub-agent, a sent `files` list REPLACES (`process-call-creatio-ai`);",
                because: "process-modeling lists the blocks whose setElement rule an edit gets wrong, and the retarget and the replacing file list are that rule here");
            resultBranches.Should().Contain("and Call Creatio.ai (its outcome codes, `process-call-creatio-ai`)",
                because: "the result-branch article lists the buildable elements that enumerate results, and this one always does");
            files.Should().Contain("Creatio.ai file inputs: `process-call-creatio-ai`.",
                because: "the Process file article hands its output to the element that consumes it");
            routing.Should().Contain("(`callCreatioAi`; the default create contract lists it):",
                because: "routing carries the guide's contract gate, as it does for the other blocks a released clio may not know");
            routing.Should().Contain("-> name=process-call-creatio-ai",
                because: "an article nothing routes to is never read");
        }
    }

    [Test]
    [Description("The guide states when not to use the element, which Sub-agent is selectable, the refusals with their remedy, how to find a Sub-agent and its parameters, and the stop when none fits.")]
    public void Guide_ShouldStateTheSubAgentChoice()
    {
        // Arrange
        string guide = ReadCollapsed(ArticlePath);

        // Act
        string[] clauses =
        [
            "a Skill whose Where to use is Prompt agents, a Prompt agent, a Workflow agent or a System intent: refused, a process cannot call one;",
            "creating or changing a Sub-agent, its prompt or parameters: `sub-agent-authoring`; its LLM model: Creatio.ai;",
            "a Sub-agent's own actions: from a process it gets none (measured); build the action with process elements;",
            "a case step: none calls it; use a sub-process step whose process contains it.",
            "ONE of them is REQUIRED on `create-business-process` and `addElement`",
            "`agent` resolves by code, then by caption, then as a UId; the first match decides.",
            "`resync`: `setElement` only, refused on create.",
            "Without CrtCopilot the type is refused, naming the package.",
            "On create the Sub-agent is selected before `mappings[]`, `flows[].results` and the other blocks, so they can name the parameters it generates; on modify put the `addElement` or `setElement` first.",
            "SELECTABLE, as in the designer's list: type Skill, Where to use = Workflows, and Active - or In development when the CALLING user has the `CanDevelopAISkills` right",
            "a run under the user's permissions without that right ends `InactiveIntent` until it is activated",
            "Activating a Sub-agent or granting the operation is for the user or an administrator: tell them; never do it yourself.",
            "REFUSED, nothing saved, one message naming every failing condition and its remedy",
            "a caption shared by several (the refusal lists their codes: send one) - unless `agentUId` names one, the element already calls one, or only one of them can be called: that one is selected (1.6.6.270+; a notice names it from 1.6.6.272). Several callable: only those are listed; none: every code.",
            "Where the environment lacks that system operation nobody holds it. The refusal says which of the two applies (1.6.6.270+).",
            "(code and caption; from 1.6.6.270 up to 100, the closest names first).",
            "a Sub-agent parameter named like one of the element's fixed parameters or a files slot (`Files<N>`), not a valid identifier, or one name used twice, case ignored: rename it in the Sub-agent.",
            "A build naming an unknown Sub-agent saves nothing and lists the Sub-agents a process may call FOR YOU",
            "when several do, ASK the user; never guess.",
            "NONE FITS: STOP; no placeholder element. Propose one (`sub-agent-authoring`), create it on the user's yes; then build."
        ];
        string[] missing = [.. clauses.Where(clause => !guide.Contains(clause, StringComparison.Ordinal))];

        // Assert
        missing.Should().BeEmpty(
            because: "a Sub-agent picked by guess, or a placeholder element, builds green and is wrong only at run time. Missing: "
                + string.Join(" | ", missing));
    }

    [Test]
    [Description("The guide states the input mapping rules and refusals, the outputs, the status codes with their aliases and the uncovered-outcome stop, and the files rules with the empty single-file hazard.")]
    public void Guide_ShouldStateInputsOutputsAndFiles()
    {
        // Arrange
        string guide = ReadCollapsed(ArticlePath);

        // Act
        string[] clauses =
        [
            "3. A SHIPPED Sub-agent (its package is not Custom or the app's; recipes in `process-call-creatio-ai-details`): BEFORE binding, find the shipped process that calls it, describe it (never edit) and bind each input alike; tell the user which stay unbound and why.",
            "An unbound input is allowed, with a notice",
            "A COLLECTION input (type CompositeObjectList, \"Serializable list of composite values\" in the Sub-agent) takes a FULL collection only",
            "an entity collection (`ResultEntityCollection`: map `ResultCompositeObjectList` instead)",
            "A single-value input takes no collection: change the input's type in the Sub-agent.",
            "When this process runs as a sub-process and that parameter is its In parameter, the CALLING process must bind the collection's item properties too, each with a dotted mapping (`process-sub-process`); unbound, the Sub-agent gets empty records (measured).",
            "On modify the entry goes in a `mapping` member: { \"op\": \"addMapping\", \"mapping\": { \"elementName\": \"SummarizeContacts\", \"elementParameter\": \"Contacts\", \"sourceElement\": \"ReadContacts\", \"sourceElementParameter\": \"ResultCompositeObjectList\" } }",
            "A successful call can return an EMPTY output (measured: no input records). When a later step writes an output into a record field, OFFER the user a guard (never add it unasked): copy the output into a process parameter (here `Answer`) with a Formula element, then an exclusive gateway with a conditional flow `!string.IsNullOrEmpty([#Answer#])` to the write and a `default` flow past it (measured). A formula on a flow leaving this element is refused (it takes `results`): put the Formula element first.",
            "clio 8.1.0.175 or later builds it. An older clio refuses the `creatioAi` block (\"is not a key of\"): tell the user to update clio; never build `ExecuteIntentUserTask` as a generic `userTask` (refused).",
            "any mapping onto an output (fixed or the Sub-agent's: the Sub-agent fills it; read it downstream), and a raw mapping onto `IntentSchemaUId` (send `creatioAi.agent`).",
            "`CopilotRootSessionId` is bound for you to the process parameter `CopilotWorkflowRootSessionId`",
            "The Sub-agent's outputs are written only on a successful call, only those its answer names; none when the Sub-agent sets its own response JSON schema (read `ResponseText`).",
            "it is sent with its type's default (0, false, an empty id or date), which the Sub-agent reads as a real value.",
            "With NO status branch (a plain flow out) a call that ends with an outcome code takes that flow: a failed call does not stop the process, its outputs stay empty. When a later step writes the outputs, branch on `ExecutedSuccessfully` and add a `default` flow.",
            "`ExecutedSuccessfully`, `FailedToExecute`, `CantGenerateGoodResponse`, `InsufficientPermissions`, `ResponseParsingFailed`, `IntentNotFound`, `WrongIntentMode`, `InactiveIntent`",
            "(Success, Execution Error, No Response, No Permissions, Parsing Error, Not Found, Unsupported, Inactive)",
            "Status branches with no default flow leave some outcomes uncovered: the process STOPS at the element on one of those.",
            "The answer warns only when the request also builds, adds, `setElement`s or maps onto the element: after a branch-only modify, check the coverage yourself.",
            "`Files<N>` included: never branch on it being empty",
            "An entry is written as an `email.attachments` entry and takes the same sources and per-entry refusals",
            "On a multi-instance element `files` is refused whole, `[]` included (1.6.6.269+). An unscoped Process file source is REFUSED as for an email, naming this element.",
            "On `setElement` a kept slot keeps its number and a new entry takes the lowest free one",
            "`value` is refused; so is a Process file element's `Files` input; more than 1000 entries are refused.",
            "On `create-business-process` the source element, and every element a formula entry reads, must be declared EARLIER in `elements[]` (forward reference); modify does not judge order.",
            "A single File builds with a notice, and it is a hazard: when that file is EMPTY at run time the PROCESS fails on this element (a platform defect, measured).",
            "No status branch catches it: keep a file in the source, pass a collection, or guard it: a conditional flow `[#File#] != null` into the element, a `default` flow past it (measured).",
            "Write the slots only through `creatioAi.files`: a mapping (`mappings[]`, `addMapping`) or a Formula element's result onto `Files<N>` or its item (any case) is refused.",
            "A notice names the removed slots (not their sources): describe right before sending and send the whole list.",
            "`setElement` with `files` REPLACES the slots:",
            "Removing a slot something reads or a Formula element writes into is refused, naming them; the check reads the process as the request found it: remove those readers in a SEPARATE, earlier call. A retarget or a re-sync never touches the slots."
        ];
        string[] missing = [.. clauses.Where(clause => !guide.Contains(clause, StringComparison.Ordinal))];

        // Assert
        missing.Should().BeEmpty(
            because: "none of these is visible from a green build. Missing: " + string.Join(" | ", missing));
    }

    [Test]
    [Description("The guide states the retarget with its reader guard and caption rename, the same-Sub-agent and resync rules, the incidental re-sync, the notices including the package closure, the run-time facts, and the read-back with what to drop before resubmitting.")]
    public void Guide_ShouldStateModifyRunTimeAndReadBack()
    {
        // Arrange
        string guide = ReadCollapsed(ArticlePath);

        // Act
        string[] clauses =
        [
            "A block naming nothing (no `agent`, `agentUId`, `files`, `resync: true`) is refused; `resync: false` opts out of nothing.",
            "a parameter of the same name is KEPT with its id, binding and readers",
            "one the new Sub-agent lacks is REMOVED with its binding: a notice names the removed and retyped parameters and the values lost with them (1.6.6.270+), and the inputs it adds (1.6.6.272+);",
            "REFUSED, nothing written, while anything reads a parameter the switch removes or retypes, naming each reader (from 1.6.6.270 only the parameters something reads, each with why it goes). Remove or re-point those uses in a SEPARATE, earlier call",
            "the caption is renamed to `<new Sub-agent caption> <N>`, unless the same `setElement` carries a `caption`, which wins (`process-modeling`).",
            "The SAME Sub-agent (a described block sent back): not judged for eligibility again",
            "Refused when the element calls no Sub-agent or it is not found or unreadable",
            "a drifted one is re-synced as by `resync: true`, under its reader guard, which can refuse; to avoid that, send `files` alone: its re-sync then runs only if nothing reads what it removes or retypes, else is skipped with a notice.",
            "Its Sub-agent deleted or unreadable: `files` is applied and the skipped re-sync reported.",
            "ANY other `setElement` on the element (`useBackgroundMode`, a `files`-only block) re-syncs it too",
            "it is skipped with a notice, never refused.",
            "so one ineligible since is kept, with a warning (1.6.6.269+);",
            "`drift.restamped` (1.6.6.269+): declared parameters another process stamped: as inputs not sent at run time; a `setElement` whose re-sync runs re-stamps them.",
            "their inputs are still sent at run time. The user removes stale ones in the Process Designer (not `removeParameter`: it removes a PROCESS parameter).",
            "Tell the user each notice the answer carries. One names a missing dependency (CrtCopilot or the Sub-agent's package): a designer save adds it, this tool does not; add it, or an install elsewhere may lack the Sub-agent. Checked only when the Sub-agent is selected or switched; there, none means none was found: do not predict one.",
            "`describe-business-process` (`process-name` with `element=<name>`, or `mode=full`)",
            "The call needs a working Creatio.ai service and the `EnableStandaloneApi` feature. It runs in the system security context (every operation check passes) unless the top-level process uses the user's permissions: then the user needs the `CanRunCreatioAIApi` operation and the execute right on the Sub-agent. A failed gate (the feature off too, in any context) ends `InsufficientPermissions`.",
            "Every input created in this process, `Files<N>` slots included, is sent by NAME, bound or not.",
            "A failed call is an OUTCOME, not an error:",
            "An entry with no source member (an empty slot, or a designer formula on the collection) is refused. To keep such slots, omit `files`; a list without that entry removes the slot - tell the user first.",
            "A Sub-agent DELETED after the build (or an element with none) fails the element and the PROCESS: no `IntentNotFound` branch is taken (measured).",
            "`foreign`: untagged parameters the Sub-agent does not declare (every untagged one when it is not found or cannot be read), never a files slot. `drift.extra`: tagged ones, for any Sub-agent, that it does not declare. A parameter whose name it declares is neither, whatever its tag: a re-sync adopts it.",
            "changing its results refreshes an empty or default label and keeps a written one.",
            "Codes differing only in case, unless `agentUId` names one;",
            "A slot spelled in another case (`files1`), never read at run time, is replaced.",
            "process takes the matching branch (measured: `FailedToExecute` on a refused call, `InactiveIntent` for a Sub-agent deactivated since the build).",
            "To resubmit, send `agent` and `agentUId` and, per `files` entry, only its source members; drop every describe-only member."
        ];
        string[] missing = [.. clauses.Where(clause => !guide.Contains(clause, StringComparison.Ordinal))];

        // Assert
        missing.Should().BeEmpty(
            because: "a replayed describe, a retarget in the same batch as its fix, or a missing dependency is how an edit breaks a working element. Missing: "
                + string.Join(" | ", missing));
    }

    [Test]
    [Description("The details article carries the two Sub-agent recipes with their filter traps, the recipe that finds the shipped process calling a Sub-agent, the rare run-time cases and the evidence, and the guide sends the reader there.")]
    public void Details_ShouldCarryTheRecipesAndTheRareCases()
    {
        // Arrange
        string details = ReadCollapsed(DetailsArticlePath);
        string guide = ReadCollapsed(ArticlePath);

        // Act
        string[] clauses =
        [
            "filter YOURSELF on Mode value `5f2dc095-4543-4972-b6bc-6599bf6bc3fd` (Workflows) and Status; captions are localized:",
            "a filter on `Code` or `Mode` is silently IGNORED and returns all rows; only Skills are listed (with the ShowSystemIntent feature on, all types: add a `Type` column and keep Skills);",
            "clio-run { command: \"execute-esq\", args: { environment-name: \"<env>\", query: { rootSchemaName: \"CopilotIntent\",",
            "(the filter is a `filterType: 6` group with `items`; a filter on `Intent` returns no rows):",
            "filters: { filterType: 6, logicalOperation: 0, items: { byIntent: { filterType: 1, comparisonType: 3, leftExpression: { expressionType: 0, columnPath: \"[CopilotIntent:Id:Intent].Id\" }",
            "a late failure leaves it waiting, no status written; a cancel from the Creatio.ai chat that started the process cancels the PROCESS (from the source)",
            "A service that takes the call and never answers keeps the element running at 12 min (measured).",
            "- A status branch whose generated flow name has a twin stays unlabelled.",
            "- Unlike Send email, no notice flags duplicate `files` entries, sub-process files or an `expression` entry.",
            "the `execute-esq` recipes that list Sub-agents, their parameters and the shipped process that calls one,",
            "Read the Sub-agent's package (first recipe; of several rows, the one that is not Custom): not Custom and not the app's package means shipped.",
            "describe them one by one (never edit); STOP at the first whose `creatioAi.agent` is the Sub-agent: it is the model. None: bind what the request names and tell the user which inputs stay unbound.",
            "columnPath: \"ManagerName\" }, rightExpression: { expressionType: 2, parameter: { dataValueType: 1, value: \"CopilotIntentSchemaManager\" } } }",
            "columnPath: \"SysPackage.Name\" }, rightExpression: { expressionType: 2, parameter: { dataValueType: 1, value: \"<package>\" } } }, processes: { filterType: 1, comparisonType: 3, leftExpression: { expressionType: 0, columnPath: \"ManagerName\" }",
            "measured Dec 2026 on 10.3.1446.0 (.NET Framework) with CrtProcessBuilder 1.6.6.271 and a shipped case Sub-agent of six inputs",
            "measured Dec 2026 on 10.3.1446.0 (.NET Framework) with CrtProcessBuilder 1.6.6.269, a call with no input records",
            "its package held four processes, one of them the caller, which binds all six."
        ];
        string[] missing = [.. clauses.Where(clause => !details.Contains(clause, StringComparison.Ordinal))];

        // Assert
        missing.Should().BeEmpty(
            because: "a recipe without its filter trap returns every row, and a rare case left unsaid is rediscovered on a stand. Missing: "
                + string.Join(" | ", missing));
        guide.Should().Contain("the `execute-esq` recipes of `process-call-creatio-ai-details`",
            because: "an article nothing points to is never read");
        guide.Should().Contain("Evidence: `process-call-creatio-ai-details`.",
            because: "the evidence moved with the recipes");
        guide.Should().Contain("- Late or cancelled answers, a silent service: `process-call-creatio-ai-details`.",
            because: "the rare run-time cases live only in the details article, so the guide must point to them");
        details.Should().NotContain("gets none of its own actions",
            because: "that fact decides whether the element fits a request, so the guide states it and the details article does not repeat it");
    }

    [Test]
    [Description("The guide no longer carries retired advice, in any punctuation or case: dropping a source-less files entry, a files-only block offered without its re-sync rule, an empty dependency check read as proof, a removal no operation performs, a chat cancel that fails only the element, and a read right on the Sub-agent.")]
    public void Guide_ShouldNotCarryRetiredAdvice()
    {
        // Arrange
        string guide = Words(ReadCollapsed(ArticlePath));

        // Act
        string[] retired =
        [
            "drop it",
            "to change only `files`, send `files` alone",
            "none means nothing is missing",
            "Remove stale ones",
            "started the process fails it",
            "read and execute rights",
            "a multi-instance element is not refused",
            "any `setElement` re-stamps them"
        ];
        string[] present = [.. retired.Where(clause => guide.Contains(Words(clause), StringComparison.Ordinal))];

        // Assert
        present.Should().BeEmpty(
            because: "dropping a source-less entry from a sent files list removes its slot, the dependency check is silent when it cannot run, no operation removes an element parameter, a chat cancel cancels the process, and a Sub-agent carries an execute right only (no read right exists to grant). Found: "
                + string.Join(" | ", present));
    }

    /// <summary>
    /// Reduces a text to its lower-case words, each followed by one space and the whole led by one, so a retired
    /// phrase is found whole-word whatever punctuation, backticks or case a reword gives it.
    /// </summary>
    private static string Words(string text) =>
        " " + string.Concat(Regex.Matches(text.ToLowerInvariant(), @"[\p{L}\p{N}]+").Select(match => match.Value + " "));

    [Test]
    [Description("The guide and its manifest description carry no internal task key, URL, host, internal path or test-stand name.")]
    public void Guide_ShouldCarryNoInternalReference()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();
        string article = ProcessGuideSet.Read(repositoryRoot, ArticlePath);
        using JsonDocument source = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(repositoryRoot, "bundle-source.json")));
        string description = source.RootElement.GetProperty("resources")
            .EnumerateArray()
            .Single(item => item.GetProperty("itemId").GetString() == ItemId)
            .GetProperty("description").GetString()!;
        string guide = article + "\n" + description;

        // Act
        bool jiraKey = Regex.IsMatch(guide, @"\b[A-Z][A-Z0-9]+-\d+\b");
        bool url = Regex.IsMatch(guide,
            @"https?://|\blocalhost\b|\b\d{1,3}(?:\.\d{1,3}){3}(?::\d+|/)|\b(?:[a-z0-9-]+\.)+(?:com|net|org|io|dev|local|cloud|ru|ua)\b",
            RegexOptions.IgnoreCase);
        bool specPath = Regex.IsMatch(guide, @"spec/|\.cs\b|docs/knowledge|packages/|\b[A-Z]:\\", RegexOptions.IgnoreCase);
        bool standName = Regex.IsMatch(guide, @"UsrSpike|\bsae-|\bstudio-\d+|\beng-?\d{4,}|\b[XQ]\d+[a-z]?\b|\bPD\d+\b|\bRF\d+\b", RegexOptions.IgnoreCase);

        // Assert
        using (new AssertionScope())
        {
            jiraKey.Should().BeFalse(because: "published guidance references no internal task");
            url.Should().BeFalse(because: "the guide names no stand, host or issue link");
            specPath.Should().BeFalse(because: "the guide names no internal file path of the clio repository or the package");
            standName.Should().BeFalse(because: "the capture processes, the stand and the research case labels are not product names");
        }
    }

    [Test]
    [Description("The guide stays inside its design target and the 19,000-byte inline reply rule.")]
    public void Guide_ShouldStayInsideItsDesignTarget()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();

        // Act
        int responseCharacters = ProcessGuideResponseSizeTests.ResponseSize(repositoryRoot, ArticlePath);
        int replyBytes = GuidanceInlineReplyBudgetTests.ReplyBytes(ProcessGuideSet.Read(repositoryRoot, ArticlePath));
        TestContext.WriteLine($"{ItemId}: {responseCharacters:N0} response characters of {DesignTargetResponseCharacters:N0}, "
            + $"{replyBytes:N0} reply bytes of {GuidanceInlineReplyBudgetTests.InlineReplyBudgetBytes:N0}");

        // Assert
        responseCharacters.Should().BeLessThanOrEqualTo(DesignTargetResponseCharacters,
            because: "a larger addition should be reviewed, or split, rather than absorbed");
        replyBytes.Should().BeLessThanOrEqualTo(GuidanceInlineReplyBudgetTests.InlineReplyBudgetBytes,
            because: "a reply over the inline rule is spilled to a file and read back in pieces");
    }

    private static string ReadCollapsed(string relativePath) =>
        Collapse(ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), relativePath));

    private static string Collapse(string text) => Regex.Replace(text, @"\s+", " ");

    private static string ReadCollapsedRoutingMap() =>
        Regex.Replace(ProcessGuideSet.ReadRoutingMap(ProcessGuideSet.FindRepositoryRoot()), @"\s+", " ");
}
