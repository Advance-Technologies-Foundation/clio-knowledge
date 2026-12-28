clio MCP page modification fields and lists details guide

This guide continues `page-modification-fields-and-lists`; read that guide first. It holds the rules of a section list
page and the evidence for the deadline timer. Rule strengths and the principles: `page-modification-design`. A check
"on the rendered page" runs as *How a check runs* in `page-modification-design` says.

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

Typical mistakes
- Every column the object has -> `page-modification-fields-and-lists` (*List columns*).
- A large list with no starting view, a sort by creation date, or metrics above the list that nobody acts on ->
  *Section list page*.

Evidence
- Product decisions of 2026-11-28, except those of 2026-12-02 (the filter order and the checkbox-filter caption) and
  2026-12-10 (the threshold of 200 records).
- The deadline timer of `page-modification-fields-and-lists` (*Special and choice controls*): `crt.Timer` (`control`,
  caption, state colours, `negativeTextValue`, the `Cases_FormPage` example) from the component registry, read on
  2026-12-10 from the catalog not tied to a version; confirm it on the target environment. Product decisions of
  2026-12-07 (the timer rule) and 2026-12-10 (the working horizon).
- Sources of `page-modification-fields-and-lists`. Column default widths: the data table's width constants in the
  platform UI source, read on 2026-12-10; not measured on a stand. `fitContent` and the default bulk actions on
  `crt.DataGrid`, the `crt.Summaries` binding, `crt.Switch`, `crt.RadioGroup` and `crt.AdvancedRadioGroup`: the
  component registry, read on 2026-12-10 from the catalog not tied to a version.
