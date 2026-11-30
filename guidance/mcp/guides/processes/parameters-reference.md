clio MCP process-parameters-reference guide — collection parameter shapes, the lookup macro round-trip, the removal scan

A details article of the process guide set, reached through `process-parameters`, which points here; a build starts at `process-digest`.
This article is the authoritative owner of a COLLECTION process parameter's shape: mirroring a collection output
with `typeFromElement` (the shape, the tag and the binding it creates, and its refusals), declaring the shape with
`itemProperties`, refreshing a mirrored shape with `setParameter` (the designer's Regenerate), and feeding a
described collection back; the `[#Lookup…#]` macro on a MAPPING's value and describe's `valueDisplay`; and why the
`removeParameter` scan is broader than the designer's, with the history of the pre-save validation gate. Split out of `process-parameters`, which keeps process parameters, the direction rule,
the mappings that bind them, type compatibility and the date/time/lookup default-value rule; read that first.

== Mirroring a collection output ==
- Mirroring a COLLECTION output with `typeFromElement` + `typeFromElementParameter` (the scalar form: `process-parameters`; a `CompositeObjectList`, e.g. a Read data element's `ResultCompositeObjectList`)
  reproduces the designer's "create parameter from element" artifact in ONE step: the per-column
  `itemProperties` are copied (name, type, tag = the column UId — the DESIGN-TIME shape a consumer binds to;
  a collection without it is an opaque list nothing can bind to), it is tagged `<element>.<parameter>`, and a mapping from that output into the new parameter is created (with
  a File-aware clio, `process-files`, each copied item is bound to the source item of its name too), so the
  parameter is never left unbound. `value` and `referenceSchema` are refused on a collection. So is a
  mirror of a collection output that carries NO `itemProperties`: the result would be a bound, tagged,
  unbindable empty shape, indistinguishable from a bare collection — the refusal names the source and the two
  ways forward (shape the source first — a Read data element in `collection` mode with explicit `columns` —
  or declare the shape yourself, `Collection` + `itemProperties`, below). The same refusal covers an output whose items carry no column UId in their `tag` — only a shape the platform stamped can be reproduced. A bare
  `type: "Collection"` IS accepted (the designer's own type-menu entry) but carries NO shape. Where no output can
  be mirrored (a sub-process input, a list of records a script fills), declare the shape, with a clio whose
  create-business-process contract (`get-tool-contract`) shows `itemProperties?` in its `parameter {...}` shape or
  says "declare the columns of a Collection": `itemProperties:
  [{name, type, direction?, caption?, description?, referenceSchema?, itemProperties?}]` creates exactly those items, in order,
  each Variable unless set, with no tag. An item takes a process parameter's types (Lookup only with `referenceSchema`,
  File); an item of a top-level collection may be a Collection whose items are not collections. Binary, a type
  outside the list (a described MaxSizeText or MediumText item: re-declare it as Long text) and anything
  deeper are refused, naming the item; so is `itemProperties` beside `typeFromElement`, and
  `setParameter` does not reshape (remove + add). `FileCollection` is this form with one item `File: File`. Mirror the shape-bearing `ResultCompositeObjectList`, not `ResultEntityCollection` (the raw list
  with no item properties, which the mirror therefore refuses). `describe-business-process` reports a collection parameter's `tag` and
  `itemProperties`; both are absent on a scalar and on a bare collection — feed a collection back by its OWN
  `tag`: a tagged (MIRRORED) one through `typeFromElement` naming its source, without its `itemProperties`; re-send an untagged (DECLARED) one as
  described, `type` + `itemProperties`, with the clio above (describe-only members are ignored; a bound one's
  `value` is its binding: drop it and replay the binding as a mapping). With a File-aware clio, a
  PROCESS parameter described as type `FileCollection` is re-sent as that type, which rebuilds its shape
  (`process-files`). A `tag` rides on items that
  are COLUMNS; where they are PARAMETERS of another process (a multi-instance Sub-process element's two
  collections) there is none at all — 0 of 407 in the shipped corpus — so never require it. A collection
  IS consumed now: such an element iterates one, bound onto `InputRecordCollection` by the ordinary
  `addMapping` route — `process-sub-process`.

== Refreshing a mirrored collection ==
- On a COLLECTION parameter, `setParameter` with `typeFromElement` +
  `typeFromElementParameter` in `parameterUpdate` refresh its `itemProperties` from the output it was CREATED
  from — the designer's Regenerate. The pair must equal the parameter's own `tag` AND the parameter must still be
  bound to that output: a different source, a binding since moved elsewhere, or a bare (untagged) collection is
  refused, and retargeting is `removeParameter` + `addParameter`. The `tag` and the binding are left untouched
  (with a File-aware clio, `process-files`, the refreshed items are bound to the source's items), both sides must
  be collections, and a shapeless source is refused here too. Nothing re-mirrors automatically when the source element's columns change, so re-issue it
  after a `setElement` that changed the element's `columns`.

== A lookup default: the package boundary and the [#Lookup…#] macro on a mapping (from process-parameters) ==
- The bare record Guid in `value` is the route for a LOOKUP parameter value (`process-parameters` owns it). The
  route ships from CrtProcessBuilder 1.3.1.1, and a current clio additionally refuses any environment older than the version
  it bundles (up front, via its package-convergence message), while an older clio surfaces the old package's
  [#Lookup…#]-macro rejection — either refusal means the package is behind, not that the default is
  unsettable.
  The `[#Lookup.{referenceObjectSchemaUId}.{recordId}#]` expression form remains for a pre-1.3.1.1 package (`process-parameters`).
  From CrtProcessBuilder 1.4.0.40 that same macro is ACCEPTED in a MAPPING's
  `value` (`addMapping`, and `mappings[]` at create) on a Lookup target and decoded back to the bare record
  id, so a value echoed from describe re-submits unchanged; that is a round-trip convenience, not a reason
  to author the macro form. It is the MAPPING route only — `addParameter` / `setParameter` still take the
  bare Guid and refuse the macro. 1.4.0.40 also resolves the referenced record's NAME into the parameter's
  display value — the designer renders that, so a lookup constant shows a word instead of a Guid, and
  describe reports it as the read-only `valueDisplay` beside the unchanged bare-Guid `value`.

== The removeParameter scan and the pre-save gate (from process-parameters) ==
- `removeParameter` is refused while anything still references the parameter (`process-parameters` owns the rule). The scan is a SUPERSET of the designer's: it
  matches a parameter UId case-insensitively where the designer matches case-sensitively, so it can refuse
  a delete the designer would allow. Broader is the safe direction — the failure it prevents is a dangling
  reference that surfaces at run time. That refusal is CrtProcessBuilder's own scan, which is why it can
  NAME each usage site. And the modify path is not unvalidated FOR A FORMULA: the whole schema goes through the platform's
  own process validation before the save (which fails CLOSED — no verdict is treated as invalid, never as
  valid), and that gate is what judges a formula — an `expression` mapping and a flow condition alike. From
  CrtProcessBuilder 1.4.0.41 it is the ONLY thing that judges one: the package no longer checks a formula
  before storing it, so a bad formula fails the whole call at the save rather than the operation that
  carried it. See `process-formulas` for what that refusal says. (The gate's own dangling-reference message
  used to be an unnamed serialised error carrying only a parameter UId; from 1.4.0.41 the package rewrites
  that one message into a sentence naming the reference and the remedy.)
