clio MCP process-activity-connections guide — bind an Activity's "Connected to" links

Part of the process guide set. A build starts at `process-digest`; open `process-modeling` only when
the card or this article sends you there.
This article is the authoritative owner of the "Connected to" links of the Activity a task creates.
Moved to `process-activity-connections-details`: the R1-R20 connection rules, the four stored shapes that read back but refuse on re-apply with the rest of what a described `connections[]` entry carries, why a connection still writes when the registration step is skipped, and the measurements behind the custom-entity recipe. Read it when you plan or validate a graph or a `validate-process-graph` finding names an R rule, when a connection you read back is refused on re-apply, or when the designer does not show a connection you registered.
Naming anything here? N1-N10 (owner `process-naming`) govern every element, parameter and process
code and caption; for a build, name from the Names block of `process-digest`, its summary. Open
`process-naming` only to relabel something that already exists or to settle a name collision.

== Activity connections ("Connected to") ==
- WHAT: which records the Activity a task creates is attached to — a contact, an account, and whatever else
  the environment registers as a connection; the set is per-environment, never a fixed list.
  It is functional, not decorative: set, the task appears on the connected record's Activities detail and
  its Timeline and the page fields are pre-filled; unset, none of that happens. An email counts as
  "processed" only with Account or Contact PLUS one further connection.
- HOW: `modify-business-process` → `setConnections` with `elementName` and
  `connections:[{ column, <exactly ONE source> }]`. Sources: `recordId` (a fixed record) |
  `processParameter` | `sourceElement` + `sourceElementParameter` | `expression` (a raw macro — for the
  CURRENT USER see the dedicated rule below, it is the one macro you may author here).
  `referenceSchema` is optional, belongs to `recordId` ALONE, and is a
  CHECK rather than a source — sending it with any other source is refused, because the entity of those is
  whatever the source resolves to.
- `recordId` NEEDS NO SCHEMA UId. The server composes `[#Lookup.{schemaUId}.{recordId}#]` from the target
  column's own reference entity, so send the bare record id. This is the one place the "you cannot guess
  these ids" warning in `process-parameters` does not apply — for a connection, do NOT hand-write the
  Lookup token.
- CURRENT USER — "link it to me / to my contact / to my account". This is the ONE macro you may author on a
  connection, because the set is CLOSED and named here. Send it as `expression`, chosen by the target
  column's own entity: a Contact column -> `[#SysVariable.CurrentUserContact#]`; an Account column ->
  `[#SysVariable.CurrentUserAccount#]`; a SysAdminUnit (user) column -> `[#SysVariable.CurrentUser#]`.
  Those three are the WHOLE set usable as a connection. Do not invent a fourth (`CurrentUserAccountId`,
  `CurrentAccount`, …), and do not look one up: system variables are not entities, so `odata-read` answers 404
  and `find-entity-schema` answers empty — the tools are right, the variable is not absent. Spell them EXACTLY
  as above; what a wrong name costs depends on the environment's CrtProcessBuilder, and BOTH are bad: a
  current build refuses it at the write, naming the valid alternatives; an older one stores it unchecked, and
  the process then fails to COMPILE later, far from the edit and with nothing pointing back at the connection.
  One caveat that is data rather than syntax: `CurrentUserAccount` writes EMPTY when the running user's
  contact has no account — silently, where `CurrentUserContact` raises an error in the same situation. If the
  Account link comes back unset, check the user's contact before suspecting the macro.
- UPSERT, keyed on `column`. The columns you list are set or re-set; every column you do NOT list is left
  alone. There is no collection-replace and no implicit clearing — so changing one connection can never
  disturb another, and clearing is only ever explicit via `clearConnections`.
- Changing a connection, INCLUDING across dialects (process parameter → fixed record), is the same
  `setConnections` call with a new source. Re-sending an unchanged request is idempotent.
- `clearConnections` takes `connections:[{ column }]` and UNBINDS — the element parameter stays. A source
  on a clear entry is rejected. Clearing an already-unbound column is a no-op, not an error. It REPORTS
  what it cleared, and you need that: a cleared connection disappears from describe, where "cleared" and
  "never bound" then look the same.
- READ IT BACK with `describe-business-process element=<name>`: the element carries `connections[]`, every entry giving
  both the raw macro (`value`) and a decoded source in exactly the shape `setConnections` accepts, so you
  can feed it straight back — with FOUR exceptions that refuse on re-apply (listed in
  `process-activity-connections-details`), none of them values you wrote: they are what a designer, an
  older build, a hand edit or another environment left behind.
- WHEN IT IS REFUSED — read each refusal rather than retrying:
  * the user task is not one connections are supported on. The supported set is exactly SIX —
    `ActivityUserTask` (`performTask`), `EmailTemplateUserTask`, `UserQuestionUserTask`,
    `OpenEditPageUserTask`, `AutoGeneratedPageUserTask`, `PreconfiguredPageUserTask` — and anything else,
    including a CUSTOM user task and `approvalUserTask`, is refused with the supported list quoted. A
    non-user-task element is refused too (it creates no record), as is one whose user-task schema does not
    resolve on the environment. The most likely refusal in practice — check it first;
  * the user task's runtime never writes connections (`CallUserTask` builds its Activity directly;
    `EmailUserTask` and `SendEmailUserTask` have none; `readData` creates no activity at all) — model a
    call as `performTask` with the Call activity category instead, and set that category with `addMapping`
    (see the next bullet — `ActivityCategory` is not a connection);
  * the column is not a CONNECTION at all — `ActivityCategory` and `ShowInScheduler` are written through
    their own path and with their own encoding, so use `addMapping` for them. Binding one as a connection
    would set the column and silently degrade the element, hence the refusal;
  * they would not TAKE EFFECT on this element — almost always `CreateActivity` left at its `false` default,
    which produces a process that saves, compiles, runs green and writes nothing. The refusal quotes the exact
    operation to PREPEND to your own array — one array element, not another round trip. `performTask` never
    hits this: it has no such parameter. A manual-send `EmailTemplateUserTask` does not either — the manual
    sender has no gate;
  * the column is not one this element can carry, or the host entity has no such column at all. Those are
    DIFFERENT diagnoses: the second needs a data-model change (add the lookup column to Activity and
    register it), which `setConnections` deliberately does not make;
  * an `expression` that is not a platform macro at all (it must look like `[#...#]`; a bare value is
    refused — use `recordId`), or one whose macro family cannot hold a record reference (a date, time or
    boolean constant);
  * `referenceSchema` sent without `recordId` — it is a check on the fixed-record source only, so accepting
    it elsewhere would ignore it;
  * a malformed `recordId`, a column that references no entity, or a `processParameter` / `sourceElement`
    of an incompatible type (same type group, and for a lookup the same reference entity — a `Guid` or a
    same-entity Lookup parameter is what works).
- WHEN THE CONNECTION DOES NOT EXIST YET — linking an activity to a record of YOUR OWN entity. This is the
  common ask ("add a button that creates a task linked to this record"), and it is the ONE case that needs a
  DATA-MODEL change, which `setConnections` deliberately does not make.
  Do NOT decide whether you are in that case by inspecting the object first — let the OPERATION tell you,
  because the table, the schema and the object designer disagree (measured:
  `process-activity-connections-details`). Which columns exist is a property of the product and the installed
  package chain, not of Creatio — so no list belongs here, including "the connections Creatio ships". The
  refusals ARE the check, and they distinguish three states:
  * `<host> has no '<column>' column` — the data-model change below is required;
  * `the column exists on <host> but no connection-registry row registers it and this element's user task
    declares no parameter for it` — only step 2 is required;
  * anything else, including success — there was nothing to add.
  1. add a Lookup column to `Activity` IN THE PACKAGE THAT OWNS THE REFERENCED ENTITY — not in `Custom`.
     `Custom` is the LAST package: it depends on the others and nothing depends on it. So a schema in the
     entity's own package cannot reference a column placed in `Custom` without adding the REVERSE edge, which
     inverts an existing one: the save is refused with "Cyclic dependencies detected", naming
     `EntityColumnValues.Column.<yours>`. Placed in the referenced entity's own package the column needs NO new
     dependency at all.
     The call is `update-entity-schema`, which is NON-RESIDENT, so send it through `clio-run`. Args:
     `environment-name`, `package-name` (the REFERENCED entity's), `schema-name: "Activity"`, and
     `operations` — an ARRAY of operation objects:
     `{"action":"add","column-name":"Usr<YourEntity>","type":"Lookup","reference-schema-name":"<your entity>","indexed":true}`.
     The first four keys are required — omitting `column-name` is the easy mistake, since the column is named
     nowhere else; `indexed` is optional, worth setting on a column you will filter by.
     The column reads back as `source: own`.
     A `Reference schema '<your entity>' was not found` refusal means the TARGET package cannot see the
     REFERENCED entity — that, not the `Activity` side, is the dependency that blocks, and the placement above
     is what makes it a non-issue.
     CAVEAT — measured only where that package ALREADY had a replacing `Activity` layer; with no layer yet
     this step takes a path nothing has exercised.
  2. register the column as a connection — ONE bound row in `EntityConnection`, through the
     `create-data-binding-db` tool (also non-resident, also via `clio-run`). Args: `package-name` (yours),
     `schema-name: "EntityConnection"`, `binding-name` (e.g. `"EntityConnectionUsr<YourEntity>"`), and
     `rows`: `[{"values":{"SysEntitySchemaUId":"c449d832-a4cc-4b01-b9d5-8a12c42a9f89","ColumnUId":"<u-id>"}}]`.
     `SysEntitySchemaUId` is Activity's ROOT schema UId — that literal. The column's `u-id` comes from
     `get-entity-schema-properties` (resident, call it natively), NOT from
     `get-entity-schema-column-properties`, whose response carries no `u-id` at all. `rows` is load-bearing:
     without it the tool creates an EMPTY binding and nothing is registered. The package must be non-foreign.
  3. `setConnections` on the element. The element may predate the column — the operation creates the
     element parameter when the user task declares none.
  Do NOT offer, as a lighter alternative, writing the record's NAME into the activity's title or description:
  that is no link — no Activities detail, no Timeline, no pre-filled fields.
- AN OBJECT'S "CONNECTIONS" LIST IS A DIFFERENT WRITE. Two stores answer "is this column a connection of
  object X"; writing the wrong one changes nothing the user asked about:
  * the `EntityConnection` table — the registry rows step 2 writes. CrtProcessBuilder reads THIS TABLE
    DIRECTLY: the `registered` flag and the "no connection-registry row" refusal come from it. With the
    `UseConnectionsComponent` feature off, the server's connection list is the table rows only;
  * the object's `EntityConnections` add-on — the Object designer "Connections" node, one layer per package,
    storing only the difference from parent layers. With `UseConnectionsComponent` on, the server merges
    it over the table rows, and that merged list is what the Freedom UI `crt.Connections` page component
    shows. It is written by `update-entity-connections` and read by `get-entity-connections`, both present
    from clio 8.1.0.142 onward (non-resident: `get-tool-contract` first, then `clio-run`; an older clio has
    neither — report the missing capability rather than writing table rows instead).
  Choose by what was asked:
  * the object's Connections list — add, remove or reorder the lookups the Connections node and
    `crt.Connections` offer -> `get-entity-connections`, change its `connections[].columnName` list, send
    the FULL ordered list back to `update-entity-connections`. `package-name` is required by both and names
    the add-on LAYER they read and write: pass the SAME package to both, a non-foreign one, and one from
    which every target lookup column is visible — the package that owns the object's replacing schema or
    the columns you add, chosen as in step 1, not `Custom` by default. A column left out is REMOVED and `[]`
    removes every connection, EXCEPT entries whose `columnName` is null (columns not visible from that
    package): never send them back — they are kept as they are. Only lookup columns are accepted; a request
    to connect a non-lookup column has no write — tell the user a connection must be a lookup. A column
    removed by another package's layer cannot be brought back from this package (the response warns). Do
    NOT write an `EntityConnection` row for this: it is not what the Connections node stores, and the add-on
    of a later package layer can still remove or reorder that column;
  * an activity a process creates must be "Connected to" a record — the recipe above, step 2 included. An
    add-on entry does NOT register it: the process builder never reads the add-on (`registered: false`);
  * `update-entity-connections` refuses because the list it reads does not reflect the add-on (feature off, or
    no server connections service; `get-entity-connections` then warns) -> tell the user. Turning the feature
    on is their decision, and a table row is not a substitute for the list they asked to change.
- SUCCEEDS WITH A WARNING, two cases. A column that exists with no connection-registry row IS written at run
  time, yet ignored by the record page's connections detail, Next Steps, email auto-relation rules and
  quick-add, and is normally absent from the designer's "Connected to" as well — except `Project`, which the
  designer injects client-side and DOES display. And an `expression` in the `[#SysSettings...#]` family is
  accepted unchecked: its value type cannot be read at design time, so a setting holding the wrong KIND of
  value leaves the column empty at run time. A setting holding NOTHING is the other case and worse: the
  interpreted engine THROWS on it rather than resolving to null, so an empty setting fails the step instead of
  blanking the column. Read the caveats — they arrive as `message-type: "Warning"` entries in
  `execution-log-messages`, NOT as a `warnings` field, so a missing field is no evidence there were none. Some
  are neutral acknowledgements (a column that was already unbound), not failures.
- `addMapping` is NOT deprecated (it is the general primitive), but it only reaches a connection the
  element ALREADY declares as a parameter and fails with "has no parameter" otherwise; the two page tasks
  (`AutoGeneratedPageUserTask`, `PreconfiguredPageUserTask`) declare none, and since unbound element inputs
  are omitted from describe you cannot tell in advance. Prefer `setConnections`: it creates the parameter
  when one is needed, and adds validation, `recordId` ergonomics and the read-back.
- Connections are NOT graph edges. `validate-process-graph` neither checks nor is affected by them; R1-R20
  (in `process-activity-connections-details`) are about sequence flows only.
