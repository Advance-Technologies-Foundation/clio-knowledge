clio MCP page modification fields and lists details guide

This guide continues `page-modification-fields-and-lists`; read that guide first. It holds the rules of a section list
page, the row height of a list and the evidence for the deadline timer. Rule strengths and the principles: `page-modification-design`. A check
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

Row height
For a `crt.DataGrid` or a `crt.ListWidget` whose values end in an ellipsis. Wider columns come first
(`page-modification-fields-and-lists`, *List columns*); when the text still does not fit, higher rows, never CSS. `small`
keeps a value on one line; `medium` wraps it onto up to 3 lines, `large` 7, `extraLarge` 11, and the rest is cut. On
10.0-10.2 only text and rich text columns wrap (other versions: unknown): for a lookup or a date, widen the column. On a list already on the page
either one needs a yes first, unless the user named it (`page-modification-design`, principle 2).
- **Without code, by the user on the running page:** the list's own menu (the three dots at the right end of the column
  headers) -> *Change row height* -> *Small*, *Medium*, *Large* or *Extra large*. It changes the list for that user only,
  and so does dragging a column's edge. In the same menu, *Save as new default settings* makes the user's columns,
  sorting and row height the default for everyone without their own list settings; *Overwrite current settings for all
  users* replaces those too. Both show only to a user with the `CanCreateDefaultGridSettings` operation. The menu is
  missing when the header is hidden or the page sets its own `headerToolbarItems`.
- **In the page's code:** `features.rows.multiline: { "enable": true, "height": "medium" }`. The list's panel in the
  Interface Designer has no such setting, so when the user asked for no code, offer the menu first and write this only
  after their yes (`page-modification-design`, principle 3). Saved list settings win over it, so the
  old height may stay. *Restore default settings* clears only the user's own settings; defaults saved for everyone stay
  until a user with that operation saves new ones.

Typical mistakes
- Styles or a custom component to show a list's cut text -> *Row height*.
- Every column the object has -> `page-modification-fields-and-lists` (*List columns*).
- A large list with no starting view, a sort by creation date, or metrics above the list that nobody acts on ->
  *Section list page*.

Evidence
- Product decisions of 2026-11-28, except those of 2026-12-02 (the filter order and the checkbox-filter caption) and
  2026-12-10 (the threshold of 200 records).
- Row height: run on Creatio 10.3 (2026-12-28) on two text columns of a `crt.ListWidget`: with no `features` the values
  were cut; *Medium* wrapped them and survived a reload; after *Save as new default settings* and a change to *Small*,
  *Restore default settings* brought *Medium* back; `height: "large"` in the page wrapped them too. Read in the platform
  UI source of 10.0 and 10.2, not run: the line limits, the column types that wrap, whose settings each menu item
  changes, the operation, the priority of saved settings and the Designer panel without the setting.
- The deadline timer of `page-modification-fields-and-lists` (*Special and choice controls*): `crt.Timer` (`control`,
  caption, state colours, `negativeTextValue`, the `Cases_FormPage` example) from the component registry, read on
  2026-12-10 from the catalog not tied to a version; confirm it on the target environment. Product decisions of
  2026-12-07 (the timer rule) and 2026-12-10 (the working horizon).
