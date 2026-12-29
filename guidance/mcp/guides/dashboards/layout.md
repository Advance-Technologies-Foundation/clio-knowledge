clio MCP dashboard and home page layout guide

Use this guide whenever you add, arrange, size, group, color, or style Freedom UI ANALYTICAL widgets
(metrics/indicators and charts) on a DASHBOARD or a HOME PAGE, new or existing, so they look like
Creatio's own product dashboards. Desktops are a separate surface: read `desktop-page` for those.

This guide is the single owner of WHERE a widget goes, HOW BIG it is (a metric's text size too) and its
card theme on dashboards and home pages; `indicator-widget` and `chart-widget` cite it. A metric's
title and text template are owned by `indicator-widget` (get-guidance name=indicator-widget, section
"Metric title and text"). The widget color palette and the metric icon rule are owned by
`widget-color-and-icon`: MUST read get-guidance name=widget-color-and-icon before you choose a widget
color or a metric icon. This guide does NOT own the rest of a widget's runtime payload: for
`crt.IndicatorWidget` read `indicator-widget`, for `crt.ChartWidget` read `chart-widget`, and call
`get-component-info`. For page structure and containers read `page-modification`; filtering a
dashboard's widgets by its page data (`DashboardDS`) is in `dashboard-design`.

Evidence: the sizes below were read with `get-page` from the 9 stock analytics dashboards and 4 stock
home pages of a Sales/Service Enterprise environment on 2026-10-15 and their 76 metric tiles' text
settings on 2026-10-22, and re-read unchanged on Creatio 10.3.1163.0 on 2026-11-18. The reference is the Accounts analytics
dashboard (`AccountsAnalyticsDashboard`). The stock home pages' metric tiles are `rowSpan` 2 with size L.
Home page tiles measured on the rendered page, Creatio 10.3.1313, 2026-12-28, width 4 of 12 columns:
- In one 64px row: the title (14px) and a size S value (20px) fit with 7px to spare, the icon too; size M (28px)
  leaves 2px. An indicator with a comparison (`bottom` or `right`) shows its title and the comparison but hides its
  value and icon. Two rows (136px) show it all.
- With `Main` `rows` merged to `minmax(64px, max-content)`, a row holding indicators with a comparison grows to
  80px and shows everything; a row of queue islands stays 64px. A `crt.GridContainer` with `rows`
  `minmax(max-content, 32px)` sizes its tiles to 80px too, but inside a fixed 64px `Main` row it is cut.
Charts, lists and pivots on the rendered page, Creatio 10.3.1313, 2026-12-28, 8 categories at 443 and 670 px wide
(width changed nothing):
- Bar or line: 136px drops every second label; 172px shows every label with 2 axis ticks; 208px 5 ticks. Doughnut:
  no ring at 136px, a small ring at 172-208px. So 3 rows of the home grid (208px), 5-6 of the dashboard grid.
- List: 1 record in 136px, 3 in 208px, 5 in 280px. Pivot: 37px a group plus about 140px; 424px showed 7 of 8 groups.
- Tabbed list: `bodyBackgroundColor` `"primary"` left the tab body `rgba(0, 0, 0, 0)`; unset it was white.

## Core rules (in priority order)

Hard rules unless the user explicitly overrides one.

1. PLACE: metric tiles form one METRIC BLOCK at the top, made of METRIC ROWS (a metric row is one
   horizontal row of tiles): rows across the page, or rows stacked in a few columns with a tall widget
   beside them. Charts go below or beside the block, never inside it; a metric never goes below the
   charts. On an existing page follow "Adding to an existing page". A surface that covers several
   subjects is split into LABELED sections (a header and spacing, never card color), each its own
   metric block and chart rows.
2. SIZE: read the page grid first; a metric tile takes the size and text size of its SURFACE ("Metric
   tile size"), and new rows take the widths of its surface ("Row widths"). Charts are sized by type
   ("Widget catalog").
3. STYLE: every widget is a plain-white card ("Card theme") and takes a color by MEANING; every metric
   tile carries an icon chosen by meaning (both per `widget-color-and-icon`) and a title and text per
   `indicator-widget`.

## Metric tile size

Sizes come from the grid the tile goes into, never from a fixed height or a span copied from another grid (product
decision of 2026-12-28).

1. READ THE GRID: before placing a block, read with `get-page` (the merged `bundle.json`) the `columns`, `rows` and
   `gap` of the container it goes into. `Main`, a tab and an island each have their own grid.
2. SPAN BY CONTENT: a tile takes the fewest rows in which it shows whole: its title, value and icon, and its
   comparison or context line when it has one. Height in px = `rowSpan` x row height + (`rowSpan` - 1) x gap, so
   the same `rowSpan` renders a different height on another grid.
3. CHANGE THE CONTAINER, NOT THE CONTENT: when the grid's row does not suit the tile (one row hides part of it, two
   leave it mostly empty), let the rows grow with the content: merge the grid's `rows` to
   `minmax(<its row height>, max-content)`. A widget that has too little height hides parts by itself (*Evidence*),
   so never drop the comparison, the icon or the text size to fit a row.
4. Blocks beside each other end together (BOTTOM ALIGNMENT in "Row widths").

What the stock grids give (facts, *Evidence*):

| Surface | `Main` rows | Metric `colSpan` | A metric tile shows whole in |
|---|---|---|---|
| Dashboard (`BaseDashboardTemplate`) | `28px` | 3, or 2 in a dense metric row | 3 rows (stock) |
| Home page (`BaseHomePage`) | `64px` | per "Row widths" | 1 row without a comparison; with one, rows that grow |

TEXT SIZE by role, as a token: the value stands out from its title and stays quieter than the page title; the
stock tiles use `text.fontSizeMode` "medium" (size M) on a dashboard. On an existing page copy the sibling tiles'
text settings instead ("Adding to an existing page"). The title and `text.template` follow "Metric title and text"
of `indicator-widget`.

## Row widths

On both surfaces a widget beside a stack has a `rowSpan` equal to the stack's total (BOTTOM
ALIGNMENT), so both end on the same row.

### Dashboard

- NEVER derive a tile width from 12 divided by the tile count, and never widen a tile to fill a row: a
  tile is at most `colSpan` 4. Two tiles are 3 + 3, not 6 + 6.
- A dense metric row has tiles of `colSpan` 2: 5 or 6 tiles across (more go on a second metric row), or
  a stack two tiles wide in 4 columns.
- The 12-column rule applies to the FILLED AREA, not to each row. A metric row that does not reach 12
  columns is COMPLETED BY A NEIGHBOURING BLOCK, such as a chart or a tall widget beside it (BOTTOM ALIGNMENT),
  never by an empty end and never by wider tiles (product decision of 2026-12-28). Only a dashboard keeps
  tiles narrow: a home page stretches its metric row to 12 columns ("Home page" below), and a record page's tile
  row shares its full width (`page-modification-metric-tiles`).

### Home page

A home page fills its width. These widths lay out new rows only ("Adding to an existing page").

- METRIC ROW: with nothing beside it, a metric row fills all 12 columns with equal tiles: 2 -> 6 + 6,
  3 -> 4 + 4 + 4, 4 -> 3 + 3 + 3 + 3, 5 -> 4 + 4 + 4 then 6 + 6, 6 -> 2 each. 7 or more: metric rows of
  at most 6 tiles, as even as possible, each with 2, 3, 4 or 6 tiles so it fills 12: 7 -> a row of 4
  tiles (3 columns each) then a row of 3 (4 each); 8 -> two rows of 4. The tiles of a row share one `rowSpan`.
- EXCEPTIONS: a single metric stays `colSpan` 3-4, never stretched to 12, or sits beside a chart. A
  metric block with a chart beside it uses `colSpan` 3, or 2 as a stack two tiles wide in 4 columns.
- CHARTS: one chart takes 12 columns. Ordinary charts (bar, line/spline, area) go at most 2 per row
  (6 + 6); an odd last one stretches to 12, preferably the one with the most data points (a trend or
  timeline). Compact charts (doughnut/pie, a bar with few short bars) may go 3 per row (4 + 4 + 4), the
  remainder split evenly (6 + 6 or 12); 4 compact charts are 6 + 6, 6 + 6. Never 4 or more charts in a
  row. Charts in one row share the same `rowSpan`. A mixed row such as doughnut 4 + wide chart 8 is fine.
  Chart heights come from "Widget catalog".

## New page layout

Every native analytics surface has the same top-down shape: a metric block, then chart rows.

```
METRIC ROW   [tile 3][tile 3][tile 3][tile 3]          (dashboard: 4 tiles; or 6 tiles at 2 columns)
CHART ROW    [ chart 4 ][ chart 4 ][ chart 4 ]
CHART ROW    [   chart 6   ][   chart 6   ]
WIDE TREND   [          line / timeline 12          ]
```

- A chart row's widths sum to 12; mix widths only so they still do. Doughnuts come in threes at 4
  columns. Each surface's widths are in "Row widths".
- Wide trends go last, full width when they have many time points.
- Patterns from the product: a 6-tile metric row then [chart 4][chart 8] rows (a small breakdown
  beside a wide trend); a metric block in columns 1-4 or 1-6 beside a focal doughnut (the reference
  below); a 6-tile metric row then [bar 6][bar 6] then three doughnuts (by service, by category, by
  channel).

The reference, a metric block with a doughnut beside it (dashboard grid):

| Widget | Type, color, icon | `layoutConfig` |
|---|---|---|
| Number of accounts | metric, `steel-blue`, `work-icon` | `{ "column": 1, "row": 1, "colSpan": 3, "rowSpan": 3 }` |
| Accounts without primary contact | metric, `cadmium-red`, `document-edit-icon` | `{ "column": 4, "row": 1, "colSpan": 3, "rowSpan": 3 }` |
| Accounts by industry | doughnut | `{ "column": 7, "row": 1, "colSpan": 6, "rowSpan": 12 }` |
| Accounts by category | bar | `{ "column": 1, "row": 4, "colSpan": 6, "rowSpan": 9 }` |
| Accounts by type | horizontal bar | `{ "column": 1, "row": 13, "colSpan": 6, "rowSpan": 8 }` |
| Accounts by employee count | bar | `{ "column": 7, "row": 13, "colSpan": 6, "rowSpan": 8 }` |

The doughnut's `rowSpan` 12 = 3 (tiles) + 9 (bar under them), so it ends on the same row as the bar.

## Adding to an existing page

The same steps hold on a dashboard and on a home page. NEVER resize, restyle, or move an existing
widget beyond what step 4 requires, even on a home page whose metric row fills 12 columns.

1. Read the page with `get-page`: the `Main` rows and every widget's `layoutConfig`, `theme`, and color.
2. Copy the SIZE and TEXT settings of the sibling metric tiles (`colSpan`, `rowSpan`,
   `text.fontSizeMode`, `text.labelPosition`), or take them from "Metric tile size" when the page has
   no metric yet, but never their `theme` or a banned color: the new tile is "without-fill" with a
   color by meaning per `widget-color-and-icon`, even when its siblings are full-fill or use a banned
   color. Its title and `text.template` follow "Metric title and text" of `indicator-widget`, whatever
   the siblings carry.
3. Put the tile in a free slot of the metric block: the next free columns of the block's metric rows.
4. When the block is full, add a new metric row directly UNDER the block, in the block's columns:
   - move every widget that starts on or below that row down by the tile's `rowSpan`, in every column,
     so nothing below overlaps;
   - extend by the same `rowSpan` a side widget whose rows exactly match the block, or the block and
     the widgets under it (it starts on the block's first row and ends on the same row as that stack),
     so the bottoms stay aligned. A side widget that does not match keeps its size.
5. NEVER append the tile at the bottom of the page or among the charts.

Worked example: "Add a metric with the number of closed cases to the Case Intelligence dashboard".
Before: 8 metric tiles 2x3 fill columns 1-4, rows 1-12 (at rows 1, 4, 7, 10 in columns 1 and 3); a
doughnut `{ "column": 5, "row": 1, "colSpan": 8, "rowSpan": 12 }` sits beside them; three
horizontal bars 4x10 start on row 13 (columns 1, 5, 9); a doughnut 4x10 and a bar 8x10 start on row 23.
The block is full, so:

- the new tile is `{ "column": 1, "row": 13, "colSpan": 2, "rowSpan": 3 }`, titled "Closed cases",
  "without-fill", `checkmark-filled-icon`, a color by meaning (e.g. `forest-green` for a good result),
  `text.fontSizeMode` "medium" like its siblings and `text.template` `{0}`;
- the doughnut matched rows 1-12, so it becomes `{ "column": 5, "row": 1, "colSpan": 8, "rowSpan": 15 }`;
- the widgets on row 13 move to row 16 and those on row 23 to row 26;
- a second new tile takes the free slot `{ "column": 3, "row": 13, "colSpan": 2, "rowSpan": 3 }`.

## Card theme

Every widget on a dashboard AND on a home page uses the plain-white card, `theme` "without-fill". On a
home page this differs from the stock home pages on purpose: they use filled cards, and new widgets do
not copy them. It OVERRIDES the `crt.IndicatorWidget` component documentation, which says `theme`
"full-fill" for home pages: follow this guide. Use a colored card only when the user explicitly asks
for one, and never in a banned color.

## Concept -> widget map

| The user wants to show... | Widget type |
|---|---|
| A single number / KPI (count, sum, average, min/max) | Metric (indicator) |
| How a total splits into parts / shares of 100% | Doughnut / Pie |
| A value compared across categories (few categories, or ranking) | Bar / Column chart |
| How a value changes over time (trend, dynamics) | Line / Spline chart |
| A "X vs Y" comparison (e.g. Accepted vs Missed) | Bar/Column (grouped) or Line if over time |
| A short live list of records (top N, my open items) | List widget |
| A multi-dimension table of aggregates | Pivot table |
| External content (report, page, embed) | Web page widget |

## Widget catalog: type, when to use, default size

Height is `layoutConfig.rowSpan`; the widths below are for dashboards. SIZE FROM THE GRID (product decision of
2026-12-28): a chart, list or pivot takes the fewest rows of its own grid in which it shows whole (READ THE GRID in
"Metric tile size"); never a fixed `rowSpan` or pixel height, nor the platform default (chart 9, funnel 15, list/pivot
9). Whole: a bar or line shows every category label and its value axis, a doughnut its ring, a list the records it is
for, a pivot every group and its totals row; heights under *Evidence*. A METRIC TILE takes its surface size. A GAUGE
ships 3 rows, too small for its arc: give it `rowSpan` 6, floor 5.

- Metric (indicator): a headline number (count, sum, average, min/max, a "without X" gap count). Size per
  this guide, color and icon per `widget-color-and-icon`, payload per `indicator-widget`.
- Bar / Column: compares a measure across categories, or a grouped "X vs Y". Vertical for few short
  labels, horizontal for many or long labels (people, accounts, services). 4 columns when 3 per row,
  6 when labels are long or it is primary.
- Doughnut / Pie: shares of a whole with <= ~6 slices; more categories -> bar chart. 4 columns, 3 per
  row; a single focal doughnut may take 8 columns beside a metric column (6 beside the reference's
  6-column block). Never for time series.
- Line / Spline: a measure over time (trend, dynamics). 4 columns beside sibling charts; 6-12 for a
  primary timeline with many points.
- List widget: individual records the user acts on (e.g. "My overdue cases"). 6-12 columns, ~5-10
  visible rows, minimal columns.
- Pivot table: a two-dimension aggregate a chart cannot convey. 6-12 columns, height by row count.
- Web page widget: external content; avoid when a native widget shows the same data. 6-12 columns.

## Tabbed list

Lists the user switches between (queues of one object) on a home page or dashboard are ONE island: tabs over their
list, across the full row.
```
ListTabs    crt.TabPanel      mode "tab", in `Main`: `colSpan` 12, `rowSpan` by content ("Widget catalog")
  Tab<N>    crt.TabContainer  caption the queue's name
    List<N> crt.DataGrid      the queue's records
```
- **Leave `bodyBackgroundColor` unset (pass/fail).** The default, `primary-contrast-500`, paints the body white. A
  value the catalog does not list (`"primary"`) paints nothing: the list stands as a separate card on grey
  (*Evidence*). `fullHeight` and `borderRadius` are not inputs.
- **A tab holds a `crt.DataGrid`, not a `crt.ListWidget`:** the panel is already the card.

## Finish checklist

- `Main` rows read; every metric tile has its surface size, and every new metric row and chart row
  follows its surface's "Row widths".
- Metric tiles form one block at the top, never among the charts or appended at the bottom; on an
  existing page the tile was placed per "Adding to an existing page".
- A widget beside a stack ends on the same row as the stack; every chart row sums to 12 columns.
- Every widget is "without-fill" (home pages too); its color and every metric icon pass the checklist
  of `widget-color-and-icon`.
- Every metric tile shows whole in its grid and has a text size by role (on an existing page its siblings'); its
  title and `text.template` pass "Metric title and text" of `indicator-widget`.
- Each chart, list and pivot takes the fewest rows of its grid in which it shows whole ("Widget catalog"); each
  gauge is 6 (floor 5).
- Multi-topic surfaces are split into labeled sections; lists the user switches between are one tabbed island
  ("Tabbed list").

For a List widget's binding and clone/repair contract, MUST read `list-widget` and fetch
`get-component-info` for its runtime assembly documentation.
