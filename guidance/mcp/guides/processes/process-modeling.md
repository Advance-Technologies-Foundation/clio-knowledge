clio MCP process-modeling guide — design Creatio business processes (BPMN)

Moved to `process-modeling-details`: the evidence, version history and reasoning behind these rules,
and the stranded-mapping-row case. Read it to rewire an existing Sub-process element, for a caller
mapping resolving to nothing, or for evidence.

== Which process article to read ==
A build starts at `process-digest`. This article owns the build lifecycle (tools, descriptor, recipe,
modify safety); every other topic has its own owner -- read the one your task needs:
  * `process-digest` - the BUILD CARD: recipe, names, buildable types, the ONE article per element.
  * `process-custom-user-task` - a reusable step with your own C#.
  * `process-custom-elements` - its toolbox entry and Classic panel.
  * `process-element-catalog` - what `create-business-process` can build TODAY; the element catalog is
    `process-element-catalog-details`.
  * `process-diagram-layout` - how the diagram is drawn, and the re-draw refusal.
  * `process-naming` - N1-N10 for every caption and code; open it only to relabel or settle a name collision.
  * `process-data-elements` - a record-event start (signalStart), and the Modify data element.
  * `process-read-data` - the Read data element: modes, outputs, columns, sort, top-N.
  * `process-add-data` - the Add data element: modes, selection, value sources, refusals.
  * `process-delete-data` - the Delete data element and the confirmation owed first. Read it BEFORE
    planning a delete.
  * `process-data-source-filters` - the `filter` those three carry: value sources, date macros, the
    signal-start restriction.
  * `process-parameters` - parameters, mappings, type compatibility, date/time/lookup defaults.
  * `process-formulas` - the `expression` mapping source and the formula vocabulary.
  * `process-branch-conditions` - a conditional flow's condition, branch precedence, and the
    parallel-split hazard.
  * `process-activity-result-branches` - a connector off an activity's results takes a result
    SELECTION, never a formula.
  * `process-perform-task` - the Perform task element and its parameter table.
  * `process-task-performer` - who performs a task: the performer block (the only route to a TEAM) or OwnerId.
  * `process-task-category` - mapping a category or priority, and what degrades silently unmapped (to BUILD
    one, `process-perform-task` suffices). Read it when a field shows a raw Guid or a results dropdown offers
    the wrong set.
  * `process-open-edit-page` - the Open edit page element, and when to choose it.
  * `process-access-rights` - the Change access rights element and its silent no-ops.
  * `process-send-email` - the Send email element: mode, sender, recipients, subject, custom HTML
    body, auto-mode checklist.
  * `process-send-email-template` - the Send email element's TEMPLATE message.
  * `process-approval` - the Approval element and its two notifications.
  * `process-preconfigured-page` - the Pre-configured page element and the page facts to read first.
  * `process-page-swap` - another page in steps that exist, Classic UI to Freedom UI included.
  * `process-sub-process` - the Sub-process element: callee, mirrored parameters, resync.
  * `process-sub-process-when` - WHEN a request needs more than one process: D1, D2, D4.
  * `process-activity-connections` - the "Connected to" links of the Activity a task creates.
  * `process-versions` - the version model and which member runs. Read it BEFORE editing or launching
    ANY existing process.
  * `process-version-writes` - saving a new version, a restore point, rollback.
Each is read WHOLE through `get-guidance`; never infer another article's rule from this one.

== How clio builds processes (read first) ==
- clio makes no LLM call: you own the intent->BPMN translation. NEVER hand-author process metadata, filters,
  or column mappings.
- The build is DECLARATIVE: describe elements + flows + parameters + mappings and clio builds + saves it in
  one call. The diagram is drawn for you; set no positions.
- Tools:
  * list-user-tasks - the user-task palette (name + uid); pass a name as `userTaskName`. Not here: `search`,
    then `get-user-task-signature` (`process-custom-user-task`; an older clio has neither). It lists
    RETIRED schemas (`CallUserTask`, `EmailUserTask`, `SendEmailUserTask`) as equal peers with no
    marker, and TWO share the caption "Send email" (`EmailTemplateUserTask` is the live one,
    `SendEmailUserTask` creates nothing): always key on the schema NAME, never on a caption.
  * create-business-process - build and save a NEW process from a JSON descriptor.
  * modify-business-process - edit an EXISTING process by an ordered list of operations.
  * describe-business-process - read a process back as a graph; from clio 8.1.0.141 a large one is a SUMMARY:
    pass `mode=full` (the whole graph) or `element=<name>` (one element).
    Every `mode=full` in these guides: on clio older than 8.1.0.141, omit `mode`. Per element also
    `connections[]`, `deprecated` (retired user-task schema) and `writesConnectionsAtRuntime`. FALSE: the
    connections persist and compile but are never written - change the element kind or set `CreateActivity`
    true. `null` (not established) is NOT permission: `setConnections` is refused on `false` AND `null`.
  * validate-process-graph - pre-check a planned graph against the connection rules R1-R20
    (`process-activity-connections-details`).
- If a tool refuses for a missing or older CrtProcessBuilder, STOP and ask the user before
  `install-process-builder`: it builds the configuration and restarts the site for every user
  (`core-rules`).

== Descriptor (create-business-process) ==
{
  "name": "UsrAccount_Onboard", "caption": "Account onboarding", "packageName": "<package-name from get-target-package>",
  "elements": [
    { "name": "OnboardingRequestedStart", "type": "startEvent", "caption": "Onboarding requested" },
    { "name": "NotifyAccountOwner", "type": "performTask", "caption": "Notify the account owner" },
    { "name": "EndOnboardingHandedOff", "type": "endEvent", "caption": "Onboarding handed off" }
  ],
  "flows": [ { "source": "OnboardingRequestedStart", "target": "NotifyAccountOwner" },
    { "source": "NotifyAccountOwner", "target": "EndOnboardingHandedOff" } ],
  "parameters": [ { "name": "AccountNameParameter", "type": "Text", "direction": "In",
    "caption": "Account name" } ],
  "mappings": [ { "elementName": "NotifyAccountOwner", "elementParameter": "<ParamName>",
    "processParameter": "AccountNameParameter" } ]
}
- `packageName` must accept edits: the package the user named, else the application's (`package-name`
  from `get-app-info` / `create-app`), else the environment's current one, resolved with ONE
  `get-target-package` call (`clio-run`; add `package` for a named or application package; it answers
  `package-name`). Never guess one from `list-packages` (`process-modeling-details`).
  On `success: false` relay its error and ask; never substitute a package.
- `name` is the local element handle used by flows (`source`/`target`) and mappings (`elementName`);
  it is `name`, not `id`. A `userTask` element auto-carries the task's parameters; map values into them
  with `mappings`. For a record trigger use `signalStart` (`process-data-elements`).
- EVERY code and caption in these guides' examples is N1-N10 compliant (`process-naming`):
  copy their SHAPE, not just their fields - never a generated `Start1` / `task1` / `End1`.

== Build recipe (intent -> running process) ==
Before step 1 you MUST read `process-element-catalog` (or `process-digest`, while every element you
plan is on its buildable list): an unbuildable plan fails only at build time. For a NEW process, or a
change for EACH item of a set, you MUST also check the D1/D2/D4 triggers of `process-sub-process-when` first (in short on
`process-digest`): they decide how many processes the request is.
1. Translate the request into a graph (starts, activities, flows, ends, parameters, mappings) and
   name them per N1-N10 in `process-naming` (a build: the card's Names block).
   ONE START PER TRIGGER the process must react to: a process run both when a record is ADDED and
   when it is CHANGED carries TWO signal starts, not two processes and not one trigger. Signal and timer starts may be several (a message start is no trigger); the SIMPLE (manual) start only
   once (`validate-process-graph` R3 and the build enforce it). Two starts need
   CrtProcessBuilder 1.6.2.24 or later on the environment AND clio 8.1.0.131 or later; older ones refuse
   the second start (`process-modeling-details`). Starts sharing a chain: `process-multi-start`.
2. (recommended) `validate-process-graph(graph)` -> fix every error-severity finding.
3. `list-user-tasks` -> pick the exact `userTaskName`(s) for your activities.
4. `create-business-process(descriptor)` -> builds + saves in one call. Pass the descriptor as the JSON
   object itself; an older clio answers "must be a string": pass the same JSON as a string.
5. Verify with `describe-business-process mode=full` (element types, user-task names, parameter sources +
   direction - an output you can map FROM has `isOutput:true`, not `isResult` - and the signal
   trigger), never with a raw `execute-esq`/`odata-read` of the process record. A runtime check is
   optional (the user's choice); use `run-process` or `trigger-smoke` (`core-rules-details`).
6. Change it later with `modify-business-process`, same shapes as a build. Ops: addElement /
   removeElement / addFlow / removeFlow / addParameter / addMapping / setParameter / removeParameter /
   setFilter / clearFilter / setSignal (a signalStart's trigger + tracked columns, in place) / setFlow /
   setFlowCondition / setFlowResults (`process-activity-result-branches`) / setConnections /
   clearConnections ("Connected to" links, `process-activity-connections`) / addUsing / removeUsing /
   setTimer (`process-timer-start`) / setMethods / setElement, which changes element-level fields in place:
   * `useBackgroundMode` where the element OFFERS it (some kinds do not:
     `process-element-catalog`);
   * `caption` on any element - renames it IN PLACE, code and UId kept (rules: `process-modeling-details`); NEVER
     remove and re-add an element to rename it;
   * `readData` / `changeData` / `addData` on the matching data element only (partial-update,
     mode-switch and retarget rules: `process-read-data`, `process-data-elements`, `process-add-data`);
   * `deleteData` on a Delete data element only - MUST: a target retarget clears the record filter, and
     without one the element deletes nothing and fails at run time, so re-issue `setFilter` in the same
     batch; state the object and the records and get an explicit yes first, as for a build
     (`process-delete-data`);
   * `accessRights` on a Change access rights element only - MUST: a supplied `add`/`remove` REPLACES
     that whole collection on live records, destroying every grant it does not restate while widening
     access to whoever it names, silently at run time; show the user the target object, the
     record `filter` and every grantee with its operations and level, and get an explicit yes first
     (`process-access-rights`);
   * a `chatMessage` block - partial; a switch to custom needs `message` (`process-send-chat-message`);
   * a `creatioAi` block - another Sub-agent retargets the element, `resync` re-reads its Sub-agent, a sent
     `files` list REPLACES (`process-call-creatio-ai`);
   * an intermediate event's block - REPLACES it whole; a `signalThrow` follows the throw question there
     (`process-intermediate-events`);
   * a sendEmail `email` block - a partial update; recipients MATCH-OR-APPEND (none removable), a sent
     `email.attachments` list REPLACES (`process-send-email-attachments`; only when the FULL contract names it).
- On a file-design-mode (FSD) stand a built process is NOT runtime-active until it is loaded FS->DB
  and published.
- Do NOT run `compile-creatio` to "make a process runnable" unless its save WARNED it cannot run until
  compiled (a `scriptTask`; then pass `process-name`), `package-name` when the CLASS of a user task is not loaded,
  and do NOT read a raw system record (`odata-read`/`execute-esq`) to decide readiness - read status back with `describe-business-process mode=full`.
  No `NeedXxx` / `IsXxx` column of a raw read is a compile instruction. WITHIN A PROCESS three
  things pull a compile in. Two are C# YOU authored: a `scriptTask` (with the `methods` it calls) and a
  `userTask` with an after-activity-save script. The third is an existing process the runtime does not interpret:
  ANY edit of it owes a compile, and until then it runs as BEFORE the edit, with no error. All else, USING a
  compiled user task included, runs without one. Other schemas (source code, business objects, value lists,
  a CUSTOM user-task schema - `process-custom-user-task`) carry their own compile obligations.

== Set what was asked for, and nothing else ==
- An OPTIONAL field the request did not mention stays OUT of the descriptor: it changes behaviour nobody
  chose; describe reports what is WRITTEN, so absence means "not set", never "off".
- Required fields need no guessing: the server REFUSES and names what is missing. When that is a BUSINESS
  decision the request did not make - who approves, who performs, whom to notify - ASK; never reuse one from a
  process built earlier in the session.

== Modifying an existing process — safety rules (modify-business-process) ==
- ALWAYS `describe-business-process mode=full` first. Confirm the edit from the write's own digest (`changes`).
  It only NAMES a changed element: read its new values with `element=<name>`. No digest, no reason: re-describe.
- The modify path runs NO structural validation (only create validates the graph):
  `removeElement` / `removeFlow` can leave the process unreachable or with dangling paths, yet the save
  succeeds. `removeElement` also CASCADES - it deletes every flow touching the element and the
  mappings TARGETING it, but does NOT re-join the gap, and mappings/values READING its outputs may
  survive as dangling references. Add the bridging `addFlow` in the same operations array, then
  re-describe and clean up leftover references.
- **`removeFlow` takes `source` and `target` ONLY — MUST strip `kind` and `condition` first.** It
  resolves the flow by the PAIR, so a field carried over from `describe` is REFUSED, and the refusal
  ABORTS THE WHOLE atomic BATCH. Do not rely on the refusal:
  it is version-dependent (`process-modeling-details`).
  `process-branch-conditions` owns the same rule for `setFlow` and `setFlowCondition`.
- Before removals, run `validate-process-graph` on the graph AS IT WILL BE after your operations, and confirm
  destructive removals with the user.
- Constructs the builder cannot create (inclusive/event-based gateways, custom-signal starts, event sub-processes;
  full list in `process-element-catalog`) survive a save untouched as data - but you CAN still remove or
  rewire them by name, unwarned.
- The SUB-PROCESS element is NOT on that list - it is buildable (`type:"subProcess"`, from CrtProcessBuilder
  1.6.3.26) and the build path warns you. CREATING one is safe; REWIRING an existing one - retargeting its
  called process, deleting it, editing its parameters - is high-risk. The build path REFUSES a retarget while
  anything reads from the element, or did when the request started; the remedy is in `process-sub-process` -
  never clear the reader in the same batch. A MULTI-INSTANCE one is de-converted, edited and re-converted
  (`process-sub-process`). `validate-process-graph` checks no parameter or mapping, so
  planning catches none of this. CONDITIONAL flows belong on this list even though you CAN build one
  (`process-branch-conditions`): removing the last conditional flow off an element drops its
  synthesized gateway, so EVERY outgoing flow is taken - a parallel split that describe reports as plain
  `kind: "sequence"` flows (`process-modeling-details`). Treat such a process as high-risk: prefer additive
  edits, do not remove or rewire those elements, and tell the user what you left alone.
- Only add/remove element/flow and `setFlow` re-draw the WHOLE diagram (1.6.6.125+); if that
  REPLACES an arrangement the server REFUSES and asks. Read `process-diagram-layout` before editing a process whose diagram matters.
- You MUST read `isActiveVersion` from the describe output before ANY modify of a process that is not a build in
  progress (`process-version-writes`): a modify overwrites the ONE schema you named, and the overwrite is
  irreversible either way. TRUE: you would overwrite the graph the runtime executes - get explicit confirmation
  (the edit request is not one; `process-version-writes` says what is) and offer
  `modify-business-process-as-new-version`: the SAME operations against a new version, or an EMPTY operations
  array first as a snapshot, then the in-place edit. FALSE: the graph you hold is not the one that runs, so do
  NOT modify it -- re-describe by `activeVersionSchemaUId` and edit that member, or report the standing and ask.
  `process-versions` owns every other outcome and the identity rules; `process-version-writes` owns what to ask
  before activating.
