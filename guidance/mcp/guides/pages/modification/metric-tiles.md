clio MCP page modification metric tiles guide

This is a design sub-guide of `page-modification`, reached from the table of `page-modification-design`. Read
`page-modification` FIRST and follow its pre-edit GATE checklist. Read this guide before you build or review a metric
tile that the indicator widget does not draw alone (a context line, a date or a lookup value, a value from a related
record, a button that opens that record), a metric compared with an earlier period, or a home page queue or stage
island.
Which metrics a record page gets and where they go: `page-modification-widgets`. Tile sizes and rows on a dashboard
or a home page: `dashboard-and-home-page-layout`. The colour and icon of a meaning: `widget-color-and-icon`. Rule
strengths: `page-modification-design`. Payloads: `get-component-info` on the target environment. Where each recipe
was verified: *Evidence*.

Choose the build
- **A number computed from data and nothing else** (a count, a sum, an average): `crt.IndicatorWidget`
  (`indicator-widget`).
- **A number judged against an earlier period:** the indicator widget with its comparison (*Comparison chip*).
- **Anything else in a tile** (a context line, a date, a lookup value, a value of the record or of a related record,
  an open button): a composed tile (*Composed metric tile*).
- **A count of things the user acts on, with the button that opens them**, on a home page: a queue island (*Queue
  island*).
- **Records counted per stage of one process, in order,** on a home page: a stage island (*Stage island*).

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
  value: `3600` for a money field, a JavaScript date string for a date, `[object Object]` for a lookup.
  - A number or a date: `"caption": "$PDS_Amount | crt.FormatValue : $Tile1_Format"`, with the format in its own
    attribute in `viewModelConfigDiff`: `"Tile1_Format": { "value": { "dataType": 6, "decimalPrecision": 0 } }`. The
    `dataType` is the column's data value type (6 money, 8 date); the user's culture formats the rest (`3,600`,
    `1/5/2026`).
  - A lookup: `"caption": "$PDS_Account | crt.ToDisplayValue"`.
- **A value from a related record** is an attribute with a path through the lookup
  (`"PDS_AccountCity": { "modelConfig": { "path": "PDS.Account.City.Name" } }`), declared in the data source's
  `config.attributes` as well (`"AccountCity": { "path": "Account.City.Name" }`).
- **Every tile of one row has the same parts (default):** a context line on every tile or on none, an icon on every
  tile. A native indicator widget in the same row keeps its own anatomy, so prefer one build per row.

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
QueueN        crt.GridContainer columns ["max-content", "minmax(0, 1fr)", "max-content"],
                                rows "minmax(max-content, 32px)", alignItems "center",
                                gap {columnGap "medium", rowGap 0}, color "primary", borderRadius "medium",
                                padding {top "small", right "medium", bottom "small", left "medium"},
                                layoutConfig colSpan 4 of 12 for three queues,
                                rowSpan: the fewest rows of the grid that show it whole
  Count       crt.IndicatorWidget column 1; theme "transparent", config.hideTitle true, text.template "{0}",
                                text.fontSizeMode "small", no icon; the queue's filter in providing
  Phrase      crt.Label         column 2; labelType "body-large", labelThickness "semibold", labelEllipsis
                                false (*registrations to decide*)
  Open        crt.Button        column 3; color "outline", iconPosition "left-icon", an icon and a verb caption
                                (*Review*)
```
- **The phrase wraps, it is never cut (pass/fail, on the rendered page):** the middle column takes the width left
  between the count and the button, and a phrase too long for one line goes to a second one. A row of `wrap
  "nowrap"` cut a long phrase at the island's edge and pushed the button out of sight. Two lines fit a 64 px
  island; a phrase that needs a third is too long: shorten it (*Evidence*).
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
- An indicator widget asked to carry a date, a lookup or a context line -> *Choose the build*.
- `3600`, a date string or `[object Object]` in a tile -> the converters in *Composed metric tile*.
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
  island is 64 px, one row of a stock home page `Main`. Queue island, same environment and date, navigation panel
  expanded, island 445 px wide (4 of 12 columns): a 55-character phrase in a `crt.FlexContainer` row with `wrap
  "nowrap"` overflowed it (585 px of content in 436 px) and hid the button; in the grid above it wrapped to two
  lines (label 40 px high) and the island stayed 64 px with no overflow.
- Row edges, measured on the rendered record page, 2026-12-28: a tile row in `MainContainer` with side padding
  `large` spanned 282-1601 px over islands at 266-1617 px, tiles 24 px apart against 8 px between the islands; with
  `small` it spanned 266-1617 px, tiles 8 px apart, and 8 px from the islands under it with bottom padding `none`. No
  value, label or context line was cut.
- Stage island, home page, 2026-12-28: 4 stages 305 px wide each with the navigation panel open and 353 px with it
  closed, 6 stages 192 px; the island 86 px high with `Main` rows `minmax(64px, max-content)`, the dividers the full
  height of the counts, no text cut.
- Platform facts from the Freedom UI source (2026-12-21): the comparison's config and difference converter, the
  chip's look and texts, the indicator Designer's comparison defaults; `crt.Icon` and `crt.Label` inputs;
  `crt.OpenPageRequest` and `crt.UpdateRecordRequest` parameters; no request that opens a filtered section list.
