clio MCP process-intermediate-events-details guide - the message start, the intermediate events' read-back, event sub-process pair and evidence

A details article of the process guide set, reached through `process-intermediate-events`, which points here and keeps
every other build rule; a build starts at `process-digest`. This article owns the message start, the name rules, reading
these events back, the message pair with a designer-built event sub-process, and the evidence.

== Message start ==
Gate: use `messageStart` only when the `create-business-process` contract (`get-tool-contract` with
`tool-names: ["create-business-process"]`) names `messageStart` - that clio refuses an older package up front. The short
reply names it in its SHAPE line, so read `detail: "full"` only when the short one does not. Otherwise this clio does
not carry it: build no message start, and tell the user that a clio update adds it. A contract that names `timerWait`
alone is not enough.
WHAT IT IS: a second entry into a run that is ALREADY going. When a `messageThrow` of the same name (letter case
included) executes in that run, the elements after the start run too, beside the throw's own path. It NEVER launches a
process and never hears an e-mail, a chat, a webhook or another process. TELL THE USER that when you build one.
Only a start OUTSIDE an event sub-process is built; one inside is designer-only. For steps that simply follow, or run
beside others, prefer a plain flow or a parallel split.

What the user asks for:
- An e-mail, a chat or a webhook starts it -> a record start (`process-data-elements`) on the record Creatio saves for
  it; find the object on the environment and confirm it with the user. A start per chat MESSAGE is not confirmed.
- A site or another system starts it -> a `startEvent` with input parameters, run through `ProcessEngineService.svc`.
- Another process starts it -> a Sub-process element (`process-sub-process`), or a record start on a record that
  process changes. A custom-signal start is drawn in the designer only.
- Continue when another process is ready -> `signalWait`; when a parallel branch is ready -> `messageWait`.
- "Whenever X happens during the run, do these steps" -> an event sub-process, drawn in the designer, when the process
  itself throws X. A record changed outside the process throws nothing -> a separate process with a record start.
- Send or show a message to someone -> `process-send-email` or `process-send-chat-message`.
- A BPMN message arrow from another pool -> ask who sends it, and pick a row above.

BUILD, with the throw on a path that always runs:
{ "name": "OrderChangedStart", "caption": "Order changed", "type": "messageStart", "messageStart": { "name": "Order changed" } }
  Start (startEvent) -> Throw (messageThrow "Order changed") -> MainStep -> Join (parallelGateway) -> End
  OrderChangedStart -> BranchStep -> Join
- JOIN both paths in one parallel gateway before the end, each by its own flow. Every end event is a terminate: one that either path reaches
  first stops the WHOLE run: the other path's steps can be lost, and the run still shows Completed.
- A throw that a condition can skip: put the join on the THROW'S OWN path, before that path merges with the one that
  skips it. A join after the merge waits for a branch that never began, and the run stays Running:
  Start -> Check (exclusiveGateway) -conditional-> Throw -> MainStep -> Join -> LastStep -> End
  Check -default-> LastStep
  OrderChangedStart -> BranchStep -> Join
- NEVER put a parallel gateway, the join included, directly after the start: it never fires and the run stays Running.
  Put a step between them. Exception: with `useBackgroundMode: true` on the start the gateway fires, and the elements
  after the start run in the background (`process-element-catalog`).
- NEVER make it the only start: a run by hand or by API is refused or does nothing, and a process that calls this
  one hangs, both runs Running. Keep a start that can begin the run, with the throw on its path.
- NEVER throw the start's own name on the start's branch: each pass enters the start again.
- A `messageWait` and a message start of one name both continue on one throw.
- Create refuses a flow INTO the start, a start with no outgoing flow and one with several. Modify SAVES all
  three, with no notice for a flow INTO the start: re-describe and check its flows yourself.

CHANGE:
- Add to a stored process: `addElement` with the block and `addFlow` from it, in one request with its throw and join.
- Rename the message in place (UId, code and flows stay). No throw follows it: rename each one, and a
  `messageWait` of that name, in the same request. A throw inside an event sub-process is renamed in the designer only.
{ "op": "setElement", "elementName": "OrderChangedStart", "elementUpdate": { "messageStart": { "name": "Order updated" } } },
{ "op": "setElement", "elementName": "Throw", "elementUpdate": { "messageThrow": { "name": "Order updated" } } }
- Replace a start in ONE request; `removeElement` deletes its flows, so add the outgoing one again:
{ "op": "removeElement", "elementName": "<old start>" },
{ "op": "addElement", "element": { "name": "OrderChangedStart", "caption": "Order changed", "type": "messageStart", "messageStart": { "name": "Order changed" } } },
{ "op": "addFlow", "source": "OrderChangedStart", "target": "<the element the old start led to>" }
  First repoint whatever reads the old start's outputs (a record signal's `RecordId`): `removeElement` leaves it behind.
- Replacing the SIMPLE start ENDS the launch by hand and by API and hangs every process that calls this one, even when a
  signal or timer start remains. By default ADD the message start beside it. When the user asks for the replacement,
  you MUST first run the caller check of `process-timer-start`, tell the user this, and get an explicit yes.
- Remove it together with the elements of its branch: a run also starts from an element left with no incoming flow.

NOTICES: the save succeeded, but the shape loses work or hangs. Fix it, or tell the user. A modify reports only what
that request caused, not what was already stored. A notice says that:
- nothing in a run throws the start's name, so its branch never runs: add the throw, correct its name, or put it
  on a path a run reaches;
- no start can begin a run: add a Simple start, or a signal or timer start for that trigger alone;
- an end is reached before the join; a parallel gateway directly follows the start; the start's branch throws its own
  name; the start leads nowhere (`addFlow` from it): the rules above;
- the process runs COMPILED: a compiled process does not enter this start. Do not use it there.
No notice is not proof: a join that hangs because a condition skipped the throw gets none.

PROVE A RUN: message starts and throws write no element-log row. Run it, then read the element log
(`process-tracing`): the element AFTER the start must have a row. The status Completed alone proves nothing.

== A message pair with an event sub-process ==
With a designer-built event sub-process that starts on a message start "Start X" and ends with a throw "End X",
modify may add `messageThrow "Start X"` and then `messageWait "End X"` to the main flow: the throw starts the
sub-process at once and its reply throw continues the wait. Two rules hold or the main flow never continues: the
element right after the sub-process's message start must not be a parallel gateway, and nothing after its reply
throw may terminate (a terminate inside it ends the whole run). Neither the event sub-process nor the message start
INSIDE it is built or changed by these tools.
Check both rules BEFORE you add the pair:
- Run `describe-business-process element=<event sub-process name>`. The element carries a read-only
  `eventSubProcess` block. Its `elements[]` lists every element inside, at any depth: `name`, `type`, and
  `buildType`, `caption`, `message` and `signal` when set (`message` on a message start, catch or throw; `signal` on
  a custom signal start, catch or throw; a record signal has none). Its `flows[]` lists `name`, `source` and
  `target`, the ends named, and `kind`, `condition` and `label`, as the top-level flows do; these flows are NOT in the top-level `flows` list.
- Find the message start whose `message` is "Start X": the element its flow leads to must not be a parallel
  gateway (`type` `ProcessSchemaParallelGateway`). Follow the flows from the reply throw whose `message` is "End X":
  nothing reachable after it may be a terminate end (`type` `ProcessSchemaTerminateEvent`, or the legacy `ProcessSchemaEndEvent`, which runs as a terminate too).
- When a rule fails, do not add the pair: tell the user what to change in the designer first. For the gateway: put
  an ordinary element between the message start and the parallel gateway. For the terminate: every end event is a
  terminate, so leave the reply throw as the last element of its path.
  Nothing inside the frame is editable through `modify-business-process`.
After a re-draw (`process-diagram-layout`), the event sub-process frames sit below the main flow.

== Names ==
The name of a custom wait, a throw signal or a message start, wait or throw is trimmed, not empty, at most 250 characters;
`null`, `"`, `\`, line breaks and other control or invisible formatting characters are refused; spaces, punctuation
and non-ASCII letters are allowed.

== Read back ==
- `buildType` is the type you built, lower case (`timerwait`, `signalwait`, `signalthrow`, `messagewait`,
  `messagethrow`; the blocks: `process-intermediate-events`), with its block, which replays into `addElement` once
  you strip the read-back-only members. A constant timer reads back in seconds (2 days as `{ "value": 172800, "unit": "seconds" }`), a parameter or an
  element output as `{processParameter}` / `{sourceElement, sourceElementParameter}`, anything else as
  `{expression}`. A record wait also reports `entitySchemaUId` and `recordId.display`: read-back only, strip them
  before you replay the block.
- A timer with NO WAIT OF ITS OWN (a stored 0 or less, or none; shipped processes store 0 and set the offset from a
  script) reads back as an EMPTY block, `"timerWait": {}`, which replays. It is not a way to write a zero wait:
  `addElement` with `{}` stores 0 with a notice that the timer continues at once; `setElement` with `{}` changes nothing
  on such a timer and is REFUSED on a timer that has a wait. `{ "value": 0 }`, or only a blank member or `unit`, stays
  refused.
- A message start reads `buildType` `messagestart` with `"messageStart": { "name": ... }`, which replays. A start the designer
  saved without a message reads a null name, refused when sent back: give it a name. One
  INSIDE an event sub-process has no `buildType`, only `message`: never rebuild it as a `messageStart`, which is another construct.
- An event the builder does not make (a boundary event) reads back generically, `buildType` null.
- `useBackgroundMode` reads `true` on a timer and `false` on a throw; both replay without a refusal.
- The `StartOffset` parameter (timer) and, in record mode only, `RecordId` (`signalWait`) stay listed among the
  element's parameters. A custom-mode wait clears `RecordId`, and describe leaves it out.

== Evidence ==
A conditional or default flow out of an event is refused because the designer draws only sequence flows from one.
Designer saves of every kind and runs, December 2026, on Creatio 10.3.1422.0 (.NET Framework 4.8, MSSQL, interpreted
processes, CrtProcessBuilder 1.6.6.268) and 10.3.1455.0 (.NET Framework, MSSQL); job and run state read after the runs; the designer's "Save current version" saved a code rename unwarned. Builds and edits through these tools: 10.3.1455.0,
CrtProcessBuilder 1.6.6.274 and .275. The builder's own refusals and notices (refused units and
`useBackgroundMode` values, the unwired-wait refusal, one catch per message name, the name rules, the dropped-filter
notice) are the package's contract and its tests up to CrtProcessBuilder 1.6.6.287, not runs. From 1.6.6.276 a dropped filter gets a notice and `eventSubProcess.flows[]` carries `kind`, `condition` and `label`; from 1.6.6.277 the message-name check counts only a catch message at any level and a message start inside an event sub-process; from 1.6.6.278 a timer with no wait of its own reads back as `{}`. The notices for a throw reaching a terminate before a join or named like the
process's own start, and the two confirmations (a new or renamed throw; a wait removed or replaced
with runs running), come with CrtProcessBuilder 1.6.6.279 (a wait inside a removed event sub-process or expanded sub-process too);
1.6.6.280 asks both in one refusal, refuses a removal whose runs cannot be counted and names the self-restart loop in the throw refusal. 1.6.6.281 rewords the refusals, refuses a removal with no schema Id as uncounted and lists custom-signal starts as unsupported (with no near match from 1.6.6.282). 1.6.6.287 counts the processes a throw starts, asks for how many runs would be stranded and warns on a throw's inner split/join too.
.NET 8 is measured too, on Creatio core 10.1.38.0 (.NET 8.0.34, MSSQL) in December 2026: builds and runs with
1.6.6.278; with 1.6.6.279 the refusals named a removed wait with its parked timer run and an added throw's signal; with 1.6.6.280 a parallel join wrote no element-log row until all its branches arrived; with 1.6.6.284 clio's end-to-end tests of these events passed, 33 of 33, a designer-drawn event sub-process among them.
A QA pass in December 2026 on 10.3.1471.0 (.NET 8, PostgreSQL) and 10.3.1474.0 (.NET Framework, MSSQL) with CrtProcessBuilder 1.6.6.278 measured: a terminate reached from a message throw ended the whole run as Completed, the waiting branch's work skipped, while a parallel join after the throw runs both branches; a wait removed and re-added while a run is
parked on it leaves that run Running with no error (a designer code rename fails it; removing the wait in the designer warned "Process has several running instances"); a page after a record wait opened on the user's screen, one after a timer did not; a record wait run by a user who cannot read the record
resumed on the change; on PostgreSQL a lower-case throw did not release a custom wait, on MSSQL it did
(the collation); a "whichever comes first" parallel split ended at the first wait's terminate,
cancelling the other wait, unless a step after a wait waited for a person. Once on .NET Framework a timer due during a restart fired late. When a restart under IIS left a second Creatio instance running outside IIS (Common.log: two "OnStart - Application started" lines seconds apart, no Application_End between; port 5000 answering proves nothing: on a shared host another Creatio may answer it), waits of processes saved after its start were lost on .NET 8, PostgreSQL, 1.6.6.284: builder 9/21, designer 10/20 never; QA's (builder 7/28, designer 0/20 never) likely too, not verified. Cure (not run): end that process on the host; re-saving cannot help; stuck runs stay Running until cancelled. A retest in December 2026 on 10.3.1486.0 (.NET 8, PostgreSQL) and 10.3.1499.0 (.NET Framework, MSSQL) with 1.6.6.284: 79 of 79 30-second timers, builder- and designer-made, fired on time; on .NET 8 a page after a record wait did not open in 3 of 3 runs in the default background mode, but did with it off and after a custom-signal wait (that run's background mode not recorded; a custom-mode wait with it off was not run). On 10.3.1502.0 (.NET Framework 4.8, MSSQL) with 1.6.6.287: with the throw inside its own inner split/join before a terminate, the waiting branch's later step ran in both flow orders; with the throw straight to the terminate, the terminate won. A throw of a name an enabled, active process's custom-signal start uses was refused naming 1 process that starts on it, an unused name 0. Not run: a message wait across an
application restart, a date-difference timer formula.
Message start: runs in December 2026 on 10.3.0.0 (.NET Framework, interpreted processes, CrtProcessBuilder 1.6.6.295), the start drawn in the designer, the rest built here. Measured: the joined shape ran both paths to Completed; a throw straight to an end completed with the end alone; a gateway after the start stayed Running, and fired in background mode; a wait and a start of one name both continued; a process with only a message start was refused by `run-process`, and one that called it stayed Running with it. The user requests come from Creatio Academy and community posts, not runs. Read from the platform source, not run: the repeat on its own name, a compiled process, a Simple start replaced beside a signal or timer start, an early end on the branch of the start (run only inside an event sub-process), a run that begins at an element with no incoming flow, a message-only process with an event sub-process. Not run: the skipped throw, the rename, the replacement through these tools, .NET.
