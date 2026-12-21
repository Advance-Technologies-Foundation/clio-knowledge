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
