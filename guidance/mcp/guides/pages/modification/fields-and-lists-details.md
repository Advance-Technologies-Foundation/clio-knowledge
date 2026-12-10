clio MCP page modification fields and lists details guide

This guide continues `page-modification-fields-and-lists`; read that guide first. It holds the recipe of a read-only
detail and the rules of a section list page. Rule strengths and the principles: `page-modification-design`. A check
"on the rendered page" follows `core-rules` ("Verification in browser preference"): on automatic, run it in the
browser; on manual, tell the user what to check, and never report it as passed.

Read-only detail
**A read-only detail is read-only on its rows too, not only without its add button (pass/fail).** Hiding the add
(`+`) button leaves existing rows editable in place, and a row that still offers Copy or Delete still creates and
destroys records. Rows still open: a read-only list is for looking records up. On a `crt.DataGrid`:
1. Hide or remove the add (`+`) button.
2. Set `features.editable` to `{ enable: false, itemsCreation: false }`.
3. Set `rowToolbarItems` to exactly one `crt.MenuItem` that mirrors the platform's own Open item: a localized
   `caption` (a resource string such as `#ResourceString(<List>_OpenMenuItem_caption)#`, never a literal `"Open"`),
   `icon: "edit-row-action"`, and `clicked` set to `{ request: "crt.UpdateRecordRequest", params: {
   itemsAttributeName: "<Items>", recordId: "$<Items>.<DS>_Id" }, useRelativeContext: true }` (`<Items>` is the
   list's items attribute, `<DS>` its data source). Keep the platform item's two guards: leave the item out when the
   list's object has no edit page, and bind `disabled` to `"$<Items>.PrimaryModelMode | crt.IsEqual : 'create'"`.

The trap (unverified: read from out-of-the-box pages, not measured on a named version; the registry declares
`rowToolbarItems` with the default `[]`): the platform adds its row actions Open, Copy and Delete only while
`rowToolbarItems` is unset, and any value replaces all three, so `[]` or `features.rows.toolbar: false` leaves no
Open. Before building, confirm the shape with `get-component-info crt.DataGrid` and `get-request-info
crt.UpdateRecordRequest`, or copy it from an out-of-the-box page whose rows offer Open alone.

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
- **Dropdown filters first, then checkbox filters, then the search (default):** the dropdowns narrow the list by its
  main attributes, so they stand where the eye starts reading the row. A checkbox filter's caption is one to three
  words (*Paid and written off*, not *Show paid and written off*).
- Where the filters, list actions and dashboards go: `page-modification-containers` (*List page slots*).

Typical mistakes
- A detail's add button is hidden but its rows still edit inline -> *Read-only detail*.
- Every column the object has -> `page-modification-fields-and-lists` (*List columns*).
- A large list with no starting view, a sort by creation date, or metrics above the list that nobody acts on ->
  *Section list page*.

Evidence
- `features.editable` and `rowToolbarItems` on `crt.DataGrid`: the component registry, read on 2026-12-10 from the
  catalog not tied to a version.
- Product decisions of 2026-11-28, except those of 2026-12-02 (the filter order and the checkbox-filter caption) and
  2026-12-10 (the threshold of 200 records).
