clio MCP process-intermediate-events-details guide - the intermediate events' read-back, event sub-process pair and evidence

A details article of the process guide set, reached through `process-intermediate-events`, which points here and keeps
every other build rule; a build starts at `process-digest`. This article owns the name rules, reading an intermediate
event back, the message pair with a designer-built event sub-process, and the evidence behind
`process-intermediate-events`.

== A message pair with an event sub-process ==
With a designer-built event sub-process that starts on a message start "Start X" and ends with a throw "End X",
modify may add `messageThrow "Start X"` and then `messageWait "End X"` to the main flow: the throw starts the
sub-process at once and its reply throw continues the wait. Two rules hold or the main flow never continues: the
element right after the sub-process's message start must not be a parallel gateway, and nothing after its reply
throw may terminate (a terminate inside it ends the whole run). Neither the event sub-process nor its message start
is built or changed by these tools.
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
A custom wait's, a throw signal's and both message kinds' names are trimmed, not empty, at most 250 characters;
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
- An event the builder does not make (a boundary event, a message start) reads back generically, `buildType` null.
- `useBackgroundMode` reads `true` on a timer and `false` on a throw; both replay without a refusal.
- The `StartOffset` parameter (timer) and, in record mode only, `RecordId` (`signalWait`) stay listed among the
  element's parameters. A custom-mode wait clears `RecordId`, and describe leaves it out.

== Evidence ==
Why a conditional or default flow out of an event is refused (`process-intermediate-events` owns the rule): the
designer draws only sequence flows from an event.
Designer saves of every kind and runs, December 2026, on Creatio 10.3.1422.0 (.NET Framework 4.8, MSSQL, interpreted
processes, CrtProcessBuilder 1.6.6.268) and 10.3.1455.0 (.NET Framework, MSSQL); state read after the runs; the designer's "Save current version" saved a code
rename without a warning. Builds and edits through these tools: 10.3.1455.0 with
CrtProcessBuilder 1.6.6.274 and 1.6.6.275. The builder's own refusals and notices (refused units, refused
`useBackgroundMode` values, the unwired-wait refusal, one catch per message name, the name rules, the dropped-filter
notice) are the package's contract and its tests up to CrtProcessBuilder 1.6.6.283, not runs. Three are new in
1.6.6.276: the message-name check counts catches and message starts inside event sub-processes (before it, only
top-level ones), a filter dropped by an entity or mode switch is reported in a notice (before it, silently), and
`eventSubProcess.flows[]` carries `kind`, `condition` and `label`. In 1.6.6.277 the check counts only a catch message at any level and a message start inside an event sub-process (before it, also a top-level message start and an inherited element, refused although the process compiles). In 1.6.6.278 a timer with no wait of its own reads back as `{}`, which replays (before it, as
a refused `{ "value": 0 }`). The notices for a throw that reaches a terminate before a join and a throw named like the
process's own start, and the two confirmations (a new or renamed throw signal; a wait removed or replaced while the
version has running instances), come with CrtProcessBuilder 1.6.6.279 (a wait inside a removed event sub-process or expanded sub-process counts too);
1.6.6.280 asks both in one refusal when one edit needs both, refuses a removal whose runs cannot be counted, and
names the self-restart loop in the throw refusal. 1.6.6.281 words the combined refusal as the guide does, rewords the throw question, refuses a
removal with no schema Id as uncounted, and lists custom-signal starts as unsupported, offering no near match for an unbuildable kind (for a custom-signal start from 1.6.6.282).
.NET 8 is measured too, on Creatio core 10.1.38.0 (.NET 8.0.34, MSSQL) in December 2026: builds and runs with
1.6.6.278; with 1.6.6.279, removing a wait a timer run was parked on was refused, naming the wait and the runs
stopped at it, and adding a throw was refused, naming the signal; with 1.6.6.280 a parallel join wrote no element-log row until all its branches arrived; with 1.6.6.282 clio's end-to-end tests of these events passed, 32 of 32, a designer-drawn event sub-process among them.
A QA pass in December 2026 on 10.3.1471.0 (.NET 8, PostgreSQL) and 10.3.1474.0 (.NET Framework, MSSQL) with CrtProcessBuilder 1.6.6.278. That pass
measured: a terminate reached from a message throw ends the whole run as Completed, the waiting branch's work
skipped, while a parallel join after the throw runs both branches; a wait removed and re-added while a run is
parked on it leaves that run Running with no error (a designer code rename fails it; removing the wait in the designer warned "Process has several running
instances"); a page after a record wait
opens on the user's screen, one after a timer does not; a record wait run by a user who cannot read the record
parks and resumes on the change; on PostgreSQL a lower-case throw did not release a custom wait, on MSSQL it did
(the collation); "whichever comes first" imitated with a parallel split ended at the first wait's terminate, which
cancelled the other wait, and ran both branches only when a step after a wait waited for a person. One observation on .NET Framework: a timer due during an application restart fired late. Under investigation, on .NET 8 with PostgreSQL, QA's parked timers: builder-made 17 on time, 4 late, 7 never; designer-made 9 on time, 11 late, 0 never. Not run: a message wait across an
application restart, a date-difference timer formula.
