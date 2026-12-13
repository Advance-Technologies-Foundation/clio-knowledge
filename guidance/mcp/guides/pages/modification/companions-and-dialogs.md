clio MCP page companions and dialogs guide

This is a design sub-guide of `page-modification`. Read `page-modification` FIRST and follow its pre-edit GATE
checklist. Read this guide before you add a deadline or amount field to a Freedom UI page, before you build a mini
page, a modal or a message dialog, before you build a step-by-step page, and before you review any of them. It does
not own component contracts: resolve every component, its properties and enums with `get-component-info` on the
target environment. Where a component is inserted is `page-modification-containers`; the
page template is chosen in `page-creation`.

Rule strengths, what a product decision means and how a check runs (a check "on the rendered page" follows the
`core-rules` browser verification preference): `page-modification-design`. The product decisions in this guide date
from 2026-12-07, except those of 2026-12-10 that *Evidence* lists. *Evidence* gives the source and version of every
registry or measured value here; a claim no source confirms is marked "not verified".

Field-driven companions
Some fields imply a component beside them. A deadline's timer is part of "the field is done" (default): without it
the user does date math the page should do. An amount's analytics depends on the page's question (heuristic). Find
each component with `get-component-info` (`search='indicator'`, `'gauge'`, `'chart'` or `'timer'`; `composite=` for
ready combinations). The profile island of a Contact or Account field: *Balance the page* in
`page-modification-layout`.

**A deadline field gets a timer beside it (default).**
- Applies to a point in time the user must act before within the page's working horizon, the span in which users
  act on a record from this page (name it in the plan): due date, expiry, valid-until, SLA response or solution time,
  next inspection, expected close date. A date beyond the horizon (a project's planned end months away) gets no timer.
- Add the timer in the same island or group as the date, on its own row under it, aligned with the fields
  (*Component alignment* in `page-modification-layout`), bound to the date column (`control`); keep the date visible:
  the timer complements it, never replaces it.
- Its caption, state colours, overdue text and the shipped `Cases_FormPage` example: `get-component-info crt.Timer`.
- If the target catalog has no timer (`get-component-info search='timer'`), say so and offer the closest native
  alternative.

**An amount field gets analytics only when the page asks a question about it (heuristic).**
- Applies to any money or quantity field (total, amount, price, cost, budget, revenue, hours, quantity), entered or
  calculated, on a record or section page.
- The question is the page's one question (`page-modification-design` principle 1) as it concerns the value: within
  the limit? how much is paid and how much remains? plan vs actual? Name it in the plan. With no such question (a line
  amount on an add mini page, a price the user only reads), the field stays alone. Which block passes: the subtract
  check in *Balance the page* of `page-modification-layout`.
- A metric that answers it says something the field does not (heuristic): a rollup across child records, paid vs
  remaining, plan vs actual, an average per unit or period, a share of a larger total, a count with its sum for a
  related list.
- Placement (default): the row of the `page-modification-design` table for a record page's metrics and charts. An
  amount that belongs to a set of records also gets its aggregate on the section page's dashboard (`dashboards`),
  where users compare records. A calculated amount also gets a tooltip saying how and when it is calculated.

Adding and editing data
- Prefer a mini page for creating or editing when the task fills the fields of one step: a quick add from a list, one
  change with its reason (default). A task that needs the record's tabs or related lists is the full page.
- Use validation, input and lookup filtering, defaults and auto-substitution (`business-rules`,
  `page-schema-validators`); configure the fields copied with a record.
- Do not overload create flows with information needed only later (default): a field the user fills only after the
  record exists (a resolution, a close reason) is not on the add page.

Mini pages
- **A mini page names what it creates and carries the fields that define the record (pass/fail).** The caption comes
  from the page template, which shows *New <object>* for a new record: leave the title element (`PageTitle` on
  shipped pages; read its name with `get-page`) as the template sets it and do not merge a `caption` into it, because
  a hand-set caption (*Service visit*) replaces the template's. Put on it the required fields and the fields that
  make the record meaningful at creation: each field beyond the required ones is one the user knows and needs when
  the record is created (its type, its contact, its date); name the reason for each in the plan.
- **Values filled in for the user are valid (pass/fail)**: a suggested number, code or date does not duplicate an
  existing record or contradict its state. Use the platform's sequence or leave the field to the user.
- **Columns follow the values (default).** One column by default; two when the fields of a row pair by meaning (a
  number beside its date) and none of them is long text; long text (a multiline input, a description) takes the full
  width. Labels: *Label position*. The window size: `page-modal-size`.

Label position
- **Inputs in one group share one label position, and no component is restyled to get it (default).** On a record
  page the stand's position wins (*Precedence* in `page-modification-layout`). Never change a component's
  `appearance` (`crt.Input` `legacy` to `outline`) to make a position render: keep the default appearance, although
  the `crt.Input` registry doc advises `outline` for `above` (*Evidence*).
- **Every field on a mini page or a modal sets `labelPosition` explicitly (pass/fail).** The default `auto` decides by
  the field's width (`labelPosition` in `get-component-info crt.ComboBox`), so a field without the property can render
  its label beside the input. One position across the dialog. Check with `get-page`: every field of the dialog has a
  `labelPosition`, none `auto`, all the same value.
- **On an S or M page the position is `above` (pass/fail).** The size is the page's modal size, a page with no size
  set included (`page-modal-size`). A `left` label column squeezes the input at that width; a stand whose M pages put
  labels on the left does not override this (an exception to *Precedence* in `page-modification-layout`).
- **On an L or XL page the position is your choice (heuristic):** `left`, `above` or another position that reads
  cleanly at that width, the stand's own included.

Dialogs and modals
- Dialogs follow the styling of Creatio mini pages: a predictable title, button placement and hierarchy (default).
- **Weigh the message before choosing its form: a snackbar or a modal (default).** A modal blocks the page and takes
  focus, so it is for what the user must read or decide before going on. Short information that need not block the
  screen is a snackbar, a background message: *Record saved*, *Process started*. A snackbar also carries an important
  message when the page's own content matters more than the message: when required fields are empty, the page
  highlights them, so the user needs to see the highlighted fields, not a modal listing their names over them. Use the
  platform's notifications: the save message of `crt.SaveRecordRequest` (`showSuccessMessage`) and a process button's
  `showNotification` (`run-process-button`). A message from a handler opens a dialog (`page-schema-handlers-dispatch`):
  never repeat in it what a platform notification already says.
- **A focused set of action parameters is collected in a modal, not a full page (default).** When an operation needs
  inputs of its own before it runs (closing an opportunity with a loss reason), ask for exactly those and no field the
  operation does not use: required ones marked, and a one-line instruction above the inputs only when the fields
  alone do not say what to do.
- Explanatory text comes before the fields and buttons that depend on it (default). Labels: *Label position*.
- Dialog errors say what the user can do next, without admin-only technical text (default).
- **A business rule is explained once, where it changes what the user does (default).** Not in the list's empty state,
  again on top of the add dialog and again in a tooltip. A dialog that adds a record does not open with a paragraph
  about the process behind it; the record's status after saving shows what happens next.
- **A side panel belongs to what it sits beside (heuristic)**, and nothing the user needs lives only in a panel. When
  reference information goes into a side panel: *Contextual side panel* in `page-modification-layout`.

Text-heavy modals
Lots of copy gets typography, spacing and hierarchy, not a wall of text.
- **Text longer than two lines has a visible structure (pass/fail, on the rendered page)**, in every dialog: a message
  dialog (`crt.ShowDialogRequest`) as much as a modal page. The user sees the point at once: the conclusion first,
  then labelled lines, bullets for a list of items, and the numbers that matter set apart. A run-on paragraph that
  buries the conclusion or strings figures into a sentence fails. How a message dialog takes its texts:
  `page-schema-handlers-dispatch`. When a message dialog shows the text as one paragraph whatever you pass it, show
  the result in a modal page with labelled fields instead.
- **The shell comes from the template (pass/fail)**: the title, close icon, actions row and outer padding are not
  restyled (`page-modification-design` principles 2 and 3). Configure only the content area.
- **Typography through the `labelType` preset (pass/fail)**, never `labelFontSize`, `labelLineHeight` or
  `labelStyle` (`get-component-info crt.Label`). A subheading you
  add: `labelType: "headline-3"` (about 18/24 px). Explanatory copy: `labelType: "body"` (about 13/20 px), muted through
  the theme token `labelColor: "var(--crt-color-text-muted)"`, never a hex value: `#757575` is the disabled text
  colour, not the muted one. Hints: `labelType: "caption"` (about 12/16 px), muted. Weight: `labelThickness`. The
  pixel sizes are a design reference, not verified on a stand.
- **Spacing (default)**: *Spacing grid* in `page-modification-layout`. In the content area a control and its
  description share a column flex with a `small` gap, blocks are separated by `medium` or `large`, and everything
  aligns to one left edge.
- **Long or conditional explanations go into a tooltip beside the control (default)**, with a link to the instruction
  when there is one; the visible copy stays one line.
- When the content still makes the dialog scroll after these steps, a full page fits better than a modal (heuristic).

Step-by-step page
- **Applies to** a page that leads the user through the ordered stages of one task (a configurator, an onboarding, a
  multi-stage request). A record's ordered process state is the DCM stage progress bar (`process-dynamic-case`; its
  template: `page-creation`), not a stepper; areas the user switches freely are tabs.
- The stepper's parts and navigation: `get-component-info crt.Stepper`.
- **The frame stays the same on every step (default).** Only the step content changes; a block several steps share
  (a running summary, a selected-items panel) keeps its position and width on each of them. The stepper island fills
  the page area's height, so a short step does not end halfway down an empty page (checked on the rendered page).
- **Each step is page content inside the ordinary shell (default)**, not a modal. A consequential either/or choice
  inside a step is card options (`crt.AdvancedRadioGroup`).
- **A wizard configures; pages maintain (default).** Every value the wizard sets stays changeable on the record or
  settings page without re-running the wizard.

Typical mistakes
- Three steps whose fields fit one form on the first screen, or a step with one field: merge them.
- No way back to an earlier step without losing input; validation only at the end.

Evidence
- `labelPosition` takes `left`, `right`, `above`, `hidden` and `auto` (default); `auto` puts the label on the left on
  a field wider than 320 px; the Designer omits `auto` on save. `appearance` takes `legacy` (default) and `outline`.
  Component registry (`crt.Input`, `crt.ComboBox`), read on 2026-12-10 from the catalog that is not tied to a version.
- `labelType` values, `labelColor` (a CSS colour or a theme token) and `labelThickness`: registry (`crt.Label`), same
  read.
- Muted and disabled text: the platform's theme files give `--crt-color-text-muted` as palette neutral 600 (`#606060`)
  and `--crt-color-text-disabled` as palette neutral 500 (`#757575`) in the default and bright themes (front-end
  source of 2026-10-07, read on 2026-12-10; the Creatio version it shipped in is not recorded).
- `crt.Timer` (`control`, caption, state colours, `negativeTextValue`, the `Cases_FormPage` example),
  `crt.Stepper` and `crt.AdvancedRadioGroup`: registry, same read; confirm on the target with `environment-name`.
- The save message: the shipped `Leads_FormPage` saves with `crt.SaveRecordRequest` and
  `params: { showSuccessMessage: true }`, and its title is a `crt.Label` named `PageTitle` (captured with
  `get-page` on 2026-08-26; the Creatio version is not recorded). That a mini page's title element has the same name
  is not verified.
- Not verified: shipped mini pages write `above` on each field with the default appearance, against the `crt.Input`
  registry doc's advice to switch to `outline`; check a shipped mini page on the target with `get-page` before relying
  on it.
- Product decisions of 2026-12-07: every default and heuristic rule of this guide not listed below.
- Product decisions of 2026-12-10: the working horizon named in the plan; the reasons for non-required mini page
  fields named in the plan; the two-column condition; the two-line threshold of a text-heavy dialog; a scrolling
  dialog as the sign for a full page; a handler message never repeats a platform notification; the strength
  (default) named on the rules that had none: dialog styling, explanatory text first, dialog errors, the add page
  without later fields.
