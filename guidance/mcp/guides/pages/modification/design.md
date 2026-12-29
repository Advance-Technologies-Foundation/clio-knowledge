clio MCP page design guide

ENTRY for Freedom UI web page design; read before a visible change or design review. Owns the principles and custom CSS rule for every page, and rule strengths and the first screen for every guide that points here for them. Mobile pages: `mobile-page-modification`.

Rule strength
pass/fail: checkable by a tool or a measurement; fix a miss before the page is done (one already there: report it). default: do it unless you tell the user the reason not to. heuristic: tell the user the reasoning. Examples do not limit rules.
Rules are dated product decisions or evidenced platform facts (or clio refusals). The user may override a product decision for their task: name what the rule protects, ask, and follow their answer. The user cannot override a platform fact: say what it does and offer what is possible.
How a check runs: what the page code shows is checked with `get-page` every time (spacing keywords and values, the island recipe, `toggleType`, panel width, no custom CSS the user did not confirm under principle 3, compared with the page before the edit, filled captions and accessible names, the contrast of two colours you wrote). A check that needs the rendered page (balance, the first screen, alignment, a colour the platform computes) follows the `core-rules` "Verification in browser preference": on automatic, run it; on manual, give the user the list of what to check and report each as not checked, never as passed.
First screen: what a browser window of about 1470 × 830 px (`window.innerWidth` 1440–1600, `innerHeight` 780–880) shows before any scroll.

Principles every page follows
Product decisions of 2026-12-09 (1, 2 and 7: 2026-12-10), unless marked otherwise. A text-only change (a caption, placeholder or tooltip) skips principles 1, 4 and 8.
1. Before you create a page, or add, move or regroup its fields, groups or islands, tell the user the page's one question and the order a user fills the page in, and fields and groups follow that order (default).
2. Native components, the template's containers and spacing (default): an addition looks like the rest of base Creatio. Native inputs (`appearance`, colour, font, size, border: `get-component-info`) need no confirmation on what you add or a page this task creates, for a change the user named, or for the shifts and resizes these cannot avoid. Any other change to a component already on the page, a standard setting too, needs a yes, "just apply" or "do not ask" first (pass/fail): one question with component, setting and result; after a no, leave it as it is (2026-12-28). Change only what the task needs. A change for every page is the theme (`theming`).
   - Named: the request says which component to change and what to change in it. A problem or a result alone ("show the full text", "the text is cut, fix it") does not name a change. A repair the user asked for, of a component or of the page, counts as named when only one native change makes the broken component work, with the same look: make it and report it.
   - Place: put an addition where the user or its guide says. When several places fit, take a free one, and only offer a better place that would move other components.
3. No-code first, custom CSS last (clio policy, clio 8.1.0.101 or later). Custom CSS includes `styles`, `classes` and `extraStyles`: apply only after explaining that no native option exists, warning of no upgrade compatibility, naming any JavaScript it needs (a page handler), and getting an explicit yes; on decline offer the nearest native one. "Just apply" waives the question, never the one-line warning (upgrade risk, JavaScript). Otherwise a yes before you named the JavaScript does not cover it: ask again (2026-12-29).
   "No code" or "standard components only" holds until the user lifts it ("just apply" and "do not ask" do not): no custom CSS, JavaScript (handlers, validators and converters included), C# or custom components; business rules are fine. When the request needs code, say so, write nothing for it, offer the nearest standard option and wait. A page-body setting not known to be in the Designer is code too, unless an added component does not work without it: offer the no-code way (a list's cut text: `page-modification-fields-and-lists-details`, *Row height*), write it only after a yes (2026-12-28).
   When nobody can answer a question of principle 2 or 3 (a headless or scheduled run), do the rest and report what you left out.
4. Before calling a page done, check the rendered page against *Balance the page*, *Islands* and *Spacing grid* in `page-modification-layout`; fix a failure or put it to the user, never defer it (default).
5. A field is required only when the record cannot be saved or processed without it; every required field is on the first screen of the page opened for a new record (default).
6. Colour is never the only signal (pass/fail): a status, an error or a choice also carries text, an icon or a shape (WCAG 2.2 SC 1.4.1).
7. Text contrast is at least 4.5:1, large text at least 3:1 (pass/fail, WCAG 2.2 SC 1.4.3), on custom areas, backgrounds, charts and dialogs too; a chart's lines and fills are not text (`widget-color-and-icon`). Every component has an accessible name with a real value (its caption or `title`, or the accessible-name property `get-component-info` lists), not an empty or default one (pass/fail, WCAG 2.2 SC 4.1.2). Check: compute the ratio from the two values when you wrote both, otherwise from the rendered colours (`getComputedStyle`) as *How a check runs* allows. A prescribed or stored colour can fall below it, such as a light lookup chip (`lookup-colors`): tell the user the ratio and a more contrasting option; they decide.
8. When the browser check is automatic (*How a check runs*), compare the rendered page with a native page on the same template; on manual, tell the user what to compare.
9. A page that adds or edits a record fits the task: a mini page when the task fills the fields of one step or is role-specific (a quick add from a list, one change with its reason), the full page when it needs the record's tabs or related lists (default). A field the user fills only after the record exists (a resolution, a close reason) is not on the page that adds it (default). Guide the input with validation, input and lookup filtering, defaults and auto-substitution (`business-rules`, `page-schema-validators`), and configure the fields copied with a record. Product decisions of 2026-12-07 and 2026-12-10.

Change -> sub-guide
A change reads every row that matches it, and where two differ, the surface's guide (a dashboard, a lookup, a widget) wins, but principles 2 and 3 decide what needs a yes or is code; a review reads every row whose element is on the page. Writes follow the `page-modification` GATE.
| Your change, or what a review looks at | get-guidance name |
| --- | --- |
| record page layout: islands, metrics and charts, balance, spacing, expansion panels, area colours | `page-modification-layout` |
| component container (`parentName`) and grid position | `page-modification-containers` |
| fields, field groups, required fields, lookups, hints, a deadline's timer, list columns, which related lists a record gets and how they add records, read-only detail, a section list page | `page-modification-fields-and-lists` |
| a button, a menu item or a panel-header action: placement, record header, dialog buttons, icons | `page-modification-actions` |
| how a related list (detail) is built and wired: data source, scope, add mechanism | `related-list` |
| the record Feed or the Attachments list | `page-modification-standard-components` |
| template-supplied tab containers, attachments toolbar and tag chips | `page-modification-template-supplied-parts` |
| what any caption, title, label, placeholder, tooltip or step name says: wording, terms, case, translation | `page-modification-labels-and-text` |
| how any such text is bound and registered as a resource | `page-schema-resources` |
| the size of a modal window, popup or mini page | `page-modal-size` |
| a mini page, modal or message dialog, its label position and text | `page-modification-dialogs` |
| colours of lookup values, status chips | `lookup-colors` |
| a metric, gauge, chart or list widget on a record page: whether an amount field gets one, where it goes, the side column, charts on a data tab, metric rows | `page-modification-widgets` |
| a dashboard or home page: widget sizes, rows, card theme | `dashboard-and-home-page-layout` |
| creating a dashboard page, or any other dashboard change | `dashboards` |
| a widget's colour, a metric's icon | `widget-color-and-icon` |
| review, audit or design judgement of a page | the rows of its elements plus the principles; cite the guide in each finding; change nothing unless asked |

A mixed review and change ("check and fix this page") is a change: follow the GATE and the review row.
