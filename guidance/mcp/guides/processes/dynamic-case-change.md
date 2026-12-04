clio MCP process-dynamic-case-change guide - read and change an existing dynamic case

Scope
Reads and changes an existing dynamic case (DCM) with `describe-dynamic-case` and `modify-dynamic-case`: its stages,
their order, groups, captions and colours, the steps inside a stage and when it moves on, the case caption, and
whether it is enabled. Switch the active version: `process-dynamic-case-versions` alone; make the change as a new
version: read that guide together with this one, in one message. Building a case, the bar, the other refusals of
`create-dynamic-case` and the undo: `process-dynamic-case`. Sending `filter`, `remove-filter` or
`deactivate-unfiltered`, or splitting an object's records into cases by a lookup column (B2B and B2C orders with
stages of their own): read `process-dynamic-case-filters` first; a stage change on one of several filtered cases
does not need it. A refusal of these tools whose fix changes a filter: relay it, the user picks
the fix, then read `process-dynamic-case-filters` before that fix's dry run. Another stage or filter column for the object's
cases: `process-dynamic-case-filters` alone.

Version boundary, before anything else: `describe-dynamic-case` and `modify-dynamic-case` need clio 8.1.0.153 or
later. If `clio-run` answers `unknown tool` for `describe-dynamic-case`, the clio serving you is older: stop here and
tell the user to update clio (until then the case designer changes a case); answer a question about the case as
`process-dynamic-case` says, from its dry run. They also need a recent CrtProcessBuilder on the
environment: clio refuses an older one, naming the version it needs (`process-builder-without-case-change` when it
has no such operation); `install-process-builder` is the remedy once the user approves it (`core-rules`). An
older clio (no `confirm-value-rename`) does not refuse removing a stage records hold: count them, ask first; the
rest: `process-dynamic-case-change-details`.

== Change an existing case ==
1. `describe-dynamic-case { environment-name, entity-schema-name | case-name | case-uid }` (read-only): the stages in
   order with `group`, `successful`, `isFinal`, `hasSteps`, `runningInstances`, `records` (the records holding its
   value, finished cases included), `steps` and `transitionType` ("Steps inside a stage"), and `enabled`.
   `packageReadOnly: true` (the package is not editable): a change to its stages, captions or filter goes straight to a new version (`process-dynamic-case-versions`), never through step 2
   (`package-read-only`); with `hasSteps` too, no version can be made (a case with steps gets one only in its own
   package): the case designer makes that change, say so before offering a version. Several cases on the object: name one with `case-name` (modify by object answers
   `case-ambiguous`). A stage that "shows as" another name: `process-dynamic-case-change-details`. `entity-schema-name`: the schema name or the user's word (a
   unique caption is resolved). `entity-not-found` or several matches list `Name (caption)` candidates: pick one or ask. None listed (older package): `find-entity-schema`.
2. `modify-dynamic-case { environment-name, case-name | case-uid | entity-schema-name, stages?, caption?, filter?,
   remove-filter?, enabled?, confirm-running-instances?, confirm-stage-records?, confirm-value-rename?, confirm-all-records?, dry-run }`
   writes; the top-level `caption` renames the CASE. `stages` is the WHOLE new list of items `{"value": Id or exact
   display value, "caption"?, "color"?, "group"?, "successful"?}`, e.g.
   `{"value":"Rejected","group":"Approved","successful":false}`: a stage left out is REMOVED with its steps ("Steps
   inside a stage"), a value not yet a stage is ADDED (it must be in the lookup: add it with the data tools first, only after the user agreed to that new
   value, never unasked; the user asked for that stage, so this changes the case, it does not get around it). Fields
   an item leaves out keep their values; `group: null` ungroups; `color` (`#RRGGBB`) recolours the stage; an item's
   `caption` renames the stage AND its lookup value, as the case designer does (the bar shows the value's name): the
   lookup's value is renamed WHEREVER it is used, in the user's language; ask for the yes in those words. From
   CrtProcessBuilder 1.6.6.238 (clio 8.1.0.163) the value is also bound into the case's package, which carries the
   new name unless a note or warning says otherwise. Dry-run a rename first: relay as written its binding notes
   before the yes, then the confirmed call's notes and warnings AGAIN, in full: whole binding names, value counts,
   install-type changes, every other package shipping it. File design mode: follow `data-bindings` before committing
   and any `pkg-to-db`. Another value of this lookup renamed before: `process-dynamic-case-change-details`.
   `dependencies-missing`:
   `add-package-dependency` after the yes, or keep the caption. A name another value has, or one two items give:
   `stage-value-ambiguous`; no right to edit the lookup: `rights-missing`. `filter` and `remove-filter`:
   MUST read `process-dynamic-case-filters` first: a FIRST filter sets the object's filter column (only a column
   change clears it), and every case of the object then needs a filter; say so before the yes. First `dry-run: true`: show
   the user `diff` and the notes, write only after their yes. `unchanged` means nothing to do.
3. Some writes need the user's own yes, and are refused until then; one refusal, and the dry run's notes, name
   every one still missing: `running-instances-confirmation-required` (cases run: how many, in which stages; they
   continue, possibly on the stages as they were) -> `confirm-running-instances: true`;
   `stage-records-confirmation-required` (records hold a removed stage's value: all keep their data; those without
   a running case show no current stage while the case is enabled, and no bar of it while it is disabled (another
   enabled case they fit shows its own); one whose case runs keeps its version while it runs; for a version, once
   it is active; relay the note's split) -> `confirm-stage-records: true`; `value-rename-confirmation-required`
   (a caption renames the lookup's value wherever it is used) -> `confirm-value-rename: true`. Unlike those,
   `step-acts-on-all-records` (an access-rights step without a filter, "Steps inside a stage") comes as a refusal of
   its own, on the dry run too, and carries the `diff` -> `confirm-all-records: true`. Tell the
   user each reason, and pass each flag only after they say yes to it, NEVER on your own.
4. `enabled: false` / `true` disables or re-enables the case and goes ALONE (`invalid-request` otherwise). Disabled:
   nothing is deleted; new records start no case of it (one that fits another enabled case of the object starts
   that one); its running cases continue, unless another case of the object stays enabled: then each is CANCELLED at
   its record's next change of the stage or filter column, and the record starts the enabled case it fits, or none (the note says so; tell the user before their yes).
   Re-enabling next to another enabled case that would start for the same records: `case-exists` or
   `filter-overlap`; ask the user whether to disable that case first or keep this one disabled. A case without a filter while the cases are split by a column:
   `filter-required` (give it a filter first). `settings-conflict` on re-enabling:
   `process-dynamic-case-change-details`.
Refusals: `stage-in-use`: tell the user how many records sit in each stage it names; they move them to another stage or wait until
the cases end - never change records' stage on your own - or, after their yes, make the change as a new version
(read `process-dynamic-case-versions` first): running cases keep the version they started on. `stage-is-condition-target` (it names every kept step whose condition moves records to it): a Perform task or approval: send that
step's `conditions` without that stage in the same change; another step: the case designer, or remove the step; or keep
the stage; `package-read-only` (the case's package is not editable: offer the change
as a new version in an editable package, `process-dynamic-case-versions`); rarer ones (`invalid-request` on `enabled`
or the object, `not-in-version`, `stage-list-duplicate`): `process-dynamic-case-change-details`.
Outcomes: `failed-restored`: the case is as before; `failed-leftover`: relay its `leftovers`
and have the user check the case in the designer; `unknown`: the reply was lost: describe the case before
retrying. No compile or restart; F5.

== Steps inside a stage ==
- Needs clio 8.1.0.159 or later (its `modify-dynamic-case` stage item takes `steps` in `get-tool-contract`)
  and CrtProcessBuilder 1.6.6.204 (`install-process-builder` once the user approves it). Older: the case designer.
- Describe first: each stage's `steps` (`uId`, `caption`, `type`, `required`, `after`, `useBackgroundMode`,
  `conditions`, `runningInstances`, and its type's block in the write shape: `performer`, `activity` (a time from a
  column as `{"expression","unit"}`), `category`, `hint`, `subject` (when not the caption) for a Perform task;
  `approval`; `openEditPage`; `subProcess` + `inputs`; `email`; `accessRights` + `filter`; `connections` on a task,
  page or email) and `transitionType`.
- A stage item's `steps` is the WHOLE ordered step list of that stage; leave it out to keep them. A stored step is
  matched by `uId`, else by caption among the steps of its type, and one left out is REMOVED (the step that waited
  for it then starts with the stage). A kept step may be sent back as describe returns it (its `name`,
  `hasConditions` and `runningInstances` are ignored): only what differs from the stored step changes. A new step:
  `{"type":"performTask","caption":"Check the order","required":true,"after":"Draft check","performer":{"type":"user","contact":"[#Record.UsrOwner#]"},"activity":{"duration":{"value":2,"unit":"hours"},"priority":"High"},"category":"To do","hint":"..."}`;
  optional by default, a task of To do and Medium for the current user, linked to the record (a note says when tasks have no connection to the object).
- Other step types (clio 8.1.0.162, CrtProcessBuilder 1.6.6.230), each with its `create-business-process`
  block and the case designer's defaults; what the designer requires is refused when missing (`step-invalid` names it):
  `{"type":"approval","caption":"Approve the order","approval":{"object":"UsrOrder","recordId":{"recordId":"[#Record.Id#]"},"approver":{"type":"role","role":"Head of sales"}},"conditions":[{"result":"Positive","nextStage":"Delivery"},{"result":"Negative","nextStage":"Cancelled"}]}`
  (required by default; ask the user who approves; conditions on Positive or Negative only);
  `{"type":"openEditPage","caption":"Enter the delivery date","openEditPage":{"page":"UsrOrder_FormPage","editMode":"edit","recordId":{"value":"[#Record.Id#]"},"performer":{"type":"role","role":"Logistics"}}}`
  (the performer gets a task that opens the page; `editMode: "add"` pre-fills with
  `"defaultValues":[{"column":"UsrOrder","value":"[#Record.Id#]"}]`, each a `value` (a column of the record or
  text), never `expression`; no conditions; blind to a record save: "when X is entered or saved, move on" is a
  required Perform task or an approval; a page step a move waits for ends only via its task's page
  (`process-dynamic-case-change-details`): say how it completes, ask whether to keep it);
  `{"type":"subProcess","caption":"Create shipment","subProcess":{"processName":"UsrCreateShipment"},"inputs":[{"parameter":"Amount","value":"[#Record.UsrAmount#]"}]}`
  (the parameter of the case's object takes the record by itself; an unknown or output input is refused with the
  inputs; no conditions);
  `{"type":"sendEmail","caption":"Send the order confirmation","email":{"sender":"orders@example.com","mode":"auto","template":"Order confirmed","to":[{"expression":"[#Record.UsrCustomer#]"}]}}`
  (sender a mailbox, never a record column; a contact column sends to that contact; a template of the case's object
  reads the record; no conditions);
  `{"type":"changeAccessRights","caption":"Set the order read-only","accessRights":{"object":"UsrOrder","remove":[{"operations":["edit","delete"],"grantee":{"type":"role","role":"Sales managers"}}]},"filter":{"conditions":[{"column":"Id","value":"[#Record.Id#]"}]}}`
  (without `filter` it changes EVERY record of the object each time a record enters the stage:
  `step-acts-on-all-records` names each such step; tell the user which, ask SEPARATELY, and only after that yes
  send `confirm-all-records: true`; no conditions).
  A pre-configured page or a script task cannot be a step (`step-type-not-supported` lists the offered types).
- `after` is the caption or `uId` of an EARLIER step of the stage; `""` makes it start with the stage. A value is a
  constant, the current user `[#SysVariable.CurrentUserContact#]` (in a field that takes a record, not text), or ONE
  column of the case's record `[#Record.<Column>#]`, also through up to four of its lookups `[#Record.Customer.Email#]`
  (the designer's "Main record"): a performer's contact or role, the record to approve or open, an approving user or
  role, a purpose, hint, recommendation or subject, a new record's pre-filled value, an input, a recipient, a filter
  value, a rights grantee, a connection, an activity's time (a whole-number column only:
  `{"expression":"[#Record.<Column>#]","unit":"days"}`). The column must fit the field: a role column for a role, a
  user column for an approver (an owner is a contact), the same type as the field. Not the sender, nor
  `approval.notifyAuthor.recipient.value` (an address as text, no macro); no text around a macro (a formula) in any
  field; a case has no process parameters (`step-value-source-unsupported`). A Perform task takes `subject` apart from its caption. A task, open-page or email step is linked to the case's record ("Connected
  to"); `connections` `[{column, expression | recordId}]` sets the ones it names, one entry per column: it is not
  the whole list, a connection left out stays and only an entry without a value clears one.
- `transitionType`: `none` (moved by hand), `afterRequired` (after its required steps), `afterAll`. A stage also
  waits for its steps with conditions. Under `afterRequired`/`afterAll` EVERY result no condition names counts as
  done, and once the wait ends the record moves to the NEXT stage: the first later one it connects to with no
  `group`, passing over a stage with nothing to wait for (the note names it). When the note names a final stage,
  ask the user before writing whether records end there; to keep them in the stage use `none` plus conditions. A
  reorder, group or removal that changes it is noted. A note warns when there is no step to wait for
  (an automatic move passes over the stage; a record put into it stays) or it cannot move on (a final stage, no
  later connection).
- Steps create work on real records: an added step starts for records that ENTER the stage from now on. Show the
  dry run's `diff.steps` and notes and write only after the user's yes. Captions go in the language the user writes
  in; if not, say so and ask. Before the write, say they are stored only in that language (the note names it) and
  that other languages show the platform's default until translated in the case designer. `step-in-use`: running
  cases wait in the removed steps (each step and its count; they never move on), so keep them or wait until they
  end; or another step's designer formula reads it (change that formula in the case designer). Other refusals name
  the stage and step: `step-invalid`, `step-after-invalid`, `step-type-not-supported`.
- Conditions (clio 8.1.0.160, CrtProcessBuilder 1.6.6.206): a Perform task step's `conditions` is its
  WHOLE list (an approval step's too), e.g. `[{"result":"Rejected","nextStage":"Cancelled"}]`; leave it out to keep
  them, `[]` removes them. `result` is a result of the step's task category, for an approval `Positive` or
  `Negative` (caption or Id; the refusal lists the results), `nextStage` another stage (value, display value or caption; an earlier one too, never its own). One
  condition per result; several results may lead to one stage. A new `category` without `conditions` clears them,
  as the designer does (an edit copied from describe: leave the old `conditions` out). A named result moves the
  record to an EARLIER stage at once, to a later one ONLY if no other required step of the stage is still open;
  else it moves nothing and the record stays until moved by hand (an automatic move then never comes); any other
  result counts as done for `transitionType`, and in a stage moved by hand it, or no result, leaves the record there.
  Before the write, show each outcome the user names with the result it maps to and the category's results, and ask
  (or offer a category that has the outcome); suggest a `hint` that names the results that move the record. Reliable: the
  conditioned step is the stage's only required step, or the other required steps are chained before it (each
  `after` the previous one) and none waits for it. A removed step (or stage) takes its
  conditions. A designer-made `formula` condition: `process-dynamic-case-change-details`.
  `step-condition-invalid` (result, shape, own stage), `step-condition-target-unknown` (no such stage,
  or one this change removes), `step-condition-not-supported` (a type marked "no conditions" above: the case designer).

