clio MCP page modification actions guide

This is a design sub-guide of `page-modification`, reached from the table of `page-modification-design`. Read
`page-modification` FIRST and follow its pre-edit GATE checklist. Read this guide before you add a button, a menu item
or an action in a panel header on a Freedom UI page, and before you review where a page's actions are. Rule strengths,
the first screen and principles 1-8: `page-modification-design`. Where a component is inserted (`parentName`,
`index`): `page-modification-containers`. Every component, its inputs and values: `get-component-info` on the target
environment; a button's look and the `color` value of each look (blue Primary, green Focus, red Warning, Plain,
outline): `get-component-info crt.Button`.

What the page code shows is checked with `get-page`, the template's own buttons in its `bundle.json`: each button's
container and order, its `color`, the number of primaries, the *Actions* menu, `fullWidthHeader`. A title or an icon
row cut on screen needs the rendered page and follows *How a check runs* in `page-modification-design`. Dates of the
product decisions and the evidence for measured values: *Evidence*.

Button placement
- **Page-level actions go in the header's `ActionButtonsContainer` (pass/fail)** (save, refresh, run a process);
  which ones become buttons and which go into the menu: *Where an action goes*. A process button there:
  `run-process-button`.
- **A context-specific action goes next to the component that shows its result (default)** (fill a field, run a
  calculation), so cause and effect connect.
- **An action on the record a profile island shows may sit in that island instead of the header (heuristic)**, in
  the island's header or under its fields in a `crt.FlexContainer`, as the context decides (a side-column panel
  header takes icon buttons only: *Actions in a panel header*): *Escalate* in the island of the case it escalates.
  Either place, never both (*Where an action goes*). **The island holds one or two such buttons (default)**, the rest
  in its menu. When the island already has an action, communication actions (*Call*, *Send email*) are not more
  buttons: they come through the platform's communication options on the phone and email fields, or the island's
  menu.
- **An action that changes one field is that field (default)**, editable in the record states where the change is
  allowed: the *Approver* field, not a *Change approver* button beside it. A one-click shortcut that sets a value
  known in advance is a button: *Assign to me* beside *Owner* saves the user opening the lookup, and the field stays
  editable.
- **Buttons go in a `crt.FlexContainer`, never directly on a grid (pass/fail).** The flex container adapts to caption
  length and translation and keeps the buttons' heights aligned. A button beside an input (*Calculate* beside a
  value) shares one flex container with it.
- **A button is visible and active only when it can be used (default)**, by record state and user rights; an action
  that no longer applies in the current state is hidden (*Submit* once the record is under approval). How:
  `page-schema-converters`, `business-rules`.

Where an action goes
**Every action has one place, chosen by what it belongs to (default).** Tell the user the place and the reason for
each action before the write. An action never appears in two places, except on a list page, where *Lists* gives the
main row action and a daily action a second way to them.

**Trimming the header moves actions, it never removes them (pass/fail).** When the header holds more than its limits
allow (*The record page header*), every other working action goes to the *Actions* menu (2), beside its block (3) or
onto its list (4). Removing an action is a separate decision for the user to make, not a side effect of the layout;
tell the user where each moved action went, in the plan before the write and in the report after it.

1. **A header button**: a key action of the record that must stay reachable from any tab and scroll position, chosen
   by the record's state: *Submit* on a draft, *Update template* on a rejected one, none once there is nothing to do.
   A decision with two outcomes (Approve / Reject) takes both; the decision the page exists to make:
   *The header carries the decision* in `page-modification-layout`. Their group, number and look:
   *The record page header*.
2. **The header's *Actions* menu**: the record's other actions once there are more than three of them, and, as its
   items, actions on the whole record that are outside the main flow of its current state (*Pause*, *Copy*). One text
   button *Actions* whose menu lists the separate actions, last in the content group, right before Close; in that
   group it is preferred over an icon `⋯`.
3. **Next to the block it acts on**: an action performed in the context of one island or field group, in that block's
   header or under its fields, as the context decides (*Request inspection* by the inspection data, *Open case* in the
   island about that case); how a block's header takes it: *Actions in a panel header*. An action on the record a
   profile island shows may sit in that island instead of the header: *Button placement*.
4. **On the related list**: an action on a detail. Adding a record is the `+` of its list; an action on the list's
   rows lives in the list panel's header (*Actions in a panel header*) or in its row menu (`rowToolbarItems` of
   `crt.DataGrid`). It is not repeated in the page header.

**A yes/no fact about the record that runs no process is a checkbox field, not an action (default):** *Documents
received* is a checkbox saved with the record, not a *Mark as received* button or menu item. The checkbox shows the
current value and is undone with the same click; a button shows neither and takes a place in the header. A change that
runs a process (an approval mark that sends an email and moves the stage) is an action and follows the rest of this
section.

The record page header
**The header's first row holds two groups of buttons, left to right (default):** the actions on the record's content
(business actions such as *Approve*, *Submit*, *Renew*), then the actions on the record page itself (Close, Print, the
lock, and when needed others such as full screen), rightmost. Buttons that look alike stand together, and within a
group buttons go by priority, highest first.
- **The content group: text buttons, exactly one of them primary when the state has an action (pass/fail):** the
  page's main action in the record's current state, blue, first in the group. In edit mode Save is that primary, so
  the content group's primary waits until the record is saved. A header never has two primaries; a state with
  nothing to do has none.
- **At most one coloured second action, and only of the same decision (pass/fail)**, right after the primary: red for
  its negative outcome (*Reject* beside *Approve*), green for a positive alternative to it (*Escalate* beside
  *Approve*). The second action may also stay Plain.
- **The other content actions are Plain buttons, like Close, at most three (pass/fail).** When there are more than
  three, all of them go into the text button *Actions* (2), the last button of the group, so it stands right before
  Close.
- **The page group: Close (or Save · Cancel in edit mode), then its icon buttons (default)**, the platform's Print
  button left of the lock or another system icon button. When the first row cannot hold both groups on one line in the
  first-screen window, the page group's icon buttons may fold into one icon button `⋯` right of Close, Print excepted
  **(heuristic)**. The lock may fold in with them or stay visible right of Print; either is right.
- **At most one `⋯` in the header, and only in the page group (pass/fail);** a header with none is better: the
  content group's extra actions go into *Actions*, not `⋯`.
- **Reports print through the platform's Print button (pass/fail)**, whose dropdown the platform fills from the
  reports registered for the object; a hand-built report button or menu drifts out of date. It stands in the page
  group, after Close and left of its system icon buttons, counts toward none of the content group's limits and is
  never hidden in a menu. The registry has no document for it yet (unverified): copy it from a shipped record page
  that shows it (`get-page`), and tell the user when none does.

The rest of the header (default):
- On a read-only page the header is [content actions] · Close · [icon buttons] · the lock.
- Its second row holds the buttons that open panels (Feed, Attachments, Next steps, Playbook). They are not actions:
  they count toward no limit, and no action goes into that row.
- *Actions* is a plain button that opens its menu, not a split button: a `crt.Button` with its `caption`, its items
  in `menuItems` (`crt.MenuItem`) and `clickMode: "menu"`, so the whole button opens the menu; `clickMode: "default"`
  would split it into a click and a chevron (`get-component-info crt.Button`).
- The header limits are limits in the sense of *Precedence* in `page-modification-layout`: a stand whose pages carry
  more header buttons does not override them.
- They govern the page header only, not a stepper's footer with its own Next and Finish.

Actions in a panel header
A panel header is the title row of an island, a field group or a related list (`crt.ExpansionPanel`): its title, the
collapse chevron and, on the right, its `tools` area where buttons go. A button there acts on that panel's content,
such as a list's own action or an action on the group's fields; an action on the whole record goes to the page header
(*The record page header*).

**In the side column: icon buttons only, and only when they fit (default).** Each icon button
(`iconPosition: "only-icon"`) has a tooltip (*Icons*); a text button never goes there. The title and the icons stay
on one line with nothing cut, so a title that leaves no room for them takes no buttons. An action that does not fit as
an icon goes next to the field it concerns, or the panel moves to a tab where there is room. Which side islands
collapse: *Balance the page* in `page-modification-layout`.

**In the main area, a list's own action (one the platform does not supply: not `+`, refresh, search or `⋮`) takes one
of two places (heuristic):**
- a button at the right end of the panel header, set apart from the standard icons. It is the only way to put a button
  at the right end, and it has a cost: the title gets a fixed share of the header, so a long or translated title, or a
  zoom, can cut it. Take it only for a title that fits its share uncut in the first-screen window. The recipe, as the
  shipped `SysSettings_FormPage` writes it (*Evidence*):
  - on the panel: `fullWidthHeader: true` and a numeric `titleWidth`, the title's share of the header in percent;
  - in `tools`: one `crt.GridContainer` with two columns, `columns: ["minmax(32px, 1fr)", "max-content"]`;
  - in its first column: a `crt.FlexContainer` (`gap: "none"`) with the standard icons;
  - in its second column: a `crt.FlexContainer` (`justifyContent: "end"`, `gap: "small"`) with the button,
    `color: "outline"`.

  What `fullWidthHeader` and `titleWidth` do: `get-component-info crt.ExpansionPanel`. A summary is not part of this
  recipe: the panel shows one only where the page needs a count or a total, and then the button stands before it in
  the second column;
- a transparent button among the standard icons, before search, styled like them (`displayType: "text"`,
  `color: "default"`, as the `tools` example of `get-component-info crt.ExpansionPanel` writes its icon button).

Icon, text, or text with an icon (`iconPosition`), as the context needs. An action on the list that is outside the
main flow of the page may go into the panel's `⋮` instead.

**A group's action in the main area goes into its header tools, set apart from the title by a padding (default).** The
header keeps `fullWidthHeader: false`: the title takes the width of its own text in any language and at any zoom, and
the tools start right after it (*Evidence*), so a button placed there bare reads as part of the title. Put the button
in a `crt.FlexContainer` with a left padding from the spacing grid (`padding: { left: "medium" }`), inside the one
`crt.GridContainer` of `tools` (`get-component-info crt.ExpansionPanel`). Do not switch the header to
`fullWidthHeader: true` for this: the numeric `titleWidth` fixes the title's share, and a longer translation or a zoom
cuts the title.

Lists
On a list page:
- **The list's main per-record action is one selection away (default).** The action users take on most rows (*Log
  call* on a collector's worklist) stands first on the selection bar, the bar that opens when rows are selected: the
  first item of the grid's `bulkActions`. The row menu may offer it too, as a second way to the same action; only in
  the row menu, beside *Open*, it hides the page's main work. How to add a bulk action without losing the platform's
  own: `get-component-info crt.DataGrid` (`bulkActions`).
- **An action the user needs every day is visible without a selection (heuristic):** one users take on most visits to
  the page. Actions that live only on the selection bar are invisible until a row is checked: give the daily one a
  visible place as well (a button in the list page's `ActionButtonsContainer`, or the list's toolbar), and leave the
  others on the bar.

Primary and coloured buttons in any context
- **One primary button per context (pass/fail)**, for the main action or the active dialog's action: in a record page
  header, the content group's primary (*The record page header*). Save and Apply stay the default primary.
- **At most one green button per context, and a dialog's buttons follow the header's colour logic (pass/fail):** the
  green one is a positive action beside the primary, in the record page header only as the coloured second action; in
  a dialog the main action is the one blue primary (*Select*, *Save*), and when it needs one more positive action,
  that one may be green. Neutral actions, and a dialog's close and cancel, are Plain, within the header's limit.
- **A dialog uses the same action captions as the rest of the app (default):** *Save*, *Cancel*, or a verb naming the
  result.
- **A primary action with close variants is a split button (default)** (Save / Save and new / Save and close) in a
  dialog or a toolbar: one `crt.Button` with its variants in `menuItems` and `clickMode: "default"`. It counts as the
  single primary. The record page header has none (*The record page header*).

Icons
- **An icon matches its action unambiguously, and every icon button has a tooltip and an accessible name
  (pass/fail).** The accessible name: principle 7 of `page-modification-design`. An icon-only `crt.Button` shows its
  `title`, or else its `caption`, as the tooltip and uses it as the accessible name unless `ariaLabel` is set: read in
  the component's source, not yet in its registry document (unverified on a stand). The icon is a registered name from
  the `ButtonIcon` list of `get-component-info crt.Button`; an unregistered name renders nothing.
- **A set of related actions or menu items gets distinct, fitting icons (default)** from the Freedom UI library, in one
  style, so the items are told apart at a glance.

Typical mistakes
- Six actions in the header as six buttons -> *The record page header*: one primary, at most one coloured second
  action, at most three Plain, the rest in *Actions*.
- An action left out because the header was full -> *Trimming the header moves actions, it never removes them*.
- A *Change approver* button beside the *Approver* field -> *Button placement*.
- A text button, or a long title with icons, in a side-column panel header -> *Actions in a panel header*.
- A button glued to a group's title, or a group header switched to `fullWidthHeader: true` -> *Actions in a panel
  header*.
- `⋯` in the content group, or two of them -> *The record page header*.
- A hand-built report button -> the Print rule in *The record page header*.
- A list's main row action only in the row menu -> *Lists*.

Evidence
- Panel header with a list's own action at the right end: the `ValuesPanel` of the shipped `SysSettings_FormPage`
  (*Values for users and roles*), read with `get-page` and rendered on Creatio 10.3.1281 (2026-12-04):
  `fullWidthHeader: true`, `titleWidth: 18` (the title 277 px of a 1553 px header), the two `tools` columns and the
  flex containers as the recipe gives them, the button `color: "outline"`.
- With `fullWidthHeader: false` the platform ignores `titleWidth`: the title is as wide as its text and the tools
  start 5 px after it (the Participants panel of `Tasks_FormPage`, Creatio 10.3.1281, 2026-12-04).
- The page group the templates ship: Save, Cancel, Close and the lock (`SetRecordRightsButton`) in the headers of
  `BasePageFreedomTemplate`, `PageWithTabsFreedomTemplate`, `PageWithAreaFreedomTemplate`,
  `PageWithTopAreaAndTabsFreedomTemplate` and `PageWithRightAreaAndTabsFreedomTemplate` (Creatio 10.3.1281,
  2026-12-04).
- Product decisions of 2026-11-28: the *Button placement* rules not listed below (flex containers since 2026-06-25),
  the split button, Print, *Icons*. Of 2026-11-29: one place per action. Of 2026-12-02: trimming moves actions,
  *Lists*. Of 2026-12-03: *The record page header*, the action in a profile island, one green button per context and
  dialog colours. Of 2026-12-04: an action that changes one field is that field, *Actions in a panel header*. Of
  2026-12-06: a yes/no fact is a checkbox. Of 2026-12-11: the one-click shortcut.
