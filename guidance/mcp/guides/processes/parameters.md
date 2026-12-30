clio MCP process-parameters guide — process parameters, mappings and formula defaults

Part of the process guide set. A build starts at `process-digest`; open `process-modeling` only when
the card or this article sends you there.
This article is the authoritative owner of process parameters, the mappings that bind them, and the date/time/lookup default macros.
Moved to `process-parameters-details`: a SUB-PROCESS element's parameters at RUN TIME — re-synchronizing callers, what crosses, `inSync`, the designer card. Read it when you change the parameters of a process that others call, or re-synchronize a Sub-process element. Also there: the evidence for the binding rule below and the Formula-per-branch shape with its wiring - how to SET a parameter on each branch where `mergeFrom` (`process-multi-start`) does not apply, or on a clio without it; and the default direction switch in full.
Moved to `process-parameters-reference`: a COLLECTION parameter's shape (mirror, declare, refresh, re-send), the lookup default's package boundary and `[#Lookup…#]` round-trip, and the removal scan's and pre-save gate's history.

== Parameters / mapping / formulas ==
- Process parameters (`parameters[]`): { name, type (Text/Long text/Integer/Float/Money/Boolean/Date/Date-time/Time/Guid/Lookup/Collection/File/FileCollection),
  direction (In/Out/Variable/Internal), caption, description, or referenceSchema = an object name (e.g. City) to make
  it a Lookup to that object - `type: Lookup` without it is refused (older packages saved a lookup to no object);
  a bare record id is a Guid }, and an optional value (a constant default; NOT valid for Date / Date-time /
  Time — those defaults are formula macros, see the date macro rule below. A LOOKUP default takes a bare
  record Guid in `value` — stored as the ConstValue the runtime reads. The route ships from
  CrtProcessBuilder 1.3.1.1; the refusals an older package or clio gives: `process-parameters-reference`). A user-task
  element's own parameters come from the task. The same shape is
  used by modify-business-process `addParameter`. Supported types: Text, Long text, Integer, Float, Money,
  Boolean, Date, Date-time, Time, Guid, Lookup, Collection (a record collection, `CompositeObjectList`,
  whose direction defaults to `Out` unless you set one), and, with a File-aware clio, File and FileCollection (one
  file and several, carried by reference: `process-files`) — other types (composite object / entity / binary /
  ...) are not supported yet, and binary never will be: a process parameter carries a file by reference (File). Name a process parameter per N8 in `process-naming`.
- CHOOSE THE DIRECTION BY WHO USES THE VALUE, and state it on every parameter you declare except a `mergeFrom` one,
  where you leave it out (`process-multi-start`). The direction is the process signature: a Sub-process element
  that calls the process maps its In and Variable parameters and reads its Out and Variable ones, and a Creatio AI
  skill built on the process exposes every parameter but an Internal one. `run-process` does not check direction -
  it accepts a value for an Internal parameter too - so a run that succeeds says nothing about the signature.
  * `Internal` — the value only passes between elements of THIS process: a record Id copied from a read to a later
    element, a counter, a flag, the shared parameter each branch of a multi-start process sets
    (`process-parameters-details`; a `mergeFrom` parameter is always `Internal`). This is the right choice for every
    helper parameter.
  * `In` — a caller passes it in (the record the button was pressed on, a sub-process input).
  * `Out` — the process returns it to its caller.
  * `Variable` — a caller passes it in AND reads it back. Use it only when both are true.
  Omitting the direction gives Variable, and Out for a generic Collection: that Out is this builder's choice, as the
  designer's plain Add gives every type Variable, a collection included. From clio 8.1.0.153 (its bundled
  CrtProcessBuilder 1.6.6.172) a top-level parameter, not a collection, that the request creates with no direction
  and an element of the process fills is saved as Internal instead, with a warning naming it - a report, not an
  error: if the process returns the value to a caller, set Out (or Variable when a caller also passes it in). A
  stated direction, a FileCollection and a parameter that existed before the request are never switched. The exact
  conditions, what the response says in each case, and the measurements: `process-parameters-details`. An older
  CrtProcessBuilder neither switches nor warns, so silence proves nothing: state Internal yourself.
  Change a direction with setParameter and `parameterUpdate.direction` — the UId and every reference INSIDE this
  process survive, but once it is no longer In or Variable a caller's Sub-process mapping onto it is cleared on that
  caller's next synchronization, with no error (`process-sub-process`). So you MUST NOT change the direction of a
  parameter that existed before this request unless the user asked for that change or agreed when you asked: the
  caller check (execute-esq over VwProcessLib, then describe each: `process-parameters-details`) finds Sub-process
  callers only, not an AI skill or a page button that runs the process, so it never proves there are none. After a
  change, re-synchronize every Sub-process caller. A multi-instance conversion of a Sub-process element drops the
  callee's Internal parameters (`process-sub-process`).
- To create a process parameter that mirrors an element parameter's EXACT type (e.g. expose a user-task
  OUTPUT for mapping with NO conversion), set `typeFromElement` + `typeFromElementParameter` instead of
  `type`/`referenceSchema` — the data value type (and lookup reference object) is copied verbatim.
  A COLLECTION parameter (`CompositeObjectList`) is usable only with a SHAPE (`itemProperties`): mirror a
  collection output this way (one step: shape, tag and a binding from the output), or declare `type: "Collection"` +
  `itemProperties`; a bare `type: "Collection"` is accepted but carries no shape. How to mirror, declare, refresh and
  re-send a collection, and every refusal on the way: `process-parameters-reference` - read it before you add,
  change or re-send a collection parameter.
- Edit a parameter with `setParameter` (parameterName + parameterUpdate: any of caption/description/code/
  direction/referenceSchema/value, applied in place — the UId and its references are preserved). A
  data-type change is rejected, and referenceSchema can only RE-TARGET a parameter that is already a
  Lookup (it cannot convert a scalar to a Lookup). On a COLLECTION parameter, `typeFromElement` + `typeFromElementParameter` in `parameterUpdate` refresh its
  `itemProperties` (the designer's Regenerate; nothing re-mirrors automatically): `process-parameters-reference`. Do NOT set a Date / Date-time / Time default
  through setParameter `value` — those defaults are formula macros, not plain constants; use the
  mapping + `expression` path below (addMapping overwrites, so it edits a default exactly as it
  creates one). A Lookup default IS settable through `value` as a bare record Guid
  (same version story as the parameters note above).
- Remove a parameter with `removeParameter` (parameterName; blocked when another parameter's value, an
  element mapping, an execution-context parameter or a CONDITIONAL FLOW'S CONDITION still references it (or,
  with a File-aware clio, `process-files`, one of its items) —
  sub-processes included. The refusal names each usage site. The scan matches a parameter UId case-insensitively, so it can
  refuse a delete the designer would allow.) The whole schema then goes through the platform's own process
  validation before the save, which fails CLOSED and is what judges a formula (`process-formulas`; from
  CrtProcessBuilder 1.4.0.41 the only judge, so a bad formula fails the whole call at the save); why the scan is
  broader than the designer's and that gate's history: `process-parameters-reference`.
  What none of that judges is whether the removal is the one you MEANT, so on an EXISTING customer process the
  describe-first and confirm-the-removal rules (owner `process-modeling`) still apply.
- Mappings (`mappings[]`): bind a TARGET parameter to a SOURCE.
  TARGET — `elementName` + `elementParameter` (an element input) OR `targetProcessParameter`
  (a process parameter, e.g. expose an element's OUTPUT as a process output).
  A `targetProcessParameter` mapping is a BINDING, not an assignment: the parameter's ONE value source,
  evaluated whenever the parameter is read - not once at start, not when a branch runs. A second mapping
  onto it REPLACES the first (the last listed is saved); a read before the source element ran, or on a
  run whose start never reaches it, gets the default. Build and modify WARN on both cases.
  Signal starts on ONE object that share a chain merge their record Ids into one parameter with `mergeFrom`
  (`process-multi-start`). To SET a parameter in the flow anywhere else - signal starts on different objects,
  a timer start, gateway branches after one start - give each branch a `formulaTask` whose
  `formula.resultProcessParameter` names it (it wins over a stored binding).
  SOURCE — exactly ONE of: `sourceElement` + `sourceElementParameter` (another element's OUTPUT parameter;
  add `sourceColumn` for ONE column of the record it carries - `process-data-elements`) |
  processParameter (a process parameter by name; with a File-aware clio `Name.Item` names an item of a collection
  parameter, as does `targetProcessParameter` - `process-files`) | value (a constant) | expression (a raw formula).
  Identifying an OUTPUT for `sourceElementParameter`: in `describe-business-process mode=full` output an element parameter
  is usable as a mapping source when `isOutput: true` — key on that, NOT on `isResult` or `direction`. Those are
  the stored facts it derives from, and a Read data element's non-`first` outputs carry neither
  (`process-read-data`); the same names sit in its `readData.outputs`.
  Exception: an output of a custom user task that is saved as Variable has no `isOutput` and is still a valid source
  (`process-custom-user-task`).
  Parameter-to-parameter mappings require COMPATIBLE TYPES (target-driven, mirroring the visual designer);
  incompatible pairs are rejected:
  * text -> text: any text source into a base-text target; Phone/Email/Web/Rich targets accept only the
    SAME extra type or a base-text source (never a different extra type);
  * Money <-> Float map to each other; Integer maps ONLY to Integer (NOT to Float or Money);
  * date/time is asymmetric via Date-time: a Date-time target accepts Date/Date-time/Time; a Date target
    accepts Date/Date-time; a Time target accepts Time/Date-time; Date <-> Time is NOT allowed;
  * Lookup: the same reference object on both sides; a Guid source INTO a lookup target IS allowed;
  * Boolean only from Boolean; any other type: exact match only. When the target must match a source
    exactly, mirror it with `typeFromElement` instead of guessing.
  `processParameter` flows a process input into the
  field (the server builds the correct reference); `expression` is a FORMULA — see `process-formulas` for the
  vocabulary and what is checked. Still PREFER `value` / `processParameter` / `sourceElement` when one of
  them expresses the intent: they are structural, so the server builds the reference and a rename cannot
  break it. Reach for `expression` when the value has to be COMPUTED, or for the constant families that have
  no literal form — date/time, system variable, system setting. A LOOKUP is not one of them on a PARAMETER:
  its value is a bare record Guid in `value`. The macro form is still the route for a CONSTANT lookup
  column on a `changeData` element, whose `value` is text-only; a column fed from the process uses
  `processParameter` or `sourceElement` — see `process-data-elements`.
- UNBOUND element INPUT parameters are NOT listed by `describe-business-process`: it returns only
  value-bearing parameters and outputs, so absence from describe does NOT mean the parameter does not
  exist. A SUB-PROCESS element is one exception — its WHOLE parameter set is reported, bound or not,
  because those parameters are the called process's own contract rather than inherited task defaults. From
  CrtProcessBuilder 1.6.6.300 a generic `userTask` element is the second one: every parameter is listed, and one
  WITHOUT `source` is not set by a mapping here: the task's own default applies if it has one (not shown), else it
  is empty, unless a Formula element or a script writes it. Input parameter names come from the user
  task's schema: `get-user-task-signature`, or without that tool the code of the task (`get-schema`)
  (`process-custom-user-task` owns lists and the compile); a wrong `elementParameter` name fails the build with a clear error and nothing is
  saved — never invent names silently.
- To CHANGE a bound value, send `addMapping` again for the same target — it overwrites the binding in
  place (like the designer). There is NO clear/unbind operation (no removeMapping): if asked to
  "remove" a value, say clearing is not supported yet and offer to overwrite it instead.
- Date / Date-time / Time DEFAULT VALUES must be a formula, not a constant: the designer stores a
  date/time constant as a formula macro (a Script source), NOT a plain `value` (a `ConstValue`). Set it via `expression` — for a process-parameter
  default, a mapping with `targetProcessParameter` + `expression`. The inner format is FIXED (NOT ISO,
  NOT locale): `dd.MM.yyyy` and 24-hour `HH:mm`.
  Date → `[#DateValue.dd.MM.yyyy#]` (e.g. `[#DateValue.03.07.2026#]`);
  Date-time → `[#DateTimeValue.dd.MM.yyyy HH:mm#]` (e.g. `[#DateTimeValue.03.07.2026 02:15#]`);
  Time → `[#TimeValue.HH:mm#]` (e.g. `[#TimeValue.12:20#]`). A LOOKUP value is DIFFERENT: prefer a bare record
  Guid in `value` (route ships from CrtProcessBuilder 1.3.1.1 — stored as the ConstValue the runtime reads; on an
  ActivityUserTask category the ConstValue encoding is REQUIRED, owned by `process-task-category`). The
  `[#Lookup.{referenceObjectSchemaUId}.{recordId}#]` expression form (both GUIDs: the referenced OBJECT's
  schema UId, NOT its name, then the RECORD's Id) still exists, but reach for it only on a pre-1.3.1.1
  package that rejects the bare Guid — and never for a parameter whose consumer reads ConstValue only, an
  ActivityUserTask's category being that case. `addParameter` / `setParameter` take the bare Guid and refuse the
  macro; a MAPPING's `value` accepting it from CrtProcessBuilder 1.4.0.40 (a describe round-trip, not a reason to
  author it) and describe's `valueDisplay`: `process-parameters-reference`.
  It remains the route for a CONSTANT lookup on a `changeData` column only (the mapping SOURCE rule above;
  a column fed from the process carries a run-time id the macro cannot — `process-data-elements`).
  EXCEPTION — an Activity CONNECTION: send a bare `recordId` to `setConnections`; the server composes the token
  from the target column, so never hand-write it there.
- To read another element's output, PREFER the structured `sourceElement` + `sourceElementParameter` mapping
  (above), plus `sourceColumn` for ONE column of its record — the server builds the correct reference. Do NOT
  hand-write an element-output reference for a MAPPING: in the saved metadata it is a server-generated UId
  meta-path (`[#...[Element:{uid}].[Parameter:{uid}]#]`), NOT a friendly `Element.Property` path. Formulas are
  strictly typed (convert with `.ToString()` etc.). Inside an `expression` there is no structured alternative and
  that UId meta-path is what you write: `process-formulas` owns it (the column form: `process-data-elements`; an
  email BODY macro has its own grammar: `process-send-email-body`).
