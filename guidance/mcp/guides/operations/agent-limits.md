clio MCP agent-limits guide

Owns: the list of things the agent cannot do on a Creatio site through clio, the kind of each entry, and what a
plan offers instead. Read it while planning, before a plan promises one of these, and when the user asks for one.

Kinds
- Platform limit: Creatio itself cannot do it. No tool helps; the plan offers what Creatio can do.
- Missing agent tool: Creatio can do it, but clio has no tool for it. A person does it in Creatio, or the plan
  uses the alternative the entry names.

How to use the list
- Check every feature of the plan against the entries. A feature that matches MUST appear in the plan as what it
  is: name its kind, offer the alternative, and, when a person has to do a step by hand, say who does it and where
  in Creatio. Do not promise it as something you build, and do not build it another way than the entry allows.
- The entries were checked against clio 8.1.0.175 on 2026-12-18. A newer clio may have the tool: look for it in
  `get-tool-contract` before you plan the hand-off.
- Some requests look like limits and are not. The order of a lookup's values in a dropdown is a page setting:
  `page-modification-lookup-order`.
- The list is not complete. A feature missing from it is not proof that you can build it; when a build step shows
  a new limit, report it as `knowledge-feedback` says.

Shared list folders (saved views)
- Kind: missing agent tool. A Creatio user creates a folder in a list (a fixed set of records or a saved filter)
  and can share it with roles; clio has no tool that creates, changes or shares a list folder.
- You MUST NOT build a folder from data rows: `page-modification-overview` owns why (a folder's filter is a
  stream column that a DataService insert refuses).
- Instead:
  - A filter the list always applies is a page edit: `Items_PredefinedFilter`, owned by
    `page-modification-overview` ("Predefined / named list-page filter").
  - Quick filters on the list page let users narrow the list themselves: *Section list page* in
    `page-modification-fields-and-lists-details`.
  - When the user needs named views to share, the plan hands the step over: a user with the rights creates the
    folder in the list and shares it with the roles that need it.

Stopping process runs
- Kind: missing agent tool. Creatio cancels a run from the Process log (select the runs, then Cancel), and its
  process engine service has a cancel method; clio has no tool that cancels a run you name. `run-process` (with
  `cleanup`) and `trigger-smoke` cancel only a still-running run of their own call, and only one that holds a record
  their cleanup deletes, itself or in a sub-process. When a sub-process holds the record, they cancel its root run,
  which stops the sub-process too: only a clio after 8.1.0.182 does, and only when the `cleanup` description of
  `trigger-smoke` in `get-tool-contract` says `with all its sub-processes`. Any other clio leaves such a record on
  the site, and can leave its runs Running.
- You MUST NOT cancel runs through a raw service call (`call-service`) or through a data write: no guide covers
  it, and a cancelled run cannot be resumed.
- Instead:
  - Before you start a run that can stay Running (it waits at an event, a timer or a user task; see
    `process-intermediate-events`), tell the user it may need to be cancelled by hand.
  - When runs must stop, list them for the user (process, start time, the element each waits on) and ask them to
    cancel them in System designer > Process log; for a sub-process name its root run, because Creatio ignores a
    cancel of a sub-process's own run.

Evidence
- clio 8.1.0.175, tag commit
  [`77d66da09`](https://github.com/Advance-Technologies-Foundation/clio/tree/77d66da09919c820b4bef51946b919fb00702b42):
  no MCP tool and no CLI verb creates a list folder or cancels a run by its id; the only cancel request is
  `ProcessRunMonitor.Cancel`
  ([`ProcessRunMonitor.cs`](https://github.com/Advance-Technologies-Foundation/clio/blob/77d66da09919c820b4bef51946b919fb00702b42/clio/Command/RuntimeVerification/ProcessRunMonitor.cs),
  `ProcessEngineService.svc/CancelExecution`), called by
  [`RunProcessCommand.cs`](https://github.com/Advance-Technologies-Foundation/clio/blob/77d66da09919c820b4bef51946b919fb00702b42/clio/Command/RunProcessCommand.cs)
  and
  [`TriggerSmokeRunner.cs`](https://github.com/Advance-Technologies-Foundation/clio/blob/77d66da09919c820b4bef51946b919fb00702b42/clio/Command/RuntimeVerification/TriggerSmokeRunner.cs)
  for the runs of their own call.
- Measured on Creatio 10.3.1314 (.NET) on 2026-12-29: a cancel of a sub-process's own run succeeds and the run stays
  Running; a cancel of the root run moves the root and its running sub-processes to Canceled.
- Observed in an agent session on Creatio 8.3.4 (December 2026): the agent could not stop running processes, and
  the user cancelled ten runs in System designer > Process log; the folder step was handed to an administrator,
  and quick filters covered most of it.
