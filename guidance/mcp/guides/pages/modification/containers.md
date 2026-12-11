clio MCP page modification containers guide

This is a focused sub-guide of `page-modification`. Read `page-modification` FIRST and follow its
pre-edit GATE checklist. This guide owns CONTAINER DISCOVERY — how to read the bundle returned by
`get-page`, walk it with jq, and pick the `parentName` a new component is inserted into, the container a
field group goes in, its grid coordinates, the insert `index` and the slots of a section list page. For the
viewConfigDiff insert rules (operation, type verification, propertyName) read
`page-modification-components`; for adding a related/child list (a "detail") read `related-list`. How fields
and groups are laid out and why: `page-modification-fields-and-lists`.

bundle.json shape (top-level keys)
- `name` — string, the page schema name.
- `viewConfig` — ARRAY container that wraps the merged root tree as its single element. By design: in `body.js`, `viewConfigDiff` is an array of operations; in `bundle.json`, `viewConfig` holds the result of applying those diffs, wrapped as `[ rootObject ]`. Walk it as `.viewConfig[0]` for the merged root, or `.viewConfig | .. | objects | ...` for recursive search.
- `containers` — ARRAY of objects `{ name, type, childCount, path }`, NOT a keyed object. Use `.containers[]`, never `.containers | keys[]` or `.containers | to_entries[]`.
- `resources` — nested object (localizable strings); not flat — `to_entries` plus `@tsv` will fail on nested values.
- `handlers`, `converters`, `validators` — plain JavaScript SOURCE STRINGS, not parsed JSON. Read with `jq -r '.handlers'`.
- `viewModelConfig`, `modelConfig`, `optionalProperties`, `parameters` — structured (object/array) merged metadata.

jq recipes for bundle.json
- Find a tab or container by name pattern (use `containers`, the index):
  `jq '.containers[] | select(.name | test("Sales"; "i"))' .clio-pages/<schema>/bundle.json`
- List all tab containers:
  `jq '.containers[] | select(.type == "crt.TabContainer") | {name, path, childCount}' .clio-pages/<schema>/bundle.json`
- Read the merged root object:
  `jq '.viewConfig[0]' .clio-pages/<schema>/bundle.json`
- Find a node deep in viewConfig by name (recursive):
  `jq '.viewConfig | .. | objects | select(.name? == "SalesTab")' .clio-pages/<schema>/bundle.json`
- Resolve a parent path for a known node:
  `jq '.containers[] | select(.name == "SalesTab") | .path' .clio-pages/<schema>/bundle.json`
- Inspect handler source code:
  `jq -r '.handlers' .clio-pages/<schema>/bundle.json`
Always use `.containers[]` (array iteration) and `.viewConfig[0]` for the merged root. Casting through `keys`, `to_entries`, or `@csv`/`@tsv` on these structures produces the errors `"object is not valid in a csv row"` or `"number cannot be matched, as it is not a string"`.

Finding a container for a new component (parentName)
- Never guess a container name. Use `bundle.containers` from `get-page` — a flat list of all containers discovered in `viewConfig`.
- Each entry exposes: `name` (value to use as `parentName`), `type` (the container's live `crt.*` type as it appears in the page — call `get-component-info` for that type to learn how to insert into it), `childCount` (existing siblings), `path` (ancestor chain, useful for disambiguation when the same `name` appears in multiple branches).
- Pick a container whose `path` matches the visual region you want to modify and whose `childCount` > 0 for consistency (existing sibling confirms the container is usable).
- On a DESKTOP page (parent template `CentralAreaDesktopTemplate`) the editable slot is fixed and the top `Main` frame is locked — read `desktop-page` (get-guidance) for the `FixedGridSlot_qwe4asds` slot rule BEFORE picking `parentName`.
- Fallback: walk `bundle.viewConfig` tree manually when `bundle.containers` is empty (possible for pages built entirely via diffs without a root viewConfig node).
- For how to insert and configure any `crt.*` component — including the child-collection slots a container exposes — `get-component-info` is the authoritative source. Call it for the exact type and build the insert from its response and embedded `documentation`; do not author component shape from this guide or from memory.

Inserting a NEW container â€” its content slot MUST be initialized (MANDATORY)
When the SAME diff inserts a NEW container (ANY `crt.*` container type), that container's `insert` MUST initialize its content-slot array in `values` (look up the exact slot name with `get-component-info` for that type â€” commonly `items`). A container inserted WITHOUT its slot is not treated as a container at runtime.
- SYMPTOM: dry-run validates JSON/schema shape ONLY and will NOT catch this; `update-page` / `sync-pages` report `success: true`. The failure surfaces at RUNTIME as `Item "X" is not a container for other items`, and the page renders blank or partial. This is the same root cause the `related-list` guide calls the "#1 detail footgun" â€” keep the two consistent.
- SCOPE: only a NEWLY-inserted container needs this. A container that ALREADY exists in the hierarchy (its `name` appears in `bundle.containers`) already has its slot â€” insert children into it normally.
- ADDING THE CHILDREN â€” two equivalent shapes, both supported. The ONLY hard requirement is that the container's slot is initialized in its own insert; inline vs separate is a style choice:
  1. INLINE â€” put the children directly in the new container's slot array in the SAME insert (slot is non-empty).
  2. SEPARATE â€” initialize the slot empty (e.g. `"items": []`) on the container insert, then add each child as its own `insert` targeting the container via `parentName` + `propertyName`. This is exactly what the `related-list` composite and the `get-component-info` examples do â€” separate `parentName` inserts are fully supported.
- Do NOT insert the container without its slot. The container `type`, the exact slot name, and each child's shape come from `get-component-info` for that container type â€” clio does not describe per-component shape; the component registry is the authoritative source. Note that inline children are config-node objects, NOT diff operations â€” they carry NO `operation`/`parentName` key (those belong only to top-level `viewConfigDiff` entries).
- For a related/child list (a "detail"), the separate-insert structure is owned by the `related-list` guide and the `get-component-info composite` recipe â€” follow those.
- Structural illustration (the container `type`, slot name, and child shape come from `get-component-info`, NOT from this guide):

```
// WRONG â€” container inserted WITHOUT its content slot â†’ runtime "Item ... is not a container for other items" (dry-run still passes):
[
    { "operation": "insert", "name": "NewPanel", "parentName": "<existing container>", "propertyName": "items", "values": { "type": "<container type from get-component-info>" } }
]

// CORRECT (inline) â€” slot populated in the same insert; children are config nodes (no "operation"/"parentName"):
[
    { "operation": "insert", "name": "NewPanel", "parentName": "<existing container>", "propertyName": "items", "values": {
        "type": "<container type from get-component-info>",
        "items": [
            { "name": "ChildA", "values": { /* ... */ } },
            { "name": "ChildB", "values": { /* ... */ } }
        ]
    } }
]

// CORRECT (separate) â€” slot initialized empty, children added by parentName (the related-list / composite pattern):
[
    { "operation": "insert", "name": "NewPanel", "parentName": "<existing container>", "propertyName": "items", "values": { "type": "<container type from get-component-info>", "items": [] } },
    { "operation": "insert", "name": "ChildA", "parentName": "NewPanel", "propertyName": "items", "values": { /* ... */ } },
    { "operation": "insert", "name": "ChildB", "parentName": "NewPanel", "propertyName": "items", "values": { /* ... */ } }
]
```

For the data-bound `items` property on `crt.ListWidget` / `crt.DataGrid`, MUST read
`list-widget` before applying any container-slot rule; that guide owns the distinction.

Containers for a field group (default)
- A field group goes in a `crt.ExpansionPanel` or in the profile island. A panel is a titled, collapsible
  field group (the same component wraps a list to form a detail); the profile island
  (`SideAreaProfileContainer`, or `TopAreaProfileContainer` on a template with a top profile) holds key
  stable data. Inside either, lay the fields out in a `crt.GridContainer` or a `crt.FlexContainer` (below).
  Prefer a panel over a bare grid when a group needs a title or must collapse. Panels at full width, one
  chevron per page, the island and plain-grid recipes: `page-modification-layout`.

Flex or grid (default)
Choose by whether the content changes while the user works. A `crt.GridContainer` pins each item to fixed
`row` / `column` coordinates, so a hidden field or a collapsing panel leaves its slot empty (unverified: follows
from the registry's row sizing, not measured); a `crt.FlexContainer` has no fixed slots, and the siblings close
the gap.
- A group with a field that a business rule can hide or show goes in a flex.
- Collapsible panels, and whatever follows them, stack in a flex.
- Buttons go in a flex, because they resize to their label.
- A grid is for a static layout whose visible items do not change at runtime.

Grid coordinates (pass/fail, checked in the body before saving)
- Read the container's column count `N` before placing fields: the length of its `columns` track list
  (`get-component-info crt.GridContainer`). Full width is `colSpan: N` at `column: 1`. A two-column row with an
  even `N` is `column: 1` and `column: N/2 + 1`, each `colSpan: N/2`; with an odd `N` the two spans add up to `N`
  (for 3: `colSpan: 1` and `colSpan: 2`), never a fractional coordinate. A `columns` given as one string (implicit
  tracks) has no count: do not assume one, and check the layout on the rendered page. Never assume 12, 6 or another
  count.
- `layoutConfig` is relative to the immediate parent, and rows and columns restart at 1 in each nested
  container. In a container that already has children (a template container) those children keep the rows they
  declare, and a new child takes the row its place in the layout needs: a free row between them (row 2 between
  template children at rows 1 and 3) or the next row after them. A field at `row: 3` while `row: 2` is empty
  leaves a blank row; a `column` / `colSpan` beyond the column count wraps to a new row and leaves a blank half.
- Rows are numbered per container, never with global numbers reused across groups.
- A container sizes to its content (default): `rows` is one sizing function applied to every row, never a fixed
  list of row tracks or an oversized `rowSpan`. The registry's default is `"minmax(max-content, 32px)"`, which
  also keeps an empty grid usable; `"auto"` sizes to content too but lets an empty grid collapse. One titled
  group is one container; groups stack with `gap`, not with empty rows.
- Before saving, in each container: `row` runs from 1 to the last row with no skips, every `column` / `colSpan` is
  within the column count, every field's `parentName` is its real group container, and the order in `items`
  matches row, then column.

Insertion index (pass/fail)
- An insert's `index` counts the children the parent already has, the template's included, not only the
  inserts you emit. Read them from the parent's node in the `get-page` bundle (`bundle.viewConfig`;
  `childCount` in `bundle.containers` gives the count; unverified: not measured). Example: on `PageWithAreaFreedomTemplate`,
  `CardContentWrapper` already holds the template's `TopAreaProfileContainer` at `row: 1`, so an island
  inserted into it at `row: 2` gets `index: 1`; `index: 0` would put it ahead of the profile container in
  `items`. In a grid container the order in `items` follows `layoutConfig` row, then column. The grid still
  renders by `layoutConfig`, so a wrong `index` does not show on the page, but the Designer and every later
  insert that relies on the order see the mismatch (unverified: not measured).
- Several inserts into one parent in one diff: each insert's `index` is its position, by row then column, among
  the template's children and the other inserts of the diff that land before it, not necessarily the end of
  `items`. Example: template children at rows 1 and 3 and a new element at row 2 give it `index: 1`, not 2.

List page slots (pass/fail)
A section list page has its own slots; confirm each name in `bundle.containers` before inserting.
- Additional list actions go in `ActionButtonsContainer` (top right).
- Analytics and dashboards go in the Dashboard component (`crt.Dashboards`, `dashboards`), or in
  `DashboardsTabContainer` when you are unsure how to configure it; never in the grid or the filter areas.
- Additional filters go in the filter row `LeftFilterContainerInner` (inside `LeftFilterContainer`; unverified:
  the Page Designer source, not measured): folder actions, the filter menu, the quick filters, `SearchFilter`
  last. Insert ahead of `SearchFilter`, reading the row's children in the bundle to set the `index`; anything
  after the search field moves while the user types (unverified: not measured). `RightFilterContainer` holds the list's own tools (summaries,
  refresh, view switch), not filters. No filter goes inline in the grid.

Evidence
- `columns` and `rows` of `crt.GridContainer`: the component registry, read on 2026-12-10 from the catalog not
  tied to a version.
- The filter row and `SearchFilter` inside `LeftFilterContainer`: the platform UI source of the Page Designer,
  read on 2026-12-10.
- Product decisions of 2026-11-28 (the container of a field group, flex or grid) and of 2026-12-03 (the list
  page slots).
