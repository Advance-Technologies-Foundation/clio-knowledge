clio MCP process-call-creatio-ai guide - the Call Creatio.ai element, a Sub-agent call (callCreatioAi)

Scope
This guide owns the `creatioAi` block of the Call Creatio.ai element (`ExecuteIntentUserTask`, package CrtCopilot),
which the Process Designer palette names "Sub-agent". Process file: `process-files`.
Needs CrtProcessBuilder 1.6.6.268 or later on the environment. The default create contract lists
`creatioAi (callCreatioAi)`; a clio without it refuses the block before sending. Always read the element back.

== When to use it, and when not ==
The element calls ONE Creatio.ai Sub-agent (a Workflows Skill) with the inputs you map;
later elements read its outputs and branch on its outcome.
Not this element:
- a Skill whose Where to use is Prompt agents, a Prompt agent, a Workflow agent or a System intent: refused, a process
  cannot call one;
- creating or changing a Sub-agent, its prompt, parameters or LLM model: Creatio.ai's designer, not a process tool;
- a case step: none calls it; use a sub-process step whose process contains it.

== The block ==
`creatioAi {agent?, agentUId?, files?, resync?}`, on `create-business-process`, `addElement` and `setElement`
(`elementUpdate.creatioAi`):
"elements": [{ "name": "SummarizeContacts", "type": "callCreatioAi", "caption": "Summarize contacts",
  "creatioAi": { "agent": "UsrContactSummarizer" } }]
- `agent`: the Sub-agent's code or caption, case ignored; `agentUId`: its schema UId. ONE of them is REQUIRED on
  `create-business-process` and `addElement` (an element with no Sub-agent fails at run time); both only when they
  name the same Sub-agent. `agent` resolves by code, then by caption, then as a UId; the first match decides.
- `files`: files for the Sub-agent (== Files ==). `resync`: `setElement` only, refused on create.
- `type: "callCreatioAi"` without the block, and the block on another type, are refused. Without CrtCopilot the type
  is refused, naming the package.
- On create the Sub-agent is selected before `mappings[]`, `flows[].results` and the other blocks, so they can name the
  parameters it generates; on modify put the `addElement` or `setElement` first.

== Which Sub-agent ==
SELECTABLE, as in the designer's list: type Skill, Where to use = Workflows, and Active - or In development when the
CALLING user has the `CanDevelopAISkills` right (built with a notice: a run under the user's permissions without
that right ends `InactiveIntent`; activate it before the process goes live). Where the environment lacks that system
operation nobody holds it: activate the Sub-agent.
REFUSED, nothing saved, one message naming every failing condition and its remedy: another type, Where to use =
Prompt agents (`Chat`), Deactivated, In development without the right. Also refused: a
name matching no Sub-agent; a caption shared by several (the refusal lists their codes: send one); codes differing only
in case, unless `agentUId` names one; `agent` and `agentUId` naming two; a Sub-agent that cannot be read; a Sub-agent
parameter named like one of the element's fixed parameters or a files slot (`Files<N>`), not a valid identifier, or
one name used twice, case ignored: rename it in the Sub-agent.
FINDING ONE:
1. A build naming an unknown Sub-agent saves nothing and lists the Sub-agents a process may call FOR YOU (code and
   caption). Pick the one that fits; when several do, ASK the
   user; never guess. None listed: none is callable.
2. To browse with status and mode, read every row and filter YOURSELF on Mode value
   `5f2dc095-4543-4972-b6bc-6599bf6bc3fd` (Workflows) and Status; captions are localized: a filter on `Code` or `Mode`
   is silently IGNORED and returns all rows; only Skills are listed (with the ShowSystemIntent feature on, all types:
   add a `Type` column and keep Skills); it ignores the In development right: the refusal list decides:
   clio-run { command: "execute-esq", args: { environment-name: "<env>", query: { rootSchemaName: "CopilotIntent", columns: { items: { Id: { expression: { expressionType: 0, columnPath: "Id" } }, Code: { expression: { expressionType: 0, columnPath: "Code" } }, Name: { expression: { expressionType: 0, columnPath: "Name" } }, Mode: { expression: { expressionType: 0, columnPath: "Mode" } }, Status: { expression: { expressionType: 0, columnPath: "Status" } } } } } } }
3. Its parameters: add the element and read `creatioAi.inputs` and `outputs` back, or before building send this
   (the filter is a `filterType: 6` group with `items`; a filter on `Intent` returns no rows):
   clio-run { command: "execute-esq", args: { environment-name: "<env>", query: { rootSchemaName: "CopilotIntentParameter", columns: { items: { Code: { expression: { expressionType: 0, columnPath: "Code" } }, SourceCollection: { expression: { expressionType: 0, columnPath: "SourceCollection" } }, DataValueTypeUId: { expression: { expressionType: 0, columnPath: "DataValueTypeUId" } } } }, filters: { filterType: 6, logicalOperation: 0, items: { byIntent: { filterType: 1, comparisonType: 3, leftExpression: { expressionType: 0, columnPath: "[CopilotIntent:Id:Intent].Id" }, rightExpression: { expressionType: 2, parameter: { dataValueType: 0, value: "<Sub-agent Id>" } } } } } } } }
4. NONE FITS: STOP; no placeholder element. The user creates the Sub-agent in Creatio.ai (a Skill, Where to use =
   Workflows, activated); then build.

== Inputs: mappings ==
The element gets one parameter per Sub-agent input and output, same name and type. Bind an input as any mapping
(`process-parameters`): `mappings[]` on create, `addMapping` on modify, the Sub-agent's parameter name as
`elementParameter`.
"mappings": [
  { "elementName": "SummarizeContacts", "elementParameter": "Contacts", "sourceElement": "ReadContacts", "sourceElementParameter": "ResultCompositeObjectList" } ]
- A shipped process calling the same Sub-agent shows what feeds each input: describe it (never edit), bind alike.
- An unbound input is allowed, with a notice; it is sent with its type's default (0, false, an empty id or date),
  which the Sub-agent reads as a real value.
- A COLLECTION input (type CompositeObjectList, "Serializable list of composite values" in the Sub-agent) takes a FULL
  collection only: a Read data element's `ResultCompositeObjectList` (mode `collection`), a sub-process output or a
  process parameter of that type. REFUSED, nothing saved: a value, a formula, an item of a collection, a source that
  is not a collection, a mapping onto an item of the input, and an entity collection (`ResultEntityCollection`: map
  `ResultCompositeObjectList` instead). A single-value input takes no collection: change the input's type in the
  Sub-agent.
- REFUSED too: any mapping onto an output (fixed or the Sub-agent's: the Sub-agent fills it; read it downstream), and a
  raw mapping onto `IntentSchemaUId` (send `creatioAi.agent`).
- `CopilotRootSessionId` is bound for you to the process parameter `CopilotWorkflowRootSessionId` when the process
  has one and the input is unbound, on a select, re-sync or `files` change.

== Outputs and status branches ==
- Read outputs with `sourceElement` + `sourceElementParameter`: its own outputs by name, and the fixed
  `ExecutionStatus` (the outcome code as text), `ExecutionStatusId` (its id), `ErrorMessage`, `WarningMessage` (declared
  inputs not sent, or sent names the Sub-agent lacks, `Files<N>` included: never branch on it being empty) and
  `ResponseText`. The Sub-agent's outputs are written only on a successful call, only those
  its answer names; none when the Sub-agent sets its own response JSON schema (read `ResponseText`).
- Branch on the OUTCOME with the activity-result dialect (`process-activity-result-branches`): `flows[].results` on
  create, `setFlowResults` on modify. They take the codes `ExecutedSuccessfully`, `FailedToExecute`,
  `CantGenerateGoodResponse`, `InsufficientPermissions`, `ResponseParsingFailed`, `IntentNotFound`, `WrongIntentMode`,
  `InactiveIntent` (case ignored), or the English designer captions as aliases (Success,
  Execution Error, No Response, No Permissions, Parsing Error, Not Found, Unsupported, Inactive), or the outcome id.
  Anything else is refused, listing them.
  { "source": "SummarizeContacts", "target": "SaveSummary", "kind": "conditional", "results": ["ExecutedSuccessfully"], "label": "Success" },
  { "source": "SummarizeContacts", "target": "NotifyFailure", "kind": "default", "label": "Failed" }
- A status branch created without `label` (`flows[].results`, `addFlow`) takes the designer's: the ticked captions
  joined by ", "; changing its results refreshes an empty or default label and keeps a written one. A
  branch whose generated flow name has a twin stays unlabelled.
- Status branches with no default flow leave some outcomes uncovered: the process STOPS at the element on one of
  those. Add a `default` flow unless that stop is intended. The answer warns only when the request also builds, adds,
  `setElement`s or maps onto the element: after a branch-only modify, check the coverage yourself.
- With NO status branch (a plain flow out) a call that ends with an outcome code takes that flow: a failed call
  does not stop the process, its outputs stay empty. When a later step writes the outputs, branch on
  `ExecutedSuccessfully` and add a `default` flow.

== Files ==
`files` is the designer's Add files: one slot `Files<N>` per entry, in list order on create. On
`setElement` a kept slot keeps its number and a new entry takes the lowest free one: read the slot names back before
another element reads a slot.
"creatioAi": { "agent": "UsrContractChecker", "files": [ { "sourceElement": "ReadFiles", "sourceElementParameter": "ObjectFiles" } ] }
- An entry is written as an `email.attachments` entry and takes the same sources and per-entry refusals
  (`process-send-email-attachments`, == The entry ==): `processParameter`, `sourceElement` + `sourceElementParameter`
  or `expression`; `value` is refused; so is a Process file element's `Files` input; more than 1000 entries are
  refused. As there, a multi-instance element is refused. An unscoped Process file source is REFUSED as for an email, naming this element. On `create-business-process` the source element, and every element a formula entry
  reads, must be declared EARLIER in `elements[]` (forward reference); modify does not judge order.
- A file COLLECTION (a Process file output such as `ObjectFiles` or `ReportFiles`, a FileCollection) binds the slot
  to the collection and its `Files<N>FileLocator` item to the collection's file.
- A SINGLE File (a File process parameter or a single-file output), or an `expression`, binds only the item. A single
  File builds with a notice, and it is a hazard: when that file is EMPTY at run time the PROCESS fails on this element
  (a platform defect, measured). No status branch catches it: keep a file in the source, pass a collection, or guard
  it: a conditional flow `[#File#] != null` into the element, a `default` flow past it (measured). An
  `expression` must yield one file.
- Write the slots only through `creatioAi.files`: a mapping (`mappings[]`, `addMapping`) or a Formula element's result
  onto `Files<N>` or its item (any case) is refused. Unlike Send email, no notice flags duplicate entries,
  sub-process files or an `expression` entry.
- `setElement` with `files` REPLACES the slots: a slot whose stored binding matches an entry is kept, every other slot
  is removed, new entries get new slots; `[]` removes them all; omitted, they are untouched. A slot spelled in another
  case (`files1`), never read at run time, is replaced. A notice names the removed slots (not their sources): describe
  right before sending and send the whole list. Removing a slot something reads or a Formula element writes into is
  refused, naming them; the check reads the process as the request found it: remove those readers in a SEPARATE,
  earlier call. A retarget or a re-sync never touches the slots.

== Changing it (modify) ==
`setElement` with `elementName` and `elementUpdate.creatioAi`. A block naming nothing (no `agent`, `agentUId`,
`files`, `resync: true`) is refused; `resync: false` opts out of nothing.
- ANOTHER Sub-agent (`agent` or `agentUId`): a RETARGET, checked for eligibility as on create:
  * a parameter of the same name is KEPT with its id, binding and readers (re-tagged); one whose type or direction
    changed loses its value; one the new Sub-agent lacks is REMOVED with its binding, with no notice: read back;
  * REFUSED, nothing written, while anything reads a parameter the switch removes or retypes, naming each reader.
    Remove or re-point those uses in a SEPARATE, earlier call: the check reads the process as the request found it;
  * the caption is ALWAYS renamed to `<new Sub-agent caption> <N>` (setElement takes no caption).
- The SAME Sub-agent (a described block sent back): not judged for eligibility again, so one deactivated since is
  kept, with a warning; an element in sync keeps its parameters, bindings and readers, a drifted one is re-synced as by
  `resync: true`, under its reader guard, which can refuse; to avoid that, send `files` alone: its re-sync then runs
  only if nothing reads what it removes or retypes, else is skipped with a notice. Its Sub-agent deleted or unreadable: `files`
  is applied and the skipped re-sync reported.
- `resync: true`: re-reads the stored Sub-agent under the same reader guard; the answer lists the changes. Refused
  when the element calls no Sub-agent or it is not found or unreadable: select one with `agent`.
- ANY other `setElement` on the element (`useBackgroundMode`, a `files`-only block) re-syncs it too, noting what
  changed. When that would remove or retype a parameter something reads, or the Sub-agent is gone or unreadable, it is
  skipped with a notice, never refused.
- Parameters with no Sub-agent tag whose name the Sub-agent does not declare are kept, with a notice on a `creatioAi`
  setElement: their inputs are still sent at run time. The user removes stale ones in the Process Designer
  (not `removeParameter`: it removes a PROCESS parameter).

== Notices (warnings: the process saves) ==
Tell the user each notice the answer carries. One names a missing dependency (CrtCopilot or the Sub-agent's
package): a designer save adds it, this tool does not; add it, or an install elsewhere may lack the Sub-agent.
Checked only when the Sub-agent is selected or switched; there, none means none was found: do not predict one.

== Run time ==
- The call needs a working Creatio.ai service and the `EnableStandaloneApi` feature. It runs in the system security
  context (every operation check passes) unless the top-level process uses the user's permissions: then the user needs
  the `CanRunCreatioAIApi` operation and the execute right on the Sub-agent. A failed gate (the feature off
  too, in any context) ends `InsufficientPermissions`.
- Every input created in this process, `Files<N>` slots included, is sent by NAME, bound or not.
- A failed call is an OUTCOME, not an error: the element completes with that code and `ErrorMessage`, and the process
  takes the matching branch (measured: `FailedToExecute` on a refused call, `InactiveIntent` for a Sub-agent
  deactivated since the build).
- A service that takes the call and never answers keeps the element running at 12 min (measured).
- From a process, a Sub-agent gets none of its own actions (measured).
- A Sub-agent DELETED after the build (or an element with none) fails the element and the PROCESS: no `IntentNotFound`
  branch is taken (measured).
- A late answer completes the element only on success; a late failure leaves it waiting, no status written; a
  cancel from the Creatio.ai chat that started the process cancels the PROCESS (from the source).

== Read back ==
`describe-business-process` (`process-name` with `element=<name>`, or `mode=full`) returns the `creatioAi` block: `agent` (the code; the
raw stored UId when not found), `agentUId`, `files` (each slot as an entry plus describe-only members such as `slot`), and the describe-only `agentCaption`, `agentType`, `agentMode`, `agentStatus`, `found`, `selectable`,
`inputs` (name, type, `bound`), `outputs`, `results`, `inSync` (absent when the Sub-agent is not found or
unreadable), `drift` (`missing`, `extra`, `retyped`, `restamped`) and `foreign`. `drift.restamped`: parameters
another process stamped (a copy): not sent at run time; any `setElement` re-stamps them. `foreign`: untagged parameters the Sub-agent
does not declare (every untagged one when it is not found or cannot be read), never a files slot.
`drift.extra`: tagged ones, for any Sub-agent, that it does not declare. A parameter whose name it declares is
neither, whatever its tag: a re-sync adopts it.
To resubmit, send `agent` and `agentUId` and, per `files` entry, only its source members; drop every describe-only member. An
entry with no source member (an empty slot, or a designer formula on the collection) is refused. To keep such slots,
omit `files`; a list without that entry removes the slot - tell the user first.

Evidence: CrtProcessBuilder 1.6.6.269; measured Dec 2026 on 10.3.1422.0 (.NET Framework) and 10.3.1416.0
(.NET: also outputs by name, a file's hand-off, the file guard); source only: late and cancelled
calls, the rights and feature gates (CrtCopilot 7.8.0, platform).
