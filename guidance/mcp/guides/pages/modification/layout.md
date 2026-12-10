clio MCP page modification layout guide

This is a design sub-guide of `page-modification`. Read `page-modification` FIRST and follow its pre-edit GATE
checklist. Read this guide before you add or move an island, a field group, an expansion panel or a spacing on a
Freedom UI record page, and before you review how a finished page looks. It does not own component contracts:
resolve every component, its properties and enums with `get-component-info` on the target environment. Where a
component is inserted is `page-modification-containers`; the page template is chosen in `page-creation`.

Rule strength. Where it is not obvious, a rule's lead sentence names it: pass/fail (checkable by a measurement or a
tool; a miss is a defect), default (do it unless the plan names the reason not to) or heuristic (a signal for
judgement; name the reasoning in the plan). Every default and heuristic rule, and every pass/fail rule without a
measurement, is a product decision of 2026-12-07, not observed platform behaviour. A measured value names its
Creatio version (Evidence).

Precedence. Before the first write, read the stand's conventions and stop at the first source that shows one: this
page (`get-page`), then the other pages of the same app or package, then a shipped page on the same template. The
stand owns styles: the panel chevron, the panel header width, the colour, radius and padding of an island, the gaps
between template islands, the label position, the column count and the tab style. This guide owns sizes and limits:
the spacing scale, the field grid, balance and alignment. A stand value off the scale is not copied: take the nearest
step and name it in the plan. With no stand convention, the values below apply.

What the page must do
- **The template fits the composition (default)**: side profile column, header above tabs, or the progress-bar
  template for a staged record. The template is chosen before the page is created (`page-creation`). Native shapes
  and the island look: *Native appearance* and *Islands*.
- **The header carries the decision (default).** If the page exists to make a decision (Approve, Escalate), that
  decision is in its header buttons for the record's current state, both outcomes of a two-outcome decision
  included. An action on the record may instead sit in the profile island that shows it.
- **State is in the first screenful (default)**: stage, overdue, at risk, approved, via the stage progress bar or a
  status in the profile island, never in a later tab.
- **Each tab answers its own question (heuristic)**, so two tabs never show the same fields; a tab strip
  needs two or more meaningful tabs.
- **Avoid long, unstructured record pages (default).** When reaching an area takes more than about two screens of
  scrolling, split the information into tabs and groups so the user reaches it in one click.

Page composition
- Use ready page templates; they carry standard spacing and alignment. Spacing: *Spacing grid*.
- Put controls in proper containers, not loose on a grid where alignment breaks.
- **A dense or overloaded layout is a fix or a question for the user, never an optional refinement (default).**
  Before calling a page done, reread the rendered page against *Balance the page*, the spacing of the island recipe
  (*Islands*) and its field groups.

Islands
- On a complex record page, prefer islands: record header; profile island for key stable data; metrics, widgets and
  charts; related record profiles; progress bar; tabs and collapsible expansion panels for secondary information.
- Avoid mixing one-column and two-column fields in one group unless it improves reading flow.
- **A new island takes the island recipe, not the Designer defaults.** A new island (a `crt.GridContainer` or a
  card-style group):
  - Column spacing: Large
  - Row spacing: None
  - Border radius: Medium
  - Spacing (padding): Top = Medium, Bottom = Medium, Left = Large, Right = Large
  - Color: White (the card background)

  These are the expected native values; a stand convention wins over them (*Precedence*). The list names each
  setting as the Designer shows it: take every property name and value to write from
  `get-component-info crt.GridContainer`.
- **A collapsible island takes the same recipe on the panel itself (pass/fail).** When an island collapses
  (*Balance the page*), the `crt.ExpansionPanel` is the island, with no container around it, so the card look goes
  on the panel. Only keywords apply on a panel (Creatio 10.3.1404): a pixel `padding` in the page code (`12` or
  `"12px"`) renders no padding at all though the Designer shows it, and a hex colour is ignored (the Designer offers
  no panel colour). Without the recipe a panel still renders white with an 8 px radius, 8 px padding at the top and
  bottom and 16 px at the sides. Property names and values: `get-component-info crt.ExpansionPanel`.
- **Plain grid for inputs (not an island) (default).** A bare `crt.GridContainer` that only lays out inputs inside
  an island, panel or tab has no card chrome (property names and values: `get-component-info crt.GridContainer`):
  - Column spacing: Large
  - Row spacing: None
  - Border radius: None
  - Spacing (padding): None on all sides
  - Color: Transparent (the parent shows through)
- **Spacing fits the content (default).** Inputs: no row spacing, column spacing kept so the columns do not touch.
  Widgets, charts and metrics: proportional row and column spacing, consistent with each other and with the
  widgets' size, never zero (*Spacing grid*).

Balance the page
This section applies to a template with a side column, on the left or on the right. A page whose area sits on top
has no side column to balance and skips it.

**The side column and the main area are proportional in length (default, checked on the rendered page).** Test with
the first tab open: the side column ends roughly level with the bottom of the main area's content; it fails when it
ends above the main area's middle. Judge the rendered height, not the schema.
- **Fill the side column with more islands, not one or two extra fields (default).** A template with a side column
  ships one profile island in it. When the main area is long, add a second (and if needed a third) side island below
  it with the island recipe (*Islands*) and distribute key stable fields into them until the test passes.
- **Fill it only with what the user needs on this page (heuristic):** key stable fields, a related-record profile, a
  metric that answers the page's question. Every block passes the subtract check: remove it; is anything lost?
  Decorative widgets, a metric that repeats a field and placeholder groups fail it.
- **With more than two islands in the side column, collapse the longer ones under the profile until every island's
  title is on the first screen (default).** The first screen is what the browser window shows before any scroll;
  the user folds away what is not needed now and reaches the next island without scrolling. The profile island
  never collapses, and an island of a few lines stays open as a plain titled island: a metrics island of a few
  tiles, or an island of a few key fields.
  - The order is the profile island first, the metrics island directly under it (or above it when its figures are
    the page's answer), then the other islands.
  - The island itself is the collapsible block: one island, one `crt.ExpansionPanel` with the island recipe set on
    the panel (*Islands*), its title and chevron the same as every other panel on the page (one chevron style per
    page, *Expansion panels on a page*).
  - Its header takes icon buttons only, and only while the title and the icons fit one line.
  - Stack the islands in a flex column with the template's own gap between them: the side container's default
    `small`, 8 px, measured between the three side islands of the shipped `Tasks_FormPage` on
    `PageWithTabsFreedomTemplate` (Creatio 10.3.1281); a stand convention wins (*Precedence*). The flex
    column lets a collapsed island give its space back; a grid keeps the collapsed island's slot empty.
- **Small single-value status islands may stack in the side column**: one metric or status per island, with an icon
  and, where relevant, a state badge, rather than one island of unlabeled numbers.
- **An empty side column is filled first, then dropped (default).** When the side column holds one or two fields (a
  lone `Name`), move the record's key stable fields into it from the content area (status, owner, key dates, the
  amount the page is about) until it passes the test above. Only when the object has nothing worth moving does the
  side column go, one of two ways; ask the user, naming the cost of each:
  - redesign this page: the key fields move into one island above the tab panel, in the main-area container that
    `bundle.json` shows (`page-modification-containers`), and the side column is emptied. Check the rendered page:
    the island spans the main area above the tabs and no empty side strip is left; otherwise try another container;
  - a new page on the template with the area on top (`PageWithTopAreaAndTabsFreedomTemplate` where
    `list-page-templates` lists it, `page-creation`), its body written again and the record pages bound to it
    (`related-page-binding`).

Spacing grid
**In the containers you add, every spacing is a step of one scale: 8, 12, 16, 24 or 32 px, on a base of 8
(pass/fail, measured on the rendered page).** The gaps between groups, fields and buttons and the padding of a plain
container take one of these values, or none; no other value appears.
- **Islands, tabs and template containers take their native recipe (pass/fail).** A new island takes the island
  recipe (*Islands*); tab and template containers stay as the template ships them. The grid does not replace a
  recipe, and a padding is never invented: an island whose padding differs from its recipe is the defect.
- **The deeper inside a card, the smaller the step (default).** The largest steps (24-32) separate the cards and
  outer blocks you add (the template's own gaps stay as shipped: its side islands stand 8 px apart, *Balance the
  page*), the middle ones (16-24) the groups inside a card.
- **A grid of fields takes Row spacing None and Column spacing Large (pass/fail).** Nothing else spaces fields.
- **One rule for all spacing: objects on one level of nesting have the same space around them (pass/fail on the
  rendered page).** Siblings in one container are spaced evenly, and two cards side by side or one under another get
  the same gap.
- **Write the `gap` and `padding` keywords (default); never a value off the scale, and never a spacing in `styles`
  (pass/fail).** A spacing in `styles` is custom CSS, which the custom CSS policy of the `update-page` and
  `sync-pages` tool descriptions governs. Each keyword renders a fixed step, the platform's container classes,
  measured on Creatio 10.3.1281; on another version confirm a step by measuring the rendered gap or padding before
  relying on it:

  | Keyword | Renders | On the scale |
  |---|---|---|
  | `none` | 0 | no space |
  | `extra-small` | 4 px | no: not used for spacing between blocks |
  | `small` | 8 px | yes |
  | `medium` | 16 px | yes |
  | `large` | 24 px | yes |

  The steps of 12 and 32 px have no keyword. When a case needs one of them, write the pixel value directly in `gap`
  or `padding` (a number applies as pixels on `crt.GridContainer` and `crt.FlexContainer`, not on
  `crt.ExpansionPanel`, *Islands*) and name it with its reason in the plan; any other pixel value is off the scale.

The grid is a product decision, like the layout sizes: a stand whose pages space otherwise does not override it
(*Precedence*).
Measure on the rendered page: the computed gap and padding of every container you added.

Expansion panels on a page
- **Expansion panels stack vertically at full width (pass/fail).** A panel spans the full width of its tab or
  container, one under another with a gap; never two in one row or in a two-column grid. Two columns apply to the
  fields inside a panel.
- **Every `crt.ExpansionPanel` sets `toggleType` explicitly, and all panels on a page share one chevron
  (pass/fail).** Field groups, lists and collapsible side islands alike take the same `toggleType` and
  `togglePosition`: the stand's chevron (*Precedence*), otherwise `"default"`. Two chevron styles on one
  page (an accent square in the content area, a plain arrow on the side islands) read as two different controls.

Native appearance
- **Custom additions do not stand out from the base product (default).** Keep the default component appearance,
  typography, colors, spacing and borders. A customization that makes the page look different from base Creatio,
  even "nicer", is a defect. Deviate only for a business priority, as a deliberate, scoped and confirmed decision.
- **Do not restyle components to fix a small nuance or satisfy another rule (default).** Switching every `crt.Input`
  to `appearance: "outline"`, or changing fonts, borders or colors across a form to work around one issue, makes the
  whole form deviate. Fix only the specific field when truly needed.

Component alignment
**A component among fields aligns with them on both axes (pass/fail, measured).** A timer, badge, button or
read-only value in a field group takes a field's anatomy: caption in the label column, value in the value column.
Its left edge lines up with the field values (or with the labels, when its caption sits in the label column), never
starting under a label. It takes a whole grid row, its text on the same line as the fields' text in that row; a
component shorter than a field row does not ride up against the field above or leave a gap below. Measure on the
rendered page: text top and left edge within 2px of the neighbouring fields.

Contextual side panel
**Reference information or tools that accompany a record go in a contextual side panel, not in the page body or a
modal (default).** Use a right-docked panel the user opens from the header and can close (a customer summary while
handling a case). Reuse the platform's ready panels (attachments, communication) instead of rebuilding them.

Article page
**A content page uses a full-width reading column, not the record field grid (default).** Long-form text
(knowledge-base article, note, digest) is one full-width rich-text column with a short meta row above it (type, last
updated, author), in the predefined typography presets; no side profile islands.

Creatio colours
**Every colour behind text or a data mark is checked as a pair on the rendered component (pass/fail):** text 4.5:1,
large text 3:1, a non-text mark (a stage, a chart segment, a chevron) 3:1 against what is next to it, on tab headers,
area backgrounds and stage bars alike. Light and bright backgrounds fail most often; no colour, black, gray or white
included, passes in every component until its pair is measured. This guide owns only that check. Where each colour
is set, and its allowed values:
- tabs: the `styleType` (`default`, `partiallyColored`, `fullyColored`), `headerBackgroundColor`,
  `underlineSelectedTabColor`, `tabTitleColor`, `selectedTabTitleColor` and `bodyBackgroundColor` of `crt.TabPanel`,
  each with its own token list: `get-component-info crt.TabPanel`. The title colours take theme tokens only;
- metric and chart colours, and the palette to pick them from: `widget-color-and-icon`; which chart types colour
  their segments themselves: `chart-widget`;
- lookup value chips: `lookup-colors`;
- the stage bar (`crt.EntityStageProgressBar`) has no colour input on the page: each stage arrives with its own colour
  (`get-component-info crt.EntityStageProgressBar`); the stages themselves: `process-dynamic-case`.

Typical mistakes
- A new side island holds only `Name` -> *An empty side column is filled first* in *Balance the page*.
- Fields in schema order instead of the order the user fills them in.
- A tab strip with one meaningful tab, or two tabs showing the same grid of fields -> *What the page must do*.
- Borders, shadows or backgrounds drawn on islands to separate them -> *Native appearance*.

Evidence
- Template gap between side islands, 8 px (`small`): measured between the three side islands of the shipped
  `Tasks_FormPage` on `PageWithTabsFreedomTemplate`, Creatio 10.3.1281, and again on 10.3.1404 (2026-12-10).
- Spacing keywords (`none` 0, `extra-small` 4 px, `small` 8 px, `medium` 16 px, `large` 24 px): the platform's
  container classes, measured on the rendered page, Creatio 10.3.1281, and again on 10.3.1404 (2026-12-10).
- Panel, grid and flex `padding`, `gap` and colour (*Islands*, *Spacing grid*): measured in the side column of
  `Tasks_FormPage`, Creatio 10.3.1404 (Studio, 2026-12-10).
- Contrast thresholds: WCAG 2.2, success criteria 1.4.3 (text) and 1.4.11 (non-text marks).
- Tab colour inputs and their tokens, and the stage colour carried by each stage: the component registry
  (`get-component-info crt.TabPanel`, `crt.EntityStageProgressBar`), read on 2026-12-10 from the catalog that is not
  tied to a version; confirm on the target with `environment-name`.
- Product decisions of 2026-12-07: every default and heuristic rule above, the spacing scale, the field grid
  (Row spacing None, Column spacing Large), panels at full width, one chevron per page, the collapsible island recipe
  and the 2px alignment tolerance.
