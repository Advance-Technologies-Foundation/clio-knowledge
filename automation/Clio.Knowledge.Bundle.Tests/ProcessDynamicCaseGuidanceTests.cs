using System;
using System.Text.Json;
using System.Text.RegularExpressions;
using FluentAssertions;
using FluentAssertions.Execution;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Pins the <c>process-dynamic-case</c> guide: <c>create-dynamic-case</c>, a minimal dynamic case (DCM) from a lookup
/// column plus the record-page stage progress bar. Registered banner-less and ungated with no legacy route, routed from
/// <c>routing</c> on its own row and from its Pages block.
/// </summary>
/// <remarks>
/// TRIM ALARMS: each clause below is a rule the tool enforces or a run-time fact an agent cannot see from a successful
/// call - the order rule, the absent compile, the undo order and what is not supported. A reword that keeps the rule
/// updates the clause here; a trim that drops it is the failure these tests exist for.
/// </remarks>
[TestFixture]
public sealed class ProcessDynamicCaseGuidanceTests
{
    private const string ItemId = "process-dynamic-case";
    private const string ArticlePath = "guidance/mcp/guides/processes/dynamic-case.md";
    private const string ChangeItemId = "process-dynamic-case-change";
    private const string ChangeArticlePath = "guidance/mcp/guides/processes/dynamic-case-change.md";
    private const string ChangeDetailsArticlePath = "guidance/mcp/guides/processes/dynamic-case-change-details.md";
    private const string FiltersItemId = "process-dynamic-case-filters";
    private const string FiltersArticlePath = "guidance/mcp/guides/processes/dynamic-case-filters.md";
    private const string CaseVersionsItemId = "process-dynamic-case-versions";
    private const string CaseVersionsArticlePath = "guidance/mcp/guides/processes/dynamic-case-versions.md";
    private const string ModelingPath = "guidance/mcp/guides/processes/process-modeling.md";
    private const string VersionsPath = "guidance/mcp/guides/processes/versions.md";

    /// <summary>A clio version boundary: the release placeholder until the release, then the version it shipped in.</summary>
    private const string ClioVersion = @"(<[A-Z][A-Z0-9-]*TBD>|\d+(\.\d+){3})";

    private static string ReadCollapsed(string relativePath) =>
        Regex.Replace(ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), relativePath), @"\s+", " ");

    [Test]
    [Description("The guide is registered at its itemId path, required by the library, and routed from routing on its own row and from the Pages block.")]
    public void Resource_ShouldBeRegisteredAndRouted()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();
        using JsonDocument source = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(repositoryRoot, "bundle-source.json")));
        JsonElement requirements = source.RootElement.GetProperty("requirements");

        // Act
        JsonElement resource = source.RootElement.GetProperty("resources")
            .EnumerateArray()
            .Single(item => item.GetProperty("itemId").GetString() == ItemId);
        string routing = ReadCollapsedRoutingMap();
        string[] requiredUris = [.. requirements.GetProperty("resourceUris").EnumerateArray().Select(uri => uri.GetString()!)];
        string guide = ProcessGuideSet.Read(repositoryRoot, ArticlePath);

        // Assert
        using (new AssertionScope())
        {
            resource.GetProperty("sourcePath").GetString().Should().Be(ArticlePath,
                because: "the manifest must point at the article this fixture pins");
            resource.GetProperty("bundlePath").GetString().Should().Be($"resources/{ItemId}.md",
                because: "the flat resources folder names each article by its itemId");
            resource.GetProperty("role").GetString().Should().Be("guidance",
                because: "get-guidance serves only guidance resources");
            requirements.GetProperty("itemIds").EnumerateArray().Select(item => item.GetString())
                .Should().Contain(ItemId, because: "the library requires every guide it ships");
            requiredUris.Should().Contain(resource.GetProperty("uri").GetString(),
                because: "the requirement lists the canonical route next to the item id");
            resource.GetProperty("topicId").GetString().Should().Be("creatio.process-dynamic-case",
                because: "the topic is the stable cross-library identity of the guide");
            resource.TryGetProperty("requiredFeatures", out _).Should().BeFalse(
                because: "the tool ships ungated; a gated guide would be hidden while the tool answers");
            guide.Should().NotContain(ProcessGuideSet.SetBanner,
                because: "a banner obliges process-modeling to index the guide, and that article has no room left");
            ProcessGuideSet.GoLiveFloor.Should().NotContain(ItemId,
                because: "the floor holds only banner-carrying articles split out of process-modeling");
            Regex.Matches(routing, $"name={ItemId}\\b").Count.Should().BeGreaterThanOrEqualTo(2,
                because: "a stage lifecycle and a progress bar on a page both lead an agent here");
        }
    }

    [Test]
    [Description("The guide carries the rules an agent cannot see from a successful call: the clio version boundary, pass stages, the order source is reported, no compile or restart, undo only what the call created and in order, and what is not supported yet.")]
    public void Article_ShouldKeepTheRulesASuccessfulCallHides()
    {
        // Arrange & Act
        string guide = ReadCollapsed(ArticlePath);

        // Assert
        using (new AssertionScope())
        {
            guide.Should().Contain("create-dynamic-case", because: "the guide owns this tool");
            guide.Should().MatchRegex(
                @"Version boundary, before anything else: `create-dynamic-case` needs clio (<[A-Z][A-Z0-9-]*TBD>|\d+(\.\d+){3}) or later\. If `clio-run` answers `unknown tool` for it, the clio serving you is older: stop here",
                because: "a published guide reaches every clio, and an older one has no such tool to call");
            guide.IndexOf("Version boundary, before anything else", StringComparison.Ordinal).Should().BeLessThan(
                guide.IndexOf("== Answer the user from the tool ==", StringComparison.Ordinal),
                because: "an agent on an older clio must meet the boundary before it reads how to call the tool");
            guide.Should().Contain("pass `stages`", because: "only the caller knows the business order");
            guide.Should().Contain("orderSource", because: "the order used is always answered and must be relayed");
            guide.Should().Contain("NO compile and NO restart", because: "a case is interpreted; a compile only costs time");
            guide.Should().Contain("ONLY when the call answered `settings.status: created`",
                because: "deleting a reused settings row cascades away other cases' link rows");
            guide.Should().Contain("Steps 1-3 ONLY for a call whose `case.status` is `created`",
                because: "after already-present the case and its link row were never written by this call");
            guide.Should().Contain("Steps 4 and 5 follow `page.status` and `dependencies.status` alone",
                because: "a call that found the case can still have inserted the bar or added dependencies");
            guide.Should().Contain("ONLY when `dependencies.status` is `added` or `left-after-failure`; for `kept-for-leftovers` only after the leftovers are gone",
                because: "removed-after-failure dependencies are already gone, and kept ones still hold the leftovers");
            guide.Should().Contain("stop at the first failure",
                because: "a later step assumes the earlier ones took");
            guide.Should().Contain("Re-run the call with `dry-run: true` before anything else",
                because: "after a lost reply the case may exist; the tool's own message says the same, and a real re-run would create it unasked");
            guide.Should().Contain("KEEP this result's `dependencies.added`: no later result reports them",
                because: "a re-run finds the dependencies present and reports none added, so step 5 would never remove them");
            guide.Should().Contain("With `outcome: refused` nothing was written",
                because: "request-failed and page-append-rejected also follow a write, under unknown and created-page-failed");
            guide.Should().Contain("or one without its settings row or link row",
                because: "already-present needs the settings row and the link row too, not only the same stages");
            guide.Should().Contain("`saveOnChange` from `save-on-change` (default false)",
                because: "the bar keeps its own default, a click that only sets the field, unless the user asks for a save on click");
            guide.Should().Contain("on clio OLDER than 8.1.0.152 (8.1.0.151 and earlier have no `save-on-change`): do not ask and do not pass it",
                because: "an older clio always saves on a click, so offering the choice would promise a bar the user does not get");
            guide.Should().Contain("the bar's \"Save on change\" toggle in the page designer is the only way to change that",
                because: "on an older clio the toggle is the only lever");
            guide.Should().Contain("ask once before the call, naming what each choice means",
                because: "the save mode is the user's choice, and the default is the manual one");
            guide.Should().Contain("nothing that reacts to a saved record (processes started by the stage or the record change, rules on the saved data) runs until Save",
                because: "the user must know that without a save no automation reacts to the new stage");
            guide.Should().Contain("a click saves the whole record with any other unsaved edit, starts what reacts to the save, and a failed save reverts the stage",
                because: "the user must know what a save on click also saves and starts");
            guide.Should().Contain("Pass `save-on-change: true` only for the second",
                because: "the default needs no argument");
            guide.Should().Contain("When the dry run plans a bar (`page.status: planned`) and the user has not already said, ask once",
                because: "a choice asked for a page that already has a bar would not be applied");
            guide.Should().Contain("With `page.status: already-present` do not ask and do not pass it",
                because: "the call never rewrites a bar it found, so the question would promise a mode the user does not get");
            guide.Should().Contain("a stage click on a bar this call inserts saves the record at once",
                because: "on an older clio only the bar the call inserts saves on a click; an existing bar keeps its toggle");
            guide.Should().Contain("(8.1.0.151 and earlier: `saveOnChange: true`, `askUserToChangeSchema: false`, no `page.saveOnChange`)",
                because: "the record-page facts differ by clio version, and an older result has no page.saveOnChange");
            guide.Should().Contain("keeps its own mode: `save-on-change` does not change it, the toggle does",
                because: "the call never rewrites a bar it found, so the user's choice does not reach it");
            guide.Should().Contain("A page stored in the full form (every record page `create-app` makes) takes it too",
                because: "an agent that read the old refusal would otherwise skip the bar on every create-app page");
            guide.Should().Contain("Remedy: `add-progress-bar: false`, fix the page as the message says, then re-run the same call",
                because: "a page refusal is fixed on the page, and the re-run answers already-present for the case");
            guide.Should().Contain("MUST have the user's explicit agreement",
                because: "the undo tools delete live data and ask for no confirmation");
            guide.Should().Contain("ONLY when `page.status` is `inserted`",
                because: "after already-present the bar on the page is not this call's to remove");
            guide.Should().MatchRegex(
                @"1\. `delete-schema \{ schema-name: case\.schemaName, environment-name, remote: true \}` .* 2\. `remove-data-binding-row-db` on the `SysDcmSchemaInSettings` entry of `settings\.bindings`, package-name `case\.packageName`, key .* 3\. `remove-data-binding-row-db` on the `SysDcmSettings` entry of `settings\.bindings`, package-name `case\.packageName`, key .* 4\. ONLY when `page\.status` is `inserted`: remove the two inserted items .* `update-page` with `mode: replace` .* 5\. `remove-package-dependency` for each of `dependencies\.added`",
                because: "the case goes first as the server's own rollback does (an enabled case without its settings rows keeps starting and cannot be opened), delete-schema reaches an environment only with remote: true, remove-data-binding-row-db requires the package the server bound the rows to, append cannot remove the bar, and the dependencies go last");
            guide.Should().Contain("== Not supported yet ==", because: "an agent must not promise what only the case designer does");
            guide.Should().NotContain("Steps inside stages",
                because: "every step type and its conditions are added by changing the case, so none is listed as not supported (review of #365)");
            guide.Should().Contain("start condition other than one filter column",
                because: "several cases are split by one filter column only; any other start condition is the case designer's");
            guide.Should().Contain("A value left out of `stages` is not a stage",
                because: "a case may take some of the lookup's values, and a record holding another shows no current stage");
            guide.Should().Contain("a start condition other than one filter column or deleting a case other than by Undo (below).",
                because: "deletion beyond what the toolkit wrote is still the case designer's and the undo removes a case or a version this toolkit saved");
            guide.Should().NotContain("or changing its stage or filter column",
                because: "a column change is modify-dynamic-case's, owned by the filters guide and routed there");
            guide.Should().Contain("Steps 1-2 also remove an inactive version this toolkit saved (`version-created`, or a `failed-leftover` naming one), never the family root (every version's parent) or a member that runs cases.",
                because: "the versions guide sends a version's removal to these steps, while they were limited to a created case; the root is every version's parent, and a member that runs cases still carries records");
            guide.Should().NotContain("a new version of a case",
                because: "a version is made and switched by the change guide's tools now, so the guide must not send the user to the designer for it");
            guide.Should().Contain("changing an existing case: `process-dynamic-case-change`; its versions: `process-dynamic-case-versions`",
                because: "an agent reaching the create guide with a version request must find the guide that owns versions");
            guide.Should().NotContain("Part of the process guide set",
                because: "a banner would make process-modeling index the guide, which has no room");
        }
    }

    [Test]
    [Description("The guide makes an agent answer a stage question from a dry run, not from schema reads, and answer the cases the tool cannot do in user words: a field that is not a lookup, what is not supported, and the Save on change toggle.")]
    public void Article_ShouldMakeTheAgentAnswerFromTheTool()
    {
        // Arrange & Act
        string guide = ReadCollapsed(ArticlePath);

        // Assert
        using (new AssertionScope())
        {
            guide.Should().Contain("answer only after `describe-dynamic-case { entity-schema-name }` (read-only)",
                because: "agents answered from schema reads, which cannot see the object's case or case settings");
            guide.Should().Contain("only after the call with `dry-run: true` (it writes nothing)",
                because: "an older clio has no describe tool, and its dry run still sees the case");
            guide.Should().Contain("gets it CHANGED (\"Change an existing case\" in `process-dynamic-case-change`), never a second one unless the user splits its records by a filter",
                because: "on prompt 11 an agent changed nothing and did not say how a case is changed");
            guide.Should().Contain("When `clio-run` answers `unknown tool` for `describe-dynamic-case` (clio older than",
                because: "the agent needs the signal that tells an older clio apart, not only its version");
            guide.Should().Contain("A newer clio refuses both for an older CrtProcessBuilder, naming the version it needs: `install-process-builder` restarts the site, so only once the user approves it",
                because: "a newer clio floors describe and create at the package version its refusal names, so no dry run answers on an older package, and an install restarts the site");
            guide.Should().NotContain("get-tool-contract",
                because: "a version check through the contract index cost a large call, and clio-run's unknown-tool answer is the signal");
            guide.Should().Contain("in any editable package and WITHOUT `stages`",
                because: "a dry run in the object's read-only package is refused package-read-only before it reaches the case");
            guide.Should().Contain("WITHOUT `stages` (a stage list is checked before the object's case)",
                because: "a stage the lookup does not have is refused before case-exists and settings-conflict, hiding them");
            guide.Should().Contain("refusal IS the answer",
                because: "agents offered to rewrite the lookup values instead of relaying case-exists or settings-conflict");
            guide.Should().Contain("Never offer to rename, replace or add lookup values, or another column (an order column), to get around an existing case",
                because: "a new column or new values still meet the existing case");
            guide.Should().Contain("adding a value the user asked to make a stage is part of changing the case",
                because: "the change flow adds a missing lookup value, and the read-first rule must not forbid it");
            guide.Should().Contain("Stages need a field with a fixed list of values (a lookup)",
                because: "an agent asked a clarifying question instead of saying an amount cannot be stages");
            guide.Should().Contain("is not supported yet; the case designer does that",
                because: "an agent planned what only the case designer does instead of saying it is not supported");
            guide.Should().Contain("Name the toggle", because: "an agent answered the save question without the Save on change toggle");
            guide.IndexOf("== Answer the user from the tool ==", StringComparison.Ordinal).Should().BeLessThan(
                guide.IndexOf("== Before the call ==", StringComparison.Ordinal),
                because: "these answers come before any call is planned, so they lead the guide");
        }
    }

    [Test]
    [Description("The change guide sends an agent to describe and dry-run before changing an existing case, never lets it confirm running cases or move records on its own, keeps enabled a call of its own, and names the remedy of every refusal and outcome.")]
    public void Article_ShouldGuideAChangeToAnExistingCase()
    {
        // Arrange & Act
        string guide = ReadCollapsed(ChangeArticlePath);
        string createGuide = ReadCollapsed(ArticlePath);
        string filters = ReadCollapsed(FiltersArticlePath);
        string details = ReadCollapsed(ChangeDetailsArticlePath);

        // Assert
        using (new AssertionScope())
        {
            guide.Should().MatchRegex(
                $@"Version boundary, before anything else: `describe-dynamic-case` and `modify-dynamic-case` need clio {ClioVersion} or later\. If `clio-run` answers `unknown tool` for `describe-dynamic-case`, the clio serving you is older: stop here",
                because: "the tools ship with a clio release, and the guide publishes to every clio at once");
            guide.IndexOf("Version boundary, before anything else", StringComparison.Ordinal).Should().BeLessThan(
                guide.IndexOf("== Change an existing case ==", StringComparison.Ordinal),
                because: "an agent on an older clio must meet the boundary before it reads how to call the tools");
            guide.Should().Contain("They also need a recent CrtProcessBuilder on the environment: clio refuses an older one, naming the version it needs",
                because: "the tools refuse an older package although the clio has them; the clio names the floor it needs, so a released clio is never told to need a package it cannot install");
            guide.Should().NotContain("1.6.6.217",
                because: "only the version tools need 1.6.6.217, and their floor lives in process-dynamic-case-versions");
            guide.Should().Contain("`process-builder-without-case-change`",
                because: "clio names this code, and the guide that owns describe and modify must give its remedy");
            createGuide.Should().Contain("Its twin for describe and modify, `process-builder-without-case-change`: `process-dynamic-case-change`",
                because: "the refusal of describe and modify is answered by the guide that owns them");
            details.Should().Contain("its describe has no `records` (absent is not 0), and removing a stage that records hold is not refused: count them with the data tools and ask the user first",
                because: "a clio of 8.1.0.153 has describe and reaches the details guide by name, so the precondition of a stage removal stays where that clio can read it; it moved there for the change guide's inline budget");
            guide.Should().Contain("older clio (no `confirm-value-rename`) does not refuse removing a stage records hold: count them, ask first; it renames only the case stage: do not offer a rename; the rest: `process-dynamic-case-change-details`",
                because: "a destructive precondition stays next to the instruction it guards; the rest of the older-clio rules moved to the details guide");
            details.Should().Contain("`caption` renames only the case stage (do not offer it; to rename one, update clio)",
                because: "an older clio renames only the stage, so the agent must not offer a rename there");
            filters.Should().NotContain("absent is not 0",
                because: "the older-clio rules have one owner, the change guide and its details");
            filters.Should().NotContain("1.6.6.179",
                because: "the stale package floor moved back to the change guide and was raised there");
            guide.Should().Contain("`packageReadOnly: true` (the package is not editable): a change to its stages, captions or filter goes straight to a new version",
                because: "a run spent a refused in-place dry run on a case describe had already shown as read-only");
            guide.Should().Contain("MUST read `process-dynamic-case-filters` first: a FIRST filter sets the object's filter column (only a column change clears it), and every case of the object then needs a filter; say so before the yes",
                because: "a split must not separate the irreversible first filter from its precondition");
            createGuide.Should().Contain("`process-builder-without-case-change`",
                because: "an agent that meets the code beside process-builder-without-build-case must find where it is answered");
            guide.Should().Contain("`describe-dynamic-case { environment-name, entity-schema-name | case-name | case-uid }` (read-only)",
                because: "the agent reads the case before it plans a change");
            guide.Should().Contain("the top-level `caption` renames the CASE",
                because: "the top-level caption renames the case; only an item's caption renames a stage");
            guide.Should().Contain("`{\"value\":\"Rejected\",\"group\":\"Approved\",\"successful\":false}`",
                because: "an item is keyed by value, and one example shows the shape the tool takes");
            guide.Should().Contain("an item's `caption` renames the stage AND its lookup value, as the case designer does (the bar shows the value's name): the lookup's value is renamed WHEREVER it is used",
                because: "the bar and the designer show the value's name, so a stage renamed alone is shown nowhere (dev testing A6)");
            guide.Should().MatchRegex(
                $@"From CrtProcessBuilder 1\.6\.6\.238 \(clio {ClioVersion}\) the value is also bound into the case's package, which carries the new name unless a note or warning says otherwise\. Dry-run a rename first: relay as written its binding notes before the yes, then the confirmed call's notes and warnings AGAIN, in full: whole binding names, value counts, install-type changes, every other package shipping it\. File design mode: follow `data-bindings` before committing and any `pkg-to-db`\. Another value of this lookup renamed before: `process-dynamic-case-change-details`\.",
                because: "manual QA on 1.15.288: agents dropped a binding's install-type reset, another package that ships the value and the count of values re-saved from their answers, so the rule names what is kept, before the yes and after; QA on 1.15.292: agents relayed the preview in full but shortened a binding name and dropped an install-type reset after the confirmed call, so the result's notes are relayed again in full; a rename refused for its confirmation carries no binding notes and a dry run reports would-be warnings as notes, so the rename is dry-run first; the new name travels unless a note or warning says otherwise (a kept install type, a skipped, blocked or failed binding, another package forcing the name); CrtProcessBuilder 1.6.6.238 binds a renamed value into the saved case's package forcing the display column (StageValueBinder); a kept install type, another package's forced binding or a failed bind come as notes or warnings, and in file design mode the binding is in the database only, lost to a pkg-to-db before the export (CaseNotes.FileDesignModeBinding)");
            ReadCollapsed(ChangeDetailsArticlePath).Should().Contain("An earlier rename is not bound, and a later designer rename in that lookup and package rebinds unforced, dropping the other values: rename each, that one too, away and back.",
                because: "a retry with the same caption answers unchanged and binds nothing (CaseModifyHandler), so an earlier rename is never bound by the toolkit (no backfill); a designer save binds only changed rows and forces no column, so it is no workaround; the case designer's next save of a changed row of the same lookup in the same package replaces the rows and resets the force-update flags to none, the value it renamed too (ADR 0011, Consequences)");
            guide.Should().Contain("`dependencies-missing`: `add-package-dependency` after the yes, or keep the caption.",
                because: "a rename in a case whose package does not reach the lookup's package is refused before any write, since its binding could not install there; modify-dynamic-case has no argument that adds a dependency, add-package-dependency does (package-dependencies)");
            guide.Should().Contain("`value-rename-confirmation-required` (a caption renames the lookup's value wherever it is used) -> `confirm-value-rename: true`",
                because: "a value rename shows on every record of the object, so the user agrees first");
            guide.Should().Contain("`stage-records-confirmation-required` (records hold a removed stage's value: all keep their data; those without a running case show no current stage while the case is enabled, and no bar of it while it is disabled (another enabled case they fit shows its own); one whose case runs keeps its version while it runs",
                because: "measured: a record with no running case shows the bar with no current stage while the case is enabled (dev testing A13) and no bar of it while it is disabled (round 4, M2), and a running case keeps showing its own version; that another enabled case the record fits draws its own bar follows from the bar's source rule (the record's running case draws it) and was not measured");
            guide.Should().Contain("`records` (the records holding its value, finished cases included)",
                because: "describe counts the records per stage, so the agent can tell the user before a removal");
            guide.Should().Contain("add it with the data tools first, only after the user agreed to that new value, never unasked",
                because: "a new lookup value shows in every record's choice list");
            guide.Should().Contain("`color` (`#RRGGBB`) recolours the stage",
                because: "the colour is changed through the tool, not left to the designer");
            details.Should().Contain("An older clio (no `confirm-value-rename`) works the older way",
                because: "a knowledge release reaches every clio at once, and an older one renames only the stage and refuses no removal");
            guide.Should().Contain("a stage left out is REMOVED",
                because: "stages is the whole new list, and a dropped item removes a stage");
            guide.Should().Contain("so this changes the case, it does not get around it",
                because: "adding a missing value the user asked for is part of the change, still after their yes");
            guide.Should().Contain("First `dry-run: true`: show the user `diff` and the notes, write only after their yes",
                because: "agents answered about existing cases without a dry run and missed what would change");
            guide.Should().Contain("confirm-running-instances?, confirm-stage-records?, confirm-value-rename?, confirm-all-records?, dry-run }",
                because: "an agent builds its call from the signature, so every flag the tool takes is listed there");
            ReadCollapsed(ChangeDetailsArticlePath).Should().Contain("`invalid-request` for `enabled` on a case that is not the active version (name the active one the message gives)",
                because: "a member that is not active is changed in place now, and only enabled, which belongs to the whole family, is refused naming the active one");
            guide.Should().NotContain("a new version is not supported yet",
                because: "package-read-only has a remedy now: the change as a new version in an editable package");
            guide.Should().Contain("`package-read-only` (the case's package is not editable: offer the change as a new version in an editable package",
                because: "the package's refusal text points at modify-dynamic-case-as-new-version, and the guide gives the same remedy");
            guide.Should().Contain("or, after their yes, make the change as a new version (read `process-dynamic-case-versions` first): running cases keep the version they started on",
                because: "a version has no stage-in-use refusal, since running cases stay on the version they started on");
            guide.Should().Contain("pass each flag only after they say yes to it, NEVER on your own",
                because: "every confirmation flag stands for the user's own yes");
            guide.Should().Contain("new records start no case of it (one that fits another enabled case of the object starts that one)",
                because: "a disabled case starts nothing, but a record that fits another enabled case of the object starts that case");
            guide.Should().Contain("its running cases continue, unless another case of the object stays enabled: then each is CANCELLED at its record's next change of the stage or filter column, and the record starts the enabled case it fits, or none",
                because: "measured: the platform cancels a disabled case's running instances when another case of the object is enabled, at a change of the stage column (dev testing X7, round 4 M3) and of the filter column (round 5 M4, 2026-11-26), and the record then starts the enabled case it fits (M4) or none (M3)");
            guide.Should().Contain("goes ALONE (`invalid-request` otherwise)",
                because: "switching a case on or off is a save of its own");
            guide.Should().Contain("`filter-overlap`; ask the user whether to disable that case first or keep this one disabled",
                because: "the platform would start both enabled cases, and which one runs is the user's choice");
            guide.Should().Contain("`settings-conflict` on re-enabling",
                because: "the package checks the settings row before it enables a case");
            guide.Should().Contain("Re-enabling next to another enabled case that would start for the same records: `case-exists` or `filter-overlap`",
                because: "a re-enabled case meets the same coexistence rules as a new one, filters included");
            guide.Should().Contain("A case without a filter while the cases are split by a column: `filter-required` (give it a filter first)",
                because: "re-enabling a case without a filter is refused while the settings row names a filter column");
            guide.Should().Contain("they move them to another stage or wait until the cases end - never change records' stage on your own",
                because: "moving records writes business data and starts what reacts to the save; a stage that holds records is never removed");
            guide.Should().Contain("`failed-leftover`: relay its `leftovers`",
                because: "only the result names what the server could not put back");
            guide.Should().Contain("describe the case before retrying",
                because: "after a lost reply the change may already be written");
            createGuide.Should().Contain("change that case instead (`modify-dynamic-case`)",
                because: "case-exists now has a remedy");
            createGuide.Should().Contain("`successful: false` (final group only",
                because: "only the final group can end a case as unsuccessful, as in the case designer");
            createGuide.Should().MatchRegex($@"GROUPS \(clio {ClioVersion}\+ with CrtProcessBuilder 1\.6\.6\.179\+",
                because: "an older clio or package refuses group and successful on create");
            createGuide.Should().Contain("has no stage until the case is changed (`process-dynamic-case-change`)",
                because: "modify-dynamic-case can add a value the lookup gained later");
        }
    }

    [Test]
    [Description("The change guide is registered, required and routed on its own row, and its catalog entry leads with its version boundary; GuidanceInlineReplyBudgetTests measures both case guides as split articles.")]
    public void ChangeGuide_ShouldBeRegisteredAndRouted()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();
        using JsonDocument source = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(repositoryRoot, "bundle-source.json")));
        JsonElement requirements = source.RootElement.GetProperty("requirements");

        // Act
        JsonElement[] resources = [.. source.RootElement.GetProperty("resources").EnumerateArray()];
        JsonElement resource = resources.Single(item => item.GetProperty("itemId").GetString() == ChangeItemId);
        JsonElement createResource = resources.Single(item => item.GetProperty("itemId").GetString() == ItemId);
        string routing = ReadCollapsedRoutingMap();
        string createGuide = ReadCollapsed(ArticlePath);

        // Assert
        using (new AssertionScope())
        {
            resource.GetProperty("sourcePath").GetString().Should().Be(ChangeArticlePath,
                because: "the manifest must point at the article this fixture pins");
            resource.GetProperty("bundlePath").GetString().Should().Be($"resources/{ChangeItemId}.md",
                because: "the flat resources folder names each article by its itemId");
            resource.GetProperty("topicId").GetString().Should().Be($"creatio.{ChangeItemId}",
                because: "the topic is the stable cross-library identity of the guide");
            requirements.GetProperty("itemIds").EnumerateArray().Select(item => item.GetString())
                .Should().Contain(ChangeItemId, because: "the library requires every guide it ships");
            resource.GetProperty("description").GetString().Should().MatchRegex($@"^Needs clio {ClioVersion} or later",
                because: "the get-guidance catalog shows the boundary before the article is opened");
            createResource.GetProperty("description").GetString().Should().Contain(ChangeItemId,
                because: "the catalog entry of the create guide must not advertise only create");
            routing.Should().Contain("a case: read or change stages, disable/enable it",
                because: "a change request read both case guides after the words naming what a change touches were dropped");
            routing.Should().Contain($"disable/enable it -> name={ChangeItemId}; switch versions -> name={CaseVersionsItemId}; change as a new version: both in one message;",
                because: "a case version request must reach the case guide, not the process version row; a switch needs only the versions guide, and a run that made a change as a new version read the second guide in a call of its own");
            resource.GetProperty("description").GetString().Should().NotContain("names the conflicting case",
                because: "settings-conflict and other refusals of the switch name no other case");
            resource.GetProperty("description").GetString().Should().Contain("(set-active-dynamic-case-version): process-dynamic-case-versions",
                because: "a version request that reaches the change guide's catalog entry must find the version tools and the guide that owns them");
            routing.Should().Contain($"send filter, remove-filter or deactivate-unfiltered, or split by type (B2B/B2C) -> name={FiltersItemId}",
                because: "a request for different stages per type must reach the guide that owns filters, and a run read it for a stage change that sent no filter");
            routing.Should().Contain("DCM: first describe-dynamic-case, even if unsure one exists (pass the user's word for the object, `find-entity-schema` if not found). None, or only asked about -> name=process-dynamic-case",
                because: "change and disable requests matched both rows and took a hop through the create guide, a run that could not tell whether a case existed read the create guide too, and a run searched find-entity-schema before describing by the user's word, then described every match");
            resource.GetProperty("description").GetString().Should().Contain(
                "the steps inside a stage (Perform task, approval, open edit page, sub-process, send email, change access rights) and their conditions",
                because: "an agent picks the guide from the catalog, so the entry names the steps it owns (review of #365)");
            Regex.Matches(routing, $"name={ChangeItemId}\\b").Count.Should().BeGreaterThanOrEqualTo(1,
                because: "routing is what an agent reads first");
            createGuide.Should().Contain($"`{ChangeItemId}`", because: "the create guide hands changes and filters over");
        }
    }

    [Test]
    [Description("The filters guide is registered, required and routed, its catalog entry leads with its version boundary, and the change guide sends filter work to it instead of carrying the rules itself.")]
    public void FiltersGuide_ShouldBeRegisteredAndRouted()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();
        using JsonDocument source = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(repositoryRoot, "bundle-source.json")));
        JsonElement requirements = source.RootElement.GetProperty("requirements");

        // Act
        JsonElement resource = source.RootElement.GetProperty("resources")
            .EnumerateArray()
            .Single(item => item.GetProperty("itemId").GetString() == FiltersItemId);
        string[] requiredUris = [.. requirements.GetProperty("resourceUris").EnumerateArray().Select(uri => uri.GetString()!)];
        string routing = ReadCollapsedRoutingMap();
        string changeGuide = ReadCollapsed(ChangeArticlePath);
        string filters = ReadCollapsed(FiltersArticlePath);
        string guide = ProcessGuideSet.Read(repositoryRoot, FiltersArticlePath);

        // Assert
        using (new AssertionScope())
        {
            resource.GetProperty("sourcePath").GetString().Should().Be(FiltersArticlePath,
                because: "the manifest must point at the article this fixture pins");
            resource.GetProperty("bundlePath").GetString().Should().Be($"resources/{FiltersItemId}.md",
                because: "the flat resources folder names each article by its itemId");
            resource.GetProperty("topicId").GetString().Should().Be($"creatio.{FiltersItemId}",
                because: "the topic is the stable cross-library identity of the guide");
            resource.GetProperty("role").GetString().Should().Be("guidance",
                because: "get-guidance serves only guidance resources");
            resource.TryGetProperty("requiredFeatures", out _).Should().BeFalse(
                because: "the filter tools ship ungated; a gated guide would be hidden while the tools answer");
            requirements.GetProperty("itemIds").EnumerateArray().Select(item => item.GetString())
                .Should().Contain(FiltersItemId, because: "the library requires every guide it ships");
            requiredUris.Should().Contain(resource.GetProperty("uri").GetString(),
                because: "the requirement lists the canonical route next to the item id");
            resource.GetProperty("description").GetString().Should().MatchRegex($@"^Needs clio {ClioVersion} or later\.",
                because: "the get-guidance catalog shows the boundary of the filter arguments before the article is opened");
            guide.Should().NotContain(ProcessGuideSet.SetBanner,
                because: "a banner obliges process-modeling to index the guide, and that article has no room left");
            Regex.Matches(routing, $"name={FiltersItemId}\\b").Count.Should().BeGreaterThanOrEqualTo(1,
                because: "every process article is named in routing, and a split request goes straight to its owner");
            changeGuide.Should().Contain($"read `{FiltersItemId}` first",
                because: "the change guide every case run reads points at the filter rules it no longer carries");
            changeGuide.Should().Contain($"Sending `filter`, `remove-filter` or `deactivate-unfiltered`, or splitting an object's records into cases by a lookup column (B2B and B2C orders with stages of their own): read `{FiltersItemId}` first; a stage change on one of several filtered cases does not need it.",
                because: "a run read the filters guide for a stage change that sent no filter, so the trigger is the action, not the object having filtered cases");
            changeGuide.Should().Contain($"A refusal of these tools whose fix changes a filter: relay it, the user picks the fix, then read `{FiltersItemId}` before that fix's dry run",
                because: "a run met 'read the filters guide first' in the scope and 'relay the refusal' in the step, so the scope names the one order: relay, the user's pick, the read, the dry run");
            ReadCollapsed(CaseVersionsArticlePath).Should().Contain($"relay it without describing again, and the user picks the fix; for one that changes a filter, read `{FiltersItemId}` before its dry run",
                because: "the switch step names the same order as the scope, so neither line can be read as reading the filters guide before the refusal is relayed");
            changeGuide.Should().NotContain("a filter refusal whose remedy is a filter change: read",
                because: "that scope line told the agent to read the filters guide before relaying the refusal");
            resource.GetProperty("description").GetString().Should().Contain("or, for another filter refusal, after relaying it and once the user picks a filter change, before its dry run",
                because: "the catalog entry names the same order as the change guide, and keeps the read before the first answer that create's unfiltered-case-exists needs");
            resource.GetProperty("description").GetString().Should().Contain("before the first answer to create-dynamic-case's unfiltered-case-exists",
                because: "the filters guide's first answer to that refusal offers the case designer's two ways, each with its dry run, so it is read before that answer");
            changeGuide.Should().NotContain("== Several cases on one object ==",
                because: "the filter rules have one owner, so they cannot drift apart");
            filters.Should().Contain("Split out of `process-dynamic-case-change`",
                because: "the split article names the entry point that owns describing, changing and every confirmation");
        }
    }

    [Test]
    [Description("The versions guide is registered, required and routed on the change row, its catalog entry leads with its version and package boundary, and the change guide sends version work to it instead of carrying the rules itself.")]
    public void VersionsGuide_ShouldBeRegisteredAndRouted()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();
        using JsonDocument source = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(repositoryRoot, "bundle-source.json")));
        JsonElement requirements = source.RootElement.GetProperty("requirements");

        // Act
        JsonElement resource = source.RootElement.GetProperty("resources")
            .EnumerateArray()
            .Single(item => item.GetProperty("itemId").GetString() == CaseVersionsItemId);
        string[] requiredUris = [.. requirements.GetProperty("resourceUris").EnumerateArray().Select(uri => uri.GetString()!)];
        string routing = ReadCollapsedRoutingMap();
        string changeGuide = ReadCollapsed(ChangeArticlePath);
        string versions = ReadCollapsed(CaseVersionsArticlePath);
        string guide = ProcessGuideSet.Read(repositoryRoot, CaseVersionsArticlePath);
        string description = resource.GetProperty("description").GetString()!;

        // Assert
        using (new AssertionScope())
        {
            resource.GetProperty("sourcePath").GetString().Should().Be(CaseVersionsArticlePath,
                because: "the manifest must point at the article this fixture pins");
            resource.GetProperty("bundlePath").GetString().Should().Be($"resources/{CaseVersionsItemId}.md",
                because: "the flat resources folder names each article by its itemId");
            resource.GetProperty("topicId").GetString().Should().Be($"creatio.{CaseVersionsItemId}",
                because: "the topic is the stable cross-library identity of the guide");
            resource.GetProperty("role").GetString().Should().Be("guidance",
                because: "get-guidance serves only guidance resources");
            resource.TryGetProperty("requiredFeatures", out _).Should().BeFalse(
                because: "the version tools ship ungated; a gated guide would be hidden while the tools answer");
            requirements.GetProperty("itemIds").EnumerateArray().Select(item => item.GetString())
                .Should().Contain(CaseVersionsItemId, because: "the library requires every guide it ships");
            requiredUris.Should().Contain(resource.GetProperty("uri").GetString(),
                because: "the requirement lists the canonical route next to the item id");
            description.Should().MatchRegex($@"^Needs clio {ClioVersion} or later with CrtProcessBuilder 1.6.6.217 or later\.",
                because: "the get-guidance catalog shows the boundary of the version tools before the article is opened");
            description.Should().Contain("modify-dynamic-case-as-new-version",
                because: "the catalog entry must show that the guide owns the new-version tool");
            description.Should().Contain("set-active-dynamic-case-version",
                because: "the catalog entry must show that the guide owns the switch");
            guide.Should().NotContain(ProcessGuideSet.SetBanner,
                because: "a banner obliges process-modeling to index the guide, and that article has no room left");
            routing.Should().Contain($"switch versions -> name={CaseVersionsItemId}",
                because: "routing names every process article, so version work goes straight to the guide that owns it");
            changeGuide.Should().Contain($"Switch the active version: `{CaseVersionsItemId}` alone; make the change as a new version: read that guide together with this one, in one message.",
                because: "the change guide points at the version rules it no longer carries, in the same reading order as routing and the versions scope");
            changeGuide.Should().Contain($"goes straight to a new version (`{CaseVersionsItemId}`), never through step 2",
                because: "a read-only package is answered by a version, and the agent must find the guide that makes one");
            changeGuide.Should().Contain($"offer the change as a new version in an editable package, `{CaseVersionsItemId}`",
                because: "package-read-only is answered by a version in an editable package");
            changeGuide.Should().NotContain("modify-dynamic-case-as-new-version {",
                because: "the version tools have one owner, so their signatures are not repeated in the change guide");
            versions.Should().Contain("Split out of `process-dynamic-case-change`",
                because: "the split article names the entry point that owns describing, changing and every confirmation");
            versions.Should().Contain("with the shapes and the confirmations of `modify-dynamic-case` (`process-dynamic-case-change`;",
                because: "the version tool takes modify's shapes and confirmations, which the change guide owns");
            versions.Should().Contain("`stages` is the WHOLE new list, as there: send every stage, a renamed one too; a stage left out is removed.",
                because: "a run sent only the renamed stage to the new-version call after the WHOLE-list rule moved out of the guide it read for that call");
            versions.Should().Contain("A switch of the active version needs nothing from it; a change made as a new version needs both articles: read them together, in one message.",
                because: "the scope said to read the change guide first while routing sends a switch straight here, and a change made as a new version read the second guide in a call of its own");
            versions.Should().NotContain("`modify-dynamic-case`; read it first",
                because: "a switch needs nothing from the change guide, so the scope names no reading order that routing contradicts");
            description.Should().Contain("switches its active version (this guide alone) or a change is made as a new version (together with process-dynamic-case-change, in one message)",
                because: "the catalog entry names the same reading order as routing and the scope");
        }
    }

    [Test]
    [Description("A request to switch an object's status flow to a new version reaches the case guide, not the process version guides: a run read process-versions and the library view before it found the case.")]
    public void CaseVersionWording_ShouldNotRouteToProcessVersions()
    {
        // Arrange & Act
        string routing = ReadCollapsedRoutingMap();
        string versions = ReadCollapsed(VersionsPath);

        // Assert
        using (new AssertionScope())
        {
            routing.Should().Contain("which one runs (not a DCM: first row), or editing or launching ANY existing process",
                because: "the process version row matched \"switch orders to the new flow\" and sent the agent to the process version model");
            ProcessGuideSet.ReadRoutingMap(ProcessGuideSet.FindRepositoryRoot()).Split('\n').Single(line => line.Contains("which VERSION of a process")).Should().NotContain(CaseVersionsItemId,
                because: "a run read process-versions after the exclusion in its row named process-dynamic-case-versions, a name that reads as a sub-guide of process-versions");
            versions.Should().Contain($"Versions of a dynamic case (an object's stages or status flow) are not here: `{CaseVersionsItemId}`.",
                because: "an agent that reached the process version guide anyway is sent back at its first lines");
        }
    }

    [Test]
    [Description("A request about the order or outcomes of an object's status values reaches the case without the word \"stage\": a stand run had one agent draw a diagram and another add an order column to the lookup instead of reading the case.")]
    public void StatusFlowWording_ShouldRouteToTheCase()
    {
        // Arrange & Act
        string guide = ReadCollapsed(ArticlePath);
        string routing = ReadCollapsedRoutingMap();

        // Assert
        using (new AssertionScope())
        {
            routing.Should().Contain("or the order records move through its status values / how that flow ends (no \"stage\" needed; not the sort order of a lookup in lists or dropdowns)",
                because: "routing is what an agent reads first, the failing prompts never said stage, and sorting a lookup in a list is not a case");
            routing.Should().Contain("pass the user's word for the object, `find-entity-schema` if not found",
                because: "the package resolves a unique caption and lists candidates, so a schema-name search first only costs calls; it stays the fallback for an older package");
            guide.Should().Contain("the order records move through status values or how that flow ends (not a lookup's sort order in lists or dropdowns)",
                because: "the scope names the wording that belongs to a case, and the one that does not");
            guide.Should().Contain("stages or status flow (\"ends Approved or Rejected\", \"move X before Y\")",
                because: "the read-first rule covers the two prompts that failed");
        }
    }

    [Test]
    [Description("process-modeling no longer lists DCM among the schemas that carry their own compile obligations: a case is interpreted.")]
    public void ProcessModeling_ShouldNotClaimACaseNeedsACompile()
    {
        // Arrange & Act
        string modeling = ReadCollapsed(ModelingPath);

        // Assert
        modeling.Should().NotContain("DCM",
            because: "the compile-obligation list sent agents to compile after creating a case, wherever DCM stands in it");
    }

    [Test]
    [Description("The filters guide carries the rules of several cases on one object: one filter column, no shared value, the designer's two ways from one unfiltered case and deactivate-unfiltered only after the user's choice, the refusals with remove-filter, the edit right, values no case is for, and what a filter or a disabled case does to running cases and the bar.")]
    public void FiltersGuide_ShouldCarryTheRulesOfSeveralCases()
    {
        // Arrange & Act
        string guide = ReadCollapsed(FiltersArticlePath);
        int boundary = guide.IndexOf("== Several cases on one object == - Needs clio 8.1.0.154 or later", StringComparison.Ordinal);

        // Assert
        using (new AssertionScope())
        {
            boundary.Should().BeGreaterThanOrEqualTo(0,
                because: "the filter arguments ship with clio 8.1.0.154, and the boundary leads the section it gates");
            boundary.Should().BeLessThan(guide.IndexOf("The platform starts EVERY enabled case", StringComparison.Ordinal),
                because: "an agent on an older clio must meet the boundary before it reads how to split the cases");
            guide.Should().Contain("If the `modify-dynamic-case` contract (`get-tool-contract`) does not list `filter`, the clio serving you is older and has no `filter`, `remove-filter` or `deactivate-unfiltered`: do not send them; tell the user to update clio",
                because: "the boundary says how to tell an older clio and what to do, and an argument is told apart by the contract");
            guide.Should().NotContain("== An older clio or CrtProcessBuilder ==",
                because: "an older clio's guards stay in the change guide, which that clio can read; its rare rules are in the details guide");
            guide.Should().MatchRegex(
                $@"From CrtProcessBuilder 1\.6\.6\.238 \(clio {ClioVersion}\) a call that sets the filter column also saves the settings row's package binding again with `Filters` updated on install: in every editable package that carries the row, or, when none does, as `SysDcmSettings_<id>` in the case's package\. `settings\.bindings` and the notes name it \(a dry run: what it would save\)\. Relay EVERY binding note and warning as written, the dry run's before the yes and the confirmed call's AGAIN in full after it, even if already said, naming each binding whole and its package \(`SysDcmSettings_<id>` when it is new\) \(one may say that installing the package sets this filter column for every case of the object there\); a failed binding keeps the change and is not retried by sending the call again: do what its warning says\. In file design mode follow `data-bindings` before committing and any `pkg-to-db`\. On `modify-dynamic-case`, `dependencies-missing` \(the case's package does not reach `SysDcmSettings`\): `add-package-dependency` only after the user's yes\.",
                because: "manual QA on 1.15.288: agents left the settings row's binding unnamed in the preview and the answer; CrtProcessBuilder 1.6.6.238 saves the SysDcmSettings row's bindings again after a filter-column write, forcing Filters only (SettingsRowRebinder), so an install no longer reverts the target's filter column; a failure is a warning that keeps the change, and a resent call no longer sets the column so it binds nothing; create adds missing dependencies itself unless told not to (process-dynamic-case)");
            guide.Should().Contain("The platform starts EVERY enabled case whose filter matches a new record",
                because: "that is why two cases must never share a value");
            guide.Should().Contain("split by ONE lookup column, the filter column (never the stage column)",
                because: "the bar binds one filter column per object, as the designer allows");
            guide.Should().Contain("`filter: {column, empty: true}`", because: "records with an empty column can have a case too");
            guide.Should().Contain("`stages` takes any 2 to 20 values of the stage lookup",
                because: "each type has stages of its own");
            guide.Should().Contain("a filtered `create-dynamic-case` is refused `unfiltered-case-exists`",
                because: "the package refuses a filtered case next to an enabled case without one, before any write");
            guide.Should().Contain("In the FIRST answer, before any write, offer the case designer's two ways, each with its dry run, and let the user choose",
                because: "turning the existing case off changes which case new records start; the user decides");
            guide.Should().Contain("(1) keep the existing stages for some values: `modify-dynamic-case { filter }` on that case, then `create-dynamic-case { filter, stages }` for the others; nothing is disabled",
                because: "the designer's first way keeps the existing case for its values and disables nothing");
            guide.Should().Contain("disables that case: new records start only the filtered cases, and each running case of it is CANCELLED at its record's next change of the stage or filter column",
                because: "measured on a stand: after deactivate-unfiltered both running cases of the disabled case were Canceled at their record's next status change, and a change of the filter column alone cancels such a case too (round 5, M4, 2026-11-26)");
            guide.Should().NotContain("next status change",
                because: "a change of the filter column cancels the disabled case's running instance before any status change (round 5, M4, 2026-11-26)");
            guide.Should().Contain("its records start no case, and one without a running case shows no stage bar",
                because: "measured: a record still running a case of a disabled family keeps that case's bar (round 4, M2 control)");
            guide.Should().Contain("A record whose filter value changes keeps its case while that case is enabled",
                because: "measured: a filter-value change cancels a disabled case's running instance when another case of the object is enabled (round 5, M4, 2026-11-26), while an enabled case keeps running");
            guide.Should().Contain("starts the filtered case its value fits, in its current status, or none",
                because: "measured: the B2B record started the B2B case at its new status, the B2C record was left without a case");
            guide.Should().Contain("Say so, with the running count from describe, before the user chooses",
                because: "the user loses those running cases, so the choice of way (2) must be informed");
            guide.Should().Contain("Pass `deactivate-unfiltered` ONLY after the user chose (2), never on your own",
                because: "it disables the case every new record of the object starts today");
            guide.Should().Contain("Undoing (2) (the undo in `process-dynamic-case`) also re-enables that case (cancelled cases stay cancelled): `modify-dynamic-case { enabled: true }`, alone, after the user's yes",
                because: "removing the new case alone would leave the case it disabled switched off");
            guide.Should().Contain("so a case without a filter is then refused `filter-required`: offer it a filter first",
                because: "the filter column the create set stays on the settings row; only a column change clears it");
            guide.Should().Contain("Refusals, all before anything is written",
                because: "a refused filter call writes nothing, so it is safe to correct and repeat");
            guide.Should().Contain("`filter-overlap` (another enabled case has one of these values",
                because: "one record never starts two cases");
            guide.Should().Contain("`filter-required` (the cases are split by a column",
                because: "a case without a filter would start for every record next to them");
            guide.Should().Contain("`remove-filter: true` removes the case's filter, but only where the settings row names no filter column",
                because: "removing the last filter column is not supported yet, so remove-filter cannot merge split cases back");
            guide.Should().Contain("it is refused `filter-required`, so do not offer it",
                because: "every filter these tools set also sets the filter column, so the agent must not offer a removal that is always refused");
            guide.Should().Contain("with `filter`: `invalid-request`",
                because: "clio refuses a call that sends a filter and removes it at once");
            guide.Should().Contain("`filter-column-invalid` (not a lookup column of the object, or the stage column)",
                because: "the filter column must be a lookup of the object other than the stage column");
            guide.Should().Contain("right to edit `SysDcmSettings` records",
                because: "the first filter sets the filter column on the case settings with the caller's rights");
            guide.Should().Contain("There is no catch-all case",
                because: "records of a value no case is for start no case, and one without a running case shows no bar");
            guide.Should().Contain("A filter decides only which NEW records start a case: running cases continue",
                because: "a filter added to a case does not move the records already going through it");
            guide.Should().Contain("`askUserToChangeSchema`", because: "the bar's switch offer is a page change the user may want");
            guide.Should().Contain("Answer \"which stages do B2B orders have\" from it",
                because: "a read-only question is answered from describe, changing nothing");
        }
    }

    [Test]
    [Description("The versions guide carries the version flow: its own clio boundary, describe of any member, a draft changed in place, a new version made with a dry run and the user's yes and never activated or removed, a separate ask before the switch, what the switch does to running cases and records, a disabled family, package position, and the outcome remedies.")]
    public void VersionsGuide_ShouldCarryTheVersionFlow()
    {
        // Arrange & Act
        string guide = ReadCollapsed(CaseVersionsArticlePath);
        string changeGuide = ReadCollapsed(ChangeArticlePath);
        int section = guide.IndexOf("== Versions of a case ==", StringComparison.Ordinal);

        // Assert
        using (new AssertionScope())
        {
            section.Should().BeGreaterThan(guide.IndexOf("Version boundary, before anything else", StringComparison.Ordinal),
                because: "an agent on an older clio must meet the boundary before it reads how to call the version tools");
            guide.Should().MatchRegex(
                $@"Version boundary, before anything else: `modify-dynamic-case-as-new-version` and `set-active-dynamic-case-version` need clio {ClioVersion} or later\. If `clio-run` answers `unknown tool` for `modify-dynamic-case-as-new-version`, the clio is older: stop here",
                because: "the version tools ship in a later clio than the change tools, and the boundary leads the article it gates");
            guide.Should().Contain("They also need CrtProcessBuilder 1.6.6.217 or later on the environment: clio refuses an older one, naming the version it needs",
                because: "the version tools refuse an older package although the clio has them");
            changeGuide.Should().NotContain("== Versions of a case ==",
                because: "the version rules have one owner, process-dynamic-case-versions, so they cannot drift apart");
            guide.Should().Contain("a missing list there does not mean the case has no other version",
                because: "an older clio drops versions from describe, and an agent must not read that as a family of one");
            guide.Should().Contain("`describe-dynamic-case` takes any member by `case-name` / `case-uid` (one that is not active gets a note naming the active one",
                because: "the package describes any member of the family by name or UId");
            guide.Should().Contain("the list is absent for a case with no other version",
                because: "versions is left out for a family of one");
            guide.Should().Contain("`modify-dynamic-case` by its `case-name` / `case-uid` changes it in place (`case.activeVersion: false`, a note)",
                because: "a draft is edited in place, and new records do not see the edit until the draft is active");
            guide.Should().Contain("on a member that is not active it is refused `invalid-request`; send it for the active one",
                because: "enabled belongs to the whole family, so the package refuses it on a member that is not active");
            guide.Should().Contain("`modify-dynamic-case-as-new-version { environment-name, case-name | case-uid | entity-schema-name, package-name?, stages?, caption?, filter?, remove-filter?, confirm-stage-records?, confirm-value-rename?, confirm-all-records?, dry-run? }`",
                because: "an agent builds its call from the signature, and the tool takes neither enabled nor confirm-running-instances; confirm-all-records is the yes to an access-rights step a version takes");
            guide.Should().Contain("copies the family's ACTIVE member (another member is refused, naming the active one) into a new version that is NOT active",
                because: "only the active member is copied, and creating never activates");
            guide.Should().Contain("otherwise refused `package-name-required`: ask the user which editable package",
                because: "the version goes to the source's package only when it is editable, and the target package is the user's choice");
            guide.Should().Contain("First `dry-run: true` (`planned`): show the user `diff`, the notes and the warnings, write only after their yes",
                because: "every write makes one more version, and no case tool removes it");
            guide.Should().Contain("NOT idempotent: every write makes one more version; no case tool or Case-library action deletes one (an inactive version goes as a case does, `process-dynamic-case` undo steps 1-2, after the user's yes; never the family root, every version's parent, or a member that runs cases)",
                because: "run 5 told the user a version cannot be deleted, while delete-schema with remote plus the link-row binding removal deleted inactive versions on the stand; only the case tools and the Case library offer no deletion; the root is every version's parent, and a member that runs cases still carries records");
            guide.Should().NotContain("cannot delete a version",
                because: "an inactive version can be removed the way a case is undone");
            guide.Should().Contain("it is saved inactive, so until a switch the new records the active case's filter fits (every new record when it has none) keep starting the active case while the family is enabled (a confirmed value rename has acted already, below), and a later change to it is `modify-dynamic-case` by its `case-name`, in place (no further version)",
                because: "a run presented a new version as irreversible, while new records keep starting the active case until a switch (only those its filter fits, and only while the family is enabled) and a member that is not active is changed in place; a confirmed value rename is written before the save, so the version is not free of effect");
            guide.Should().Contain("say so before the yes; activating then changes no stage name on the bar or in the designer",
                because: "a run gave the rename as a reason to activate, while the bar and the designer show the value's name, renamed at the write (dev testing A6); other surfaces were not measured");
            guide.Should().MatchRegex(
                $@"From CrtProcessBuilder 1\.6\.6\.238 \(clio {ClioVersion}\) its binding is written at once too, into the version's package, as `process-dynamic-case-change` step 2 says \(notes, warnings, file design mode\); `failed-leftover` and `unknown` bind nothing\.",
                because: "after the version's read-back the renamed values are bound into the version's package; a leftover or a lost reply binds nothing");
            guide.Should().Contain("A stage value rename (`confirm-value-rename`) acts AT ONCE, not at activation: it renames the value for the active case and every record too - say so before the yes",
                because: "a lookup value rename is written at once, not at activation");
            guide.Should().Contain("so it is refused `not-in-version` (set the filter on the active case with `modify-dynamic-case` first, or leave the version without one)",
                because: "a first filter sets the object-wide filter column, which would split the live cases at once");
            guide.Should().Contain("the version was saved and is KEPT, named in `leftovers` with its link row - do not activate it",
                because: "a failure after the save keeps the version, and it may read back wrong");
            guide.Should().Contain("do not activate it; relay `leftovers` in full (a value left renamed stays renamed: offer to rename it back) and describe the family before telling the user what changed; to remove it: undo steps 1-2 of `process-dynamic-case`, after the user's yes;",
                because: "a confirmed value rename stays on failed-leftover and is listed in leftovers, and this outcome is also reached when the saved version reads as active or the save flipped the family's enabled flag, so the agent reads the family before saying what changed; a kept version is removed only as a case is undone, with the user's yes");
            guide.Should().NotContain("in the case library",
                because: "the case library hides Delete on its rows and on its Versions tab (VwDcmLibSection, ProcessVersionsDetail.getDeleteRecordMenuItem), so the guide names no deletion route there");
            guide.Should().Contain("After `failed-leftover`, `unknown` or no reply at all (a timeout), describe the family before any retry: a retry makes another version",
                because: "a retry after a saved or possibly saved version adds one more version");
            changeGuide.Should().Contain("`entity-schema-name`: the schema name or the user's word (a unique caption is resolved). `entity-not-found` or several matches list `Name (caption)` candidates: pick one or ask. None listed (older package): `find-entity-schema`",
                because: "the package resolves a unique caption, so a find-entity-schema call first only adds a call; candidates replace the search, which stays for an older package");
            guide.Should().Contain("Asked for the switch (\"switch orders to it\")? That is the yes: notes only - switch; with the result, relay every note sentence about the user's records as written, none dropped or merged (a tool call in a note is for you: offer it as the user's next step in plain words); warnings - show them, wait for the yes. Not asked: step 3",
                because: "the owner decided that a request to switch is the consent after a dry run without warnings, while a version only created still needs its own question; a run that condensed a note dropped its sentences about the records they applied to, so the rule names what is relayed as written, and a note addressed to the agent is said as the user's step");
            guide.Should().NotContain("relay every note in full",
                because: "two runs condensed the notes under that rule, and the test case accepted the summary, so the rule was not followable");
            guide.Should().Contain("Tell the user what the switch does, for the records that fit the version's filter (if any): new ones start it once the family is enabled (unless Package position, below, applies)",
                because: "a disabled family starts nothing whichever member is active, and a filtered version starts only for the records its filter is for (a run told the user every new record starts the new version)");
            guide.Should().Contain("At most one member is ACTIVE: while the family is enabled, new records start that one (if it has a filter, only those it is for; Package position, below, is the exception)",
                because: "the version model names the active member as the one new records start, which holds only while the family is enabled, only for the values of its filter, and only where no member outranks it by package position");
            guide.Should().NotContain("new records start the active version",
                because: "that sentence holds only for an enabled family and for the records the version's filter is for");
            guide.Should().Contain("`version-not-found`: describe the case by its object (`entity-schema-name`) and name the family's `versions` to the user; never guess a name",
                because: "a run that left for find-app after version-not-found never named the existing versions");
            guide.Should().Contain("give the user its `designerUrl`",
                because: "the user checks the version in the case designer before deciding to activate it");
            guide.Should().Contain("ASK the user whether to make it active: a decision of its own, never part of the yes to create it",
                because: "the case designer asks separately whether a new version becomes actual, and the tool never activates");
            guide.Should().Contain("`set-active-dynamic-case-version { environment-name, version-name | version-uid, confirm-package-position?, dry-run? }`, destructive",
                because: "the switch changes what new records start");
            guide.Should().Contain("`unchanged`: it is active already, nothing written",
                because: "the switch is idempotent, so a repeat is answered unchanged");
            guide.Should().Contain("Refused before any write: `settings-conflict`, `case-exists`, `filter-overlap`, `unfiltered-case-exists`, `filter-required`",
                because: "activation runs the case library's coexistence checks before it writes");
            guide.Should().Contain("First `dry-run: true`; do not describe that member to prepare the switch (step 2's check aside)",
                because: "a run described the target before a dry run that answered the question, and step 2's check still describes a new version");
            guide.Should().Contain("the message says what conflicts and how to fix it; `settings-conflict` for another stage or filter column on the object's case settings: a column change if the user chooses it (`process-dynamic-case-filters`, read alone); for settings rows the family cannot be matched to one of: the case designer settles it; relay it without describing again",
                because: "a run re-described the target after a filter-overlap refusal that named the case and the value; a version and its activation use the row the family is linked to, so settings-conflict means that row cannot be told");
            guide.Should().NotContain("names the conflicting case",
                because: "settings-conflict and the first filter-required branch name no other case");
            guide.Should().Contain("a running case keeps its version while it runs, and Change case on the record's page cancels it and starts the enabled case the record fits, if any (with this family enabled and the record fitting it: the new version, from its first stage, written into the record); open pages need F5",
                because: "a switch never migrates running cases, and Change case starts only an enabled case the record fits (measured)");
            guide.Should().Contain("while the family is enabled, one with no running case shows the version at once (no current stage if it holds a stage value the version lacks)",
                because: "measured: a record without a running case follows the active version at the switch itself while the family is enabled, and shows no bar of it while it is disabled (round 4, M2)");
            guide.Should().Contain("never \"the records show no current stage\"",
                because: "only records without a running case lose their current stage");
            guide.Should().Contain("Change case cancels the record's running case and starts only an enabled case the record fits, never a version of this family",
                because: "the package's note: a disabled family is never started by Change case");
            guide.Should().Contain("the family's running cases are cancelled at their record's next change of the stage or filter column, and the record then starts the enabled case it fits, or none",
                because: "measured: a change of the stage column (round 4, M3) or of the filter column (round 5, M4, 2026-11-26) cancels a disabled family's running case while another case of the object is enabled, and the record then starts the enabled case it fits (M4) or none (M3)");
            guide.Should().Contain("Until then a record without a running case shows no bar of it (an enabled case it fits shows its own);",
                because: "a disabled family draws no bar for a caseless record, and Change case starts none of its versions (measured, round 4 M2); that another enabled case the record fits draws its own bar follows from the bar's source rule (the record's running case draws it) and was not measured");
            guide.Should().Contain("A disabled family is switched too, and starts nothing until `modify-dynamic-case { enabled: true }` on the new active member, alone, after the user's yes",
                because: "activation does not change enabled, so a disabled family stays silent after the switch");
            guide.Should().Contain("may not become the one new records start",
                because: "a member in a non-editable package is never written False, and the platform's pick then falls to the package rank");
            guide.Should().Contain("The switch is then refused `package-position-confirmation-required`",
                because: "a switch a foreign member may outrank is refused until the user's yes, like the other confirmations");
            guide.Should().Contain("the remedy is a dependency of the version's package on that member's package, or `confirm-package-position: true` to switch anyway, each only after the user's yes to it",
                because: "a dependency ranks the version's package higher, switching anyway may leave new records on a member nobody chose, and both are the user's to approve");
            guide.Should().Contain("it does not travel with any package (a note); tell the user",
                because: "a switch to a member in a non-editable package is kept as a setting of this environment only");
            guide.Should().Contain("it is never undone, and the same call can be repeated once the cause is fixed",
                because: "a switch that did not read back is reported, not restored, and the call is idempotent");
            guide.Should().NotContain("DcmCasesVersioning",
                because: "only the shipped default of the feature is supported, so the guide says nothing about it");
        }
    }

    [Test]
    [Description("The create guide keeps the precondition of deactivate-unfiltered next to the flag, states what makes a filtered re-run already-present, undoes what a deactivating create disabled, and leaves the filter rules to the filters guide.")]
    public void CreateGuide_ShouldKeepTheFilterPreconditionsAndOneOwner()
    {
        // Arrange & Act
        string guide = ReadCollapsed(ArticlePath);

        // Assert
        using (new AssertionScope())
        {
            guide.Should().Contain("`deactivate-unfiltered` disables the object's unfiltered case: pass it only after the user chose that, never on your own",
                because: "a split must not separate a destructive flag from its precondition, and agents reach this guide first");
            guide.Should().Contain("`case-exists`: the object already has an enabled case without a filter that is not this call's equivalent",
                because: "a case next to filtered ones is answered by the filter refusals, not case-exists");
            guide.Should().Contain("is `already-present` only with the SAME object, column, stages in order, groups and filter (a call without a filter matches only a case without one)",
                because: "the package's equivalence check compares the stage column, the stages in order, the groups, the filter and the settings link");
            guide.Should().Contain("or the cases are split by another filter column",
                because: "a filtered create can meet settings split by another column, and without the cause an agent just retries");
            guide.Should().Contain("After `deactivatedCases`, also re-enable those cases (`modify-dynamic-case { enabled: true }`, alone, after the user's yes); the filter column the call set stays: `process-dynamic-case-filters`",
                because: "undoing only the new case would leave the case it disabled switched off, and the filter column cannot be removed");
            guide.Should().Contain("(a `filter` needs one more: `process-dynamic-case-filters`)",
                because: "the filter rules have one owner; this guide only names it");
            guide.Should().Contain("several cases on one object split by a filter: `process-dynamic-case-filters`",
                because: "the scope sends a split straight to its owner instead of through the change guide");
            guide.Should().NotContain("There is no catch-all case",
                because: "the filter rules have one owner, process-dynamic-case-filters, so they cannot drift apart");
            guide.Should().NotContain("right to edit `SysDcmSettings`",
                because: "the edit right a filter needs is owned by process-dynamic-case-filters");
        }
    }

    [Test]
    [Description("The case guides state what a stage's steps do to a change: a removed stage takes its steps, a removal is refused only for a step condition that moves records to it, and a new version (the versions guide) copies the source's steps and refuses steps sent with it.")]
    public void ChangeGuide_ShouldCarryTheStepRulesOfAStageChangeAndAVersion()
    {
        // Arrange & Act
        string guide = ReadCollapsed(ChangeArticlePath);
        string versions = ReadCollapsed(CaseVersionsArticlePath);

        // Assert
        using (new AssertionScope())
        {
            guide.Should().Contain("a stage left out is REMOVED with its steps (\"Steps inside a stage\")",
                because: "the package removes a stage together with its steps, and the steps section owns relaying the dry run's diff.steps before the yes");
            guide.Should().NotContain("relay them before the yes",
                because: "the yes over diff.steps has one owner, the steps section");
            guide.Should().Contain("`stage-is-condition-target` (it names every kept step whose condition moves records to it): a Perform task or approval: send that step's `conditions` without that stage in the same change; another step: the case designer, or remove the step; or keep the stage;",
                because: "this is the only refusal of a stage removal that the steps cause, and its remedy is the package's in-place one for every type that takes conditions (review of #365)");
            guide.Should().Contain("with `hasSteps` too, no version can be made (a case with steps gets one only in its own package): the case designer makes that change, say so before offering a version",
                because: "a read-only package is answered by a version, which a case with steps cannot get outside its own package");
            versions.Should().Contain("`stage-is-condition-target` (a step condition moves records to a stage the version removes): as on `modify-dynamic-case`: for a Perform task or approval, send that step's `conditions` without that stage in the same call; for another step, remove the step or keep the stage",
                because: "a version takes steps, so the package answers a removed stage a step condition targets with the same in-place remedy as modify-dynamic-case");
            versions.Should().NotContain("then change the version in place with `modify-dynamic-case` by its `case-name`: for a Perform task",
                because: "the conditions go with the version call; a second call is no longer needed");
            versions.Should().Contain("Never for a case with steps (`hasSteps`) in a package that is not editable",
                because: "a case with steps gets a version only in its own package, so offering one there is a dead end");
            versions.Should().Contain("`filter` or `remove-filter`: MUST read `process-dynamic-case-filters` first",
                because: "a first filter is irreversible, and its precondition must be where the version tool takes it");
            versions.Should().NotContain("the shapes of `stages`, `caption` and `filter`",
                because: "the filter shape is owned by process-dynamic-case-filters, not the change guide");
            guide.Should().NotContain("step-has-conditions",
                because: "the package that takes step conditions no longer refuses a step or a stage removal for them");
            guide.Should().NotContain("stage-has-steps",
                because: "the package no longer refuses a stage only because it has steps");
            versions.Should().Contain("Steps go with the same call: a stage's `steps` (its WHOLE step list) and `transitionType` work as on `modify-dynamic-case` (\"Steps inside a stage\" in `process-dynamic-case-change`: the same shapes, refusals and `confirm-all-records`), and act once the version is active; a stage sent without `steps` keeps the source's steps as they are, with their conditions",
                because: "the version tool takes steps as modify-dynamic-case does, and steps not sent are copied");
            versions.Should().Contain("`steps-not-supported`: `package-name` names another package while the case has steps or the call sends a non-empty `steps` list: a case with steps gets a version only in its own package (or in the case designer); otherwise send the version without the steps",
                because: "a version in another package is the one cause of steps-not-supported left, and a case without steps is not stuck in its read-only package");
            versions.Should().Contain("With an older CrtProcessBuilder, steps sent with a version are refused `steps-not-supported` in the case's own package too: save the version without them, then change them on it in place (`modify-dynamic-case` by its `case-name`)",
                because: "an older package still refuses steps on a version, and the in-place change is the way around it");
            versions.Should().Contain("An older clio refuses `confirm-all-records` here as an unknown argument: tell the user to update clio, or give the step a filter",
                because: "the released clio forwards steps but has no confirm-all-records on the version tool");
            versions.Should().Contain("Tell the user with the yes that the steps start running when the version is made active",
                because: "the yes is given when the version is written, but its steps act only at the later switch");
            versions.Should().Contain("If the version carries steps the active case lacks, name them in the question: they start running at the switch",
                because: "the activation is where a version's new steps, an access-rights one included, start acting");
            ReadCollapsed(ArticlePath).Should().Contain("or there are several rows (a new case needs at most one row)",
                because: "BuildCase creates a missing row and refuses several, which on a product object such as Lead are permanent, so a retry does not help");
            ReadCollapsed(ChangeDetailsArticlePath).Should().Contain("several settings rows and the family linked to none or several (the message names them and their cases): relay it as written, the case designer settles that",
                because: "re-enabling uses the row the family is linked to, so several rows are refused only when that row cannot be told");
            versions.Should().NotContain("so steps or `transitionType` sent with it are refused",
                because: "a version takes steps and transitionType");
            versions.Should().Contain("a case with steps gets a version only in its own package",
                because: "a version in another package would miss the steps' own schemas, so the package refuses it");
        }
    }

    [Test]
    [Description("The change guide owns the steps inside a stage: the clio and package boundary, the whole-list rule, the value forms a case has, the step refusals, and the user's yes before steps start on live records (ENG-107646).")]
    public void ChangeGuide_ShouldGuideTheStepsInsideAStage()
    {
        // Arrange & Act
        string guide = ReadCollapsed(ChangeArticlePath);
        string createGuide = ReadCollapsed(ArticlePath);

        // Assert
        using (new AssertionScope())
        {
            guide.Should().MatchRegex($@"== Steps inside a stage == - Needs clio {ClioVersion} or later",
                because: "steps ship with a clio release, and the guide publishes to every clio at once");
            guide.Should().Contain("and CrtProcessBuilder 1.6.6.204",
                because: "an older package refuses a stage's steps, or a step copied from describe");
            guide.Should().Contain("A kept step may be sent back as describe returns it (its `name`, `hasConditions` and `runningInstances` are ignored)",
                because: "the whole-list rule makes the agent copy a stage's other steps from describe");
            guide.Should().Contain("A stage item's `steps` is the WHOLE ordered step list of that stage; leave it out to keep them",
                because: "a stored step left out of the list is removed");
            guide.Should().Contain("Not the sender, nor `approval.notifyAuthor.recipient.value` (an address as text, no macro); no text around a macro (a formula) in any field; a case has no process parameters (`step-value-source-unsupported`)",
                because: "a case has no process parameters or earlier elements to read");
            guide.Should().Contain("Show the dry run's `diff.steps` and notes and write only after the user's yes",
                because: "steps start on live records at stage entry");
            guide.Should().Contain("`step-in-use`", because: "a running case waits in the step forever once it is removed (S7)");
            guide.Should().Contain("`transitionType`: `none` (moved by hand), `afterRequired` (after its required steps), `afterAll`",
                because: "the wire names of when a stage moves on are the package's");
            guide.Should().NotContain("`stage-has-steps` (it has steps",
                because: "a removed stage now takes its steps with it; only an older package still answers stage-has-steps");
            createGuide.Should().Contain("the steps in its stages (Perform task, approval, open edit page, sub-process, send email, change access rights), their conditions and a stage's `transitionType`: `process-dynamic-case-change`",
                because: "a case is built without steps, and the change guide owns every step type, their conditions and the stage's transition (review of #365)");
            createGuide.Should().NotContain("approvals, pages, sub-processes",
                because: "every step type is supported through the change guide, so none is listed as not supported");
            ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), ChangeArticlePath).Should().Contain(
                "{\"type\":\"performTask\",\"caption\":\"Check the order\",\"required\":true,\"after\":\"Draft check\",\"performer\":",
                because: "the guide is served raw, and a line break inside the example's strings would be copied into the request");
            createGuide.Should().NotContain("transition rules",
                because: "a stage's transitionType is set through modify-dynamic-case, not only in the designer");
        }
    }

    [Test]
    [Description("QA round of the steps part: under afterRequired / afterAll every result no condition names moves the record to the next stage, which may be a final one; the guide says so, has the agent ask the user then, and says a reorder can change that stage. step-in-use and stage-in-use name each busy step or stage.")]
    public void ChangeGuide_ShouldSayWhereAnAutomaticMoveGoes()
    {
        // Arrange & Act
        string guide = ReadCollapsed(ChangeArticlePath);

        // Assert
        using (new AssertionScope())
        {
            guide.Should().Contain("Under `afterRequired`/`afterAll` EVERY result no condition names counts as done, and "
                + "once the wait ends the record moves to the NEXT stage: the first later one it connects to with no `group`, "
                + "passing over a stage with nothing to wait for (the note names it, 1.6.6.260+; a record put into it stays)",
                because: "QA saw a lead with an unconditioned result move to the final stage while the agent said it stays");
            guide.Should().Contain("When the note names a final stage, ask the user before writing whether records end "
                + "there; to keep them in the stage use `none` plus conditions",
                because: "a record that reaches a final stage ends its case");
            guide.Should().Contain("A reorder, group or removal that changes it is noted",
                because: "the next stage follows the stage order, so a reorder moves it silently otherwise");
            guide.Should().Contain("running cases wait in the removed steps (each step and its count",
                because: "the refusal names every busy step, not only the first");
            guide.Should().Contain("`stage-in-use`: tell the user how many records sit in each stage it names",
                because: "the refusal names every busy stage, not only the first");
        }
    }

    [Test]
    [Description("The change guide owns a step's conditions: the clio and package boundary, the whole-list rule, results of the step's task category, the category rule, how a condition meets the stage's automatic move, and the condition refusals; step-has-conditions is gone (ENG-107647).")]
    public void ChangeGuide_ShouldGuideAStepsConditions()
    {
        // Arrange & Act
        string guide = ReadCollapsed(ChangeArticlePath);

        // Assert
        using (new AssertionScope())
        {
            guide.Should().MatchRegex($@"- Conditions \(clio {ClioVersion}, CrtProcessBuilder 1\.6\.6\.206\)",
                because: "conditions ship with a clio release and an older package refuses them");
            guide.Should().Contain("a Perform task step's `conditions` is its WHOLE list",
                because: "the stored conditions a list leaves out are removed");
            guide.Should().Contain("`result` is a result of the step's task category",
                because: "the results come from the category, as the designer lists them");
            guide.Should().Contain("A new `category` without `conditions` clears them",
                because: "the designer clears a step's conditions when its category changes");
            guide.Should().Contain("A named result moves the record to an EARLIER stage at once, to a later one ONLY if "
                + "no other required step of the stage is still open",
                because: "the runtime moves forward only with no required step running (dev testing of ENG-107647, F2)");
            guide.Should().Contain("Reliable: the conditioned step is the stage's only required step, or the other required "
                + "steps are chained before it (each `after` the previous one) and none waits for it", because: "a case built the other way gets records stuck in the stage (measured: a required step that waits for it blocks the move too); `after` names one step, so the others are chained (review of #369)");
            guide.Should().Contain("any other result, or none, counts as done for `transitionType`",
                because: "the stage's automatic move joins a conditioned step's other results (measured)");
            guide.Should().Contain("A designer-made `formula` condition or performer, `step-read-by-formula`, condition refusals: "
                + "`process-dynamic-case-change-details`", because: "the refusals explain themselves; the rare ones moved out");
            ReadCollapsed(ChangeDetailsArticlePath).Should().Contain("`step-condition-invalid`")
                .And.Contain("`step-condition-target-unknown`").And.Contain("`step-condition-not-supported`")
                .And.Contain("one condition per result, several results may lead to one stage");
            guide.Should().NotContain("`step-has-conditions`",
                because: "a step or a stage with conditions is now removed with them");
        }
    }

    [Test]
    [Description("QA of the story: the user learns before the write which result their word maps to and which results the category has, and that in a stage moved by hand another result or none leaves the record there; the performer is told by a hint; captions go in the user's language; a step another step's designer formula reads is refused step-read-by-formula, and a performer such a formula sets is kept.")]
    public void ChangeGuide_ShouldShowTheResultMappingAndWriteCaptionsInTheUsersLanguage()
    {
        // Arrange & Act
        string guide = ReadCollapsed(ChangeArticlePath);

        // Assert
        using (new AssertionScope())
        {
            guide.Should().Contain("in a stage moved by hand it leaves the record there",
                because: "a task closed without a result keeps the record in a `none` stage for good (QA, BR-02)");
            guide.Should().Contain("Before the write, show each outcome the user names with the result it maps to and the "
                + "category's results (the note lists them, 1.6.6.260+), and ask",
                because: "'rejects' was mapped to 'Canceled' and the user learned it only after the write (QA)");
            guide.Should().Contain("offer a category that has the outcome",
                because: "a category with the outcome needs no mapping");
            guide.Should().Contain("suggest a `hint` naming the results that move the record",
                because: "nobody told the performer which result to pick (QA)");
            guide.Should().Contain("Captions go in the user's language (if not, say so and ask)",
                because: "users writing in Russian or Ukrainian got English captions without being told (QA, BR-02, BR-08)");
            string details = ReadCollapsed(ChangeDetailsArticlePath);
            details.Should().Contain("`step-read-by-formula` for a removed step another step's "
                + "designer formula reads (the message names both): change that formula in the case designer first, or "
                + "keep the step", because: "the remedy lives with the rare cases, under the refusal's own code");
            details.Should().Contain("A performer that a case designer formula reads from another step (describe names it "
                + "in `contactDisplay`) stays when `performer` is left out or sent as describe returns it",
                because: "describe showed that formula raw, and only the case designer changes it (regression run)");
            details.Should().Contain("another `type`, or a `role`, is refused `step-value-source-unsupported`",
                because: "a formula performer is kept only with its own performer type, and a role is never dropped");
            guide.Should().Contain("Marked 1.6.6.260+: from CrtProcessBuilder 1.6.6.260 (clio 8.1.0.166); an older package "
                + "gives no such note",
                because: "the results and captions-language notes come only with that cut, while clio's case-change floor is lower (review of #386)");
            details.Should().Contain("keep the step. From CrtProcessBuilder 1.6.6.260 (clio 8.1.0.166); an older package has "
                + "no such code: relay its refusal as written",
                because: "an older package refuses that removal without the code (review of #386)");
            details.Should().Contain("only the case designer changes it. From CrtProcessBuilder 1.6.6.260 (clio 8.1.0.166); an "
                + "older package shows the formula in `contact`, with no `contactDisplay`: leave `performer` out",
                because: "an older package gives no contactDisplay, and leaving the performer out keeps it (review of #386)");
            guide.Should().Contain("A designer-made `formula` condition or performer, `step-read-by-formula`, "
                + "condition refusals: `process-dynamic-case-change-details`",
                because: "the agent finds the guide that owns a refusal by its code");
            guide.Should().Contain("before the write, say they are stored in it only (the note names it, 1.6.6.260+) and others see "
                + "the platform's default until translated in the case designer",
                because: "a Russian user saw the default caption instead of an English one nobody told them about (QA, D1)");
        }
    }

    [Test]
    [Description("One yes covers one decision: a new version, a package dependency and the switch are asked about one by one, and a plan that grew is shown again.")]
    public void Guides_ShouldAskForEachVersionDecisionAndShowAGrownPlanAgain()
    {
        // Arrange & Act
        string versions = ReadCollapsed(CaseVersionsArticlePath);
        string routing = ReadCollapsedRoutingMap();

        // Assert
        using (new AssertionScope())
        {
            versions.Should().Contain("A new version, a dependency of its package and the switch to it are three "
                + "decisions: present each and get its own yes; one general \"go ahead\" never covers all three",
                because: "one general 'go ahead' made a version, added dependencies and activated it (QA, BR-08)");
            versions.Should().Contain("a switch asked for before the version exists is still asked at step 3",
                because: "a request that names the switch up front is not its yes; the switch is a decision of its own");
            routing.Should().Contain("A yes covers only the plan shown: before writing anything it did not show (a new "
                + "process, column, step or stage), show the grown plan and ask again",
                because: "a vague request grew into four timer processes and two columns shown only after the first yes "
                    + "(QA, BR-04)");
        }
    }

    [Test]
    [Description("The change guide owns the other step types: the clio and package boundary, one example per type, the approver the user is asked for, approval conditions on Positive or Negative, the sub-process inputs, the sender a mailbox, and an access-rights step on every record only after the user's separate yes (ENG-107648).")]
    public void ChangeGuide_ShouldGuideTheOtherStepTypes()
    {
        // Arrange & Act
        string guide = ReadCollapsed(ChangeArticlePath);

        // Assert
        using (new AssertionScope())
        {
            guide.Should().MatchRegex($@"- Other step types \(clio {ClioVersion}, CrtProcessBuilder 1\.6\.6\.230\)",
                because: "the step types ship with a clio release, and the guide describes the 1.6.6.230 cut: value-only pre-fills, the refusal carrying the diff, one stage-is-condition-target for every blocking step (review of #369)");
            guide.Should().Contain("{\"type\":\"approval\"").And.Contain("{\"type\":\"openEditPage\"")
                .And.Contain("{\"type\":\"subProcess\"").And.Contain("{\"type\":\"sendEmail\"")
                .And.Contain("{\"type\":\"changeAccessRights\"",
                    because: "the guide shows one example per step type the package takes");
            guide.Should().Contain("\"approval\":{\"object\"",
                because: "an approval step's settings go in its approval block, which starts with the object under approval");
            guide.Should().Contain("\"openEditPage\":{\"page\"",
                because: "an open-edit-page step's settings go in its openEditPage block, which names the page");
            guide.Should().Contain("\"subProcess\":{\"processName\"",
                because: "a sub-process step names the called process in its subProcess block");
            guide.Should().Contain("\"inputs\":[{\"parameter\"",
                because: "a sub-process step's inputs are a list of the called process's parameters, beside the subProcess block");
            guide.Should().Contain("\"email\":{\"sender\"",
                because: "a send-email step's settings go in its email block, not under the type's name");
            guide.Should().Contain("\"accessRights\":{\"object\"",
                because: "a change-access-rights step's settings go in its accessRights block, which names the object");
            guide.Should().Contain(",\"filter\":{\"conditions\"",
                because: "a rights step's filter sits beside its accessRights block and holds conditions on the record");
            guide.Should().Contain("ask the user who approves",
                because: "the case designer requires an approver and sets none");
            guide.Should().Contain("conditions on Positive or Negative only",
                because: "the case designer offers no condition on a cancelled approval");
            guide.Should().Contain("sender a mailbox, never a record column",
                because: "the case designer maps no record column to the sender");
            guide.Should().Contain("ask SEPARATELY, and only after that yes send `confirm-all-records: true`; no conditions)",
                because: "an access-rights step without a filter changes every record of its object, and the condition refusal points at the types marked no conditions");
            guide.Should().Contain("`step-acts-on-all-records` names each such step; tell the user which",
                because: "one confirm-all-records yes covers every unfiltered rights step of the change");
            guide.Should().Contain("Unlike those, `step-acts-on-all-records` (an access-rights step without a filter, \"Steps inside a stage\") comes as a refusal of its own, on the dry run too, and carries the `diff` -> `confirm-all-records: true`",
                because: "the rights refusal is not among the confirmations one refusal names together, it stops the dry run too (review of #365), and like every refusal after the plan it carries the planned diff (dev testing of ENG-107648)");
            ReadCollapsed(ChangeDetailsArticlePath).Should().Contain("`editMode: \"add\"` pre-fills with `\"defaultValues\":[{\"column\":\"UsrOrder\",\"value\":\"[#Record.Id#]\"}]`, each a `value` (a column of the record or text), never `expression`",
                because: "a case step takes a pre-filled value as 'value' only and refuses the process's 'expression' (dev testing of ENG-107648); a rare case, so it lives with the details");
            ReadCollapsed(ChangeDetailsArticlePath).Should().Contain("A `subProcess` step's parameter of the case's object takes the record by itself; an unknown or output input is refused with the inputs",
                because: "the agent sends only the inputs the user names, and relays the list a wrong one is refused with");
            guide.Should().Contain("`editMode: \"add\"` and its pre-fills, the inputs of a sub-process: `process-dynamic-case-change-details`",
                because: "the change guide points at the article that owns them");
            guide.Should().Contain("`after`, `useBackgroundMode`, `conditions`",
                because: "describe returns useBackgroundMode for every step type, and a kept step is copied from it");
            guide.Should().Contain("`email`; `accessRights` + `filter`",
                because: "describe returns every step type's block, and a kept step is copied from it");
            guide.Should().Contain("for an approval `Positive` or `Negative`",
                because: "an approval's conditions name its results, not a task category's");
        }
    }

    [Test]
    [Description("An open-edit-page step cannot react to a save of the record, so \"move on when X is entered or saved\" is a task or an approval with a condition; a page step an automatic move waits for completes only through its task's page, so the agent says that and asks (QA: records stayed in the stage for good).")]
    public void ChangeGuide_ShouldSayAPageStepDoesNotReactToASaveOfTheRecord()
    {
        // Arrange & Act
        string guide = ReadCollapsed(ChangeArticlePath);
        string details = ReadCollapsed(ChangeDetailsArticlePath);

        // Assert
        using (new AssertionScope())
        {
            guide.Should().Contain("blind to a record save: \"when X is entered or saved, move on\" is a required Perform task or an approval; a page step a move waits for ends only via its task's page (`process-dynamic-case-change-details`): say how it completes, ask whether to keep it)",
                because: "the agent made a required page step for \"when the date is entered, move on\", and every record stayed in the stage");
            details.Should().Contain("saving the record another way, completing the task, or opening the task from the Tasks list or the record's Next steps (they show the task's own form) leaves the step open",
                because: "measured on 10.2 and 10.3: only a save of the page the task opens completes the step");
            details.Should().Contain("while the step is open the platform refuses to move the record by hand, so the record stays in the stage for good",
                because: "the manual move is refused with the step's name, so the agent must say this before the write");
            details.Should().Contain("open the task's row in the Activities section; the record's page opens with Save",
                because: "the user needs the one path that completes the step");
            details.Should().Contain("offer a required Perform task under `afterRequired` (the user enters the value on the record's page, then completes the task, and the stage moves on to its next stage) or an approval (its `conditions` choose the stage by its result)",
                because: "a completed required task moves the stage on with no condition, and an approval's result picks the stage");
            details.Should().Contain("A stage that moves on by itself waits for such a step when it is required under `afterRequired`, or under `afterAll` whatever `required` says",
                because: "the same scope as the package's note");
            details.Should().Contain("tell them how it is completed (above) before the write, and ask whether to keep it",
                because: "the user decides, knowing records can stay in the stage");
            ReadCollapsed("guidance/mcp/guides/routing.md").Should().Contain("an older clio, a page step a stage waits for) -> name=process-dynamic-case-change-details",
                because: "routing is how an agent reaches the moved older-clio rules and the page-step detail");
        }
    }

    [Test]
    [Description("Main record (2026-11-27): every step field the case designer offers \"Main record column\" for takes one column of the case's record, which must fit the field; the sender, an activity's times and a path do not, and a task, page or email step is linked to the case's record (ENG-107648).")]
    public void ChangeGuide_ShouldSayWhereAColumnOfTheCasesRecordGoes()
    {
        // Arrange & Act
        string guide = ReadCollapsed(ChangeArticlePath);

        // Assert
        using (new AssertionScope())
        {
            guide.Should().Contain("ONE column of the case's record `[#Record.<Column>#]`, also through up to four of its lookups `[#Record.Customer.Email#]` (the designer's \"Main record\")",
                because: "an agent that knows only the record id leaves the other Main record fields to the designer");
            guide.Should().Contain("the current user `[#SysVariable.CurrentUserContact#]` (in a field that takes a record, not text)",
                because: "a text field shows a platform macro as written, so the package refuses it there (review of #365)");
            guide.Should().Contain("no text around a macro (a formula) in any field",
                because: "the package refuses a formula in every step field (review of #140)");
            guide.Should().Contain("an activity's time (a whole-number column only:",
                because: "an activity's start, duration and reminder take a column only, a whole number, with its unit");
            guide.Should().Contain("a role column for a role, a user column for an approver (an owner is a contact)",
                because: "a contact column names no user or role, so the package refuses it there");
            guide.Should().Contain("`{\"expression\":\"[#Record.<Column>#]\",\"unit\":\"days\"}`",
                because: "a time from the record needs its unit, which the column does not carry");
            ReadCollapsed(ChangeDetailsArticlePath).Should().Contain("A step's `connections` `[{column, expression | recordId}]` sets the ones it names, one entry per column: it is not the whole list, a connection left out stays and only an entry without a value clears one",
                because: "unlike steps, conditions, inputs and recipients, a connection left out is kept (review of #365); a rare case, so it lives with the details");
            guide.Should().Contain("`connections`: `process-dynamic-case-change-details`",
                because: "the change guide points at the article that owns connections");
            guide.Should().Contain("`subject` (when not the caption) for a Perform task",
                because: "describe gives every member an agent sends back (review of #365)");
            guide.Should().Contain("`connections` on a task, page or email) and `transitionType`",
                because: "describe gives every member an agent sends back (review of #365)");
            guide.Should().Contain("A task, open-page or email step is linked to the case's record (\"Connected to\")",
                because: "the user sees the step's activity on the record, as with a designer-made step");
        }
    }

    [Test]
    [Description("QA of the column change: switching back to a column a disabled case runs on re-enables that case instead of building a copy; the old-stages question points at the page's Replace; a read-only first dry run moves to an editable package.")]
    public void ColumnChange_ShouldReEnableTheDisabledCaseOnSwitchBack()
    {
        // Arrange
        string filters = ReadCollapsed(FiltersArticlePath);

        // Assert
        using (new AssertionScope())
        {
            filters.Should().Contain("Switching back, or to any column a DISABLED case is already built on: do not build a new case for the same values,",
                because: "QA: the old advice to build a case on the column left two cases on it, the old one and its copy");
            filters.Should().Contain("offer enabling one of them again with `modify-dynamic-case { case-name, enabled: true }`, alone, after the user's yes, with `confirm-running-instances: true`",
                because: "the disabled case only needs to be enabled again");
            filters.Should().Contain("has `askUserToChangeSchema` on (off by default, above), the record page also offers",
                because: "QA: agents blamed leftover data and never mentioned the page's Replace prompt, which shows only with that bar setting");
            filters.Should().Contain("offer an editable package they work in (for example `Custom`) and repeat the dry run with it",
                because: "QA: a read-only first dry run showed no plan and the agents offered no editable package");
            filters.Should().Contain("The cases' `enabled` state DOES travel with the package",
                because: "QA: on a stand with the row the installed cases ran on the new column while the settings kept the old one");
        }
    }

    [Test]
    [Description("The column change of modify-dynamic-case is owned by the filters guide, routed there alone, asks the user before it disables cases, goes alone, and names no code the package no longer returns.")]
    public void ColumnChange_ShouldBeRoutedAloneAndAskBeforeDisablingCases()
    {
        // Arrange
        string routing = ReadCollapsedRoutingMap();
        string filters = ReadCollapsed(FiltersArticlePath);
        string changeGuide = ReadCollapsed(ChangeArticlePath);

        // Assert
        using (new AssertionScope())
        {
            ReadCollapsed(ChangeDetailsArticlePath).Should().Contain($"another stage or filter column: a column change if the user chooses it (`{FiltersItemId}`, read alone); several settings rows",
                because: "from CrtProcessBuilder 1.6.6.252 the re-enable refusal for another column points to the column change, which the case designer cannot make");
            routing.Should().Contain($"a column change, it disables the cases on the old column) -> name={FiltersItemId} ALONE, not {ChangeItemId}; skip the describe: its dry run is the first call",
                because: "measured: agents routed to the change guide loaded it on top of the filters guide and described the case before the dry run");
            routing.IndexOf("the object's cases on ANOTHER column", StringComparison.Ordinal).Should().BeGreaterThanOrEqualTo(0,
                because: "the order check below means nothing once the column-change row is reworded away");
            routing.IndexOf("- a case: read or change stages", StringComparison.Ordinal).Should().BeGreaterThanOrEqualTo(0,
                because: "the order check below compares two rows that must both exist");
            routing.IndexOf("the object's cases on ANOTHER column", StringComparison.Ordinal).Should().BeLessThan(
                routing.IndexOf("- a case: read or change stages", StringComparison.Ordinal),
                because: "the column-change row is matched before the general case row");
            changeGuide.Should().Contain($"Another stage or filter column for the object's cases: `{FiltersItemId}` alone.",
                because: "an agent that reaches the change guide anyway is sent to the one owner of the column change");
            filters.Should().Contain("Only after their yes, repeat it without `dry-run`, with `deactivate-cases: true`; NEVER set it on your own.",
                because: "the column change disables cases in every package, so the user's yes to the listed cases is the only consent");
            filters.Should().Contain("Show the user that list whole (each case by its caption, its package, its running count)",
                because: "the user consents to the cases the dry run lists, not to a count, and knows them by caption");
            filters.Should().Contain("LANGUAGE: answer in the language the user wrote in (a request in Russian gets a Russian answer): the plan, every list, the notes you relay (translate them;",
                because: "QA round 2: a Russian request got an English plan and lists although the rule stood inside step 2 only");
            filters.Should().Contain("Tool names and keys in the notes (`case-name`, `confirm-*`) are for you: tell the user what would happen, not the call.",
                because: "QA round 2: the switch-back plan showed the user tool keys and case codes");
            filters.Should().Contain("`deactivatedCases[].packageName` is the package of the case's active version, and `readOnly` says that package does not accept changes",
                because: "QA round 2: a case whose active version was moved into Custom was listed in the installed package of its first version");
            filters.Should().Contain("When the case family's first version is in a read-only package (the note names it, even when the active version is in `Custom`), the case is disabled through a user property",
                because: "SetEnabled writes the family root, so the root's package decides the user property, not the listed one");
            filters.Should().Contain("ALONE: no `case-name`, `case-uid`, `stages`, `caption`, `filter`, `remove-filter`, `enabled` or `confirm-*` (`invalid-request`)",
                because: "clio refuses a column change sent with any argument of a case change");
            filters.Should().Contain("The dry run (step 1 below) is the FIRST call: no `describe-dynamic-case`, `get-entity-schema-properties` or `get-tool-contract` before it",
                because: "measured: agents spent a describe, a schema read and a contract read before a dry run that resolves all of it");
            filters.Should().NotContain("process-builder-without-column-change",
                because: "clio refuses an older CrtProcessBuilder by naming its floor; that interim code no longer exists");
            filters.Should().Contain("a caption the user gave (`Phase`) works when exactly one lookup column of the object carries it, and a note names the column taken",
                because: "from CrtProcessBuilder 1.6.6.256 the planner resolves a caption only when one lookup column carries it, and says so in a note");
            filters.Should().Contain("comes WITH the plan (`settings`, `deactivatedCases`, notes) and writes nothing",
                because: "from 1.6.6.256 a read-only package is refused after the plan, so the user sees what a repeat in an editable package would do");
            filters.Should().Contain("offer `add-package-dependency` and add it only after the user's yes",
                because: "the package warns when the row's package does not depend on the object's; adding a dependency is a change the user approves");
            filters.Should().Contain("it REPLACES the case's filter on the old column: `remove-filter` is refused `filter-required` while the object has a filter column",
                because: "QA tried remove-filter after a filter-column change; the package refuses it by design while the settings name a filter column");
            filters.Should().Contain("ask the user for its caption, do not invent one",
                because: "QA saw an agent build the new case under a caption it made up");
            ReadCollapsed(ArticlePath).Should().Contain("CAPTION. Ask the user what to call the case, with the order, and pass it as `caption`; never invent one",
                because: "QA round 2: an agent that read only the case-building guide planned the default UsrInvoiceCase without asking");
            filters.Should().Contain("so it may include an instance whose record was deleted",
                because: "the count is the designer's own (running instances of the case), and QA saw a deleted record's instance in it");
            filters.Should().Contain("An older clio refuses it with Unknown args naming `stage-column-name`, `filter-column-name` or `package-name` (not a misspelling: do not retry other names)",
                because: "an older clio does not know the argument, and that refusal is how the agent learns to ask for an update");
            filters.Should().NotContain("`stage-column`", because: "the argument is stage-column-name");
            filters.Should().NotContain("`filter-column`", because: "the argument is filter-column-name");
            filters.Should().Contain("Read the object's columns only after a `column-not-found` (stage column) or a `filter-column-invalid` saying the object has no such column (filter column)",
                because: "the package refuses a filter column the object does not have as filter-column-invalid, never column-not-found");
            routing.Should().Contain("A FIRST split of cases not split yet (B2B/B2C by Type) is a filter, the row below, never a column change",
                because: "a column change to a first filter column disables the object's one unfiltered case, while a filter keeps it running");
            filters.Should().Contain("Not for a FIRST split: cases not split yet (no filter column) are split with `filter`",
                because: "CaseColumnChangePlanner.SameFilterColumn takes an unfiltered case and a new filter column as different, so the column change disables it");
            filters.Should().Contain("A dry run with `filterColumnSet: true` and no `previousFilterColumnName`: stop and offer the filter route first",
                because: "the dry run is the first call, so it is where a first split sent down the column-change route is caught");
            filters.Should().MatchRegex($@"== Change the object's stage or filter column == - Needs clio {ClioVersion} or later\. The dry run",
                because: "the column change needs a clio newer than the article's own boundary, so its section states it first");
            filters.Should().Contain("It also needs CrtProcessBuilder 1.6.6.257 or later: clio refuses an older one, naming that version",
                because: "the article relies on the caption names, the plan before a read-only refusal and the dependency warning, completed in 1.6.6.257; clio's column-change floor is 1.6.6.257");
            filters.Should().NotContain("1.6.6.250", because: "the floor moved to 1.6.6.257");
            filters.Should().NotContain("1.6.6.256", because: "below the floor clio refuses the call, so no older-package route is described");
            filters.Should().Contain("For the first dry run use the package the user works in (ask if unknown)",
                because: "package-name is required by the dry run itself, which comes before any read that could name the carrier");
            filters.Should().Contain("compare its `deactivatedCases` with the list the user approved",
                because: "deactivate-cases is one flag for every case the write finds, including one enabled after the dry run");
            filters.Should().NotContain("1.6.6.245",
                because: "the column change ships in a later CrtProcessBuilder cut than the one first planned");
        }
    }

    private static string ReadCollapsedRoutingMap() =>
        Regex.Replace(ProcessGuideSet.ReadRoutingMap(ProcessGuideSet.FindRepositoryRoot()), @"\s+", " ");
}
