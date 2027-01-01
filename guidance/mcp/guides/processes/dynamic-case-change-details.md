clio MCP process-dynamic-case-change-details guide - the rare cases and evidence behind changing a dynamic case

A details article of the dynamic case guides, reached through `process-dynamic-case-change`, which points here and
is read first: it keeps the common rules and every confirmation duty of `describe-dynamic-case` and
`modify-dynamic-case`. This article is the authoritative owner of the rare cases and remedies split out of it: a stage that
"shows as" another name, another value of the lookup renamed before (not bound), `settings-conflict` on
re-enabling, the rarer refusals (`invalid-request`, `not-in-version`, `stage-list-duplicate`, the condition
refusals, `step-read-by-formula` for a step a designer formula reads), a step's `connections`, an `openEditPage` step's pre-fills and a `subProcess` step's inputs, a designer-made `formula` condition, the evidence behind where an automatic move takes a record (the rule itself is the
`transitionType` bullet of `process-dynamic-case-change`), what an OLDER clio does, and how an `openEditPage` step a
stage's move waits for completes.

== Rare cases of a change ==
- A warning that a stage "shows as" another name: the bar and designer show the value's name, not the caption
  (users say it: match both); a rename (an item's `caption`, after the user's yes) fixes it.
- Another value of the lookup renamed before (a rename is bound from CrtProcessBuilder 1.6.6.238, clio 8.1.0.163).
  An earlier rename is not bound, and a later designer rename in that lookup and package rebinds unforced, dropping
  the other values: rename each, that one too, away and back. Each rename is a rename of the lookup's value wherever it is used: dry run, the user's yes and
  `confirm-value-rename`, as `process-dynamic-case-change` says.
- `settings-conflict` on re-enabling: the object's case settings name another stage or filter column: a column
  change if the user chooses it (`process-dynamic-case-filters`, read alone); several settings rows and the family
  linked to none or several (the message names them and their cases): relay it as written, the case designer
  settles that.
- `invalid-request` for `enabled` on a case that is not the active version (name the active one the message gives)
  or for a case not of `entity-schema-name`; `not-in-version` (a first filter on a member that is not active:
  `process-dynamic-case-versions`); `stage-list-duplicate` for a case with two stages on one value (the case
  designer fixes it).
- A designer-made `formula` condition (`{"formula":...,"nextStage":...}`) stays when `conditions` is left out or
  sent as describe returns it; a list that changes it is refused: the case designer owns it.
- Condition refusals: `step-condition-invalid` (a result the category lacks, a result in two conditions - one
  condition per result, several results may lead to one stage - the shape, its own stage),
  `step-condition-target-unknown` (no such stage, or one this change removes), `step-condition-not-supported` (a
  type marked "no conditions": the case designer).
- An `openEditPage` step with `editMode: "add"` pre-fills with
  `"defaultValues":[{"column":"UsrOrder","value":"[#Record.Id#]"}]`, each a `value` (a column of the record or
  text), never `expression`. A page with several record types: `recordType` chooses one (`process-open-edit-page`). `describe-dynamic-case`
  shows it, and the reply warns about a type you did not choose, since CrtProcessBuilder 1.6.6.323.
- A `subProcess` step's parameter of the case's object takes the record by itself; an unknown or output input is
  refused with the inputs.
- A step's `connections` `[{column, expression | recordId}]` sets the ones it names, one entry per column: it is not
  the whole list, a connection left out stays and only an entry without a value clears one.
- `step-read-by-formula` for a removed step another step's designer formula reads (the message names both): change
  that formula in the case designer first, or keep the step. From CrtProcessBuilder 1.6.6.260 (clio 8.1.0.166); an
  older package has no such code: relay its refusal as written.
- A performer that a case designer formula reads from another step (describe names it in `contactDisplay`) stays when
  `performer` is left out or sent as describe returns it (`showPage` may change; another `type`, or a
  `role`, is refused `step-value-source-unsupported`); only the case designer changes it. From CrtProcessBuilder
  1.6.6.260 (clio 8.1.0.166); an older package shows the formula in `contact`, with no `contactDisplay`: leave
  `performer` out.

== Where an automatic move takes a record ==
Measured on Creatio 10.3 (CrtProcessBuilder 1.6.6.253, 2026-12-04): an order case whose "Confirmation" stage is `afterRequired`, with a required Call task whose only condition sends "Not interested" to
"Canceled"; the task completed with "No answer" moved the order past "In progress" (grouped under
"Confirmation") to the final "Completed", where the case ended.
A note warns when there is no step to wait for (an automatic move passes over the stage; a record put into it stays)
or it cannot move on (a final stage, no later connection).

== An older clio ==
An older clio (no `confirm-value-rename`) works the older way: its describe has no `records` (absent is not 0), and
removing a stage that records hold is not refused: count them with the data tools and ask the user first; an item's
`caption` renames only the case stage (do not offer it; to rename one, update clio).

== A page step a stage's move waits for ==
An `openEditPage` step is done only when its performer opens the step's task and saves the page the task opens. It
cannot react to a save of the record itself: saving the record another way, completing the task, or opening the
task from the Tasks list or the record's Next steps (they show the task's own form) leaves the step open. A task
completed that way leaves no task to open, and while the step is open the platform refuses to move the record by
hand, so the record stays in the stage for good. The path that works (measured on 10.3): open the task's row in the
Activities section; the record's page opens with Save, and saving it completes the step.

A stage that moves on by itself waits for such a step when it is required under `afterRequired`, or under `afterAll`
whatever `required` says; the dry run and the write then carry a note that says so (from CrtProcessBuilder 1.6.6.260). For "when X is entered or saved,
move on", offer a required Perform task under `afterRequired` (the user enters the value on the record's page, then
completes the task, and the stage moves on to its next stage) or an approval (its `conditions` choose the stage by its
result). If the user still wants the page step, tell them how it is completed (above) before the write, and ask
whether to keep it.
