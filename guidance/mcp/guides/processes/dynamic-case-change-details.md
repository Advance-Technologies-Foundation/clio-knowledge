clio MCP process-dynamic-case-change-details guide - the rare cases and evidence behind changing a dynamic case

A details article of the dynamic case guides, reached through `process-dynamic-case-change`, which points here and
is read first: it keeps every rule, confirmation duty and refusal remedy of `describe-dynamic-case` and
`modify-dynamic-case`. This article is the authoritative owner of the rare cases split out of it: a stage that
"shows as" another name, a rename's binding in file design mode and an earlier rename the binding misses,
`settings-conflict` on re-enabling, the rarer refusals (`invalid-request`, `not-in-version`,
`stage-list-duplicate`), a designer-made `formula` condition, and the evidence behind where an automatic move
takes a record.

== Rare cases of a change ==
- A warning that a stage "shows as" another name: the bar and designer show the value's name, not the caption
  (users say it: match both); a rename (an item's `caption`, after the user's yes) fixes it.
- A rename's binding (CrtProcessBuilder 1.6.6.238, clio 8.1.0.163): File design mode: follow `data-bindings` before
  committing and any `pkg-to-db`. An earlier rename is not bound, and a later designer rename in that lookup and
  package rebinds unforced, dropping the other values: rename each, that one too, away and back. Each rename is a
  rename of the lookup's value wherever it is used: dry run, the user's yes and `confirm-value-rename`, as
  `process-dynamic-case-change` says.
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

== Where an automatic move takes a record ==
The platform picks the next stage at run time: the first stage after this one, by position, that the stage
connects to and that is not grouped under another stage; a stage with no step to wait for is passed over the same
way, and a record stays in such a stage when it has nowhere to go next. With no such stage the record stays. A
change that reorders, groups or removes stages can change that stage, and the dry run notes each stage whose next
stage changes. Measured on Creatio 10.3 (CrtProcessBuilder 1.6.6.253, 2026-12-04): an order case whose
"Confirmation" stage is `afterRequired`, with a required Call task whose only condition sends "Not interested" to
"Canceled"; the task completed with "No answer" moved the order past "In progress" (grouped under
"Confirmation") to the final "Completed", where the case ended.
