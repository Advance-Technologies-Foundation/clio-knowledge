clio MCP page modification fields and lists details guide

This guide continues `page-modification-fields-and-lists`; read that guide first. It holds the rules of a section list
page, the column default widths, the evidence for the deadline timer and the evidence of that guide. Rule strengths and the principles:
`page-modification-design`. A check "on the rendered page" runs as *How a check runs* in `page-modification-design`
says.

Section list page
List columns: `page-modification-fields-and-lists` (*List columns*).
- **One list fills the work area (default)** under the title with the New action and a toolbar: folders, filters and
  search on the left; summaries, view switch and list actions on the right. A section page is a plain list or a
  section home of titled groups, never content tabs; the view switch moves between the list and its dashboards
  (`dashboards`).
- **It opens on a useful starting view (default).** A list of 200 records or more gets a default folder, a quick
  filter or "Show closed" off.
- **It is sorted by what users scan for (default)**, not by creation date or code.
- **A counter above the list is a subset the user opens (heuristic);** a KPI nobody acts on here belongs on the
  dashboard.
- **Each quick filter has its own icon (pass/fail)**, distinct and fitting its meaning; filters sharing an icon
  cannot be told apart.
- **Dropdown filters before checkbox filters (default):** the dropdowns narrow the list by its main attributes, so
  they stand where the eye starts reading the row; the search stays last (`page-modification-containers`, *List page
  slots*). A checkbox filter's caption is one to three words (*Paid, written off*, not *Show paid and written off*).
- Where the filters, list actions and dashboards go: `page-modification-containers` (*List page slots*).

Column default widths
A column without `width` takes its type's default (unverified: platform UI source, not measured; *Evidence*): text
250 px, lookup and date-time 200, number and time 120, date 100, boolean 76, so six text or lookup columns need
1,200 px or more. Set a width on every column: `page-modification-fields-and-lists` (*List columns*).

Typical mistakes
- Every column the object has -> `page-modification-fields-and-lists` (*List columns*).
- A large list with no starting view, a sort by creation date, or metrics above the list that nobody acts on ->
  *Section list page*.

Evidence
- Column default widths: the data table's width constants in the platform UI source, read on 2026-12-10; not measured
  on a stand.
- For `page-modification-fields-and-lists`: product decisions of 2026-11-28, except those of 2026-12-01 (a related
  list per 1:M child), 2026-12-02 (field width, group size and caption, the placeholder sample), 2026-12-03 (metrics
  instead of fields), 2026-12-04 (a page per related list, the small-list exception, the summary), 2026-12-06 (list
  columns, inline editing always on, the Designer panel, the `+`), 2026-12-07 (lookups), 2026-12-10 (the thresholds of
  more than ten fields and three columns), 2026-12-11 (no exception for a profile island; no call-to-action
  placeholder; the composed display name is not a page rule; with inline editing off, the page adds and edits; a
  read-only detail changes no record from any control) and 2026-12-21 (widths set once, six to eight columns in a
  list as amended on 2026-12-22, a scrolling list with the name and status in view, the list checked with the panels
  closed).
- For `page-modification-fields-and-lists`: `fitContent` and the default bulk actions on `crt.DataGrid`, the
  `crt.Summaries` binding, `crt.Switch`, `crt.RadioGroup` and `crt.AdvancedRadioGroup`: the component registry, read
  on 2026-12-10 from the catalog not tied to a version.
- Product decisions of 2026-11-28, except those of 2026-12-02 (the filter order and the checkbox-filter caption) and
  2026-12-10 (the threshold of 200 records).
- The deadline timer of `page-modification-fields-and-lists` (*Special and choice controls*): `crt.Timer` (`control`,
  caption, state colours, `negativeTextValue`, the `Cases_FormPage` example) from the component registry, read on
  2026-12-10 from the catalog not tied to a version; confirm it on the target environment. Product decisions of
  2026-12-07 (the timer rule) and 2026-12-10 (the working horizon).
- For `page-modification-fields-and-lists`: product decisions of 2026-11-28, except those of 2026-12-01 (a related
  list per 1:M child), 2026-12-02 (field width, group size and caption, the placeholder sample), 2026-12-03 (metrics
  instead of fields), 2026-12-04 (a page per related list, the small-list exception, the summary), 2026-12-06 (list
  columns, inline editing always on, the Designer panel, the `+`), 2026-12-07 (lookups), 2026-12-10 (the thresholds of
  more than ten fields and three columns), 2026-12-11 (no exception for a profile island; no call-to-action
  placeholder; the composed display name is not a page rule; with inline editing off, the page adds and edits; a
  read-only detail changes no record from any control) and 2026-12-22 (every related list keeps the `+` in its panel
  header, inline adding on or off; the inline row alone only on a small list).
