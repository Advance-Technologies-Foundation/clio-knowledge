clio MCP process-intermediate-events-details guide - the intermediate events' read-back, event sub-process pair and evidence

A details article of the process guide set, reached through `process-intermediate-events`, which points here and keeps
every build rule; a build starts at `process-digest`. This article owns reading an intermediate event back, the message
pair with a designer-built event sub-process, and the evidence behind `process-intermediate-events`.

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
  `target`, the ends named; these flows are NOT in the top-level `flows` list.
- Find the message start whose `message` is "Start X": the element its flow leads to must not be a parallel
  gateway. Follow the flows from the reply throw whose `message` is "End X": nothing reachable after it may be a
  terminate end.
- When a rule fails, do not add the pair: tell the user the sub-process must be changed in the designer first.
  Nothing inside the frame is editable through `modify-business-process`.
After a re-draw (`process-diagram-layout`), the event sub-process frames sit below the main flow.

== Read back ==
- `buildType` is the type you built, lower case (`timerwait` ...), with its block: a constant timer as
  `{value, unit: "seconds"}`, a parameter or an element output as `{processParameter}` /
  `{sourceElement, sourceElementParameter}`, anything else as `{expression}`; a stored 0 is reported as 0. A record
  wait also reports `entitySchemaUId` and `recordId.display`: read-back only, strip them before you replay the block.
- `useBackgroundMode` reads `true` on a timer and `false` on a throw; both replay without a refusal.
- The `StartOffset` (timer) and `RecordId` (any `signalWait`, cleared in custom mode) parameters stay listed among
  the element's parameters.

== Evidence ==
Designer saves of every kind and runs on Creatio 10.3 (.NET Framework, MSSQL), December 2026; job, record link and
parked-run state read after the runs, the job table for the timer runs; the first runs were of interpreted (not
compiled) processes. The builder's own refusals and notices (refused units, refused `useBackgroundMode` values, the
unwired-wait refusal, one catch per message name, the name rules) are the package's contract and its tests, not runs.
.NET Core (.NET 8 and later) and PostgreSQL are not measured; the custom-signal letter-case behaviour is the MSSQL
collation's. Not run: a message wait across an application restart, a date-difference timer formula.
