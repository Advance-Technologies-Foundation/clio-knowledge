using System.Text.Json;
using System.Text.RegularExpressions;
using FluentAssertions;
using FluentAssertions.Execution;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Pins the <c>process-intermediate-events</c> guide: the five intermediate events the builder makes mid-flow
/// (<c>timerWait</c>, <c>signalWait</c>, <c>signalThrow</c>, <c>messageWait</c>, <c>messageThrow</c>), the confirmation
/// a throw signal needs, the insertion recipe and the message pairings that run. It is registered as
/// <c>process-timer-start</c> is - banner-less, ungated, no legacy route, loaded on demand - and reached from the
/// element catalog, its details, process-modeling and the process routing map. The process digest card names it among
/// its articles ("waits") and lists none of its build types.
/// </summary>
/// <remarks>
/// TRIM ALARMS: every clause below is a run-time fact an agent cannot see from a green build (a missing record fails
/// the run, a raw SQL write never releases a record wait, a renamed waiting element fails its parked runs, a throw
/// signal reaches the whole environment, a message is a jump and not a rendezvous). A reword that keeps the rule updates
/// the clause here; a trim that drops it is the failure these tests exist for.
/// </remarks>
[TestFixture]
public sealed class IntermediateEventsGuidanceTests
{
    /// <summary>
    /// The floor sentence, in the form <c>process-timer-start</c> uses. It names no version: the clio side of the gate is
    /// the create contract naming <c>timerWait</c>, and that clio refuses an older package up front.
    /// </summary>
    private const string FloorSentence =
        "Gate: use these five types only when the `create-business-process` contract (`get-tool-contract` with `tool-names: [\"create-business-process\"]`) names `timerWait` - that clio refuses an older package up front. The short reply names it in its SHAPE line, so read `detail: \"full\"` only when the short one does not. Otherwise this clio does not carry them: build no intermediate event, and tell the user that a clio update adds them.";

    /// <summary>
    /// The message start's own gate. It opens the section of the details article: the parent guide's gate names
    /// <c>timerWait</c>, which a clio without the message start names too.
    /// </summary>
    private const string MessageStartFloorSentence =
        "Gate: use `messageStart` only when the `create-business-process` contract (`get-tool-contract` with `tool-names: [\"create-business-process\"]`) names `messageStart` - that clio refuses an older package up front. The short reply names it in its SHAPE line, so read `detail: \"full\"` only when the short one does not. Otherwise this clio does not carry it: build no message start, and tell the user that a clio update adds it.";

    /// <summary>The confirm-before-save gate of a throw signal, worded on the save rather than on a tool.</summary>
    private const string ThrowGate =
        "STOP AND CONFIRM FIRST. Never add a throw the user did not ask for. Before any action after which a `signalThrow` that did not fire before, or fires a different name, sits in the enabled, active version of a process, you MUST state the name, that EVERY process and waiting run listening for it on the environment reacts (no tool names them), the refusal's counts (below, if any), and how often it fires (once per run; once per record or per pass when it sits on a per-record or loop path; an element before it that waits for a user, such as a Perform task, an approval or a page, holds the throw until that element completes), and get an explicit yes before the call that lets it fire. That covers a create or an `addElement` with a throw, a `setElement` that changes `signalThrow.name`, `set-active-business-process-version` on a version that carries one, and enabling a disabled process that does.";

    private const string ItemId = "process-intermediate-events";

    private const string DetailsItemId = "process-intermediate-events-details";

    private const string DetailsPath = "guidance/mcp/guides/processes/intermediate-events-details.md";

    /// <summary>
    /// The details article's design target, in response characters; it holds the message start, the name rules, read-back,
    /// one pairing and the evidence of both platforms (raised from 8,000 when the QA measurements and the name rules moved here, so the
    /// guide keeps its build rules under its own target, to 10,500 for the runs of the package's two confirmations, and to
    /// 11,000 for the .NET 8 stand's runs of 1.6.6.279 and 1.6.6.280, to 11,600 for the 1.6.6.287 runs: a throw in its own
    /// inner split/join before a terminate, and the count of processes a throw starts, and to 20,600 for the message start
    /// section: the parent guide is at its own target, and the section is one element with its recipes). The next
    /// addition of that size is split into its own article: the 19,000-byte inline rule leaves about 400 bytes.
    /// </summary>
    private const int DetailsDesignTargetResponseCharacters = 20_600;

    private const string ArticlePath = "guidance/mcp/guides/processes/intermediate-events.md";

    private const string CatalogPath = "guidance/mcp/guides/processes/element-catalog.md";

    private const string CatalogDetailsPath = "guidance/mcp/guides/processes/element-catalog-details.md";

    private const string ModelingPath = "guidance/mcp/guides/processes/process-modeling.md";
    private const string ModelingDetailsPath = "guidance/mcp/guides/processes/process-modeling-details.md";

    private const string ConnectionsDetailsPath = "guidance/mcp/guides/processes/activity-connections-details.md";

    private const string SubProcessWhenPath = "guidance/mcp/guides/processes/sub-process-when.md";

    private const string TimerStartPath = "guidance/mcp/guides/processes/timer-start.md";

    private const string DigestPath = "guidance/mcp/guides/processes/digest.md";

    private static readonly string[] BuildTypes = ["timerWait", "signalWait", "signalThrow", "messageWait", "messageThrow"];

    /// <summary>
    /// This guide's design target, in the response characters of <see cref="ProcessGuideResponseSizeTests"/>. The cut
    /// after review is about 19,800 (the throw-signal gate, the insertion recipe's MUSTs and the parked-run rules grew
    /// it); the headroom was for the final package contract. That contract arrived with the QA round (the throw-signal
    /// and running-instances confirmations), so the target is 21,000, after the name rules and rarer sentences moved
    /// to the <c>-details</c> article. A larger addition is split there too. It is 21,100 since the page after a signal
    /// wait names the default's step too (set the flag on the wait, or tell the user). The 19,000-byte inline rule is
    /// asserted separately.
    /// </summary>
    private const int DesignTargetResponseCharacters = 21_100;

    [Test]
    [Description("The guide is registered banner-less, ungated and without a legacy route, required by the library, its description opens with the contract gate, and the element catalog, its details, process-modeling, the process routing map, the routing map's process row, the timer-start guide and the digest card send the reader to it.")]
    public void Guide_ShouldBeRegistered_AndTheEntryArticlesShouldRouteToIt()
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
        string catalog = ReadCollapsed(CatalogPath);
        string details = ReadCollapsed(CatalogDetailsPath);
        string modeling = ReadCollapsed(ModelingPath);
        string routing = Collapse(ProcessGuideSet.Read(repositoryRoot, ProcessGuideSet.ProcessRoutingPath));
        string timerStart = ReadCollapsed(TimerStartPath);
        string card = ReadCollapsed(DigestPath);
        string mainRouting = Collapse(ProcessGuideSet.Read(repositoryRoot, ProcessGuideSet.RoutingPath));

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
            resource.GetProperty("description").GetString().Should().StartWith(
                "Only when the create-business-process contract names timerWait (the short reply names it).",
                because: "a boundary that gates the whole article comes first, so the get-guidance catalog shows it before the article is opened");
            resource.TryGetProperty("requiredFeatures", out _).Should().BeFalse(
                because: "the clio side is gated by the create contract, not by a feature; a gated guide would be hidden while the tool accepts the block");
            resource.TryGetProperty("legacyUris", out _).Should().BeFalse(
                because: "the guide was born after the v0 migration and has no v0 route to preserve");
            requiredItems.Should().Contain(ItemId,
                because: "the library requires every item it publishes for the process tools");
            requiredUris.Should().Contain($"docs://knowledge/com.creatio.clio/{ItemId}",
                because: "the requirement lists the canonical route next to the item id");
            raw.Should().NotContain(ProcessGuideSet.SetBanner,
                because: "the guide is loaded on demand; a banner obliges process-modeling to index it, and that article has no room left under the inline rule");

            catalog.Should().Contain("- Waits and throws `timerWait` `signalWait` `signalThrow` `messageWait` `messageThrow`: `process-intermediate-events`; start `messageStart`: `process-intermediate-events-details`; only when the create contract names them.",
                because: "the catalog owns what builds today, and the types must carry their contract gate and the article that owns each");
            details.Should().Contain("intermediate catch/throw (BUILDABLE only when the create contract names them, owned by `process-intermediate-events`:",
                because: "the element entry names the build types, their contract gate and the owner of their blocks");
            foreach ((string dataId, string type) in new[]
            {
                ("intermediateCatchEventTimer", "timerWait"), ("intermediateCatchEventSignal", "signalWait"),
                ("intermediateThrowEventSignal", "signalThrow"), ("intermediateCatchEventMessage", "messageWait"),
                ("intermediateThrowEventMessage", "messageThrow"), ("startEventMessage", "messageStart")
            })
            {
                details.Should().Contain($"`{dataId}`->`{type}`",
                    because: "the data-id a validate or describe speaks must map to the build type an agent writes");
            }
            catalog.Should().Contain("does not pop a page open on the user's screen (evidence: `process-element-catalog-details`; after a signal wait: `process-intermediate-events`)",
                because: "the catalog's background-page rule points to the owner of the page after a signal wait, which names the condition that opens it");
            details.Should().Contain("a boundary or non-interrupting one is not built",
                because: "the builder claims only the plain intermediate kinds; a boundary variant is described generically");
            modeling.Should().Contain("an intermediate event's block - REPLACES it whole; a `signalThrow` follows the throw question there (`process-intermediate-events`)",
                because: "process-modeling lists what setElement does per block and names the owner of each");
            routing.Should().Contain("WAIT inside a run (a delay, one record's change, another process's signal), THROW a signal to other processes (confirm first), or hand over between parallel branches with a message",
                because: "an agent asked to wait or to notify other processes finds the guide from the routing map, not from the block name it does not know yet");
            routing.Should().Contain("-> name=process-intermediate-events",
                because: "the routing row must name the guide as a get-guidance topic");
            timerStart.Should().Contain("It is not a per-record delay or a wait inside a run (a `timerWait`: `process-intermediate-events`).",
                because: "the timer start sends a wait inside a run to the guide that owns it");
            foreach (string type in BuildTypes)
            {
                card.Should().NotContain(type,
                    because: "the card names the guide, not the types; the create contract gates the types, and ProcessDigestTests holds the card's budget");
            }
            card.Should().Contain("waits/messages `process-intermediate-events`",
                because: "every build reads the card first; without this pointer agents reached the guide only through the element catalog");
            mainRouting.Should().Contain("waits and throws inside a run (a delay, a record change, a signal, a message)",
                because: "the routing map's process row is read on every run and must name waits as process work");
        }
    }

    [Test]
    [Description("The guide states the floor sentence in the process-timer-start form right after its Scope, with no version placeholder in the article or its description.")]
    public void Guide_ShouldStateTheFloor_WithoutAPlaceholder()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();
        using JsonDocument source = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(repositoryRoot, "bundle-source.json")));
        Regex placeholder = new(@"<[A-Z][A-Z0-9-]*TBD>", RegexOptions.Compiled);

        // Act
        string raw = ProcessGuideSet.Read(repositoryRoot, ArticlePath);
        string guide = Collapse(raw);
        string description = source.RootElement.GetProperty("resources")
            .EnumerateArray()
            .Single(item => item.GetProperty("itemId").GetString() == ItemId)
            .GetProperty("description").GetString()!;
        int scope = guide.IndexOf("Scope", StringComparison.Ordinal);
        int gate = guide.IndexOf(FloorSentence, StringComparison.Ordinal);
        int firstSection = guide.IndexOf("== ", StringComparison.Ordinal);

        // Assert
        using (new AssertionScope())
        {
            gate.Should().BeGreaterThan(scope,
                because: "the floor sentence follows the Scope paragraph, in the form process-timer-start uses");
            gate.Should().BeLessThan(firstSection,
                because: "a boundary that gates the whole article is met before anything else is read");
            placeholder.IsMatch(raw).Should().BeFalse(
                because: "a published body never carries an unresolved version boundary; merging publishes");
            placeholder.IsMatch(description).Should().BeFalse(
                because: "the manifest description is published too");
            Regex.IsMatch(raw, @"\b1\.\d+\.\d+\.\d+\b").Should().BeFalse(
                because: "the gate is the contract naming the types; a package cut in prose goes stale with the next cut");
        }
    }

    [Test]
    [Description("The throw signal is stated as environment-wide, gated on an explicit yes before a save that adds or renames one, named uniquely and exactly, and told to omit useBackgroundMode.")]
    public void Guide_ShouldGateTheThrowSignal()
    {
        // Arrange
        string guide = ReadCollapsed(ArticlePath);

        // Act
        string section = Regex.Match(guide, @"== signalThrow ==(?<body>.+?)== ").Groups["body"].Value;

        // Assert
        using (new AssertionScope())
        {
            section.Should().NotBeEmpty(because: "anti-vacuity: the throw signal has its own section");
            section.Should().Contain("A thrown signal is ENVIRONMENT-WIDE: it starts EVERY enabled process whose actual version has a custom-signal start of that name and releases EVERY waiting custom `signalWait` of that name",
                because: "a throw reaches processes the agent never built; that is what the confirmation is about");
            section.Should().Contain(ThrowGate,
                because: "the save is the moment the signal becomes live; a later notice comes after the fact");
            section.Should().Contain("never a generic `Done` or `Finished`; the throw and every catch use the same exact name",
                because: "a common name starts unrelated processes on the environment");
            section.Should().Contain("Omit `useBackgroundMode`: the designer hides it on a throw, so `true` is refused (`false` passes).",
                because: "an agent ticking background mode on every element of a signal-started process would be refused on the throw");
            ReadCollapsed(DetailsPath).Should().Contain("`null`, `\"`, `\\`, line breaks and other control or invisible formatting characters are refused",
                because: "the name is written into generated code unescaped");
            guide.Should().Contain("ALWAYS use EXACTLY the throw's name, letter case included: on PostgreSQL the catch matches only the exact name, on MSSQL any letter case; a custom-signal start, only the exact name.",
                because: "a lower-case throw did not release a wait on PostgreSQL, and a rule read on MSSQL alone would let the agent rely on any case");
        }
    }

    [Test]
    [Description("The message section states the jump semantics, the parallel-branch pairing with the wait first, the double-run shape not to build, the refused and never-continuing shapes, and the two rules of the event sub-process pairing.")]
    public void Guide_ShouldStateTheMessagePairings()
    {
        // Arrange
        string guide = ReadCollapsed(ArticlePath);
        string[] clauses =
        [
            "A throw message jumps to the `messageWait` with the same name in the SAME run and continues on its own outgoing flow too.",
            "ONE catch per message name in a process: a new or renamed top-level `messageWait` is refused when a catch message at any level, or a message start INSIDE an event sub-process, already uses its name. A top-level message start does not count, nor does an element inherited from a parent process. Give each wait its own name.",
            "One that no throw of its name releases keeps the run Running until it is cancelled: TELL THE USER.",
            "It is not a rendezvous: the wait continues when the throw fires, whether or not its own branch has reached it, and a token that reaches a wait from any element other than a same-name throw stops there for good.",
            "Names match exactly, letter case included.",
            "the other branch STARTS with `messageWait \"X\"`, the wait FIRST on its branch",
            "DO NOT BUILD a throw followed directly by its own wait: the element after the wait runs twice.",
            "A `messageWait` with no incoming flow is refused (it fails the whole run at launch); one that already had none before an edit gets a notice instead: wire it or remove it.",
            "keeps the run Running until it is cancelled",
            "runs only under two rules: read them in `process-intermediate-events-details` BEFORE you add one.",
            "Message elements write no element-log row",
            "A message needs no `confirm-signal-throw`.",
            "Lead the throw's branch and the waiting branch into a parallel join before the end. Every end event is a terminate: NEVER let the throw's path reach one before the join: it can end the WHOLE run before the waiting branch's work runs, as Completed with no error (newer packages warn)."
        ];

        // Act
        string section = Regex.Match(guide, @"== Messages: a jump inside ONE run ==(?<body>.+?)== ").Groups["body"].Value;
        string pairing = Regex.Match(ReadCollapsed(DetailsPath), @"== A message pair with an event sub-process ==(?<body>.+?)== ").Groups["body"].Value;
        string[] pairingClauses =
        [
            "the element right after the sub-process's message start must not be a parallel gateway, and nothing after its reply throw may terminate (a terminate inside it ends the whole run).",
            "Neither the event sub-process nor the message start INSIDE it is built or changed by these tools.",
            "Run `describe-business-process element=<event sub-process name>`. The element carries a read-only `eventSubProcess` block.",
            "these flows are NOT in the top-level `flows` list.",
            "the element its flow leads to must not be a parallel gateway (`type` `ProcessSchemaParallelGateway`).",
            "nothing reachable after it may be a terminate end (`type` `ProcessSchemaTerminateEvent`, or the legacy `ProcessSchemaEndEvent`, which runs as a terminate too).",
            "For the terminate: every end event is a terminate, so leave the reply throw as the last element of its path.",
            "the ends named, and `kind`, `condition` and `label`, as the top-level flows do;",
            "Nothing inside the frame is editable through `modify-business-process`."
        ];
        string[] missing = [.. clauses.Where(clause => !section.Contains(clause, StringComparison.Ordinal)),
            .. pairingClauses.Where(clause => !pairing.Contains(clause, StringComparison.Ordinal))];

        // Assert
        using (new AssertionScope())
        {
            section.Should().NotBeEmpty(because: "anti-vacuity: the messages have their own section");
            pairing.Should().NotBeEmpty(because: "anti-vacuity: the details article owns the event sub-process pairing");
            missing.Should().BeEmpty(
                because: "each of these is a measured run-time behaviour a green save does not show. Missing: "
                    + string.Join(" | ", missing));
            section.Should().NotContain("End such a run with a terminate",
                because: "a terminate reached from the throw ended the whole run as Completed and skipped the waiting branch's work");
        }
    }

    [Test]
    [Description("The guide states the run-time facts of the timer and the signal wait, the insertion recipe, the in-place edit and the rename hazard, none of which a green build shows.")]
    public void Guide_ShouldStateWhatAGreenBuildDoesNotShow()
    {
        // Arrange
        string guide = ReadCollapsed(ArticlePath);
        string[] clauses =
        [
            "Run the WHOLE process on a schedule -> a timer start (`process-timer-start`), not a wait.",
            "`months` and `years` are refused (no fixed length)",
            "A decimal result is refused at save by the platform",
            "`(int)` makes it save and TRUNCATES (`(int)20.7` waits 20 s)",
            "Everything after it runs in the BACKGROUND: the designer locks that on, so `useBackgroundMode: true` is accepted and `false` is refused: omit it.",
            "unless `ShowProcessExecutionPageAfterTimer` is on: an application config-file value, not a system setting, off by default.",
            "TELL THE USER when you build one: the steps after the wait run in the background, and no page opens on their screen after it. The classic designer shows the wait in seconds (two days as 172800).",
            "TELL THE USER, for \"a month later\" or a fixed calendar date: a wait counts seconds and refuses months, so recommend a timer start that runs daily and picks the records whose date has come, skipping the ones already handled (`process-timer-start`), instead of a wait. Use a fixed number of days or weeks only when the user asked for it.",
            "A throw named like the process's OWN custom-signal start (designer-drawn) starts a new run on every throw, an endless chain. Before you build or confirm it, ASK what stops the chain: data the runs store, such as a record field, not a parameter (a signal carries only its name). Put that check before the throw: an exclusive gateway that reads the data, with the throw only on its continue arm. Never build or offer it unbounded; tell the user the chain runs until that data stops it.",
            "A task deadline (\"escalate if not done in 2 days\") needs a boundary timer, not buildable: offer the designer. Never imitate it with a parallel timer branch: its end terminates the run, the task's next steps included.",
            "Unlike after a timer, a page after a signal wait can open on the user's screen; in the default it may not. When it must open, set `useBackgroundMode: false` on the wait (measured on a record wait); otherwise TELL THE USER it may not open.",
            "TELL THE USER when you build one: a raw SQL update does not release the wait, and a record deleted before the run reaches it fails the run.",
            "A record the user running the process cannot read does NOT fail the run: it parks and resumes on the change.",
            "`on` is `modified` (the default) or `deleted`; `added` is refused",
            "`recordId` is REQUIRED",
            "An empty Id, or a record deleted before that, does not park: the run fails at once, in Error.",
            "A raw SQL statement or an `Update` query bypasses the record events, and the wait never fires",
            "A new `signalWait` of either mode runs the following elements in the background by default",
            "TELL THE USER when you build a custom-mode wait: the run stays Running until a throw of that name fires from any process on the environment; nothing else releases it.",
            "between record and custom mode clears the other mode's settings and its filter for good. Pointing a record wait at another `entity` clears the filter too: re-issue `setFilter` after it in the same request when one is still wanted.",
            "A custom-mode wait takes no filter: `setFilter` on it is refused.",
            "read `process-intermediate-events-details` before you replay one.",
            "A constant timer reads back in seconds (2 days as `{ \"value\": 172800, \"unit\": \"seconds\" }`)",
            "A timer with NO WAIT OF ITS OWN (a stored 0 or less, or none; shipped processes store 0 and set the offset from a script) reads back as an EMPTY block, `\"timerWait\": {}`, which replays.",
            "It is not a way to write a zero wait: `addElement` with `{}` stores 0 with a notice that the timer continues at once; `setElement` with `{}` changes nothing on such a timer and is REFUSED on a timer that has a wait.",
            "`{ \"value\": 0 }`, or only a blank member or `unit`, stays refused.",
            "from 1.6.6.278 a timer with no wait of its own reads back as `{}`.",
            "from 1.6.6.277 the message-name check counts only a catch message at any level and a message start inside an event sub-process",
            "in record mode only, `RecordId` (`signalWait`) stay listed among the element's parameters. A custom-mode wait clears `RecordId`, and describe leaves it out.",
            "{ \"op\": \"removeFlow\", \"source\": \"A\", \"target\": \"B\" }, { \"op\": \"addElement\", \"element\": {",
            "{ \"op\": \"addFlow\", \"source\": \"A\", \"target\": \"TwoDaysPassed\" }, { \"op\": \"addFlow\", \"source\": \"TwoDaysPassed\", \"target\": \"B\" }",
            "You MUST carry what A -> B was onto the new A -> W flow, exactly as describe shows it: its `kind`, its `condition` or its `results` (a branch on an activity result: `process-activity-result-branches`), and its `label`; W -> B stays a plain sequence flow.",
            "In one request the new A -> W takes A -> B's place among A's flows, so the evaluation order stays (`process-branch-conditions`). With two insertions from A in one request a branch can move ahead of one it followed: insert after one flow of A per request; re-describe A and check its branch order and default flow.",
            "First `describe-business-process mode=full`, and on an existing process read `isActiveVersion`",
            "A conditional or default flow OUT of an intermediate event is refused",
            "refused: branch in an exclusive gateway after it.",
            "REPLACES that element's configuration whole: send every member you keep.",
            "`setSignal` and `setTimer` refuse intermediate events",
            "To act on many records at a set time, prefer ONE timer start that reads the due records (`process-timer-start`) to one parked timer, a job on the shared scheduler, per record.",
            "Runs already parked keep waiting and resume on the version they started on, also after the process is deactivated or a new version is made actual (measured on a timer and a record wait).",
            "Inserting a wait before a parked one or changing one in place also edits the graph runs resume on: when runs may wait, prefer `modify-business-process-as-new-version` (`process-version-writes`) and tell the user parked runs finish on the old version.",
            "An in-place edit that removes or replaces a wait, at any level, strands the runs stopped there: a newer package REFUSES it while the version has running instances or they cannot be counted (`running-instances-confirmation-required`): send the edit without the flag first (a save means none waited there). Tell the user how many runs it says it would strand (or that they could not be counted) and that they stay Running until cancelled; set `confirm-running-instances: true` only after a user yes to the refusal's running-instances question, never unasked; otherwise make a new version. If the modify contract lacks that flag, no refusal may come: ask the user first or make a new version. An edit that also adds or renames a throw gets ONE refusal (`signal-throw-confirmation-required`) asking both: resend only after a yes to both. If the user declines the throw, drop it; if they decline the removal, make it a new version (with `confirm-signal-throw` if they agreed to the throw).",
            "A newer package REFUSES a write that adds or renames a throw without `confirm-signal-throw: true` (`signal-throw-confirmation-required`), also on an inactive new version, and counts the runs waiting for the name and the enabled processes it starts. If the tool's contract has that flag, send the write WITHOUT it first, give the user those counts (missing: unknown) and resend with it only after the yes, never unasked; else ask first. Saved instead (an older package): tell the user at once it is live; remove it unless they agree. If, on that refusal, the tool has no such argument, or you sent it as true and got this same refusal back, clio is older than the package: tell the user to update clio (also for `confirm-running-instances`). Other edits of a process that already throws need no flag. Activating a designer-saved version with a throw is not refused: the confirmation is yours.",
            "To rename an element for the user, change its CAPTION in place: `setElement` with `elementUpdate: { \"caption\": \"<new text>\" }` (`process-modeling-details`). Code and UId stay, so parked runs keep resuming.",
            "Never remove and re-add a wait to rename it: the new wait has a new code, and a run parked on the old one stays Running for good, with no error; putting a wait back under a new code does not release it.",
            "NEVER rename the CODE of an element that runs may be parked on, in the version they run",
            "the designer's \"Save current version\" saved a code rename unwarned.",
            "(a designer code rename fails it; removing the wait in the designer warned \"Process has several running instances\");",
            "come with CrtProcessBuilder 1.6.6.279 (a wait inside a removed event sub-process or expanded sub-process too); 1.6.6.280 asks both in one refusal, refuses a removal whose runs cannot be counted and names the self-restart loop in the throw refusal.",
            "1.6.6.287 counts the processes a throw starts, asks for how many runs would be stranded and warns on a throw's inner split/join too.",
            ".NET 8 is measured too, on Creatio core 10.1.38.0 (.NET 8.0.34, MSSQL) in December 2026: builds and runs with 1.6.6.278; with 1.6.6.279 the refusals named a removed wait with its parked timer run and an added throw's signal;",
            "with 1.6.6.280 a parallel join wrote no element-log row until all its branches arrived; with 1.6.6.284 clio's end-to-end tests of these events passed, 33 of 33, a designer-drawn event sub-process among them.",
            "Not buildable (the full list: `process-element-catalog`): custom-signal starts (a `signalStart` takes no `name`), event sub-processes, boundary and non-interrupting events, the event-based gateway. Edit them in the classic designer.",
            "offer the designer, not a parallel split (a terminate after the first wait cancels the other, unless a step waiting for a person comes first: then both branches run).",
            "strip them before you replay the block.",
            "A QA pass in December 2026 on 10.3.1471.0 (.NET 8, PostgreSQL) and 10.3.1474.0 (.NET Framework, MSSQL)",
            "a terminate reached from a message throw ended the whole run as Completed, the waiting branch's work skipped",
            "a wait removed and re-added while a run is parked on it leaves that run Running with no error (a designer code rename fails it;",
            "on PostgreSQL a lower-case throw did not release a custom wait, on MSSQL it did",
            "Creatio 10.3.1422.0 (.NET Framework 4.8, MSSQL, interpreted processes, CrtProcessBuilder 1.6.6.268) and 10.3.1455.0",
            "are the package's contract and its tests up to CrtProcessBuilder 1.6.6.287, not runs."
        ];

        // Act
        string pair = guide + " " + ReadCollapsed(DetailsPath);
        string[] missing = [.. clauses.Where(clause => !pair.Contains(clause, StringComparison.Ordinal))];

        // The build and confirmation rules must be in the guide itself: the details article is opened only for
        // read-back and evidence, so a rule that moved there is one the agent does not read before it builds.
        string[] guideOnlyPrefixes =
        [
            "An in-place edit that removes or replaces a wait",
            "A newer package REFUSES a write that adds or renames a throw",
            "A throw named like the process's OWN custom-signal start",
            "A task deadline (",
            "Unlike after a timer, a page after a signal wait",
            "A record the user running the process cannot read",
            "To act on many records at a set time",
            "NEVER rename the CODE of an element that runs may be parked on",
            "Never remove and re-add a wait to rename it",
            "Inserting a wait before a parked one",
            "You MUST carry what A -> B was"
        ];
        string[] guideRules = [.. clauses.Where(clause => guideOnlyPrefixes.Any(prefix => clause.StartsWith(prefix, StringComparison.Ordinal)))];
        string[] rulesOutsideGuide = [.. guideRules.Where(clause => !guide.Contains(clause, StringComparison.Ordinal))];

        // Assert
        missing.Should().BeEmpty(
            because: "none of these is visible from a green build. Missing: " + string.Join(" | ", missing));
        guideRules.Should().HaveCount(guideOnlyPrefixes.Length, because: "anti-vacuity: each build rule is pinned once");
        rulesOutsideGuide.Should().BeEmpty(
            because: "a build or confirmation rule belongs in the guide the agent reads before it builds. Outside it: "
                + string.Join(" | ", rulesOutsideGuide));
        pair.Should().NotContainEquivalentOf("refused on replay",
            because: "a timer with no wait of its own now reads back as an empty block that replays");
        foreach ((string stale, string reason) in new[]
        {
            ("So does a record the user running the process cannot read", "measured: such a run parks and resumes on the change"),
            ("a run parked on it fails when the wait ends", "measured: a run parked on a removed wait stays Running with no error"),
            ("both branches run on", "measured: the first wait's terminate ends the run and cancels the other wait"),
            ("are not measured", ".NET 8 and PostgreSQL are measured now"),
            (".NET 10", "there is no .NET 10 Creatio build to measure on"),
            ("removing a wait gives no warning", "an in-place edit that removes a wait while runs are running is now refused with running-instances-confirmation-required"),
            ("names them in a notice", "the post-save wait-removal notice is gone; the edit is refused until the user confirms"),
            ("never build that", "a conditional self-restart (a retry) is valid; the write answers with a specific notice"),
            ("the waiting branch's work included", "the shape decides: with the throw in its own inner split/join the waiting step ran in both flow orders, with the throw straight to the terminate the terminate won, so a terminate CAN end the run before that work, not always"),
            ("no tool lists the listeners", "the throw refusal counts the runs waiting for the name and the enabled processes that start on it: no tool names them, but the counts go into the question"),
            ("you cannot promise there are none", "the agent sends the throw write without the flag first and gives the user the refusal's counts, instead of telling them nothing can be known"),
            ("get an explicit yes BEFORE you call the tool. That covers a create", "asking before the first write hides the refusal's counts from the user: the write goes out without the flag first"),
            ("which runs would be stranded", "from CrtProcessBuilder 1.6.6.287 the refusal asks for how many runs would be stranded: it gives counts, not run names"),
            ("the runs a refusal counted", "a refusal may count no runs; the yes is to the refusal's running-instances question"),
            ("without stopping the task", "a parallel timer branch ends in a terminate and drops the task's next steps; offer the designer"),
            ("drop or rename it", "a renamed throw is asked about again; the package's combined refusal says drop it"),
            ("send each flag the user said yes to", "a partial yes resent is refused again: resend only after a yes to both"),
            ("[#Delay#] * 60", "the platform refuses that formula; the refusal names the UId-token form instead"),
            ("edit in place only after the user confirms no run waits", "the running-instances confirmation is the user's yes; a new version is the other way"),
            ("with a plain end event", "every end event is a terminate at run time: there is no plain end"),
            ("saves such a rename without a warning);", "the QA pass did not measure the designer save; it saw the running-instances warning")
        })
        {
            pair.Should().NotContain(stale, because: reason);
        }

        string modelingDetails = ReadCollapsed(ModelingDetailsPath);
        modelingDetails.Should().NotContain("fails when it resumes",
            because: "measured: a run stopped at a removed wait stays Running for good, with no error");
        modelingDetails.Should().Contain("A run stopped at a removed wait stays Running for good, with no error; an in-place removal while runs are running needs the user's confirmation or a new version (`process-intermediate-events`).",
            because: "process-modeling-details must agree with the guide that owns the parked-run rule");
    }

    [Test]
    [Description("The lost-timer note blames a second application instance left by a restart, for processes saved after it started, whoever built them; the details article keeps measured counts apart from the unverified QA cause, and the old builder-only wording is gone.")]
    public void TimerLossNote_ShouldNameTheSecondInstance_AndNotBlameTheBuilder()
    {
        // Arrange
        string guide = ReadCollapsed(ArticlePath);
        string details = ReadCollapsed(DetailsPath);

        // Act
        string pair = guide + " " + details;

        // Assert
        using (new AssertionScope())
        {
            guide.Should().Contain("under IIS on .NET 8 a second instance a restart left can delay or lose waits of processes saved after it started, whoever built them.",
                because: "measured: builder- and designer-made timers saved after the second instance started were lost alike");
            details.Should().Contain("When a restart under IIS left a second Creatio instance running outside IIS (Common.log: two \"OnStart - Application started\" lines seconds apart, no Application_End between; port 5000 answering proves nothing: on a shared host another Creatio may answer it), waits of processes saved after its start were lost on .NET 8, PostgreSQL, 1.6.6.284: builder 9/21, designer 10/20 never;",
                because: "the details article carries the discriminating sign and the measured counts");
            details.Should().Contain("QA's (builder 7/28, designer 0/20 never) likely too, not verified. Cure (not run): end that process on the host; re-saving cannot help; stuck runs stay Running until cancelled. A retest in December 2026 on 10.3.1486.0 (.NET 8, PostgreSQL) and 10.3.1499.0 (.NET Framework, MSSQL) with 1.6.6.284: 79 of 79 30-second timers, builder- and designer-made, fired on time; on .NET 8 a page after a record wait did not open in 3 of 3 runs in the default background mode, but did with it off and after a custom-signal wait (that run's background mode not recorded; a custom-mode wait with it off was not run).",
                because: "the QA stand was never checked for a second instance, so its cause stays an inference shown with its counts, and the cure is untested");
            guide.Should().Contain("Read back, the name rules, evidence and a lost timer's sign and cure: `process-intermediate-events-details`.",
                because: "the guide names no sign of the second instance itself, so it must point to the article that does");
            details.Should().Contain("Once on .NET Framework a timer due during a restart fired late.",
                because: "a single observation must read as one, not as measured behavior");
            pair.Should().NotContain("builder-made ones were seen",
                because: "the loss is not builder-specific: designer-made timers saved after the second instance started were lost too");
            pair.Should().NotContainEquivalentOf("under investigation",
                because: "the timer loss is explained now; no open investigation remains in these articles");
            guide.Should().NotContain("stuck runs stay Running",
                because: "one owner: the details article carries the cure and that stuck runs stay Running until cancelled");
            guide.Should().NotContain("under IIS on .NET a second instance",
                because: "the loss was measured on .NET 8 only; a bare \".NET\" also reads as .NET Framework, where every Creatio runs under IIS");
            details.Should().Contain("port 5000 answering proves nothing: on a shared host another Creatio may answer it",
                because: "on a shared host port 5000 can answer with a different Creatio while every timer fires; the Common.log lines are the sign");
            guide.Should().NotContain("OnStart",
                because: "the sign lives only in the details article, where it carries its discriminating condition: two OnStart lines seconds apart with no Application_End between");
        }
    }

    [Test]
    [Description("A page after a signal wait is promised only with background mode off, as measured: no article claims the default background mode opens it, and the page after a timer stays closed.")]
    public void PageAfterASignalWait_ShouldBePromisedOnlyWithBackgroundModeOff()
    {
        // Arrange
        string guide = ReadCollapsed(ArticlePath);
        string details = ReadCollapsed(DetailsPath);
        string catalog = ReadCollapsed(CatalogPath);

        // Act
        string all = guide + " " + details + " " + catalog;

        // Assert
        using (new AssertionScope())
        {
            guide.Should().Contain("Unlike after a timer, a page after a signal wait can open on the user's screen; in the default it may not. When it must open, set `useBackgroundMode: false` on the wait (measured on a record wait); otherwise TELL THE USER it may not open.",
                because: "on .NET 8 with PostgreSQL the page did not open in 3 of 3 default runs and opened with background mode off; the guide names that condition and no platform split");
            guide.Should().Contain("A page after a timer does not open on the user's screen unless `ShowProcessExecutionPageAfterTimer` is on",
                because: "after a timer no page opened, as stated before");
            details.Should().Contain("on .NET 8 a page after a record wait did not open in 3 of 3 runs in the default background mode, but did with it off and after a custom-signal wait (that run's background mode not recorded; a custom-mode wait with it off was not run).",
                because: "the evidence carries the retest that contradicts the earlier pass");
            all.Should().NotContain("still opens on the user's screen",
                because: "the default background mode was measured not to open the page");
            all.Should().NotContain("after a record wait it does",
                because: "the catalog must not promise that the default opens the page");
        }
    }

    [Test]
    [Description("No process article and no manifest description still claims, in any letter case, that the intermediate events are read-only or cannot be built, and the message start left every not-buildable list while the custom-signal start and the event sub-process stay on them.")]
    public void NoProcessArticleOrManifestDescription_ShouldClaimIntermediateEventsAreUnbuildable()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();
        using JsonDocument source = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(repositoryRoot, "bundle-source.json")));
        string catalog = ReadCollapsed(CatalogPath);
        string details = ReadCollapsed(CatalogDetailsPath);
        string modeling = ReadCollapsed(ModelingPath);
        string connections = ReadCollapsed(ConnectionsDetailsPath);
        string subProcessWhen = ReadCollapsed(SubProcessWhenPath);
        string timerStart = ReadCollapsed(TimerStartPath);

        // Act
        string catalogDescription = Collapse(source.RootElement.GetProperty("resources")
            .EnumerateArray()
            .Single(item => item.GetProperty("itemId").GetString() == "process-element-catalog")
            .GetProperty("description").GetString()!);
        string readOnlyInDescription = Regex.Match(catalogDescription, @"while (?<list>[^.]+?) remain read-only").Groups["list"].Value;
        string notBuildable = Regex.Match(catalog, @"NOT yet buildable(?<list>.+?)== Building from a data-id").Groups["list"].Value;
        string readOnlyInDetails = Regex.Match(details, @"in `process-naming`\)\. (?<sentence>[^.]+?) are READ-ONLY here").Groups["sentence"].Value;
        string cannotCreate = Regex.Match(modeling, @"Constructs the builder cannot create \((?<list>[^)]+)\)").Groups["list"].Value;
        string notInSlice = Regex.Match(connections, @"are all in that slice now; (?<list>.+?) are not\.").Groups["list"].Value;
        string phaseRule = Regex.Match(subProcessWhen, @"A wait with no person in it (?<rule>.+?)- SIZE WITHOUT PHASES").Groups["rule"].Value;
        string r13 = Regex.Match(connections, @"R13 (?<rule>.+?)R14 ").Groups["rule"].Value;
        Regex staleClaim = new(@"intermediate (catch |throw )?(events?|timers?)[^.;]{0,40}?(read-only|not (yet )?buildable|cannot be built)",
            RegexOptions.IgnoreCase);
        string[] staleArticles = [.. ProcessGuideSet.Declared(repositoryRoot)
            .Where(article => staleClaim.IsMatch(ReadCollapsed(article.SourcePath)))
            .Select(article => article.ItemId)];
        Regex staleMessageStartClaim = new(@"message starts?\b[^.;:]{0,60}?(read-only|unbuildable|not (yet )?buildable|cannot be built|are not\.)",
            RegexOptions.IgnoreCase);
        string[] staleMessageStart = [.. ProcessGuideSet.Declared(repositoryRoot)
                .Where(article => staleMessageStartClaim.IsMatch(ReadCollapsed(article.SourcePath)
                    .Replace("the message start inside it included, are READ-ONLY here", string.Empty, StringComparison.Ordinal)))
                .Select(article => article.ItemId),
            .. source.RootElement.GetProperty("resources").EnumerateArray()
                .Where(item => staleMessageStartClaim.IsMatch(Collapse(item.GetProperty("description").GetString()!)))
                .Select(item => $"{item.GetProperty("itemId").GetString()} (description)")];
        string[] staleDescriptions = [.. source.RootElement.GetProperty("resources").EnumerateArray()
            .Where(item => staleClaim.IsMatch(Collapse(item.GetProperty("description").GetString()!)))
            .Select(item => item.GetProperty("itemId").GetString()!)];

        // Assert
        using (new AssertionScope())
        {
            notBuildable.Should().NotBeEmpty(because: "anti-vacuity: the catalog lists what does not build");
            notBuildable.Should().NotContainEquivalentOf("intermediate", because: "the intermediate events are buildable now");
            notBuildable.Should().NotContainEquivalentOf("message start", because: "a message start outside an event sub-process is buildable now");
            notBuildable.Should().Contain("event sub-processes", because: "the event sub-process is still drawn in the designer");
            readOnlyInDetails.Should().NotBeEmpty(because: "anti-vacuity: the details catalog names what is read-only");
            readOnlyInDetails.Should().NotContainEquivalentOf("intermediate", because: "the read-only marker would now be a lie");
            readOnlyInDetails.Should().Contain("the event sub-process, the message start inside it included,",
                because: "only the message start outside an event sub-process became buildable");
            readOnlyInDetails.Should().Contain("A custom-signal start",
                because: "the builder makes record signal starts only; a custom-signal start is drawn in the designer");
            notBuildable.Should().Contain("custom-signal start",
                because: "the signal block takes entity, on and changedColumns only, so a custom-signal start is not built");
            readOnlyInDescription.Should().NotContainEquivalentOf("message", because: "the message start is buildable now");
            readOnlyInDescription.Should().Contain("custom-signal starts and event sub-processes",
                because: "the manifest description must agree with the catalog's not-buildable list");
            cannotCreate.Should().NotBeEmpty(because: "anti-vacuity: process-modeling lists what the builder cannot create");
            cannotCreate.Should().NotContainEquivalentOf("intermediate", because: "the builder creates the five intermediate kinds now");
            cannotCreate.Should().NotContainEquivalentOf("message", because: "the builder creates a message start now");
            cannotCreate.Should().Contain("custom-signal starts", because: "the custom-signal start is still not built");
            notInSlice.Should().NotBeEmpty(because: "anti-vacuity: the R1-R20 heading lists what is outside the buildable slice");
            notInSlice.Should().NotContainEquivalentOf("intermediate", because: "a validated intermediate event is buildable now");
            notInSlice.Should().NotContainEquivalentOf("message", because: "a validated message start is buildable now");
            connections.Should().Contain("R4 Every end event ends the whole instance. The legacy Simple end (`ProcessSchemaEndEvent`) too: read from the 10.3 platform source",
                because: "a Simple end does not end its own path only, and the rule names what that rests on");
            connections.Should().Contain("Message starts may be several too, but none is a trigger",
                because: "one start per trigger must not lead to a message start for a request to start on a message");
            modeling.Should().Contain("Signal and timer starts may be several (a message start is no trigger)",
                because: "the build recipe states the same rule as R3");
            connections.Should().Contain("message=a throw in the SAME run, never a launch;",
                because: "the start-trigger rule must not present a message as something that launches a process");
            staleMessageStart.Should().BeEmpty(because: "no process article or description may still call the message start unbuildable");
            readOnlyInDescription.Should().NotBeEmpty(because: "anti-vacuity: the description lists what remains read-only");
            readOnlyInDescription.Should().NotContainEquivalentOf("intermediate",
                because: "a manifest description is what an MCP client shows an agent choosing a guide");
            catalogDescription.Should().Contain("intermediate events (gated; owner process-intermediate-events)",
                because: "the description lists what builds today and names the owner");
            phaseRule.Should().NotBeEmpty(because: "anti-vacuity: D4 still says what a wait with no person is");
            phaseRule.Should().NotContainEquivalentOf("read-only", because: "a plan may hold a wait now");
            phaseRule.Should().Contain("`process-intermediate-events`", because: "the rule names the owner of the waits it counts");
            r13.Should().NotBeEmpty(because: "anti-vacuity: R13 is still in the connection rules");
            r13.Should().NotContain("builds the shape without complaint",
                because: "the server refuses a new conditional flow off an intermediate event");
            r13.Should().Contain("refuses a NEW one off an intermediate event (`process-intermediate-events`)",
                because: "the warning stays for shipped content while the builder refuses the new shape");
            staleArticles.Should().BeEmpty(because: "no process article may still call an intermediate event read-only or unbuildable");
            staleDescriptions.Should().BeEmpty(because: "no manifest description may still call an intermediate event read-only or unbuildable");
            timerStart.Should().NotContain("intermediate timer: read-only",
                because: "the timer start must not send a wait inside a run to a read-only element");
        }
    }

    [Test]
    [Description("The details article is registered, routed, and reached from the guide it was split out of.")]
    public void DetailsGuide_ShouldBeRegistered_AndReachedFromTheGuide()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();
        using JsonDocument source = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(repositoryRoot, "bundle-source.json")));
        JsonElement resource = source.RootElement.GetProperty("resources").EnumerateArray()
            .Single(item => item.GetProperty("itemId").GetString() == DetailsItemId);
        string guide = ReadCollapsed(ArticlePath);
        string routing = ReadCollapsed(ProcessGuideSet.ProcessRoutingPath);

        // Act
        int responseCharacters = ProcessGuideResponseSizeTests.ResponseSize(repositoryRoot, DetailsPath);
        TestContext.WriteLine($"{DetailsItemId}: {responseCharacters:N0} response characters of {DetailsDesignTargetResponseCharacters:N0}");

        // Assert
        using (new AssertionScope())
        {
            resource.GetProperty("sourcePath").GetString().Should().Be(DetailsPath, because: "the manifest names the source file");
            resource.GetProperty("role").GetString().Should().Be("guidance", because: "it is guidance like its parent");
            resource.GetProperty("description").GetString().Should().EndWith(
                "Split out of process-intermediate-events, which keeps every other build rule and is read first.",
                because: "an agent choosing a guide must read the parent first");
            guide.Should().Contain("`process-intermediate-events-details`", because: "the parent points at what it moved out");
            routing.Should().Contain("-> name=process-intermediate-events-details", because: "routing reaches the details article");
            responseCharacters.Should().BeLessThanOrEqualTo(DetailsDesignTargetResponseCharacters,
                because: "the details article holds one element, read-back, one pairing and evidence; more is split out");
        }
    }

    [Test]
    [Description("The guide stays inside its design target and the inline reply rule.")]
    public void Guide_ShouldStayInsideItsSizeTargets()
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

    [Test]
    [Description("The in-place caption rename keeps its rules in process-modeling-details: it wins over a derived caption, any setElement re-synchronizes a calling element, and the package floor is clio's.")]
    public void CaptionRename_ShouldBeOwnedByTheModelingDetails()
    {
        // Arrange
        string modeling = ReadCollapsed(ModelingPath);
        string details = ReadCollapsed("guidance/mcp/guides/processes/process-modeling-details.md");
        string[] clauses =
        [
            "renames the element: its code, UId and flows stay, so runs parked on it keep resuming.",
            "the caption describe returned is no change, and empty text is refused.",
            "It is applied after every other block of the same `setElement`, so it wins over a caption a retarget derives",
            "Any `setElement` on a Sub-process, Pre-configured page or Call Creatio.ai element, a caption-only one too, re-synchronizes it with what it calls",
            "A CrtProcessBuilder older than clio's floor is refused up front, before anything is sent; the refusal names the floor and the install hint."
        ];

        // Act
        string[] missing = [.. clauses.Where(clause => !details.Contains(clause, StringComparison.Ordinal))];

        // Assert
        using (new AssertionScope())
        {
            modeling.Should().Contain("`caption` on any element - renames it IN PLACE, code and UId kept (rules: `process-modeling-details`); NEVER remove and re-add an element to rename it;",
                because: "process-modeling keeps the pointer and the hazard, the details article the rules");
            missing.Should().BeEmpty(because: "Missing: " + string.Join(" | ", missing));
        }
    }

    [Test]
    [Description("The message start section opens with its own contract gate, in the process-timer-start form, before any build rule, and carries no version placeholder.")]
    public void MessageStart_ShouldOpenWithItsContractGate()
    {
        // Arrange
        string details = ReadCollapsed(DetailsPath);

        // Act
        string section = MessageStartSection(details);

        // Assert
        using (new AssertionScope())
        {
            section.Should().NotBeEmpty(because: "anti-vacuity: the details article owns the message start");
            section.TrimStart().Should().StartWith(MessageStartFloorSentence,
                because: "guidance reaches every installed clio, and an older one refuses the type; the reader must meet the gate before the recipe");
            section.Should().Contain("A contract that names `timerWait` alone is not enough.",
                because: "the parent guide's gate is on timerWait, which an older clio already names");
            Regex.IsMatch(section, @"<[A-Z][A-Z0-9-]*TBD>|\b1\.\d+\.\d+\.\d+\b").Should().BeFalse(
                because: "the gate is the contract naming the type; a version in the recipe goes stale with the next cut");
        }
    }

    [Test]
    [Description("The message start section states what the element is and is not, the joined shape, the rule for a skipped throw, the gateway rule with its background exception, the edit recipes with the lost manual launch, the notices and the proof of a run.")]
    public void MessageStart_ShouldStateWhatAGreenBuildDoesNotShow()
    {
        // Arrange
        string section = MessageStartSection(ReadCollapsed(DetailsPath));
        string[] clauses =
        [
            "a second entry into a run that is ALREADY going.",
            "It NEVER launches a process and never hears an e-mail, a chat, a webhook or another process. When you build one, ALWAYS write in your answer: \"It begins no run, and no e-mail, other system or other process can trigger it.\"",
            "Only a start OUTSIDE an event sub-process is built; one inside is designer-only.",
            "An e-mail, a chat or a webhook starts it -> a record start (`process-data-elements`)",
            "Another process starts it -> a Sub-process element (`process-sub-process`)",
            "\"type\": \"messageStart\", \"messageStart\": { \"name\": \"Order changed\" }",
            "Start (startEvent) -> Throw (messageThrow \"Order changed\") -> MainStep -> Join (parallelGateway) -> End OrderChangedStart -> BranchStep -> Join",
            "JOIN both paths in one parallel gateway before the end.",
            "stops the WHOLE run: the other path's steps can be lost, and the run still shows Completed.",
            "put the join on the THROW'S OWN path, before that path merges with the one that skips it.",
            "Start -> Check (exclusiveGateway) -conditional-> Throw -> MainStep -> Join -> LastStep -> End Check -default-> LastStep OrderChangedStart -> BranchStep -> Join",
            "NEVER put a parallel gateway, the join included, directly after the message start: it never fires and nothing after it runs.",
            "Exception: with `useBackgroundMode: true` on the start the gateway fires",
            "NEVER make it the only start: a run by hand or by API is refused or does nothing, and a process that calls this one hangs, both runs Running.",
            "NEVER throw the start's own name on the start's branch",
            "Modify SAVES all three, with no notice for a flow INTO the start: check its flows in the reply's digest yourself.",
            "No throw follows it: rename each one, and a `messageWait` of that name, in the same request. A throw inside an event sub-process is renamed in the designer only.",
            "add the throw, correct its name, or put it on a path a run reaches;",
            "\"elementUpdate\": { \"messageStart\": { \"name\": \"Order updated\" } }",
            "`removeElement` deletes its flows, so add the outgoing one again: { \"op\": \"removeElement\", \"elementName\": \"<old start>\" }, { \"op\": \"addElement\",",
            "First repoint whatever reads the old start's outputs",
            "Replacing the SIMPLE start ENDS the launch by hand and by API and hangs every process that calls this one, even when a signal or timer start remains. By default ADD the message start beside it.",
            "BEFORE your first answer describe the process and run the caller check of `process-timer-start`; in that answer tell the user this and NAME each caller; then get an explicit yes.",
            "A modify reports only what that request caused, not what was already stored.",
            "a compiled process does not enter this start.",
            "No notice is not proof: a join that hangs because a condition skipped the throw gets none.",
            "the element AFTER the start must have a row. The status Completed alone proves nothing."
        ];

        // Act
        string[] missing = [.. clauses.Where(clause => !section.Contains(clause, StringComparison.Ordinal))];

        // Assert
        missing.Should().BeEmpty(
            because: "each of these saves green and then loses work, hangs or builds the wrong trigger. Missing: " + string.Join(" | ", missing));
    }

    [Test]
    [Description("The operation and element examples of the message start section are valid JSON and use only the frozen contract: type messageStart with a block of one name.")]
    public void MessageStartExamples_ShouldParse_AndUseTheContract()
    {
        // Arrange
        string raw = ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), DetailsPath);
        string section = Regex.Match(raw, @"== Message start ==(?<body>.+?)\n== ", RegexOptions.Singleline).Groups["body"].Value;

        // Act
        string[] lines = [.. section.Split('\n').Select(line => line.Trim().TrimEnd(',')).Where(line => line.StartsWith('{'))];
        JsonElement[] examples = [.. lines.Select(line => JsonSerializer.Deserialize<JsonElement>(line))];
        JsonElement[] starts = [.. examples
            .Select(example => example.TryGetProperty("element", out JsonElement element) ? element : example)
            .Where(element => element.TryGetProperty("type", out _))];

        // Assert
        using (new AssertionScope())
        {
            examples.Should().HaveCount(6, because: "one element, two renames and the three operations of a replacement");
            starts.Should().HaveCount(2, because: "the build example and the one the replacement adds");
            foreach (JsonElement start in starts)
            {
                start.GetProperty("type").GetString().Should().Be("messageStart", because: "that is the build token");
                start.GetProperty("messageStart").EnumerateObject().Select(member => member.Name).Should().Equal(["name"],
                    because: "the block declares the name only, and an undeclared key is refused");
            }
        }
    }

    [Test]
    [Description("The read-back names the message start's buildType and block and forbids rebuilding a nested start as a top-level one, the parent guide and the routing map lead to the section, and the evidence separates measured facts from the ones only read or not run.")]
    public void MessageStart_ShouldBeReachable_AndReadBack()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();
        using JsonDocument source = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(repositoryRoot, "bundle-source.json")));
        string details = ReadCollapsed(DetailsPath);
        string guide = ReadCollapsed(ArticlePath);
        string routing = ReadCollapsed(ProcessGuideSet.ProcessRoutingPath);

        // Act
        string description = source.RootElement.GetProperty("resources").EnumerateArray()
            .Single(item => item.GetProperty("itemId").GetString() == DetailsItemId)
            .GetProperty("description").GetString()!;
        string evidence = Regex.Match(details, "Message start: runs in December 2026(?<body>.+)$").Groups["body"].Value;

        // Assert
        using (new AssertionScope())
        {
            details.Should().Contain("A message start reads `buildType` `messagestart` with `\"messageStart\": { \"name\": ... }`, which replays. A start the designer saved without a message reads `{}`, refused when sent back: give it a name.",
                because: "an agent must recognize the start it built and may send the block back");
            details.Should().Contain("One INSIDE an event sub-process has no `buildType`, only `message`: never rebuild it as a `messageStart`, which is another construct.",
                because: "a nested start rebuilt at the top level would mean something else");
            guide.Should().Contain("second start `messageStart`: `process-intermediate-events-details`",
                because: "the element catalog sends the reader to the parent guide, which must pass it on");
            routing.Should().Contain("for a message start (`messageStart`: a second branch of the SAME run, started by a throw; an e-mail, a chat or another process never starts it)",
                because: "a user who says \"start on a message\" usually means another trigger, and the routing row is read first");
            description.Should().StartWith("Owns the message start (messageStart, only when the create contract names it)",
                because: "the catalog of guides shows the gate before the article is opened");
            evidence.Should().Contain("Read from the platform source, not run:", because: "a fact nobody ran must not read as a measured one");
        }
    }

    private static string MessageStartSection(string collapsedDetails) =>
        Regex.Match(collapsedDetails, "== Message start ==(?<body>.+?)== ").Groups["body"].Value;

    private static string ReadCollapsed(string relativePath) =>
        Collapse(ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), relativePath));

    private static string Collapse(string text) => Regex.Replace(text, @"\s+", " ");
}
