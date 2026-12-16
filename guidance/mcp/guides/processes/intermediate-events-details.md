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
