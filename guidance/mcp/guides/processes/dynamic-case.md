clio MCP process-dynamic-case guide - a minimal dynamic case (DCM) from a lookup column and the record-page stage progress bar

Scope
This guide owns `create-dynamic-case`: it gives an object a stage lifecycle. One call builds a dynamic case (DCM)
whose stages are the values of one lookup column of the object (for example `Status`), in a stated order, and adds
the stage progress bar (`crt.EntityStageProgressBar`) to the object's Freedom UI record page. Use it when the user
asks for "stages", "a status lifecycle", the order records move through status values or how that flow ends (not
a lookup's sort order in lists or dropdowns), "a progress bar on the record page" or "a case".
"When X happens, do Y" is a business process: `process-digest`. A case is not the `Case` object. Reading and
changing an existing case: `process-dynamic-case-change`; its versions: `process-dynamic-case-versions`;
several cases on one object split by a filter: `process-dynamic-case-filters`; the steps in its stages (Perform
task, approval, open edit page, sub-process, send email, change access rights), their conditions and a stage's
`transitionType`: `process-dynamic-case-change`.

Version boundary, before anything else: `create-dynamic-case` needs clio 8.1.0.150 or later. If `clio-run` answers
`unknown tool` for it, the clio serving you is older: stop here and tell the user to update clio - do not build a
case by other means.

== Answer the user from the tool ==
- Anything about an EXISTING object's stages or status flow ("ends Approved or Rejected", "move X before Y"),
  even "just tell me, change nothing": answer only after
  `describe-dynamic-case { entity-schema-name }` (read-only). When `clio-run` answers `unknown tool` for
  `describe-dynamic-case` (clio older than 8.1.0.153), answer only after the call with `dry-run: true` (it writes
  nothing) in any editable package and WITHOUT `stages` (a stage list is checked before the object's case). A newer
  clio refuses both for an older CrtProcessBuilder, naming the version it needs: `install-process-builder` restarts
  the site, so only once the user approves it (`core-rules`).
  Schema reads cannot see a case. An object that has one gets it CHANGED ("Change an existing case" in
  `process-dynamic-case-change`), never a second one unless the user splits its records by a filter
  (`process-dynamic-case-filters`);
  on an older clio its `case-exists` or `settings-conflict` refusal IS the answer. Never offer to rename, replace or
  add lookup values, or another column (an order column), to get around an existing case; adding a value the user
  asked to make a stage is part of changing the case.
- Stages need a field with a fixed list of values (a lookup); an amount, a date or a text cannot be stages
  (`column-not-lookup`). Say exactly that; do not first ask which field was meant.
- Anything under "Not supported yet": say "<it> is not supported yet; the case designer does that" first, and do
  not build it another way unasked.
- Saving, on clio OLDER than 8.1.0.152 (8.1.0.151 and earlier have no `save-on-change`): do not ask and do not
  pass it. Tell the user a stage click on a bar this call inserts saves the record at once (with any other unsaved
  edit; a failed save reverts the stage) and starts what reacts to the save, and that the bar's "Save on change"
  toggle in the page designer is the only way to change that; a bar already on the page (`already-present`) keeps
  its own mode.
- Saving, on clio 8.1.0.152 or later: by default a stage click only sets the field and the user presses Save (the
  bar's "Save on change" toggle off, as on Leads). When the dry run plans a bar (`page.status: planned`) and the
  user has not already said, ask once before the call, naming what each choice means:
  the default - a click only marks the stage, and nothing that reacts to a saved record (processes started by the
  stage or the record change, rules on the saved data) runs until Save; or save at once - a click saves the whole
  record with any other unsaved edit, starts what reacts to the save, and a failed save reverts the stage. Pass
  `save-on-change: true` only for the second; with no one to ask, keep the default. Name the toggle. With
  `page.status: already-present` do not ask and do not pass it: the bar on the page keeps its own mode, and only
  the toggle changes it.

== Not supported yet ==
Only the case designer does a start condition other than one filter column or deleting a case other than by Undo
(below). No mobile page, mini page or Classic page bar.

== Before the call ==
- The object and the lookup column are PUBLISHED: a column saved and not published is refused `column-not-published`
  (publish the object, then retry), one that does not exist `column-not-found`. The case takes 2 to 20 values of
  the lookup the caller can see, and the target package is editable.
- The case's package must reach the packages of the object, the column and the lookup, and CrtCoreBase / CrtBase
  (the case settings tables). The tool adds the missing ones itself (`dependencies.added`); with
  `add-package-dependencies: false` it refuses `dependencies-missing` and reports them in `dependencies.missing`.
- The call runs as a General user with `CanManageDcm`, `CanManageSolution` and the right to add `SysDcmSettings` and
  `SysDcmSchemaInSettings` records (by default only System administrators); it is refused `rights-missing` naming
  the missing one, before anything is read (a `filter` needs one more: `process-dynamic-case-filters`).
  `CanManageProcessDesign` is not needed.

== The call ==
`create-dynamic-case { environment-name, package-name, entity-schema-name, stage-column-name, stages?, filter?,
deactivate-unfiltered?, order-column?, name?, caption?, add-progress-bar = true, page-schema-name?,
add-package-dependencies = true, dry-run = false }`; it writes, so it is destructive (clio 8.1.0.150 or later: see
Scope). `deactivate-unfiltered` disables the object's unfiltered case: pass it only after the user chose that, never
on your own; `filter` and `deactivate-unfiltered` (clio 8.1.0.154+): `process-dynamic-case-filters`.
- ORDER. Nothing on the platform orders a lookup's values, and the bar shows the stages in the stored order, so
  pass `stages` (2 to 20 values in order, by Id or exact display value) whenever the business order matters.
  Without it: `order-column` (an integer column of the lookup) > `Position` > `StageOrder` (then
  `StageInnerOrder`) > `Number` > `StageNumber` > display value. Display order puts Done before New. The
  result ALWAYS states `case.orderSource` and the ordered captions: read them back to
  the user. The dry run returns the whole plan: confirm the order with it first.
- GROUPS (clio 8.1.0.153+ with CrtProcessBuilder 1.6.6.179+; an older clio refuses them: `unknown-keys`): an item may
  name `group` (another stage's value: they share one bar slot, the member right after it; one level) and
  `successful: false` (final group only - the last stage and its members: it ends the case as unsuccessful), e.g.
  `{"value":"Rejected","group":"Approved","successful":false}`; else `stage-group-invalid`.
- A value named twice and an unknown or ambiguous value are refused (`stage-list-duplicate`,
  `stage-value-unknown`, `stage-value-ambiguous`). A value left out of `stages` is not a stage (clio 8.1.0.154+;
  older: `stage-list-incomplete`): a note names it, and a record holding it that runs no case shows no current
  stage. Tell the user.

== What one call writes ==
- The case schema in the package: one EMPTY stage per value (`Stage1..N`, caption = the display value, colour
  `#0C8701`), every stage connected to every other (so every stage is clickable on the bar), enabled, the active
  version. Its link row (`SysDcmSchemaInSettings`), bound to the package, and its settings row (`SysDcmSettings`):
  created and bound, or reused when the object already has one with the same stage column. A reused
  row no package carries yet is bound to this package; one another package carries stays there, and the note names
  that package to deploy with this one: relay it. The case designer needs both rows to open the case;
  `settings.bindings` names the bindings this call wrote.
- The record page: a `ProgressBarContainer` at index 0 of `MainContainer` holding `crt.EntityStageProgressBar` with
  the object's `entityName`, in the default design package (as `update-page` writes). A page stored in the full
  form (every record page `create-app` makes) takes it too: its body is saved by `replace` with only these two items
  added, pinned to the checksum the plan read. Never add `recordId`,
  `value`, `stages` or handlers to it: the runtime wires them on every open. `page.status = already-present` when
  the page has a bar already. From clio 8.1.0.152 the bar is inserted with `saveOnChange` from `save-on-change`
  (default false) and `askUserToChangeSchema: true`; `page.saveOnChange` reports it (8.1.0.151 and earlier:
  `saveOnChange: true`, `askUserToChangeSchema: false`, no `page.saveOnChange`). Tell the user which mode, naming
  the toggle (Saving, above, says what each does). A bar that was already there (`already-present`) keeps its own
  mode: `save-on-change` does not change it, the toggle does.
- NO compile and NO restart, on either runtime: a case is interpreted. `obligations.compileRequired` and
  `restartRequired` are false; do not run `compile-creatio` or `restart` after it. One exception: with
  `dependencies.compilationRequired: true` the dependency save asked for a compilation, `obligations` lists
  `package-dependencies`, and a configuration compile (`compile-creatio` without `package-name`) is due. Tell the
  user to reload (F5) any open page of the object (`reloadOpenPages`). Before your next `update-page` of a page
  this call wrote, `get-page` it again.

== Tell the user (relay the notes) ==
- Existing records get a case on their next change of the stage column; new records start one on insert. A record
  that runs no case and whose stage column is empty, or holds a value that is not a stage, shows no current stage. Offer (do not do it
  unasked) to set the column's default to the first stage with the entity tools.
- The lookup values are referenced by Id and NOT bound to the package: another environment needs the same value
  Ids. A value added to the lookup LATER has no stage until the case is changed (`process-dynamic-case-change`).
- A business process that also sets the stage column fights the case; the Academy recommends disabling it.
- The case opens in the designer at `case.designerUrl`.

== Refusals that need the user ==
With `outcome: refused` nothing was written, unless the item says otherwise. The same `errorCode` can come with
another outcome (`request-failed` with `unknown`, `page-append-rejected` with `created-page-failed`): then read
"Partial and unknown outcomes".
- `case-exists`: the object already has an enabled case without a filter that is not this call's equivalent:
  other stages, another column, or one without its settings row or link row. The platform starts every enabled
  case, so a second one is never created: change that case instead (`modify-dynamic-case`) as
  `process-dynamic-case-change` says. A re-run, filtered creates included, is `already-present` only with the SAME
  object, column, stages in order, groups and filter (a call without a filter matches only a case without one); it
  writes nothing to the case (it still adds the bar when the page has none), so a failed call is safe to repeat.
- `settings-conflict`: the object's case settings use another stage column, or there are several rows (a new case
  needs at most one row), or the cases are split by another filter column: that one, the other filter refusals
  (`unfiltered-case-exists`, `filter-required`, `filter-overlap`, ...) and a column change (the user's choice) are
  in `process-dynamic-case-filters`.
- Page refusals, all BEFORE anything is written: `record-page-not-found` (no record page could be found: pass
  `page-schema-name`), `record-page-ambiguous` (a typed page set such as Activity: pass `page-schema-name`),
  `record-page-not-freedom` (a Classic page: create a Freedom UI page and its related-page add-on first),
  `placement-unsupported` (a mini page), `page-entity-mismatch` (the page's primary data source `PDS` is not the
  object: a page made by `create-page` from a template has none until a field of the object is added),
  `page-append-rejected` (the dry run of the bar's write failed, or the stored page cannot take it; the message
  says why). Remedy: `add-progress-bar: false`, fix the page as the message says, then re-run the same call: it
  answers `already-present` for the case and adds the bar.
- `dependency-cycle` (the package storage refused the added dependencies) and `dependency-add-failed`: settle
  the package's dependencies with the user, or pass a package that already reaches the object.
- `request-failed`: BuildCase could not be called or gave no result; read the message, retry once the environment
  answers.
- `process-builder-without-build-case`: BuildCase answered 404, so the environment's CrtProcessBuilder has no
  dynamic-case operation (it needs 1.6.6.165 or later); `install-process-builder`, once the user approves it
  (`core-rules`), is the remedy. Its twin for describe and modify, `process-builder-without-case-change`:
  `process-dynamic-case-change`.

== Partial and unknown outcomes ==
- `unknown`: the reply to the writing pass was lost, so the case may or may not exist. Re-run the call with
  `dry-run: true` before anything else, and KEEP this result's `dependencies.added`: no later
  result reports them. `case.status: already-present` means the case was written, but that answer names no link
  row or binding to undo: tell the user it can be removed in the case designer. `planned` means it was not: with the user's agreement run the real call, or remove those dependencies
  (step 5). Never undo from the `unknown` result itself.
- `created-page-failed`: the case is in place (`case.status` `created` or `already-present`) and kept; the bar is
  not. `page.retry` carries the exact `update-page` call; for a full-form page that is a `replace` of the whole
  body with its `checksum`, and a conflict means the page changed since: re-run the `create-dynamic-case` call.
- `failed-rolled-back` / `failed-leftover`: the build failed after writing; the second lists what to remove by
  hand, in order (the case schema with the undo step 1 call, `remote: true` included), and keeps the dependencies
  this call added (`dependencies.status: kept-for-leftovers`): remove them only after the leftovers. Either way the platform's own save may have left a start-event row
  (`SysEntityPrcStartEvent`); the message says so.

== Undo (sequential, in this order; stop at the first failure) ==
Steps 1-3 ONLY for a call whose `case.status` is `created`; after `already-present` this call wrote no case, so
never remove the case or its link row. Steps 1-2 also remove an inactive version this toolkit saved (`version-created`,
or a `failed-leftover` naming one), never the family root (every version's parent) or a member that runs cases. Steps 4 and 5 follow `page.status` and `dependencies.status` alone. Each
step deletes live data and none asks for confirmation: it MUST have the user's explicit agreement for the named
environment and rows first (`core-rules`). Take every name from the result, never compose one from an Id.
1. `delete-schema { schema-name: case.schemaName, environment-name, remote: true }` (without `remote` it acts
   on a local workspace). The case goes first, as the server's own rollback does: an enabled case without its
   settings rows keeps starting and cannot be opened in the designer.
2. `remove-data-binding-row-db` on the `SysDcmSchemaInSettings` entry of `settings.bindings`, package-name
   `case.packageName`, key `settings.sysDcmSchemaInSettingsId`.
3. `remove-data-binding-row-db` on the `SysDcmSettings` entry of `settings.bindings`, package-name
   `case.packageName`, key `settings.sysDcmSettingsId`, ONLY when the call answered `settings.status: created`: a reused row carries other cases' link rows, which
   deleting it would cascade away. A reused row this call bound stays bound (no tool removes only the binding):
   tell the user the package now ships it.
4. ONLY when `page.status` is `inserted`: remove the two inserted items (the container and the
   `crt.EntityStageProgressBar` in it, by the exact names in `page.fragment`): `get-page`, then `update-page` with
   `mode: replace` and the body without them (append cannot remove). Never delete the page schema. After
   `already-present` the bar was there before the call.
5. `remove-package-dependency` for each of `dependencies.added`, unless something else in the package needs it,
   ONLY when `dependencies.status` is `added` or `left-after-failure`; for `kept-for-leftovers` only after the
   leftovers are gone; `removed-after-failure` needs nothing.
After `deactivatedCases`, also re-enable those cases (`modify-dynamic-case { enabled: true }`, alone, after the
user's yes); the filter column the call set stays: `process-dynamic-case-filters`.

Troubleshooting: no bar after F5 - the object has no enabled active-version case, or the feature
`DisableEntityStageProgressBarPreprocessing` is ON on the environment (the bar is then not wired).
