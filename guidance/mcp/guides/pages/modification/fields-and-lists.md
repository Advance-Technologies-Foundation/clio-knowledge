clio MCP page modification fields and lists guide

This is a design sub-guide of `page-modification`, reached from the table of `page-modification-design`. Read
`page-modification` FIRST and follow its pre-edit GATE checklist. Read this guide before you add or change a field, a
field group, a lookup, a field's hint, list columns, a related list (detail) or a section list page, and before you
review them. Rule strengths, the first screen and principles 1-8: `page-modification-design`. How a field binds:
`page-modification-field-contract`; its container and grid position: `page-modification-containers`; how a related
list is wired: `related-list`. Every component, its inputs and values: `get-component-info` on the target environment.

A check "on the rendered page" runs as *How a check runs* in `page-modification-design` says. Dates of the product
decisions and the evidence for platform facts: *Evidence*.

Field layout and order
These two rules are for a record page; a mini page or a modal is out of their scope.
- **Standard record fields take two columns (default).** A long value takes a full-width row (below).
- **A field's width follows the length of its value (default).** Short values (email, phone, date, number, code,
  lookup) sit two to a row; a full-width row is for long text (notes, description), a long URL or a rich-text field.
  A group of short fields each on a full-width row, with the values using less than half of it, fails. A label that
  wraps onto two lines means its column is too narrow for it.
- **A label names the value (default);** an explanation goes in a placeholder or a tooltip (*Field guidance*).
- **Fields follow the fill order of `page-modification-design` principle 1; within it, a required field comes before
  the optional ones of its group, and fields edited on most visits come early (default).**
- **A checkbox comes after the inputs it relates to (default)**; one that relates to the whole group or island goes
  at its bottom.
- **Related fields sit next to each other (default):** same group, adjacent rows, so the two columns read as pairs.
- **A process with clear steps reveals its fields step by step (default):** a step-by-step page, or business rules
  that show later fields once earlier ones are filled (`business-rules`).
- **A value the user reads faster as a figure or a chart than as fields becomes a metric or a chart (heuristic)**
  when it answers the page's question; where it goes: `page-modification-layout` (*Islands*).

Field groups
Which island a group goes in: `page-modification-layout` (*Islands*); its container (panel or profile island) and its
grid: `page-modification-containers`.
- **Groups nest at most two levels deep (default).** Tabs for a long page: `page-modification-layout` (*What the page
  must do*).
- **A group is a meaningful block (heuristic, except the one-field case).** A group, tab or island holds a coherent
  block of related fields; three or four fields is a signal to check against the page's question, not a quota.
  - A group with one data-entry field fails (pass/fail); one with two is merged (default): merge it with a related
    group or pull in the rest of its block; two fields may stay if you tell the user why. One business block is never
    split into groups of one or two fields.
  - The same holds for a side island: one with one field fails (pass/fail). What a related-record profile island
    holds: `page-modification-layout` (*Balance the page*).
- **A long group is split by meaning (heuristic).** A group of more than ten fields, or one taller than the first
  screen, becomes several groups named by what they hold (*Term and renewal*, *Commercial terms*, *Signature*): a
  long group scrolls its own caption away while the user fills it, and a caption per block lets the user find a field
  without reading the whole list.
- **A group caption names its content and never repeats its tab's name (pass/fail):** a tab *General information*
  holding a panel *General information* says the same thing twice. A tab that holds one group drops the group caption.
- **The main information block is filled out (default).** The profile island plus the first tab carry the core
  attributes a user expects for the record type: owner, type or status, key dates, not `Name` alone.

Required fields
The rule and the first screen: `page-modification-design` principle 5. The detail beyond it:
- **A required field on a later tab needs a reason (default):** the user meets it only when saving fails, so tell
  the user why it cannot be on the first screen.
- **A field the business wants filled but the record can be saved without stays optional (default):** nudge the user
  with a default value, a placeholder or a business rule instead. Extra required fields block quick creation and
  invite junk values. A required field shows the platform's own required mark.

Lookups
- **A lookup to a small fixed catalogue opens as a dropdown; any other lookup opens the selection window
  (pass/fail).** A small fixed catalogue holds values that admins maintain and users only pick, 20 values or fewer:
  status, type, category, stage, priority. A lookup to records users create (Contact, Account, a parent record), or a
  catalogue that grows past 20 values, keeps the selection window. Which setting wins: `get-component-info` for
  `crt.ComboBox` (`mode`); the column flag through clio: `page-modification-field-contract` (*Lookup: dropdown or
  selection window*).
- **A lookup is filtered to the relevant values (default)**, such as only the colleagues responsible for this kind of
  record (`business-rules`), with a hint (*Field guidance*) when the label does not say the list is filtered.
- **A status-like lookup gets coloured chips (default).** Which lookups are status-like, their colours, how to write
  them and what to confirm with the user first: `lookup-colors`.

Field guidance
- **A field that is not self-explanatory gets guidance (default).** Test: a new user could not fill it in correctly
  from the label alone, because it has a format, a unit or scale, limited allowed values, or a source. A non-obvious
  input without guidance is a defect, and so is an empty, generic or "e.g."-prefixed hint.
- **Placeholders go on free-entry inputs whose format or sample helps (default)** (text, number, date, email, phone,
  web). Skip them on self-evident fields, lookups and checkboxes; an unneeded placeholder is as bad as a missing one.
  A date with a picker needs none; a date hint follows the user's culture. **A placeholder is a format or a sample
  value, never a sentence (pass/fail)** (for example *250 or -100*); guidance longer than that goes into the tooltip.
- **The channel follows when the user needs it (heuristic):** placeholder for a format or sample; tooltip (the `i`
  icon) for meaning a sample cannot carry (units, source, the rule behind a calculated value); a muted one-line
  description under the field only for guidance needed on every visit. Two channels only when format and meaning
  both need it, never three.
- **The text is specific and localizable (pass/fail).** "Enter value" or a repeat of the label helps nobody. Every
  placeholder, tooltip and description is a resource string (`page-schema-resources`).
- **A read-only or calculated field gets a tooltip (default)** saying why it is read-only and how and when it is
  filled.

Special and choice controls
- **An ordered process state is the stage progress bar (default)** (`crt.EntityStageProgressBar`), not a status
  combo box. Its template is chosen before the page is created (`page-creation`); the stages: `process-dynamic-case`.
- **A value with no time of day (a birthday, a due date, a contract start) gets a date-only picker (pass/fail):** a
  date column is stored as `DateTime`, so without it the field asks for and shows a time nobody needs. How:
  `app-modeling` (date-only field).
- **A deadline field gets a timer beside it (default):** without it the user does date math the page should do. A
  deadline is a point in time the user must act before within the page's working horizon, the span in which users act
  on a record from this page (tell the user what it is): a due date, expiry, valid-until, SLA response or solution
  time, next inspection, expected close date. A date beyond the horizon (a project's planned end months away) gets no
  timer. The timer sits in the date's island or group, on its own row under it, aligned with the fields
  (`page-modification-layout`, *Component alignment*), bound to the date column (`control`); the date stays visible.
  Caption, state colours, overdue text and the shipped `Cases_FormPage` example: `get-component-info crt.Timer`. No
  timer in the target catalog (`get-component-info search='timer'`): say so and offer the closest native alternative.
  Evidence: `page-modification-fields-and-lists-details`.
- **A bounded number the user sets by feel is a slider (heuristic)** (`crt.Slider`) showing the range endpoints (a
  confidence level 0-100); a value typed exactly keeps a number input.
- **A switch sets an on/off setting that takes effect as configuration (default)** (for example *Use contact's
  timezone*); a checkbox records a yes/no value with the record's data (`get-component-info crt.Switch`). Swapping
  one for the other to change the look is a restyle (`page-modification-design` principle 2).
- **A consequential choice of two or three options is a radio group, not a dropdown (heuristic):** when each option
  changes what happens next (send now, schedule, smart send), show every option at once, one selection. By the page's
  context: cards with an icon, a short title and a one-line consequence (`crt.AdvancedRadioGroup`), or plain radio
  buttons (`crt.RadioGroup`); tell the user which and why. An ordinary value pick stays a dropdown.

List columns
For the section list and every related list. Widths and cut values exist only on the rendered page, so these rules
are checked there only, with data, in the first-screen window (`page-modification-design`). An existing list changes
only as principle 2 allows.
- **Nothing is cut (pass/fail).** No value or header ends in an ellipsis; money shows the whole amount with its
  currency. The list's and its panel's titles are not cut either. When width
  does not help: `page-modification-fields-and-lists-details`, *Row height*.
- **Every column has a width (default):** `width` on each column definition. Without it a column takes its type's
  default (unverified: platform UI source, not measured; *Evidence*): text 250 px, lookup and date-time 200, number
  and time 120, date 100, boolean 76. A date, a code, a count or
  a checkbox is narrow; a name or a description is wide. Shorten a caption rather than cut it (*Overdue*, not *Is
  overdue*).
- **The columns fill the list's width (pass/fail):** measured, not judged by eye, the columns end at the list's right
  edge. Spare width goes to names, descriptions and accounts; a list missing a column its user needs gets it. The list spans its panel: `fitContent: false` on `crt.DataGrid` (`true` hugs the content).
- **A horizontal scroll is the last resort (default).** Before it, narrow the columns to their values and remove the
  least needed ones (they stay in the column settings); never cut a value to avoid it. If the needed columns still
  do not fit, the list scrolls: tell the user which columns are past its edge.
- **The record's name and its status come first, visible without scrolling (pass/fail)**, as does the column the user
  decides by.
- **Height follows the rows (pass/fail):** no inner scroll, and no fixed height leaving a blank band below a short
  list.

Related lists
**Every 1:M child object of this record gets a related list on the record page, with a working add flow (default).**
Do not omit a list because the app is simple. A list whose records cannot be created, or whose add opens a page not
registered for the object, is a defect (pass/fail), unless the user asked for a read-only list (*Read-only detail*).
The default is two layers together:
- **Inline adding and editing, always on (default).** The user adds and edits rows in place, with the master link
  pre-set (`related-list`, *Mechanism B*). Turn inline off only when the user names that restriction; the page then
  adds and edits. A list the user asks to be read-only follows *Read-only detail*.
  - A required column the inline row cannot fill leaves the record unsaved: set the list up so the user can fill
    every required column, or let the page add. Measured for the master link (`related-list`, *Mechanism B*); for
    another required column it is unverified: not measured.
- **Plus a page for adding and editing (default).** Any one of three is right: a mini page for both, a full page for
  both, or a mini page with the starter fields for adding and the full page for opening and editing. Register the
  pages for the child's object, the adding page as add page and the opening page as default and edit page, also when
  the child has no section of its own (`related-page-binding`; the add button: `related-list` (*Mechanism A*)).
- **Only a small list skips the pages (heuristic):** three columns or fewer, each a short value (a tag, a date, an
  amount), and no long text. A list with more columns gets a page as well as inline editing.

Tell the user the choice for each list. A lookup is not a related list. Build the list with `related-list` and
`get-component-info composite='Expanded list'`.
- **The list's panel looks like the one the Designer drops (pass/fail on the rendered page):** build it from the
  *Expanded list* composite as clio gives it, then check its header: the title whole, the page's one chevron style
  (`page-modification-layout`, *Expansion panels on a page*), the toolbar icons in one row, each with its own
  spacing. A stand convention wins (*Precedence* in `page-modification-layout`).
- The `+` at the right end of the list's column header adds columns to the list, not records: it is not a second add
  button. A list's own action beyond the standard icons (*Request quote* on a quotes list) goes in the panel header.
- **A summary only where the user on this page needs the count or the total (heuristic):** a record count, a sum or
  another aggregate at the right of the panel header (`crt.Summaries` with `crt.SummaryItem`, bound to the list's
  data source, never `PDS`: `get-component-info crt.Summaries`). Pick the aggregate by the user's question and tell
  the user the reason; a list whose size or total nobody asks about gets none.

Read-only detail
**A read-only detail changes no record from any of its controls (pass/fail on the rendered page).** Hiding the add
(`+`) button is not enough. A read-only detail has no add (`+`) button and no import, no inline adding or editing, and
no bulk action that changes records (the platform adds bulk Delete by default).
**Ask the user whether the records may be opened (default: ask).** Open in the row menu, a double click and the cell
links all open the record's editable page: close all of them (strict), or keep one Open item; an object without an
edit page gets the strict one.

How, both variants: *Read-only detail* in `get-component-info crt.DataGrid` (§ 5.3); the toolbar: `get-component-info
composite='Expanded list'`; the wiring: `related-list`. Check on the rendered page that one row, and a selection of
several rows, offer nothing that changes a record.

Section list page
The rules of a section list page (one list, starting view, sort, counters, quick filters) and where its filters,
actions and dashboards go: `page-modification-fields-and-lists-details`.

Typical mistakes
- A small-catalogue lookup opens a selection window -> *Lookups*.
- A date field shows a time, or an ordered status is a combo box -> *Special and choice controls*.
- A non-obvious or read-only field without a tooltip or placeholder -> *Field guidance*.
- A detail's add button is hidden but its rows still edit inline, or its rows are read-only because inline editing
  was never turned on -> *Read-only detail*, *Related lists*.
- Columns keep their default widths, cutting values while the right part stays empty, or every column of the object
  is shown -> *List columns*.
- A panel header unlike the Designer's: a stretched title, a bare chevron, glued toolbar icons -> *Related lists*.

Evidence
- Column default widths: the data table's width constants in the platform UI source, read on 2026-12-10; not measured
  on a stand.
- `fitContent` and the default bulk actions on `crt.DataGrid`, the `crt.Summaries` binding, `crt.Switch`,
  `crt.RadioGroup` and `crt.AdvancedRadioGroup`: the component registry, read on 2026-12-10 from the catalog not tied
  to a version.
- Product decisions of 2026-11-28, except those of 2026-12-01 (a related list per 1:M child), 2026-12-02 (field
  width, group size and caption, the placeholder sample), 2026-12-03 (metrics instead of fields), 2026-12-04 (a page
  per related list, the small-list exception, the summary), 2026-12-06 (list columns, inline editing always on, the
  Designer panel, the `+`), 2026-12-07 (lookups), 2026-12-10 (the thresholds of more than ten fields and three
  columns) and 2026-12-11 (no exception for a profile island; no call-to-action placeholder; the composed display
  name is not a page rule; with inline editing off, the page adds and edits; a read-only detail changes no record
  from any control).
