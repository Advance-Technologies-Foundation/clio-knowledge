clio MCP process-versions-details guide — the evidence and reasoning behind the process version model and its field traps

A details article of the process guide set, reached through `process-versions`, which points here; a build starts at `process-digest`.
This article is the authoritative owner of the EVIDENCE behind the version model V1-V7 (which stand,
which build, what was read and what was not exercised), of the REASONING behind V6 (why a version
cannot be deleted), behind V7's name examples, and behind two field traps (why `activeVersionSource`
names its authority, why `IsMaxVersion` is not surfaced), and of the quoted wrong advice that the
identity rule forbids. It also owns enabling and disabling a process ("Enabling or disabling a
process") and the evidence for the package a version is saved into. Split out of `process-versions`,
which keeps the model V1-V7, the version fields, the three outcomes of `isActiveVersion`, the identity and launch rules with their measurements,
and every refusal and stop; read that first. Nothing here relaxes a rule stated there.

== Enabling or disabling a process ==
`set-business-process-enabled` (`process-name` or `process-uid`, and `enabled`) switches a business process, with
every version of its family; any member names the family. Use it only when `get-tool-contract` lists it. Otherwise
this clio does not carry it: tell the user that a clio update adds it, or that they can switch the process in the
process library. A dynamic case is switched with `modify-dynamic-case` instead.
- ASK FIRST, in both directions. Name the process and the environment, say what changes, and get an explicit yes.
- `enabled: false`: nobody can start the process by hand, no signal or timer starts it, and the start timers leave
  the schedule. It is not a full stop. Say these before the yes:
  * A Sub-process element of an enabled process, or a step of an enabled dynamic case, KEEPS RUNNING it. Find the
    callers first (the caller check in `process-timer-start`) and name them; the check does not list dynamic cases,
    so ask the user about those. To stop those runs too, the user decides about each caller.
  * Running instances are NOT cancelled: they continue. When the user wants them stopped, clio has no tool for it:
    `agent-limits`, "Stopping process runs".
  * Signals skipped while it is disabled do not run after it is enabled again, so records changed meanwhile stay
    unprocessed.
- `enabled: true`: signals start the process again and the start timers of the active version are scheduled again, so
  it can run unattended at once. A process with a timer start also owes the confirmation of `process-timer-start`,
  and one that throws a signal that of `process-intermediate-events`.
- It saves no schema, creates no version and needs no compile. It does not choose which version runs
  (`process-version-writes` owns that).
- The state is read back after the write. On a failure read the message before you try again: the state may have
  changed. `versions[].enabled` of `describe-business-process` shows it.
  * After `enabled: true`: the platform stores the state first and updates the timers after it, so for a process with
    a timer start check the timer's `scheduled` block too. The same call again does not repair the timers, because
    clio sends nothing when the state matches: follow the message.
  * After `enabled: false`: when `enabled` already reads `false`, do not repeat it. A timer that is still in the
    schedule starts nothing while the process is disabled.
Measured on 10.3.1447 (.NET), 2026-12-25: refused manual run, silent signal, timer state `processDisabled`, a parked
instance that completed while its process was disabled, skipped signals that did not run later, and all starts back
after enabling. Measured on 10.3.1447 (.NET), 2026-12-26: a disabled process that an enabled process ran as a sub-process.
Read from the platform source, not measured: the order of the state and the timers, the timer left in the schedule,
and the dynamic case.

== The model (V1-V7) — evidence ==
(These are PLATFORM facts, not authoring rules. Nothing you write changes them, and every one of them
has bitten an agent that assumed the ordinary "one schema, many revisions" shape instead.)
Evidence, so you can weigh each one rather than trust the list: V1-V4 were read off a live
Creatio (core 10.1.448.0, 2026-09-03) -- the stock family `InvoiceVisaProcess` /
`InvoiceVisaProcessInvoice1` in package `Invoice`, queried through the process-library view and then
through `describe-business-process`; 14 such families are visible in the process library on a stock
install (18 version schemas exist, and the view does not show them all), so this is the default
state of a fresh install rather than a contrived one. V5 and V6 are read from the platform's own
code, quoted where each is stated, and were NOT exercised -- neither an instance migration nor a
delete was attempted, because both are destructive and the second is what V6 forbids.
V7 is DERIVED, not observed: it follows from V4 plus the fact that the root carries no marker, and the
two shapes it warns about were seen on that same stand. Nothing was probed to prove a name CANNOT carry
the information -- a negative like that is not observable, which is itself the reason to stop trying to
read it out of the name.

== V6 (deleting a version) — why ==
V6 says DELETING a version does not exist. Not "not yet" -- the product exposes it nowhere (the process
card's versions detail disables Add, Edit, Copy and Delete alike), and the platform's own removal
path sets EVERY process log row of that schema to Cancelled, so a delete would rewrite the history
of completed runs.

== Saving a version — what the family run showed, and why its package needs the dependency ==
In the end-to-end run that `process-version-writes` cites, the numbers came out consecutive, every version was created
inactive, and activation warned about the re-save of the whole family before doing it.
That article also says that the package of a version must depend on the packages of the source and of the family root.
A source that is itself a version saved without the dependency is in the wrong package already, so its own package
proves nothing: the root's does. The Process Designer adds the packages a process needs when it saves;
`modify-business-process-as-new-version` does not. Measured on Creatio 10.2.437
(.NET Framework), 2026-12-29: a version of `LeadManagementDistribution` (package `CoreLead`) saved into `Custom`, which
does not depend on `CoreLead`, saved and compiled with no warning, and its Modify data step failed with
`ItemNotFoundException` because a column of Lead was not found. After `add-package-dependency` the same version ran and
wrote the data. A CrtProcessBuilder that checks this names the missing package in a warning of the save; an older one
says nothing. A dependency on a package that already depends on the target is a loop, which the platform refuses when
the package is saved (code-read). What is left is another package: the missing one or one that depends on it, or, when
several are missing, one that has them all. Repeat the call on the same source: with the saved version as the source, its
package becomes a required one too. The saved version stays, inactive (V6). Only the packages of the source and of the
family root are checked, not the package of an object your own operations bring in.

== Never infer versionhood from a name (V7) — examples ==
A process nobody ever versioned can be NAMED with a numeric tail. The designer's own
autogenerated codes end in hex; a person may write `UsrOrder_Approve2` meaning "the second
attempt at this idea". Neither is a version.

== Reading the standing — why two field traps exist ==
`activeVersionSource` is `process-library-view`, the platform's own library view. The RUNTIME consults
the schema manager instead, and the two rank a
family by different tail keys. They agree wherever the explicit active flag discriminates, which is
every family observed so far -- but a family that ties on the earlier keys can diverge, so the
answer names its authority instead of promising the runtime's verdict.
`IsMaxVersion` is deliberately not surfaced. The library
view computes it with a lexicographic MAX over a character column across an asymmetric pool, and two
versions of one root created in different packages BOTH report true.

== Choosing an identity — the wrong advice, quoted ==
`process-versions` ("Choosing an identity") forbids telling a builder to prefer the CODE over the caption for "what runs". That advice
inverts this section, and it has been given: in a test session the assistant wrote "resolving
this process by its caption is ambiguous and silently picks v2 ... if you script anything against it,
use the schema code, not the caption".
