clio MCP process-dynamic-case-filters guide - several dynamic cases on one object split by a filter

Scope
Split out of `process-dynamic-case-change`, which owns describing, changing and disabling a case and every
confirmation of a case change; read it first (versions: `process-dynamic-case-versions`), except for a column change, which needs only
this article. This article owns the filter rules of `modify-dynamic-case` and
`create-dynamic-case` (several cases on one object split by one lookup column, `filter`, `remove-filter`,
`deactivate-unfiltered`, the filter refusals and their remedies) and the column change of `modify-dynamic-case`
(the object's stage column or filter column).

== Several cases on one object ==
- Needs clio 8.1.0.154 or later. If the `modify-dynamic-case` contract (`get-tool-contract`) does not list `filter`,
  the clio serving you is older and has no `filter`, `remove-filter` or `deactivate-unfiltered`: do not send them;
  tell the user to update clio, or to split the cases in the case designer.
- The platform starts EVERY enabled case whose filter matches a new record. One object's cases are split by ONE
  lookup column, the filter column (never the stage column): each case takes some of its values
  (`filter: {column, values: [Id or exact display value]}`) or its empty value (`filter: {column, empty: true}`),
  and no two cases share a value. Each case has its own stages: `stages` takes any 2 to 20 values of the stage
  lookup, in order.
- Describe first: `describe-dynamic-case { entity-schema-name }` shows each case's `filter` and the settings row's
  `filterColumnName`; its notes name the values no case is for. Answer "which stages do B2B orders have" from it.
- The object has ONE case without a filter (the usual start), so a filtered `create-dynamic-case` is refused
  `unfiltered-case-exists`. In the FIRST answer, before any write, offer the case designer's two ways, each with
  its dry run, and let the user choose:
  (1) keep the existing stages for some values: `modify-dynamic-case { filter }` on that case, then
  `create-dynamic-case { filter, stages }` for the others; nothing is disabled. (2) turn the existing stages off:
  `create-dynamic-case { filter, stages, deactivate-unfiltered: true }` disables that case: new records start only
  the filtered cases, and each running case of it is CANCELLED at its record's next change of the stage or filter
  column; the record then starts the filtered case its value fits, in its current status, or none. Say so, with the running count from
  describe, before the user chooses. Pass `deactivate-unfiltered` ONLY after the user chose (2), never on your own.
  Undoing (2) (the undo in `process-dynamic-case`) also re-enables that case (cancelled cases stay cancelled):
  `modify-dynamic-case { enabled: true }`, alone, after the user's yes. The filter column the create set stays (only a
  column change clears it, below), so a case without a filter is then refused `filter-required`: offer it a filter first.
- Refusals, all before anything is written: `filter-overlap` (another enabled case has one of these values, or the
  empty value: change that case instead, one record never starts two cases); `filter-required` (the cases are split
  by a column, so the case needs a filter). `remove-filter: true` removes the case's filter, but only where the
  settings row names no filter column (a filter made in the designer): once a filter column is set, which every
  filter set by these tools does, it is refused `filter-required`, so do not offer it; with `filter`:
  `invalid-request`. `settings-conflict` (they are split by another column: use that column, or, if the user chooses it, change the
  column first as "Change the object's stage or filter column" below says);
  `filter-column-invalid` (not a lookup column of the object, or the stage column); `filter-value-unknown` /
  `filter-value-ambiguous` (as for stages).
- The first filter sets the filter column on the object's case settings (`settings.filterColumnSet`): from then on
  every case of the object needs one. A call with a filter needs the right to edit `SysDcmSettings` records too
  (`rights-missing` otherwise).
- From CrtProcessBuilder 1.6.6.238 (clio 8.1.0.163) a call that sets the filter column also saves the settings row's
  package binding again with `Filters` updated on install: in every editable package that carries the row, or, when
  none does, as `SysDcmSettings_<id>` in the case's package. `settings.bindings` and the notes name it (a dry run:
  what it would save). Relay EVERY binding note and warning as written, the dry run's before the yes and the confirmed
  call's AGAIN in full after it, even if already said, naming each binding whole and its package
  (`SysDcmSettings_<id>` when it is new) (one may say that installing the package sets this filter column for every
  case of the object there); a failed binding keeps the change and is not retried by sending the call again: do what
  its warning says. In file design mode follow `data-bindings` before committing and any `pkg-to-db`. On
  `modify-dynamic-case`, `dependencies-missing` (the case's package does not reach `SysDcmSettings`):
  `add-package-dependency` only after the user's yes.
- A value no enabled case is for (a note names it): its records start no case, and one without a running case shows
  no stage bar. There is no catch-all case; a type that should have no stages gets no case: create nothing and say so.
- A filter decides only which NEW records start a case: running cases continue, and an existing record without a
  case gets the matching one at its next change of the stage or filter column. A record whose filter value changes
  keeps its case while that case is enabled. The record page is not changed: the bar switches to the matching case only when its
  `askUserToChangeSchema` is true; offer that page change, do not make it unasked.

== Change the object's stage or filter column ==
- Needs clio 8.1.0.165 or later. The dry run (step 1 below) is the FIRST call: no `describe-dynamic-case`,
  `get-entity-schema-properties` or `get-tool-contract` before it; it resolves the object and both columns and lists
  every case it would disable. An older clio refuses it with Unknown args naming `stage-column-name`, `filter-column-name`
  or `package-name` (not a misspelling: do not retry other names): tell the user to update clio, or to change the columns on the object's Cases page. It also needs CrtProcessBuilder 1.6.6.257 or
  later: clio refuses an older one, naming that version; `install-process-builder` is the remedy once the user
  approves it (`core-rules`).
- LANGUAGE: answer in the language the user wrote in (a request in Russian gets a Russian answer): the plan, every
  list, the notes you relay (translate them; keep codes and captions) and the question. Name cases by caption, as the
  notes do: `'Order flow' (UsrOrderFlow)`. Tool names and keys in the notes (`case-name`, `confirm-*`) are for you:
  tell the user what would happen, not the call.
- Use it when the object's cases must run on another lookup column: another stage column (the column whose values are
  the stages), another filter column (the column that splits the cases), or none (clear the filter column). It is the
  Cases page's own change. Never edit the `SysDcmSettings` row with the data tools, and never build a case on the
  other column next to the old ones.
- Not for a FIRST split: cases not split yet (no filter column) are split with `filter`, "Several cases on one
  object" above, which keeps the existing case running; a column change to a filter column DISABLES that unfiltered
  case. A dry run with `filterColumnSet: true` and no `previousFilterColumnName`: stop and offer the filter route first.
- `modify-dynamic-case { environment-name, entity-schema-name, package-name, stage-column-name?, filter-column-name?,
  deactivate-cases?, dry-run }`. A `stage-column-name` or `filter-column-name` makes the call a column change, and it goes
  ALONE: no `case-name`, `case-uid`, `stages`, `caption`, `filter`, `remove-filter`, `enabled` or `confirm-*`
  (`invalid-request`). `package-name` is required: the editable package the settings row is bound into. For the first
  dry run use the package the user works in (ask if unknown); if its binding notes name another editable package that
  carries `SysDcmSettings_<id>`, repeat the dry run with that one. `package-read-only` (the app is installed, so its
  package does not accept changes) comes WITH the plan (`settings`, `deactivatedCases`, notes) and writes nothing, when
  the change is otherwise valid; that plan has no binding notes and no dependency warning. Show the user that plan,
  offer an editable package they work in (for example `Custom`) and repeat the dry run with it: its answer adds those.
  `stage-column-name` and `filter-column-name` take the column's name (`UsrPhase`); a caption the user gave (`Phase`)
  works when exactly one lookup column of the object carries it, and a note names the column taken: tell the user
  which column that is. A caption several columns carry is refused naming them: ask the user which one. Read the object's columns only after a `column-not-found` (stage column) or a
  `filter-column-invalid` saying the object has no such column (filter column). A key left
  out keeps that column, so send `filter-column-name` only when the user asked to change it; `filter-column-name: ""` clears
  the filter column (the object may then have one enabled case without a filter). `stage-column-name` cannot be cleared.
- As the Cases page does, but in EVERY package (read-only ones too): it writes the object's settings row and its SSP
  portal twin(s), if any, and DISABLES every enabled case of the object whose stage column or filter column differs
  from the new ones, also a case linked to no settings row. Cases linked only to the object's other settings
  rows (7.x section forms, listed in `otherRows`) stay as they are. Nothing is deleted, no filter is moved to the new
  column and no case is built: new records start NO case until one on the new columns exists, unless an enabled case
  already on them, or one kept on another row, remains (the note says which).
- Two calls, the user's yes between them:
  1. `dry-run: true` answers `planned` with `settings` (the old and new columns) and `deactivatedCases`
     (`caseName`, `packageName`, `readOnly`, `runningInstances`, `stageColumnName`, `filterColumnName`). A write
     without `deactivate-cases` is refused `deactivation-confirmation-required` with the same list, and writes
     nothing.
  2. Show the user that list whole (each case by its caption, its package, its running count) with the consequences
     below, in the user's language, and ask. Only after their yes, repeat it without `dry-run`, with `deactivate-cases: true`; NEVER set it on your own. No case to
     disable: the write needs no flag. `unchanged`: the row already names these columns; nothing is written, and an
     enabled case still on another column is named, not disabled. After the write, compare its `deactivatedCases` with
     the list the user approved and tell them of any case not on it (one enabled in between is disabled too).
- `deactivatedCases[].packageName` is the package of the case's active version, and `readOnly` says that package
  does not accept changes: such a case is enabled again through a version in an editable one (the note gives the
  route), never "only on the Cases page". A case whose active version was saved into `Custom` is listed there.
- `deactivatedCases[].runningInstances` is the count the case designer shows (running process instances of the case), so it may include
  an instance whose record was deleted: relay the number as given, do not recount it from the object's records.
- Consequences, said before the yes (the notes repeat them): each disabled case's running cases keep moving by the
  old column while no case on the object is enabled; once one is, they are cancelled at their record's first change
  of the new stage column or of an enabled case's filter column (measured 2026-12-03 on Creatio 10.3.1267
  .NET Framework and 10.3.1197 .NET 10). After a stage-column change, a record still running an old case shows the
  OLD stages on its bar; one click on such a stage writes an old value into the new column and the save fails. The
  failed save does not cancel the old case: it is cancelled only as said above, once a case on the object is enabled.
  When the case family's first version is in a read-only package (the note names it, even when the active version is
  in `Custom`), the case is disabled through a user property that packages do not carry: installing a package does not
  disable it on another environment.
- Asked why a record shows the old stages: it still runs its old case (not leftover or empty data). Once a case on
  the object is enabled, the old one is cancelled at the record's next change of the stage column or of an enabled
  case's filter column. Where the page's bar has `askUserToChangeSchema` on (off by default, above), the record page
  also offers "There is more relevant case ... Replace?", and pressing Replace starts the new case on that record.
- Binding: each written row is bound into `package-name` as `SysDcmSettings_<id>` (a new binding, or the one there
  saved again) with NO column updated on install, as the Cases page binds it. Installing that package inserts the row where it is absent, but where the row exists it
  keeps its old columns: there the user changes them on the Cases page ("Which column to build the stages by?",
  "Which column determines which case to use with a record?"). The cases' `enabled` state DOES travel with the package, so
  on such an environment the installed cases may run on the new column while its settings still name the old one: say
  so with the binding note. A binding in another package is not touched; one that
  updates its columns on install puts them back when its package is installed or updated (a note names it).
  Relay every binding note and warning as written, before the yes and again after the write. A warning that
  `package-name` does not depend on the object's package: offer `add-package-dependency` and add it only after the
  user's yes; without it, installed elsewhere, the package may come before the object and its row binding fails. File design mode: follow `data-bindings` before committing and any `pkg-to-db`.
- Switching back, or to any column a DISABLED case is already built on: do not build a new case for the same values,
  it would be a copy. The dry run's note names those cases (by caption: name them so): offer enabling one of them again with
  `modify-dynamic-case { case-name, enabled: true }`, alone, after the user's yes, with `confirm-running-instances: true`
  when cases run on it (the note says) and the user agreed to them too. A case whose version is in a read-only package
  is enabled through a version in an editable one (the note gives the route). Without a filter column the object can
  have only one enabled case; with one, a case for values none of them covers is still built with `create-dynamic-case`.
- Afterwards, offer what the notes name; do it only after the user asks: a case on the new column with
  `create-dynamic-case` (`process-dynamic-case`; ask the user for its caption, do not invent one; with a `filter` on the
  new filter column when one is set), or, after a filter-column change only, a filter on that column for an existing
  case with `modify-dynamic-case { filter }` (the rules above; it REPLACES the case's filter on the old column:
  `remove-filter` is refused `filter-required` while the object has a filter column), then
  `modify-dynamic-case { enabled: true }`, alone, after the user's yes.
- Refusals, before anything is written: `settings-not-found` (the object has no object-form settings row; rows of 7.x section forms do not count: nothing to change;
  build its first case on the wanted column with `create-dynamic-case`, which creates the row); `settings-conflict`
  (two settings rows in the object form: relay it as written, the user settles it on the Cases page; a row with no
  stage column, a stage or filter column the object no longer has, or a filter column this package cannot read and no
  `filter-column-name` sent: relay it, and once the user picks the column, resend with `stage-column-name` or
  `filter-column-name`); `rights-missing` (the user needs edit on
  `SysDcmSettings` as well as the case rights); `column-not-found`, `column-not-published`, `column-not-lookup` (the
  stage column must be a published first-level lookup of the object); `filter-column-invalid` (no such column, not a
  lookup of the object, or the stage column: they must differ, so a new stage column that is the current filter column needs
  `filter-column-name` too); `package-not-found`, `package-read-only` (name an editable package);
  `entity-not-found` (pick one of the candidates it lists, or ask); `internal-error` (for example, the portal sections could not be read): retry.
- Outcomes of a write: `modified`; `failed-restored` (the rows and the cases are as before); `failed-leftover`:
  relay its `leftovers` (each row and case not put back) and have the user check the object's Cases page; `unknown`: the reply was
  lost, so repeat it with `dry-run: true` first. No compile or restart; F5.
