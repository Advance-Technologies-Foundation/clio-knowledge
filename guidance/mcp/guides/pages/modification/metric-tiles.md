clio MCP page modification metric tiles guide

This is a design sub-guide of `page-modification`, reached from the table of `page-modification-design`. Read
`page-modification` FIRST and follow its pre-edit GATE checklist. Read this guide before you build or review a metric
tile: which build a number, a date or a lookup value takes, the record's own number in an indicator widget, a tile
with a date, a timer, a lookup value or a related record to open, a metric compared with an earlier period, or a home
page queue or stage island.
Which metrics a record page gets and where they go: `page-modification-widgets`. Tile sizes and rows on a dashboard
or a home page: `dashboard-and-home-page-layout`. The colour and icon of a meaning: `widget-color-and-icon`. Rule
strengths: `page-modification-design`. Payloads: `get-component-info` on the target environment. Where each recipe
was verified: *Evidence*.

Choose the build
- **A number is always `crt.IndicatorWidget` (pass/fail; product decision of 2026-12-29)** (`indicator-widget`): a
  count, a sum or an average, and the record's own field too (an amount, a number of days; *Own-record number*). The
  user tunes it in the Interface Designer as a metric; a composed tile shows there only as its parts (*Evidence*).
- **A number judged against an earlier period:** the indicator widget with its comparison (*Comparison chip*).
- **A date, a timer, a lookup value or a related record to open:** a composed tile (*Composed metric tile*).
- **A count of things the user acts on, with the button that opens them**, on a home page: a queue island (*Queue
  island*).
- **Records counted per stage of one process, in order,** on a home page: a stage island (*Stage island*).

Own-record number
The indicator widget shows a field of the open record as an aggregate over that one record. In its `config.data`:
```json
"providing": { "attribute": "<Widget>_Data", "schemaName": "<the page's object>",
  "filters": <an empty filter group with rootSchemaName the page's object>,
  "aggregation": <Sum (aggregationType 2) of the column>,
  "dependencies": [{ "attributePath": "Id", "relationPath": "PDS.Id" }] }
```
- **The dependency ties the aggregate to the open record:** the object's `Id` equals the page data source's `Id`, so
  the sum covers one record and equals its field. The full aggregation shape: `get-component-info
  crt.IndicatorWidget`.
- **The widget formats the number:** `config.data.formatting` (`decimalPrecision`, `thousandSeparator`) and the user's
  culture; no converter.

Composed metric tile
One island built from native components, spaced like the native metric tile so it reads as one. No custom CSS.
```
TilesRow    crt.GridContainer  columns ["minmax(32px, 1fr)" x N], rows "minmax(max-content, 32px)",
                               gap {columnGap: the gap of the islands beside it, rowGap: "none"}
  Tile      crt.FlexContainer  direction "column", color "primary", borderRadius "medium", gap "none",
                               padding {top "small", right "medium", bottom "small", left "medium"},
                               wrap "nowrap", alignItems "stretch"
    Head    crt.FlexContainer  direction "row", justifyContent "space-between", alignItems "center", wrap "nowrap"
      Label   crt.Label        labelType "body", labelColor "var(--crt-color-text-muted)", labelEllipsis true
      Marks   crt.FlexContainer direction "row", justifyContent "end", alignItems "center", gap "extra-small"
        Icon  crt.Icon         size "16", backgroundType "circle", padding "s", color and backgroundColor below
        Open  crt.Button       only on a tile whose value comes from a related record (*Open button*)
    Value   crt.Label          labelType "headline-3", labelColor = the icon's colour
    Context crt.Label          labelType "caption", labelColor "var(--crt-color-text-muted)"
```
- **The row lines up with the islands above and below it (default; product decision of 2026-12-28):** its outer
  edges are theirs and its `columnGap` is the gap between them. Read both with `get-page` (`bundle.json`). On a
  record page the islands sit in `CardContentWrapper`, side padding `small`, `columnGap` `small` (8 px). A row in
  `MainContainer`, above it, takes `padding {left "small", right "small", bottom "none"}` and `columnGap` `small`;
  a row inside one column (`CardContentContainer`) takes no side padding. Never `large`: it moves the row 16 px inside
  the islands on each side and spaces the tiles 24 px (*Evidence*).
- **The value and the icon take one colour, by meaning (default).** Take the meaning and its preset from
  `widget-color-and-icon` and write the preset's hex value: `crt.Label` and `crt.Icon` take a colour, not a widget
  preset name. The icon's `backgroundColor` is a light tint of the same hue (`#E7EFFE` behind `#0058EF`, `#F0EBFD`
  behind `#7848EE`). The value is normal-size text for the contrast check of `page-modification-design`
  principle 7.
- **The tile is compact (default; product decision of 2026-12-28):** the value at `headline-3`, padding `small` on
  top and bottom, the context one line. The value stands out from its label and stays quieter than the page title;
  `headline-2` and `headline-1` are larger in some themes. Its height comes from its content: the row's `rows`
  `minmax(max-content, 32px)` grows with it, and a row is as tall as its tallest tile (*Evidence*).
- **The label and the context line look the same on every tile (default):** the same muted colour, the same size
  (`body` and `caption`) and the same place (the label at the top left, the context line under the value).
- **`crt.Icon` is a mark, not a button:** it has no `clicked` output.
- **Bind the value through a converter (pass/fail).** A `crt.Label` bound straight to an attribute shows the raw
  value: a JavaScript date string for a date, `[object Object]` for a lookup.
  - A date: `"caption": "$PDS_DueDate | crt.FormatValue : $Tile2_Format"`, with the format in its own attribute in
    `viewModelConfigDiff`: `"Tile2_Format": { "value": { "dataType": 8 } }`. The `dataType` is the column's data
    value type; the user's culture formats the rest (`1/5/2026`).
  - A lookup: `"caption": "$PDS_Account | crt.ToDisplayValue"`.
- **Only platform converters (pass/fail):** `crt.FormatValue` and `crt.ToDisplayValue`. No converter, handler or text
  written on the page shapes the value: a currency sign, a culture format or words such as *of ... invoiced* written
  there ignore the user's culture and the data.
- **A value from a related record** is an attribute with a path through the lookup
  (`"PDS_AccountCity": { "modelConfig": { "path": "PDS.Account.City.Name" } }`), declared in the data source's
  `config.attributes` as well (`"AccountCity": { "path": "Account.City.Name" }`).
- **One build per row (pass/fail):** a row is all indicator widgets, or all composed tiles when every tile shows a
  date, a timer, a status or a related record to open. The two builds differ in label colour, size and value
  position. Beside numbers, a date or a status goes to the profile island or the stage bar, a related record to its
  related profile; a number is never composed to match them. Composed tiles of one row have the same parts (default):
  a context line on every tile or on none, an icon on every tile.

Open button
- **Shape:** `crt.Button` with `icon: "open-button-icon"`, `iconPosition: "only-icon"`, `displayType: "text"`,
  `color: "default"`, `size: "small"`, and a `caption` that names what it opens (*Open account*): the caption is the
  button's accessible name and tooltip (`page-modification-design` principle 7).
- **Action:** `"clicked": { "request": "crt.UpdateRecordRequest", "params": { "entityName": "Account", "recordId":
  "$PDS_Account" } }`. `entityName` is the object the lookup points to, not the page's object; the lookup attribute
  gives the id, no `.value` needed. It opens that object's default edit page.
- **A tile about the page's own record has no open button (default).**

Comparison chip
**The comparison is the indicator widget's own (platform fact).** No composed tile can compute it: no native
component returns the difference of two aggregates to a `crt.Label` without handler code. Add to the widget's
`config`:
```json
"comparison": { "type": "percent", "trendColor": { "up": "forest-green", "down": "burnt-coral" },
                "text": "#ResourceString(<Widget>_compare)#", "position": "bottom" }
```
and to `config.data` a second, complete providing named `comparisonProviding`, with its own `attribute`
(`<providing attribute>_Comparison`), `schemaName`, `filters` and `aggregation`.
- **The earlier period is the comparison's own filter:** there is no period-shift setting. For *this year vs last
  year*, the main filter has `CreatedOn` Equal macro 19 (CurrentYear) and the comparison the same leaf with macro 18
  (PreviousYear); the macro catalog: `esq-filters-frontend`.
- **The chip:** a pill with the change and an arrow, its ground the trend colour at half strength, its text a darker
  shade; then `text` in grey (*vs last year*). `type` `percent` shows `(current - earlier) / |earlier| x 100`, an
  earlier value of 0 shows ±100 %; `absolute` shows the difference in the value's format. No change shows *No
  changes*. `position` `bottom` (default) puts the chip under the value, `right` beside it.
- **`trendColor` follows what is good for this measure (default):** `up` is the colour of a rise, `down` of a fall.
  The Designer's defaults are `green` and `red`; for a measure where a fall is good (overdue cases), swap the
  meaning. The chip never recolours the value.
- **`text` names the period (default)** and is a registered resource (`page-schema-resources`).

Queue island
One island per queue on a home page, one line high, in the home page's `Main` grid:
```
QueueN        crt.FlexContainer direction "row", wrap "nowrap", alignItems "center", gap "medium",
                                color "primary", borderRadius "medium",
                                padding {top "small", right "medium", bottom "small", left "medium"},
                                layoutConfig colSpan 4 of 12 for three queues,
                                rowSpan: the fewest rows of the grid that show it whole
  Count       crt.IndicatorWidget theme "transparent", config.hideTitle true, text.template "{0}",
                                text.fontSizeMode "small", no icon; the queue's filter in providing
  Phrase      crt.Label         labelType "body-large", labelThickness "semibold" (*registrations to decide*)
  Spacer      crt.FlexContainer stretch true, no items
  Open        crt.Button        color "outline", iconPosition "left-icon", an icon and a verb caption (*Review*)
```
- **The filtered list opens from the count (platform fact):** clicking the indicator widget opens the records behind
  its number, filtered (its drill-down; `indicator-widget`).
- **No request opens a section list with a filter (platform fact, UNSUPPORTED):** `crt.OpenPageRequest` takes
  `schemaName`, `parameters` and `modelInitConfigs`, no filter. `"clicked": { "request": "crt.OpenPageRequest",
  "params": { "schemaName": "<List page>" } }` opens the whole list. Tell the user that the button opens the whole
  list and the count the filtered records; do not build a handler or a custom component for it unless the user asks.

Stage island
Records counted per stage of one process, in order, on a home page: ONE island across its row, one count per stage, a
line between stages. No arrows or chevrons: the order reads left to right.
```
StageIsland  crt.FlexContainer  direction "row", wrap "nowrap", alignItems "stretch", gap "none", color "primary",
                                borderRadius "medium", padding {top "small", right "medium", bottom "small", left
                                "medium"}, in `Main`: colSpan 12
  StageN     crt.IndicatorWidget theme "transparent", layoutConfig {grow 1, shrink 1, basis "0px"}, title the stage's
                                name, the stage's filter in providing
  DivN       crt.Divider        between two stages: thickness 1, padding {left "medium", right "medium"}
```
- **The divider turns vertical by itself in a row container (platform fact):** it has no orientation input.
- **Grow 1 with basis "0px" gives every stage the same width.**
- **The island is taller than one 64 px `Main` row:** let the row grow with it, as `dashboard-and-home-page-layout`
  says ("Metric tile size").

Typical mistakes
- A number, the record's own field included, in a `crt.Label` -> *Choose the build*, *Own-record number*.
- An indicator widget asked to carry a date or a lookup -> *Choose the build*.
- A composed tile in a row of indicator widgets -> *Composed metric tile* (one build per row).
- A date string or `[object Object]` in a tile, or a currency sign or format written on the page -> *Composed metric
  tile*.
- A widget preset name in `labelColor` or in `crt.Icon` `color` -> the preset's hex value.
- A comparison built from two tiles or a label -> *Comparison chip*.
- A queue button expected to open the filtered list -> *Queue island*.
- Stages as separate tiles, or joined by arrows -> *Stage island*.
- A tile row narrower than the islands under it, or its tiles further apart than the islands -> *Composed metric
  tile*.

Evidence
- All recipes built with `update-page` and checked on the rendered page, Creatio 10.3.1313 (Sales and Service
  Enterprise, Freedom UI), 2026-12-22: a record page over Opportunity with three composed tiles (amount, close date,
  account with its city and an open button) and an indicator widget with a percent comparison; a home page with two
  queue islands.
- Rendered: `3,600`, `1/5/2026` and `Accom (sample)` through the converters, the raw `3600`, date string and
  `[object Object]` without them; the chip *-100 % ↓ vs last year*; the open button opened the account's edit page;
  the count opened its filtered records; the queue button opened the list page unfiltered.
- Icons that rendered: `coins-icon`, `calendar-icon`, `work-icon`, `goal-icon`, `flag-icon`, `open-button-icon`;
  `check-list-icon` rendered nothing on that version.
- Tile size, measured on the rendered page on the same environment, 2026-12-28 (Freedom theme): the tree above is 77
  px high with the value at 16 px, weight 500; `headline-2` renders 18 px (81 px tile); padding `medium` on top and
  bottom gives 93 px; the indicator widget with a comparison is 90 px. Theme files of the platform UI source, read on
  2026-12-28: `headline-3` 16 px (default) or 18 px (bright, dark), `headline-2` 22 px (default) or 20 px. A queue
  island is 64 px, one row of a stock home page `Main`.
- Row edges, measured on the rendered record page, 2026-12-28: a tile row in `MainContainer` with side padding
  `large` spanned 282-1601 px over islands at 266-1617 px, tiles 24 px apart against 8 px between the islands; with
  `small` it spanned 266-1617 px, tiles 8 px apart, and 8 px from the islands under it with bottom padding `none`. No
  value, label or context line was cut.
- Stage island, home page, 2026-12-28: 4 stages 305 px wide each with the navigation panel open and 353 px with it
  closed, 6 stages 192 px; the island 86 px high with `Main` rows `minmax(64px, max-content)`, the dividers the full
  height of the counts, no text cut.
- Builds a number takes, 2026-12-29: in the Interface Designer a composed tile showed only its label and its icon, not
  a metric to tune (seen by the product owner). The own-record widget above is read from a page built with it; its
  look in the Designer and whether it changes right after Save or only after the page is reopened: NOT VERIFIED (the
  test environment was down). Until checked, assume it reads saved data.
- Platform facts from the Freedom UI source (2026-12-21): the comparison's config and difference converter, the
  chip's look and texts, the indicator Designer's comparison defaults; `crt.Icon` and `crt.Label` inputs;
  `crt.OpenPageRequest` and `crt.UpdateRecordRequest` parameters; no request that opens a filtered section list.
