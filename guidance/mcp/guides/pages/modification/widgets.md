clio MCP page modification widgets guide

This is a design sub-guide of `page-modification`, reached from the table of `page-modification-design`. Read
`page-modification` FIRST and follow its pre-edit GATE checklist. Read this guide before you put a metric, a gauge, a
chart or a list widget on a Freedom UI record page, and before you review one. Rule strengths, the first screen and
principles 1-8: `page-modification-design`. Islands, balance and spacing: `page-modification-layout`. A dashboard or a
home page: `dashboard-and-home-page-layout`; a desktop: `desktop-page`. A widget's colour and a metric's icon:
`widget-color-and-icon`. A widget's payload: `indicator-widget`, `chart-widget`, `list-widget` and
`get-component-info` on the target environment.

A check "on the rendered page" runs as *How a check runs* in `page-modification-design` says. What the page code shows
(`layoutConfig`, `text.fontSizeMode`, `text.template`, `legend.enabled`, `expanded`) is checked with `get-page` every
time. Dates of the product decisions and the evidence for platform facts: *Evidence*.

Widgets
The widgets a record page takes: a single metric or count (`crt.IndicatorWidget`), a value on a scale
(`crt.GaugeWidget`), a chart (`crt.ChartWidget`), an embedded list (`crt.ListWidget`). Confirm each with
`get-component-info` on the target environment: the catalog read without one is a superset of every version. Every number,
the record's own field included, is a `crt.IndicatorWidget`; the record's own number, a tile with a date, a timer, a
lookup value or an open button, and a comparison: `page-modification-metric-tiles`.

Amount fields
**An amount field gets analytics only when the page asks a question about it (heuristic).**
- Applies to any money or quantity field (total, amount, price, cost, budget, revenue, hours, quantity), entered or
  calculated.
- The question is the page's one question (`page-modification-design` principle 1) as it concerns the value: within
  the limit? how much is paid and how much remains? plan vs actual? Name it to the user before the write. With no such
  question (a line amount on an add mini page, a price the user only reads), the field stays alone. Which block
  passes: the subtract check in *Balance the page* of `page-modification-layout`.
- **A metric that answers it says something the field does not (heuristic):** a rollup across child records, paid vs
  remaining, plan vs actual, an average per unit or period, a share of a larger total, a count with its sum for a
  related list. It goes where *Placement* puts it.
- An amount that belongs to a set of records also gets its aggregate on the section page's dashboard (`dashboards`),
  where users compare records. A calculated amount also gets a tooltip saying how and when it is calculated.

Placement
- **Widgets go where they are seen first (default):** in their own island in the side column, in the place
  `page-modification-layout` (*Balance the page*) gives the metrics island (directly under the profile island, or
  above it when its figures are the page's answer), or first in the tab that holds their data. Which side islands
  collapse: *Balance the page* too.
- **On a template without a side column (`PageWithTopAreaAndTabsFreedomTemplate`), the metrics island goes in the area
  above the tabs (default):** directly after the island of key fields, or before it when its figures are the page's
  answer, the order *Balance the page* gives the side column. Charts stay on their data tabs on every template
  (*Charts on a data tab*).
- **The whole metrics block takes at most a third of the first screen's height (pass/fail on the rendered page)**, on
  every template, so the islands the user works with (a customer's or a manager's profile, the key fields) start on
  the first screen too.
- **A widget gets its own island (default).** A gauge or a block of tiles does not share an island with input fields;
  a field joins it only when it explains that metric. The island takes the island recipe of
  `page-modification-layout` (*Islands*), with the row and column spacing *Islands* gives widgets, never zero.
- **The one exception to *A widget gets its own island*: a small summary widget may be the first cell of a field grid
  in the main area (default)**: `layoutConfig` `column: 1` in the first row of that grid, value size XS or S
  (`text.fontSizeMode` `"extra-small"` or `"small"`), the fields in the remaining columns, and the `colSpan` values
  of that row adding up to the grid's column count (`page-modification-containers`).

Side column
This section applies to a template with a side column, on the left or on the right.
**The side column holds only small metrics, except for a gauge when its percentage is the page's answer (pass/fail).**
- Tiles go two per row, except three tiles, which stack one per row (a row of two and one leaves a row half full),
  value size S or XS (`text.fontSizeMode` `"small"` or `"extra-small"`), each with an icon
  (`widget-color-and-icon`), at the lowest `rowSpan` at which every tile's title and value show whole on the rendered
  page.
- **At most four tiles in the side column (pass/fail).** More metrics go to a metric row at the top of the main area
  or of the first tab (*Metric rows*), or to the tab that holds their data. A cut value is fixed by the steps of *A
  metric value is never cut* in *Metric rows*, with fewer tiles in place of its last step: never by giving every tile
  its own row, which doubles the column's height.
- A chart (`crt.ChartWidget`) goes in the main area (the wide part of the page beside the side column, where the
  tabs are), never in the side column.
- **A gauge belongs there only when its percentage is the page's answer**; otherwise the value is a tile. It takes the
  lowest height its component allows, never more: `get-component-info crt.GaugeWidget` (*Size*) found the dial clipped
  at 100 px and readable from 172 px, so give it the lowest `rowSpan` whose rendered height reaches 172 px in the
  island's grid: the default 32 px rows plus the row gaps between them, never zero in a widget island (*Islands*), so
  5 rows at `small` (192 px) and 4 rows at `medium` or `large` (176 or 200 px); these heights are computed, not
  measured on a stand. The larger gauge of
  `dashboard-and-home-page-layout` is for a full-width dashboard, not this narrow column. Unverified: the 172 px were
  measured on a dashboard grid, not in a side column.
- These sizes are limits this guide owns, so a stand whose side-column tiles are larger is not a convention to copy
  (`page-modification-layout`, *Precedence*); the tiles' colours and icons follow the stand, within
  `widget-color-and-icon`.

Charts on a data tab
- **Every chart answers a question you name to the user before the write, and shows all the data it compares
  (pass/fail on the rendered page).** A comparison chart (budget against actual) carries every measure it names, each
  with data. A chart that answers no question is removed. Which chart type answers which question:
  `dashboard-and-home-page-layout` (*Concept -> widget map*).
- **The chart tells its values apart on the stand's data (pass/fail on the rendered page).** When every bar or slice
  is the same (seven categories at 1 each), the chart says nothing: change the grouping (risks by probability ×
  impact instead of by category) or remove the chart. The records whose grouping column is empty (drawn as *Value is
  not defined*) are filtered out by an is-not-null condition on that column in each series' static filter
  (`chart-widget`, *Filters*; the condition's shape: `esq-filters-frontend`), unless "not set" is the answer.
- **Numbers on a chart read like the field they come from (default):** thousands separators and the currency's
  decimals, not raw values such as *12500000*. Set these in each series' `data.formatting` (`thousandSeparator`,
  `decimalPrecision`). For a chart with axes, also set the `formatting` of the axis that shows the values (`scales`).
  Both shapes are in the type definitions of `get-component-info crt.ChartWidget`.
- **A chart goes beside the data it sums up (default):** at the top of the tab that holds its records, or in its own
  expansion panel there when it needs its legend and more height (below).
- **Charts stay on their data tabs; an Analytics tab only for four or more (pass/fail).** A separate tab for one to
  three charts hides them from the data they sum up. With four or more, one Analytics tab may hold them all, with the
  sizes and arrangement of `dashboard-and-home-page-layout`, and the data tabs then hold none: panels on the data tabs
  or one Analytics tab, one choice per page.
- **Sizes and arrangement follow `dashboard-and-home-page-layout` (default):** use its guidance for chart and tile
  sizes, the number of widgets in a row, and the order of metrics and charts, adapting them to the current page's grid
  and the record-page limits in this guide.
- **On a data tab a chart is supporting information, so it is low (pass/fail on the rendered page).** A chart that
  sits openly above the records it sums up is at most 6 grid rows: `rowSpan` 6 in a `crt.GridContainer` with the
  default rows (`minmax(max-content, 32px)`, `get-component-info crt.GridContainer`): 192 px plus the 5 row gaps of
  that grid (232 px at `small`, 272 px at `medium`); in a grid with other rows, that rendered height. Within this cap
  the chart takes the fewest rows in which it shows whole (`dashboard-and-home-page-layout`, *Widget catalog: type,
  when to use, default size*); never its default 9, and never taller to make room for a legend. Such a chart sits in
  a `crt.GridContainer`, not a `crt.FlexContainer`, where `chart-widget` requires an explicit `height`. A row of charts takes at
  most a third of the first screen's height, and the list the charts sum up starts on the first screen of the tab.
- **Each chart series represents one measure from an object (default).** To compare separate fields of one project,
  such as budget, actual cost, invoiced and paid, use a separate series for each field. Configure each series with the
  appropriate object and numeric column, and use a legend to identify the measures. A chart with one numeric measure
  grouped by a category, such as payments by month, can use one series.
- **A chart that needs its legend and more than 6 rows goes into its own expansion panel on the data tab (default):**
  one `crt.ExpansionPanel` per chart or per row of charts, titled with the question the chart answers, with the page's
  one chevron style (`page-modification-layout`, *Expansion panels on a page*). Inside the panel the chart takes the
  sizes of `dashboard-and-home-page-layout`. The panel starts collapsed (`expanded: false`,
  `get-component-info crt.ExpansionPanel`) when, expanded, it would push the list it sums up off the first screen.

Metric rows
- **Tiles in one metric row are one size and read on one line (pass/fail on the rendered page).** On a record page
  tiles in a row have the same `rowSpan` and `colSpan`. When a value remains cut after the steps in *A metric value is
  never cut*, widen every tile in that row equally, with fewer tiles in the row if needed, or give the long value its
  own row across the island. Keep every row filled. The metric that answers the page's question is the first tile in its row. On a dashboard or a home page, tile widths follow
  `dashboard-and-home-page-layout` (*Row widths*). Each title fits on one line in the first-screen window, so every
  value sits at the same height across the row: shorten the title (*Overdue invoices*, not *Number of overdue
  invoices*; its length: `indicator-widget`, *Metric title and text*) or put fewer tiles in the row. A title cut by an
  ellipsis or wrapped to two lines while its neighbour has one fails. A long title wraps by default, and `wrapTitle:
  false` cuts it with an ellipsis (`get-component-info crt.IndicatorWidget`), so neither setting replaces a shorter
  title.
- **A metric row is full (pass/fail on the rendered page).** The tiles fill every row they start: as many tiles as the
  row has places, or tiles sized so they fill it (six tiles are one row of six or two rows of three, never four and
  two). A last row with an empty half fails: add a tile the page needs or resize the tiles.
- **A metric value is never cut (pass/fail on the rendered page).** *566,2…* or *10,23…* hides the answer; a value is
  cut when its rendered text ends in an ellipsis or is wider than its box. Take these steps in order: first fewer
  decimals (`decimalPrecision` in `data.formatting`, `get-component-info crt.IndicatorWidget`), with the unit in the
  title, not beside `{0}` (`indicator-widget`, *Metric title and text*); then a smaller value size
  (`text.fontSizeMode`: `"small"` is S, then `"extra-small"` is XS); only if the value is still cut, widen every tile in
  the row equally, with fewer tiles in the row if needed, or place the long value in its own row across the island.
  Check the rendered page after each step as `core-rules` sets ("Verification in browser
  preference"); on manual, take the first step and tell the user to check whether the value is still cut.

Typical mistakes
- A metric that repeats the amount field it sits beside -> *Amount fields*.
- A metric tile in an island of input fields -> *Placement*.
- A chart, or a gauge whose percentage is not the page's answer, in the side column -> *Side column*.
- A chart taller than 6 grid rows above the list it sums up, to fit its legend -> *Charts on a data tab*.
- Several fields of one record configured as one chart series -> *Charts on a data tab*.
- An Analytics tab for one to three charts -> *Charts on a data tab*.
- Six tiles in the side column, or every side tile on its own row to fit a cut value -> *Side column*.
- Tiles of different sizes in one row, or one title on two lines beside one-line titles -> *Metric rows*.
- Six tiles as a row of four and a row of two -> *Metric rows*.

Evidence
- The widget types, the `text.fontSizeMode` values, `wrapTitle`, `data.formatting`, `scales`, `legend.enabled`,
  `expanded` and the default rows of `crt.GridContainer`: the component registry,
  read on 2026-12-10 from the catalog not tied to a Creatio version (version: unknown); confirm on the target with
  `get-component-info` and its `environment-name`.
- The gauge heights (100 px clipped, 172 px readable): measured on a dashboard grid of 28 px rows and 8 px gaps, as
  `get-component-info crt.GaugeWidget` (*Size*) states, read on 2026-12-10, Creatio version unknown; not measured in a
  side column.
- The rendered heights of a 6-row chart and of a 4- or 5-row gauge: computed from the default 32 px rows and the gap
  keywords of `page-modification-layout` (*Spacing grid*), not measured on a stand.
- Product decisions of 2026-12-06, except those of 2026-11-28 (a widget gets its own island), 2026-11-29 (values told
  apart, numbers formatted like the field), 2026-12-01 (a chart answers a named question, a chart beside its data, a
  low chart on a data tab), 2026-12-02 (where widgets go, a full metric row),
  2026-12-07 (an amount field's analytics), 2026-12-10 (the gauge at the lowest height its component allows, a chart
  on a data tab in a `crt.GridContainer`), 2026-12-13 (the metrics island on a template without a side column, the
  metrics block on every template, the side-column tile height) and 2026-12-14 (a record page's chart sizes from
  `dashboard-and-home-page-layout`). The rules for chart series, equal-width metric rows and adapting chart sizes to
  the page grid were revised on 2026-12-15; the side-column tile limit was added on 2026-12-21.
