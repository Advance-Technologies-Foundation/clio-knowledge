clio MCP related list guide

Use this guide whenever you add a related/child list — a "detail" — to a Freedom UI record page
(FormPage), or whenever a list on a page must show only the records that belong to the current
record. This is the "filter the list by page data" requirement: a child list scoped to the master
record open on the page.

Before you author or edit a detail, fetch the structure from `get-component-info`: the full
"Expanded list" recipe with `composite="Expanded list"`. Read it in full. Also read `page-modification`
and its sub-guides (`page-modification-overview` for body markers / append vs replace,
`page-modification-field-contract` for static-vs-diff body forms, `page-modification-containers` for
container selection). Those are the source of truth for the component/composite shapes; this guide owns
the master-detail WIRING that connects them — the part AI most often gets wrong.

The headline rule — scope a detail with `modelConfig.dependencies`, NOT a handler
The platform filters a child list by the open record DECLARATIVELY. You declare the child→master
foreign-key relationship in `modelConfig.dependencies`, and the runtime builds the ESQ filter for
you AND waits for the master record to load before it does (so there is no timing race to solve).
This is exactly what the Freedom UI page designer emits for every out-of-the-box detail — every OOB
FormPage with a detail ships `handlers: []`. Do NOT hand-write a `crt.HandleViewModelInitRequest`
handler, a seeded empty-Guid filter, or a `filterAttributes` entry to scope by the record — those
are not how the platform does it and they break (see Common mistakes).

There is NO single "detail" component — the "Expanded list" composite (fetched above) is the
structure; do not look for a single "detail" component type or hand-assemble one from raw types.
- Slot-init footgun (the #1 detail break): every container node you INSERT in `viewConfigDiff` MUST
  initialize its content-slot array in `values` (e.g. `"items": []`); the recipe and
  `page-modification` show the exact slots per container. A slot-less container is not treated as a
  container, so the page fails at RUNTIME with `Error: Item "<name>" is not a container for other
  items` and the whole record card stops rendering. `update-page` still returns `success: true` —
  the break only surfaces in the browser, so always reload and verify the page renders (and the
  detail's tab appears) after saving.

Verifying a list in the browser — a placeholder is NOT a failure
A `<div data-qa="crt-data-grid-placeholder">` inside the grid's container is the platform's normal
PRE-LOAD state for EVERY Freedom UI list — an inserted detail, an out-of-the-box detail, and a
section `*_ListPage` grid alike. Measured on Creatio 10.0.0.934 (.NET Framework); treat the rule as
applying to 10.0.0.9xx and later, and re-verify on an older build before relying on it there. While it shows, the grid has no rows yet for one of two reasons:
its `DataService/json/SyncReply/SelectQuery` has not been issued AT ALL (the grid is outside the
viewport of its scroll container), or that query is still in flight. So the triple "placeholder in
the DOM + no JavaScript error + no failing network request" is exactly what a list that has not
loaded YET looks like. It is NOT evidence that the configuration is wrong, and an agent that reads
the DOM right after the save and stops there reports a WORKING list as broken.

The placeholder is replaced when BOTH hold: the grid has entered the viewport of its own scroll
container (on a FormPage that is the page `MainContainer`, NOT `window` — scrolling the window does
nothing), and the data load has returned. Waiting alone is enough only for a grid that is ALREADY in
the viewport, and even then it takes tens of seconds on a slow instance. A grid left below the fold
stays a placeholder for as long as it stays there — through a save, a `compile-creatio`, and an
environment restart (observed on 10.0.0.934) — because nothing ever requests its data.

Verify a list this way, and do not report failure before all three steps:
1. Reload the page and bring the grid into view — set `scrollTop` on the page `MainContainer`, or
   scroll the mouse over the page body. Confirm `getBoundingClientRect().top` is inside the viewport.
   `MainContainer` is the FormPage scroll container; on a section `*_ListPage` the grid fills the page
   and is normally already in view, so do not hunt for a named container there — read the grid's own
   `getBoundingClientRect()` and, if it is off-screen, scroll its nearest ancestor whose
   `scrollHeight` exceeds its `clientHeight`.
2. Wait for the `SelectQuery` on the grid's `entitySchemaName`. Tens of seconds between viewport
   entry and the first row is normal on a slow instance (cloud demo, PostgreSQL), so poll instead of
   sampling once.
3. Read the rows out of the grid container. Absence of the placeholder is not the same as rows.
   This step is also where the rule TERMINATES — name the failure, in either direction:
   - once the `SelectQuery` for the grid's `entitySchemaName` has been issued AND has returned, the
     grid's content is a real result. An empty grid at that point is a genuine finding, not a
     pre-load state: either the child set really is empty, or the configuration is wrong (a missing
     or wrong `dependencies` entry, an `attributePath` pointing at the `...Id` form instead of the
     bare reference column — see Common mistakes below).
   - if NO `SelectQuery` for that entity appears at all after the grid is confirmed inside its scroll
     container's viewport and polled for tens of seconds, that ABSENCE is itself the broken signal —
     typically the slot-initialization footgun above ("Item ... is not a container for other items")
     or a grid that was never wired to a data source. Report it as a failure; do not keep waiting.
   In short: keep reporting "still loading" only while the query is outstanding. Once it has returned,
   or once it has demonstrably never been issued, you have a verdict and must give it.

Evidence (September 2026, Creatio 10.0.0.934, .NET Framework): an inserted `crt.DataGrid` over
`Contact` on `Accounts_FormPage` stayed a placeholder with no query for 30 s at `rect.top` 1051 in a
700 px viewport, and loaded 15+ rows once scrolled to `rect.top` 498. A section list generated by
`create-app-section` behaved identically — placeholder and no rows ~20 s after load, full rows by
~45 s — even though it sits at the top of the page.

Filter the list by page data (the master-detail pattern) — three declarative edits
A detail is scoped to the current record by a child entity data source, a collection attribute the
grid binds to, and a `dependencies` entry that links the child foreign-key column to the master
record. No handler, no seeded filter, no `filterAttributes`:

1. A child `crt.EntityDataSource` under `modelConfig.dataSources`, `scope: "viewElement"`, with the
   child `entitySchemaName` and the columns you display under `config.attributes` (e.g. data source
   `UsrContactDS` over entity `UsrContact`). The foreign-key column does NOT need to be listed in
   `config.attributes` — the dependency references it directly.
2. A COLLECTION attribute (`"isCollection": true`) under `viewModelConfig.attributes` whose
   `modelConfig.path` points at that data source. The grid `items` binds to this attribute
   (`$UsrContactGrid`). List the child columns under the collection attribute's own
   `viewModelConfig.attributes`. Do NOT add a `filterAttributes` entry here for record scoping.
3. A `dependencies` entry under `modelConfig.dependencies` keyed by the child data-source name. Its
   value is an array of `{ "attributePath": "<ChildForeignKeyColumn>", "relationPath": "PDS.Id" }`.
   `attributePath` is the CHILD entity's foreign-key column that points back at the master (the bare
   reference column name, NOT a `...Id` suffix form). `relationPath` is the MASTER data source's id
   attribute — `"PDS.Id"` when the page's `primaryDataSourceName` is `PDS` (use
   `"<primaryDataSourceName>.Id"` otherwise). The runtime resolves the open record's id from this
   path, waits for the master model to load, and applies the filter automatically.

Canonical payload (a Contact detail on an Account/Client FormPage, scoped to the open record via the
child FK column `UsrClient`). Shown as the static full-body form. Note `handlers: []` — there is no
init handler and no seeded filter; the `dependencies` entry is the whole scoping mechanism:

```jsonc
// viewModelConfig.attributes — the collection attribute the grid binds to ($UsrContactGrid):
"UsrContactGrid": {
  "isCollection": true,
  "modelConfig": {
    "path": "UsrContactDS"
  },
  "viewModelConfig": {
    "attributes": {
      "UsrContactDS_Id":         { "modelConfig": { "path": "UsrContactDS.Id" } },
      "UsrContactDS_UsrName":    { "modelConfig": { "path": "UsrContactDS.UsrName" } },
      "UsrContactDS_UsrJobTitle": { "modelConfig": { "path": "UsrContactDS.UsrJobTitle" } }
    }
  }
}

// modelConfig.dataSources — the child entity data source:
"UsrContactDS": {
  "type": "crt.EntityDataSource",
  "scope": "viewElement",
  "config": {
    "entitySchemaName": "UsrContact",
    "attributes": {
      "UsrName":     { "path": "UsrName" },
      "UsrJobTitle": { "path": "UsrJobTitle" }
    }
  }
}

// modelConfig.dependencies — links the child FK column to the open master record (NO handler):
"dependencies": {
  "UsrContactDS": [
    { "attributePath": "UsrClient", "relationPath": "PDS.Id" }
  ]
}
```

In a diff-form (replacing/diff body), carry the same three pieces through diff entries instead of a
static body (see `page-modification` for the static-vs-diff body decision):
- `viewModelConfigDiff`: `{ "operation": "merge", "path": ["attributes"], "values": { "UsrContactGrid": { ... } } }`
- `modelConfigDiff`: one `{ "operation": "merge", "path": ["dataSources"], "values": { "UsrContactDS": { ... } } }`
  and one `{ "operation": "merge", "path": [], "values": { "dependencies": { "UsrContactDS": [ { "attributePath": "UsrClient", "relationPath": "PDS.Id" } ] } } }`
  (root path, not `path: ["dependencies"]`: that merge is skipped when no layer has declared `dependencies` yet —
  see the merge-path rule in `page-modification-overview`)

Wiring rules
- `attributePath` is the CHILD entity's foreign-key column that points back at the master (here
  `UsrClient` on `UsrContact`), NOT a path on the master entity and NOT a `...Id` suffix form. Use
  the bare reference column name.
- `relationPath` is the master data source's id attribute, normally `"PDS.Id"`. It must start with
  the page `primaryDataSourceName` (the data source whose `scope` is `page`). A detail can also be
  scoped to a non-id master column (e.g. `"PDS.Account"`) when the relationship runs through that
  column.
- Leave `handlers: []` FOR SCOPING. The dependency is evaluated on first load and recomputed whenever the
  master id changes, so switching the open record re-scopes the child list with no handler. Mechanism C below
  adds a handler for the ADD action, not for the filter — the scoping itself stays handler-free either way.
- The grid `items` binding and the panel/grid `viewConfigDiff` inserts are normal page edits — fetch
  the structure with `get-component-info composite="Expanded list"` (the canonical recipe), and see
  `page-modification-components` for `parentName`/`propertyName`, `page-modification-containers` (*Insertion
  index*) for `index`, and `get-component-info` for `columns`, `features`, and toolbar slots.

Default sort
The order the list opens in is declared on its collection attribute, next to `path`:
`"modelConfig": { "path": "ActivityDS", "sortingConfig": { "default": [ { "columnName": "StartDate", "direction": "desc" } ] } }`.
- `columnName` is the data source column (`StartDate`), not the grid attribute code (`ActivityDS_StartDate`);
  `direction` is `asc` or `desc`; more than one entry sorts by each in turn.
- For a `crt.DataGrid` nothing else is written: the platform adds the sorting attribute (`<Grid>_Sorting`) and the
  grid's `sorting` binding, and the header shows the sort arrow on that column. Do not write `viewConfig.sorting`.
- A collection bound to anything other than a `crt.DataGrid` also needs `"attributeName"` in `sortingConfig`.
- Verified with update-page on a record page over Opportunity, Creatio 10.3.1313, 2026-12-22: an activity list with
  `default` StartDate `desc` rendered the arrow on its *Start* header.

Adding records to the detail — three mechanisms
This guide owns only the MECHANICS of each add mechanism. WHICH ones a list gets is a design default owned by
`page-modification-fields-and-lists` (*Related lists*). The panel / grid / toolbar STRUCTURE comes from
`get-component-info composite="Expanded list"`; this guide adds only the wiring below.

A and B both create a NEW record; C links records that ALREADY exist through a selection window. A and B are
the default pair; C is opt-in — pick it only when the task asks for existing records to be linked.

Mechanism A — page-based add: a header "Add" button opens a page
- The "Expanded list" composite's header add button (`crt.CreateRecordRequest`) opens the child entity's
  REGISTERED add page. That page MUST be resolvable, or the click throws the runtime toast
  "There is no page for new or existing record. System administrator must check the button settings in the
  Freedom UI." (console: `_openEntityPage` -> `_showEntityNavigationError`). The page and grid still load and
  `update-page` reports `success: true` — the failure surfaces only on click, so reload and click to verify;
  never trust the save result alone.
- Make the page resolvable in one of these ways:
  - Register the entity's pages with `create-related-page-addon` (see `get-guidance name=related-page-binding`):
    bind a default/edit page (`is-default`) and, if it differs, a separate add page (`is-add`) — e.g. a full
    `create-page` FormPage for edit + a `BaseMiniPageTemplate` mini page for add. `crt.CreateRecordRequest`
    then resolves the registered add page automatically. This is the standard section-less-entity path.
    (Note: `create-related-page-addon` rebuilds static content and bumps the page checksum, so a subsequent
    `update-page` may report a false "external modification" conflict — re-fetch, or force after confirming
    the change is your own.)
  - or pass an explicit `entityPageName` in the request `params` (e.g. `"entityPageName": "UsrContactItem_FormPage"`)
    to open a specific FormPage without registration; or
  - give the child entity a real section (`create-app-section`) so its edit page is registered for navigation.
- In every case extend the add button's `params` with `defaultValues` so the new record stays linked to the
  open master: `params.defaultValues: [{ "attributeName": "<ChildForeignKeyColumn>", "value": "$Id" }]` (the
  same column used as the dependency `attributePath`).
- Authoring the pages themselves: a `create-page` page starts with an EMPTY body and is the DIFF body form, so
  you must add the `PDS` data source via `modelConfigDiff` (it is NOT auto-provisioned as with `create-app`);
  mini-page fields go in `MainContainer`. See `create-page` / `page-modification` before writing the bodies.

Mechanism B — inline grid add: edit rows in the grid
- Enable inline editing/creation on the inner `crt.DataGrid` via its `features` (fetch the exact flags from
  `get-component-info crt.DataGrid`). The grid renders an add row; the new record inherits the master foreign
  key from the `dependencies` relationship, so it is scoped to the open record with NO separate page and NO
  navigation. This works for ANY child entity — including a section-less detail entity.
- Inline add comes IN ADDITION to the composite's header add button, never instead of it: every related list keeps
  the header `+` (Mechanism A), so the user sees how to add without scrolling to the inline row at the end of the
  list. Only a small list (three columns or fewer, each a short value: `page-modification-fields-and-lists`
  (*Related lists*)) may add by the inline row alone, with no page and no header button. A list the task calls
  read-only has no add action at all (`page-modification-fields-and-lists`, *Read-only detail*). Product decision
  of 2026-12-22, after a blind build removed the `+` from all nine related lists of a record page and left the
  inline row as their only add action.
- REQUIRED wiring for inline add to SAVE: the child FK column (the `attributePath` reference column, here
  `UsrContact.UsrClient`) MUST be one of the grid's columns / collection attributes. The `dependencies`
  relationship populates the FK on the new row only when that column is present in the grid; omit it and the
  inline add row's parent FK stays empty, so the save fails with the runtime error "<FK caption> field must be
  filled in" (a detail FK is normally required). Add the FK column to the grid — it may be hidden in the UI, but
  it must be in the collection so inline create inherits the open master (confirm via OData that the child's
  `...Id` equals the master Id after save).

Mechanism C (opt-in) — add EXISTING records through a selection window (many-to-many via a link object)
Mechanisms A and B both CREATE a record. This one LINKS records that already exist: the Add button opens
the platform's record-selection window over the related object, the user picks one or several, and
confirming creates the link (junction) records. It is OPT-IN — the default for an Add button stays
"create a new record". Switch to it when the developer asks for it, or when the task plainly describes
selecting/linking records that already exist ("add existing contacts", "link products to the order").

Scope: a many-to-many relation implemented through a link (junction) object. Do NOT apply it to a direct
lookup (one-to-many) relation: there "add existing" would move a child away from its current owner, which
is a reassign scenario, not a link one.

The window is opened by dispatching `crt.OpenSelectionWindowRequest` from a page handler. Two things about
it are worth knowing before you look for it elsewhere:
- it is NOT in the `get-request-info` catalog, so the catalog's absence is not evidence it does not exist;
- `crt.OpenLookupPageRequest` is its DEPRECATED predecessor (the platform source says so in as many words).
  Author the new name.

Wire it in three pieces — a button, a handler, and the same `dependencies`-scoped grid the rest of this
guide describes over the JUNCTION entity:

1. A `crt.Button` in the detail's toolbar whose `clicked` dispatches your own request, e.g.
   `{ "request": "usr.AddExistingSkillsRequest" }`. A custom request name (the package's namespace, `page-schema-handlers` "Custom namespace") is correct here: the platform has
   no declarative request that both opens the window and writes the links, so a handler has to sit between.
   This button REPLACES the "Expanded list" composite's default header add button — it does not coexist with
   it. Either rebind the composite's own add button (point its `clicked` at the `usr.*` request) or remove it
   and add the custom toolbar button in its place; do not leave both. The default button dispatches
   `crt.CreateRecordRequest` over the JUNCTION entity, which has no registered add page, so clicking it throws
   the same "There is no page for new or existing record" toast Mechanism A documents above — and the detail
   would show two Add buttons instead of the single one the add-existing flow expects.
2. A handler for that request which opens the window and, in `afterClosed`, writes the links.
3. The junction data source + collection attribute + `dependencies` entry exactly as above, so the detail
   shows the linked records and the row delete action UNLINKS (see below).

This is the first snippet in this guide that uses `sdk.*` (`sdk.HandlerChainService`, `sdk.Model`,
`sdk.FilterGroup`, `sdk.ComparisonType`). That needs `"@creatio-devkit/common"` in the page's `SCHEMA_DEPS`,
bound as `sdk` in `SCHEMA_ARGS` — read `get-guidance name=page-schema-handlers` and
`name=page-schema-creatio-devkit-common` for the binding (an existing page may already bind the alias as
`devkit`; use the existing alias, do not rename it). Without the binding the page fails at runtime with
`sdk is not defined` while `update-page` still reports `success: true`.

```js
// handlers — opens the selection window and links what the user picked
{
    request: "usr.AddExistingSkillsRequest",
    handler: async (request, next) => {
        const masterId = await request.$context["Id"];
        await sdk.HandlerChainService.instance.process({
            type: "crt.OpenSelectionWindowRequest",
            entitySchemaName: "UsrSkill",              // the RELATED object, not the junction
            caption: "Select skills",
            features: {
                create: { enabled: false },            // no "New" button inside the window
                select: { multiple: true, selectAll: false }
            },
            afterClosed: async (result) => {
                if (result.canceled) {
                    return;                            // cancelling must link nothing
                }
                const lookupValues = await result.getLookupValues();   // [{ value, displayValue }]
                const linkModel = await sdk.Model.create("UsrProjectSkill");   // the JUNCTION entity
                const linkedFilters = new sdk.FilterGroup();
                await linkedFilters.addSchemaColumnFilterWithParameter(
                    sdk.ComparisonType.Equal, "UsrProject", masterId);
                const linkedRows = await linkModel.load({
                    attributes: ["Id", "UsrSkill"],
                    parameters: [{ type: sdk.ModelParameterType.Filter, value: linkedFilters }]
                });
                const linkedIds = (linkedRows || []).map(row => (row.UsrSkill && row.UsrSkill.value) || row.UsrSkill);
                for (const lookupValue of lookupValues) {
                    if (lookupValue && !linkedIds.includes(lookupValue.value)) {
                        await linkModel.insert({ UsrProject: masterId, UsrSkill: lookupValue.value });
                    }
                }
                await sdk.HandlerChainService.instance.process({
                    type: "crt.LoadDataRequest",
                    dataSourceName: "UsrProjectSkillDS",
                    $context: request.$context,
                    scopes: [...request.scopes]
                });
            },
            $context: request.$context,
            scopes: [...request.scopes]
        });
        return next?.handle(request);
    }
}
```

Rules that the runtime does NOT enforce for you:
- `entitySchemaName` is the RELATED object (what the user picks), while the model you insert into is the
  JUNCTION object. Passing the junction there lists link records instead of business records.
- The window ALWAYS allows multi-select in this mode: `features.select.multiple: true`. (`features` is
  marked internal in the platform type, but it is what the platform's own `BaseRelatedInMainRecordsHandler`
  passes, so it is the supported shape in practice.)
- `result.canceled` is the ONLY cancel signal. A handler that goes straight to `getLookupValues()` links
  records after the user pressed Cancel — `getLookupValues()` returns an empty array on a cancelled window,
  so the bug is silent rather than loud.
- Nothing de-duplicates for you. Load the existing links for the open master and skip an already-linked id,
  or picking the same record twice creates a second link record and the detail shows it twice.
- Nothing refreshes the grid either. Dispatch `crt.LoadDataRequest` with the junction `dataSourceName` at
  the end of `afterClosed`, or the linked records appear only after the next page load.
- The master id must come from the page context (`await request.$context["Id"]`) OUTSIDE `afterClosed` —
  read it once before opening the window and close over it.

Unlinking is a plain delete of the JUNCTION row, which is what the grid's bulk delete already does when the
grid is bound to the junction data source: `crt.DeleteRecordsRequest` with `dataSourceName` set to the
junction data source. The related record itself is untouched. Do not add a custom "unlink" handler for this.

Do NOT try to build the window by creating a page from `BaseLookupPageTemplate`. That template IS the
selection window's schema, but a page created from it cannot be opened by `crt.OpenPageRequest`: it needs
the lookup host context the platform supplies internally, so it renders BLANK with an Angular `NG0201`
injector error while `create-page` and `update-page` both report success. The same happens to the
out-of-the-box `AddEventAudiencePage` when it is opened that way, so this is a property of the template,
not of your page. `create-page` also refuses the template outright today ("Template ... is not supported").

Evidence (September 2026, Creatio 10.0.0.9xx, .NET Framework): a junction detail built exactly as above opened
the modal window, linked two selected records, left the links unchanged on Cancel, created no duplicate when
an already-linked record was picked again, and removed only the junction row on unlink.

Reuse, don't duplicate
- Do NOT create a new child schema when an existing child entity + relationship already models the
  detail. Reuse the existing entity and just wire the data source, collection attribute, and
  dependency. Confirm the relationship with `get-app-info` / `get-entity-schema-properties` first
  (see `app-modeling` and `existing-app-maintenance`).

When `filterAttributes` IS appropriate (NOT for record scoping)
- `filterAttributes` + `loadOnChange` is the channel for an interactive SEARCH/quick-filter on the
  list (e.g. a `crt.SearchFilter` the user types into) — a UI filter the user changes, not the
  master-record scope. The designer emits these alongside `dependencies`, never instead of it. Use
  `dependencies` for "records that belong to the open record"; use `filterAttributes` only for a
  user-driven filter on top.

Acting on the rows the user selected (row selection)
- Checkboxes appear when the grid has `features.rows.selection: { "enable": true, "multiple": true }`
  (the Designer sets it on every dropped list).
- The selection lives in a page attribute that the grid binds with `selectionState`, by convention
  `"selectionState": "$<GridName>_SelectionState"`. The Designer also writes
  `"_selectionOptions": { "attribute": "<GridName>_SelectionState" }` (the same name, without `$`). Write both, so
  the body has the shape the Designer gives it. A `crt.DataGrid` or `crt.ListWidget` whose body has the
  `selectionState` binding but no `_selectionOptions` is NOT broken: at page load the platform derives
  `_selectionOptions` from that binding and declares the attribute (creatio-ui commit `cc78bd8be9b`,
  `DataGridSelectionOptionsBackwardCompatibilityPreprocessor`, since July 2023). Do not "fix" a missing
  `_selectionOptions`: look for the cause in the handler or the button.
- The attribute holds `{ "type": "specific", "selected": [<ids>] }`, or `{ "type": "all", "unselected": [<ids>] }`
  after "select all" (`selection-state.model.ts`, same commit). Code that reads it (`await request.$context.<GridName>_SelectionState`) handles BOTH types; reading only
  `selected` misses every "select all".
- To act on the selected rows from a bulk action or a button, pass the selection as filters with the converter chain
  `$<items> | crt.ToCollectionFilters : '<items>' : $<sel> | crt.SkipIfSelectionEmpty : $<sel>`.
  `get-component-info component-type="crt.DataGrid"` owns the bulk-action recipe and how the runtime picks `<sel>`;
  use it rather than a hand-written loop over the ids.
- Verify selection-dependent behavior by selecting rows in a browser session; a body read-back cannot prove it.

Common mistakes (these are why a detail shows ALL records or none — or the page will not render)
- Inserting the `crt.ExpansionPanel` (or any wrapping container) without `"items": []` in its
  `values`. The engine rejects it at runtime with `is not a container for other items` and the
  record card does not render at all — even though `update-page` reported `success: true`.
- Using a `crt.HandleViewModelInitRequest` handler to scope the list. Inside that handler, after
  `await next?.handle(request)`, the page attributes are NOT loaded yet, so `request.$context["Id"]`
  is undefined; the `if (id)` guard fails and the master filter is never applied — the list stays
  empty, or shows every child record when the first collection load wins the race.
  Use `modelConfig.dependencies` instead; the runtime injects the id and waits for the master load.
- Seeding a static filter with the empty Guid `00000000-0000-0000-0000-000000000000` and a separate
  `filterAttributes` entry to scope by the record. That is the hand-rolled handler anti-pattern; the
  empty Guid simply returns 0 rows and nothing replaces it. Declare a `dependencies` entry instead.
- Putting `attributePath` as the MASTER entity's primary key, or `relationPath` as the child FK.
  It is the reverse: `attributePath` = child FK column, `relationPath` = master id path (`PDS.Id`).
- Pointing `relationPath` at something other than the page `primaryDataSourceName` — the runtime
  cannot resolve the open record's id and the list is not scoped.
- Wiring a header "Add" button (`crt.CreateRecordRequest`) for a child entity whose add/edit page is not
  resolvable (no registered page, no `entityPageName`, no section). The click throws
  "There is no page for new or existing record" even though `update-page` returned `success: true`. Fix by
  registering the page (`related-page-binding`), passing `entityPageName`, or adding a section — see
  "Adding records to the detail, Mechanism A". With inline add (Mechanism B), ensure the FK column is present in
  the grid collection.
- Removing the composite's header add button because inline add is on. The inline row sits at the end of the
  list, so the user does not see how to add; keep the header `+` beside inline add (Mechanism B). Only a small list
  may add by the inline row alone.
- Wiring the header add button to `crt.CreateRecordRequest` when the task asked for EXISTING records to be
  linked. That opens an add page for one new record at a time; the multi-select selection window is
  Mechanism C, and it is a handler, not a request binding.
- Building the selection window as a page from `BaseLookupPageTemplate`. It renders blank — see Mechanism C.
- Using a `...Id` path form for the FK column in `attributePath` — see `esq-filters-frontend` column-path
  normalization; use the bare reference column name.
- Declaring the list broken because the grid container holds only `crt-data-grid-placeholder`. That
  is the pre-load state, not a failure — see "Verifying a list in the browser". Scroll the grid into
  its scroll container's viewport and wait for the `SelectQuery` before you judge it.