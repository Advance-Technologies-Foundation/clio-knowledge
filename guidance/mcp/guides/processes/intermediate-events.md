clio MCP process-intermediate-events guide - waits and throws in the middle of a flow

Scope
Five intermediate events: `timerWait` (the designer's Wait for
timer), `signalWait` (Wait for signal), `signalThrow`, `messageWait` and `messageThrow`.
Gate: use these five types only when the `create-business-process` contract (`get-tool-contract` with
`tool-names: ["create-business-process"]`) names `timerWait` - that clio refuses an older package up front. The short
reply names it in its SHAPE line, so read `detail: "full"` only when the short one does not. Otherwise this clio does
not carry them: build no intermediate event, and tell the user that a clio update adds them.
Read each element back with `describe-business-process element=<name>`; read `process-intermediate-events-details` before you replay one.

== Which one ==
- Delay THIS run by a fixed time ("wait 2 days, then remind") -> `timerWait`. Run the WHOLE process on a schedule ->
  a timer start (`process-timer-start`), not a wait.
- Wait until ONE known record is modified or deleted -> `signalWait` in
  record mode. React to ANY record of an object, or EVERY change of a record -> a record start (`process-data-elements`), not a wait: a loop misses changes during its steps. Wanted INSIDE this process: recommend the separate process FIRST; a wait is unreliable for it.
- Wait until another process says so -> `signalWait` in custom mode, released by a `signalThrow` with the same name.
- Hand over to a parallel branch of the same run -> the message pair below; second start `messageStart`: `process-intermediate-events-details`.
- A wait for whichever comes first (a timer or a signal) needs an event-based gateway, which is not buildable: offer
  the designer, not a parallel split (a terminate after the first wait cancels the other, unless a step waiting for a person comes first: then both branches run).
- A task deadline ("escalate if not done in 2 days") needs a boundary timer, not buildable: offer the designer. Never imitate it with a parallel timer branch: its end terminates the run, the task's next steps included.
Not buildable (the full list: `process-element-catalog`): custom-signal starts (a `signalStart` takes no `name`), event sub-processes, boundary and
non-interrupting events, the event-based gateway. Edit them in the classic designer.

== timerWait ==
`timerWait` takes exactly ONE of:
- `{ "value": 2, "unit": "minutes" }` - `value` a whole number above 0; `unit` `seconds`, `minutes`, `hours`, `days` or
  `weeks`; `months` and `years` are refused (no fixed length).
- `{ "processParameter": "DelaySecondsParameter" }` - an Integer process parameter holding SECONDS; or
  `{ "sourceElement": "<element>", "sourceElementParameter": "<its Integer output>" }`, also SECONDS (another
  type is refused).
- `{ "expression": "<formula giving seconds>" }` - a formula (`process-formulas`) giving whole SECONDS. A decimal
  result is refused at save by the platform ("Cannot convert type Decimal to Int32"); `(int)` makes it save and
  TRUNCATES (`(int)20.7` waits 20 s). With any source but `value`, `unit` is omitted or `seconds`.
"elements": [{ "name": "TwoDaysPassed", "caption": "Two days passed", "type": "timerWait",
  "timerWait": { "value": 2, "unit": "days" } }]
At run time:
- The run parks; a one-shot scheduler job continues it when due. A parked timer holds no worker and survives a restart; under IIS on .NET 8 a second instance a restart left can delay or lose waits of processes saved after it started, whoever built them. A parameter or expression that gives 0 or less continues at once.
- Everything after it runs in the BACKGROUND: the designer locks that on, so `useBackgroundMode: true` is accepted
  and `false` is refused: omit it. A page after a timer does not open on the user's screen unless `ShowProcessExecutionPageAfterTimer` is on: an application config-file
  value, not a system setting, off by default. The step still waits in the performer's task list.
- TELL THE USER when you build one: the steps after the wait run in the background, and no page opens on their
  screen after it. The classic designer shows the wait in seconds (two days as 172800).
- To act on many records at a set time, prefer ONE timer start that reads the due records (`process-timer-start`)
  to one parked timer, a job on the shared scheduler, per record.
- TELL THE USER, for "a month later" or a fixed calendar date: a wait counts seconds and refuses months, so
  recommend a timer start that runs daily and picks the records whose date has come, skipping the ones already handled
  (`process-timer-start`), instead of a wait. Use a fixed number of days or weeks only when the user asked for it.

== signalWait ==
Record mode waits for ONE record, named by `recordId`:
"elements": [{ "name": "AccountOnboardingCompleted", "caption": "Account onboarding completed", "type": "signalWait",
  "signalWait": { "entity": "Account", "on": "modified", "changedColumns": ["UsrOnboardingCompleted"],
    "recordId": { "processParameter": "AccountIdParameter" } },
  "filter": { ... } }]
- `on` is `modified` (the default) or `deleted`; `added` is refused.
  `changedColumns` only with `modified`: it then fires only when one of those columns changes; omitted, any column.
  Columns are codes, not captions, and only of that object: a changed child record (an order line) does not release it.
- `recordId` is REQUIRED, exactly one of: `{ "processParameter": "<Guid or lookup parameter>" }`,
  `{ "sourceElement": "<element>", "sourceElementParameter": "<its output>" }` (with `sourceColumn` for one column of the record it holds), `{ "expression": "<formula>" }` or a constant `{ "value": "<record Id>" }`.
- The record MUST exist when the run reaches the wait. An empty Id, or a record deleted before that, does not park:
  the run fails at once, in Error. A record the user running the process cannot read does NOT fail
  the run: it parks and resumes on the change. If the record may be gone, read it first and branch around the wait.
- An element-level `filter` narrows which change releases it (`process-data-source-filters`); unlike a
  signal start's, it may compare with a process parameter. In modify,
  `setFilter` / `clearFilter` change it. A custom-mode wait takes no filter: `setFilter` on it is refused.
- Only a change saved through the entity layer releases it (a page, Modify data, OData). A raw SQL
  statement or an `Update` query bypasses the record events, and the wait never fires: ask how the record changes when the user names an integration or a script.
- TELL THE USER when you build one: a raw SQL update does not release the wait, and a record deleted before the run
  reaches it fails the run.
Custom mode waits for a signal NAME: `"signalWait": { "name": "UsrOrderSyncFinished" }` (prefix from
`get-schema-name-prefix`). ALWAYS use
EXACTLY the throw's name, letter case included: on PostgreSQL the catch matches only the exact name, on MSSQL any
letter case; a custom-signal start, only the exact name.
- TELL THE USER when you build a custom-mode wait: the run stays Running until a throw of that name fires from any process on the environment; nothing else releases it.
A new `signalWait` of either mode runs the following elements in the background by default; both `useBackgroundMode` values are accepted. Unlike after a timer, a page after a signal wait can open on the user's screen; in the default it may not. When it must open, set `useBackgroundMode: false` on the wait (measured on a record wait); otherwise TELL THE USER it may not open.

== signalThrow ==
`"signalThrow": { "name": "UsrOrderSyncFinished" }`. A thrown signal is ENVIRONMENT-WIDE: it starts EVERY enabled
process whose actual version has a custom-signal start of that name and releases EVERY waiting custom `signalWait` of that name, including ones you did not build.
- STOP AND CONFIRM FIRST. Never add a throw the user did not ask for. Before any action after which a `signalThrow`
  that did not fire before, or fires a different name, sits in the enabled, active version of a process, you MUST
  state the name, that EVERY process and waiting run listening for it on the environment reacts (no tool names them), the refusal's counts (below, if any), and how often it fires (once per run; once per record or per
  pass when it sits on a per-record or loop path; an element before it that waits for a user, such as a Perform task,
  an approval or a page, holds the throw until that element completes), and get an explicit yes before the call that lets it fire. That covers a
  create or an `addElement` with a throw, a `setElement` that changes `signalThrow.name`,
  `set-active-business-process-version` on a version that carries one, and enabling a disabled process that does.
  A newer package REFUSES a write that adds or renames a throw without `confirm-signal-throw: true`
  (`signal-throw-confirmation-required`), also on an inactive new version, and counts the runs waiting for the name and the enabled processes it starts. If the tool's contract has that flag, send the write WITHOUT it first, give the user those counts (missing: unknown) and resend with it only after the yes, never unasked; else ask first. Saved instead (an older package): tell the user at once it is live; remove it unless they agree. If, on that refusal, the tool has no such argument, or you sent it as true and got this same refusal back, clio is older than the package: tell the user to
  update clio (also for `confirm-running-instances`). Other edits of a process that already throws need no flag. Activating a designer-saved version with a throw is not refused: the confirmation is yours.
  A throw named like the process's OWN custom-signal start (designer-drawn) starts a new run on every throw, an endless chain. Before you build or confirm it, ASK what stops the
  chain: data the runs store, such as a record field, not a parameter (a signal carries only its name). Put that check before the throw: an exclusive gateway that reads the data, with the throw only on its continue arm. Never build or offer it unbounded; tell the user the chain runs until that data stops it.
- Make the name unique and specific: the schema prefix and what happened (`UsrOrderSyncFinished`), never a generic
  `Done` or `Finished`; the throw and every catch use the same exact name.
- Omit `useBackgroundMode`: the designer hides it on a throw, so `true` is refused (`false` passes).
- The write answers with a notice naming the environment-wide effect: pass it on.

== Messages: a jump inside ONE run ==
`"messageWait": { "name": "Order recalculated" }` and `"messageThrow": { "name": "Order recalculated" }`. A throw
message jumps to the `messageWait` with the same name in the SAME run and continues on its own outgoing flow too. It
is not a rendezvous: the wait continues when the throw fires, whether or not its own branch has reached it, and a
token that reaches a wait from any element other than a same-name throw stops there for good. Names match exactly, letter case included.
- BUILD: after a parallel split, one branch ends its work with `messageThrow "X"`; the other branch STARTS with
  `messageWait "X"`, the wait FIRST on its branch, then the work that needs X done. Anything before the wait on its
  branch runs late, and its token stops at the wait. Lead the throw's branch
  and the waiting branch into a parallel join before the end. Every end event is a terminate: NEVER let the
  throw's path reach one before the join: it can end the WHOLE run before the waiting branch's work runs, as Completed with no error (newer packages warn).
- ONE catch per message name in a process: a new or renamed top-level `messageWait` is refused when a catch message
  at any level, or a message start INSIDE an event sub-process, already uses its name. A top-level message start does
  not count, nor does an element inherited from a parent process. Give each wait its own name.
- DO NOT BUILD a throw followed directly by its own wait: the element after the wait runs twice.
- A `messageWait` with no incoming flow is refused (it fails the whole run at launch); one that already had none
  before an edit gets a notice instead: wire it or remove it. One that no throw of its name
  releases keeps the run Running until it is cancelled: TELL THE USER. The write answers with a notice for an
  unmatched wait or a throw that reaches nothing: fix the name or add the partner.
- A pair with a designer-built EVENT SUB-PROCESS (the main flow throws to its message start and waits for its
  reply) runs only under two rules: read them in `process-intermediate-events-details` BEFORE you add one.
- A message needs no `confirm-signal-throw`. Message elements write no element-log row: check the
  element AFTER them.

== Put a wait or throw into an existing flow ==
First `describe-business-process mode=full`, and on an existing process read `isActiveVersion` (`process-modeling`,
`process-version-writes`). Then four operations in one `modify-business-process` request, A -> B becoming A -> W -> B:
{ "op": "removeFlow", "source": "A", "target": "B" },
{ "op": "addElement", "element": { "name": "TwoDaysPassed", "caption": "Two days passed", "type": "timerWait",
  "timerWait": { "value": 2, "unit": "days" } } },
{ "op": "addFlow", "source": "A", "target": "TwoDaysPassed" },
{ "op": "addFlow", "source": "TwoDaysPassed", "target": "B" }
You MUST carry what A -> B was onto the new
A -> W flow, exactly as describe shows it: its `kind`, its `condition` or its `results` (a branch on an activity
result: `process-activity-result-branches`), and its `label`; W -> B stays a plain sequence flow. In one request the
new A -> W takes A -> B's place among A's flows, so the evaluation order stays (`process-branch-conditions`). With two insertions from A in one request a branch can move ahead of one it followed: insert after one flow of A per request;
re-describe A and check its branch order and default flow. Do not insert into a
flow out of a synthesized gateway (`process-modeling`). A conditional or default flow OUT of an intermediate event is
refused: branch in an exclusive gateway after it.

== Change one in place ==
- `setElement` with the block (`elementUpdate.timerWait`, `.signalWait`, `.signalThrow`, `.messageWait`,
  `.messageThrow`) REPLACES that element's configuration whole: send every member you keep. Switching a `signalWait`
  between record and custom mode clears the other mode's settings and its filter for good. Pointing a record wait at another `entity` clears the filter too: re-issue
  `setFilter` after it in the same request when one is still wanted. `setSignal` and `setTimer` refuse
  intermediate events: they are the start elements' ops.
- The element's UId and code stay. Runs already parked keep waiting and resume on the version they started on, also
  after the process is deactivated or a new version is made actual (measured on a timer and a record wait).
- NEVER rename the CODE of an element that runs may be parked on, in the version they run: when the wait ends the run
  looks the element up by its old code and fails in Error.
- To rename an element for the user, change its CAPTION in place: `setElement` with
  `elementUpdate: { "caption": "<new text>" }` (`process-modeling-details`). Code and UId stay, so parked runs keep resuming.
  Never remove and re-add a wait to rename it: the new wait has a new code, and a run parked on the old one stays
  Running for good, with no error; putting a wait back under a new code does not release it.
- An in-place edit that removes or replaces a wait, at any level, strands the runs stopped there: a newer package
  REFUSES it while the version has running instances or they cannot be counted
  (`running-instances-confirmation-required`): send the edit without the flag first (a save means none waited there). Tell the user how many runs it says it would strand (or that they could not be counted) and that they stay Running until cancelled; set `confirm-running-instances: true` only after a user yes to the refusal's running-instances question, never unasked;
  otherwise make a new version. If the modify contract lacks that flag, no refusal may come: ask the user first or make a new version. An edit that also adds or renames a throw gets ONE refusal
  (`signal-throw-confirmation-required`) asking both: resend only after a yes to both. If the user declines the throw, drop it; if they decline the removal, make it a new version (with `confirm-signal-throw` if they agreed to the throw). Inserting a wait before a parked one or changing one
  in place also edits the graph runs resume on: when runs may wait, prefer
  `modify-business-process-as-new-version` (`process-version-writes`) and tell the user parked runs finish on the old
  version.

Read back, the name rules, evidence and a lost timer's sign and cure: `process-intermediate-events-details`.
