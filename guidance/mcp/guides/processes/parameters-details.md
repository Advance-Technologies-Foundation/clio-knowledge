clio MCP process-parameters-details guide — a Sub-process element's parameters at run time and after a re-sync

A details article of the process guide set, reached through `process-parameters`, which points here; a build starts at `process-digest`.
This article is the authoritative owner of what a SUB-PROCESS element's parameters do at RUN TIME (the re-sync
rule, what a re-sync costs and reports, how values cross, which callee version runs, what `inSync`, describe
and the designer card can show, how a rename is followed); the evidence for the binding rule
`process-parameters` owns, with the Formula-per-branch shape; and the default direction switch in full
(conditions, responses, measurements) with the steps before you change an existing parameter's direction.
`process-parameters` keeps parameters, the direction rule, mappings, type compatibility and the default-value
rule; read that first.

== Sub-process element parameters at run time ==
- A SUB-PROCESS element's parameters are the CALLED process's contract, copied onto the element and re-derived
  whenever the platform builds a schema instance. `process-sub-process` owns the BUILD contract - how the callee
  is named, which directions keep a value, what `resync` refuses. Here: what the call does at RUN TIME and how little of it shows:
  * THE RULE: after any change to a called process's parameters, re-synchronize every caller with `subProcess:
    {resync: true}`, a MULTI-INSTANCE element included (de-converted, re-synchronized, re-converted around the
    same five). Skip one and its values, bound by NAME, quietly stop arriving. Nothing lists a process's
    callers: `execute-esq` over `VwProcessLib` gives the candidates, then `describe` each and look for a
    `subProcess.process` naming it.
  * A `setElement` carrying NO `subProcess` block does not write THE ELEMENT: the rest of the edit applies, and
    the element is only reported as a re-synchronization OWED. Three shapes DO re-synchronize, and two are easy
    to send by accident: `{resync: true}`, any block naming the process ALREADY called (`resync: false` does not
    decline it - that only declines when no process is named), and an EMPTY `subProcess: {}`. A block naming a
    DIFFERENT process is a retarget: it replaces the whole contract, and `process-element-catalog` owns its
    refusals.
  * WHAT A RE-SYNCHRONIZATION COSTS. Where the callee legitimately DROPPED a parameter and the write LANDS, the
    platform removes that parameter AND DELETES ITS MAPPING ROW, flags every element that referenced it invalid,
    and any replacement it creates carries a NEW UId - so re-selecting the process does not restore
    the binding. Where the callee cannot be delivered at all, the same removal happens in memory and is
    DISCARDED with the refusal: nothing is saved. A re-sync that was not needed is otherwise safe, with one
    cost: it clears values that came from the callee's own defaults, keeps the ones the caller wrote, and says
    so in its notices.
  * READ ALL THE NOTICES. A re-sync answers with what the platform's diff moved - parameters ADDED, REMOVED,
    RENAMED, RETYPED, values CLEARED - separately the references left DANGLING (sites still bound to a parameter
    the element no longer carries), and whether it SKIPPED the element, for a self-reference or a callee it
    could not read. Two answers look like success and are not. An EMPTY diff is what you get when the load
    already converged the element: "nothing left to see", not "nothing changed". And a notice saying the
    dangling scan could not complete does not mean nothing broke. THE ONE POSITIVE SIGNAL: a `resync: true` that
    RETURNS AT ALL guarantees every parameter the callee currently declares is now present on the element - the
    write refuses rather than save a copy that did not land.
  * WHAT THE DANGLING NOTICE CATCHES, from CrtProcessBuilder 1.6.3.26, is the sites the platform's own pre-save
    validation does not catch first - a stored blob such as a Modify-data element's column bindings. A reference
    this package wrote (a formula or a mapping, both stored as `Script`) is usually refused by that validation
    before the re-sync reports it; usually, because that refusal is gated on an application-CONFIGURATION
    key, `Feature-UseVerificationOfProcessParameterDirection`, default ON and not switchable from the product
    UI. Where it is off the notice reaches those sites too, and it can name several in one message.
  * WHY IT MATTERS: values cross by parameter NAME, matched CASE-SENSITIVELY, and the receiving side ignores
    direction - the copy-back writes into whatever element parameter carries the callee's name, `In` included. A
    name present on only one side is SKIPPED, on the interpreted path with no exception and no log line.
    Requiredness is never validated on either side. A COLLECTION-typed parameter crosses like any other; what
    does not cross is a member of a collection ITEM's structure. The cases that bite: a parameter the callee
    DROPPED, one it renamed while the element stayed BEHIND, and - for that parameter alone - one it ADDED that
    nobody mapped. A RETYPE still crosses. To USE an output, map FROM it: name the element and the parameter as
    the SOURCE of a mapping onto a process parameter or another element's input.
  * AND WHICH PROCESS ACTUALLY RUNS is not the one you synchronized against, if the callee is VERSIONED. Design
    time uses the stored UId; run time resolves that UId's family and executes its ACTIVE VERSION. So a caller
    re-synchronized against the version you edited can still call another, and no read says so - check which
    callee version is active before concluding a correct re-sync fixed the delivery.
  * `inSync` IS NOT A DRIFT REPORT. It compares NAMES only, CASE-INSENSITIVELY, in ONE direction: whether every
    parameter the callee declares is PRESENT on the element. So it catches an ADD, and misses a REMOVE, a
    caption change, and a CASE-ONLY code rename, which the runtime does bind on. On a MULTI-INSTANCE element it
    says nothing EITHER way: it reads the ROOT parameters, which there are the five service ones, so it is
    `false` whenever the callee declares anything and VACUOUSLY TRUE when it declares nothing. Check
    `multiInstance` first, then `multiInstanceOptions.calleeInSync`: the same test one level down, in the
    collections' item properties, where that element's contract lives. `false` there DOES mean a
    re-sync is owed (`subProcess.resync: true`). A `true` means nothing on its own - besides the
    vacuous case, the read repairs the element on its way to you: materialising a schema instance from metadata,
    and every fetch of the DESIGN instance, re-synchronizes its sub-process elements. Never read `true` as
    "intact".
  * A parameter on the element that the callee does NOT declare is not necessarily damage: one the CALLER
    created, with no mapping row, is legitimate and permanent - no re-synchronization removes it.
  * IF YOU NEED `inSync` AS EVIDENCE: save the caller, `describe` it once, change the callee, `describe` again.
    Step 1 is a WRITE that converges and persists the element, erasing any earlier drift, and the caller must
    not be saved again in between - a second save re-converges and re-persists it. If that does not fit, just
    re-synchronize - its notices are computed against the callee as currently held, which a save of the CALLEE
    refreshes.
  * A RENAME is followed automatically. The element parameter is paired to the callee's through the mapping
    row's source UId rather than by name, so the element's copy keeps its own UId while its name, caption, data
    type, direction and five other properties are overwritten from the callee. Its VALUE survives only with BOTH
    a provenance stamp saying the caller wrote it and a direction of `In` or `Variable`; the notice says whether
    it survived, not which condition failed. Anything YOU wrote naming the old parameter is NOT followed; update
    it by hand.
  * THE DESIGNER CARD cannot check any of this. Its parameter row shows a type icon, a direction icon, the
    caption (the CODE when there is none) and the mapping value - no code column. Opening the card re-derives
    the element's parameters and re-attaches the stored values BY NAME, so a code rename can leave the row EMPTY
    while the caller's stored mapping is intact: the carry-over did not match, the data is not gone. Do not
    re-map on the strength of one, and DO NOT SAVE the caller from that card - re-deriving drops the unmatched
    parameter's mapping row in memory, and saving persists that. Close it and read `describe-business-process
    element=<name>`, which reports each sub-process element parameter with its `source` and `value`. (Observed once,
    2026-09-17, only with the caption renamed alongside the code; unexplained - assume EITHER rename can do it
    until re-measured.)
  `describe` reports the element's parameters as the instance it was handed carries them.
  `direction` and `isRequired` are re-copied from the callee on every synchronization; `isResult` only when the
  element parameter is CREATED, so a callee that later flips it leaves the element reporting the old value, and
  no re-sync reports or fixes that.

== A process-parameter mapping is a binding — evidence and the Formula-per-branch shape ==
`process-parameters` owns the rule; this is its evidence and the shape for the case it warns about.
- Measured on a sandbox stand (October 2026) with `run-process` result parameters and `trigger-smoke`:
  * a parameter bound to a Read data column read EMPTY in a Formula placed BEFORE the read and the
    column value in one placed after it - the binding is evaluated on every read, not once at start;
  * two mappings onto one parameter kept only the LAST one listed, with no error;
  * two signal starts (record added / modified), each reading the triggering record and mapping its `Name`
    into one shared parameter: the run started by the FIRST signal read it EMPTY, because the surviving
    binding points at the other branch's read, which never ran. The same process
    with a Formula per branch produced the record's name;
  * a Formula writing a parameter that still carries a binding wins over it.
- Signal starts on ONE object that share a chain merge their record Ids with `mergeFrom` instead
  (`process-multi-start`). A Formula per branch - the shape below - SETS a shared parameter everywhere else
  (starts on different objects, a timer or message start, gateway branches), and also for these two starts on
  a clio whose `create-business-process` contract does not name `mergeFrom`:
```
"elements": [
  { "name": "RequestAddedSignal", "caption": "Request added", "type": "signalStart", "signal": { "entity": "UsrRequest", "on": "added" } },
  { "name": "RequestModifiedSignal", "caption": "Request modified", "type": "signalStart", "signal": { "entity": "UsrRequest", "on": "modified" } },
  { "name": "ReadAddedRequest", "caption": "Read added request", "type": "readData", "readData": { "source": "UsrRequest", "mode": "first" },
    "filter": { "object": "UsrRequest", "logicalOperation": "and", "conditions": [ { "column": "Id",
      "comparison": "equal", "elementParameter": { "elementName": "RequestAddedSignal", "parameter": "RecordId" } } ] } },
  { "name": "ReadModifiedRequest", "caption": "Read modified request", "type": "readData", "readData": { "source": "UsrRequest", "mode": "first" },
    "filter": { "object": "UsrRequest", "logicalOperation": "and", "conditions": [ { "column": "Id",
      "comparison": "equal", "elementParameter": { "elementName": "RequestModifiedSignal", "parameter": "RecordId" } } ] } },
  { "name": "SetDaysLeftFromAddedRequest", "type": "formulaTask", "caption": "Set days left from added request",
    "formula": { "body": "[#ReadAddedRequest.ResultEntity.UsrDaysLeft#]", "resultProcessParameter": "DaysLeftParameter" } },
  { "name": "SetDaysLeftFromModifiedRequest", "type": "formulaTask", "caption": "Set days left from modified request",
    "formula": { "body": "[#ReadModifiedRequest.ResultEntity.UsrDaysLeft#]", "resultProcessParameter": "DaysLeftParameter" } }
]
```
  Declare the shared parameter as a helper - no caller passes or reads it:
  `"parameters": [ { "name": "DaysLeftParameter", "type": "Integer", "direction": "Internal", "caption": "Days left" } ]`.
  Flow each start into its own read, each read into its own Formula and both Formulas into the shared next
  step; `mappings[]` carries no `targetProcessParameter` entry for `DaysLeftParameter`. One mapping per branch
  instead is the shape the build warns about, and it reads the default on every run but one branch's.

== The default direction switch, in full ==
`process-parameters` owns the direction rule: state a direction on every parameter you declare. This is what clio
8.1.0.153 and later (its bundled CrtProcessBuilder 1.6.6.172) does when a direction is left out, and what it says.
- THE SWITCH. A top-level parameter that a create-business-process, modify-business-process or
  modify-business-process-as-new-version request creates with no direction (and that no later setParameter in that
  request gives one), which an element of the process fills (an element output mapped onto it, an expression that
  reads an element, or a Formula element's result), and which is not a collection, is saved as Internal. The
  response carries a warning naming it and the way back: if the process returns the value to a caller, set Out (or
  Variable when a caller also passes it in). A constant default does not count as filling it.
- NEVER SWITCHED: a direction the request states - a stated Variable on a parameter the request creates and an
  element fills is kept and advised once, in that request; a FileCollection, which keeps its Variable default and is
  never advised; and a parameter that existed before the request.
- AN EXISTING PARAMETER. When the request makes an element fill an existing Variable parameter - maps an element
  output onto it, maps an expression that reads an element onto it, or points a Formula element's result at it (an
  edit that keeps the Formula's target does not count) - it stays Variable and the response reports it. The report
  adds that other processes may already call it, that changing its direction clears a calling Sub-process element's
  mapping for it on that caller's next synchronization with no error, and that its callers must be found (or the
  user asked) first. It is a report, never an order to switch.
- BEFORE YOU CHANGE THE DIRECTION of a parameter that existed before the request: change it only when the user
  asked for that change; otherwise ask the user first. The caller check - `execute-esq` over `VwProcessLib` for the
  candidates, then `describe` each and look for a `subProcess.process` naming this process -
  finds Sub-process callers only. A Creatio AI skill built on the process and a page button
  that runs it are callers it cannot see, so never conclude from it that nobody calls the process. With the user's
  answer: if no caller passes or reads it, Internal keeps it out of the signature; a caller that only reads it needs
  Out; a caller that passes it in keeps it Variable. After the change, re-synchronize every Sub-process caller with
  `subProcess: {resync: true}` and read its notices.
- ONLY WHAT A REQUEST TOUCHES IS JUDGED, so no warning after a modify does not mean the process has no Variable
  helpers, and an older CrtProcessBuilder neither switches nor advises. Neither is a reason to look for them: a
  request changes only the directions the user asked for, and a report on an existing parameter is passed to the
  user, not acted on.
- Measured on Creatio 10.2.522 (.NET Framework, MSSQL) with CrtProcessBuilder 1.6.6.172, 2026-11-13: Formula-,
  mapping- and expression-filled parameters declared with no direction read back Internal,
  a stated Variable stayed Variable with the advice, a constant-only one stayed Variable with no warning, a
  FileCollection a Process file element fills stayed Variable with no advice, and a modify that mapped onto an
  existing Variable parameter kept it and advised once, asking for its callers first.
