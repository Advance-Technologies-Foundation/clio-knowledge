clio MCP page design guide

ENTRY for Freedom UI web page design; read before a visible change or design review. Owns the principles and custom CSS rule for every page, and rule strengths and the first screen for every guide that points here for them. Mobile pages: `mobile-page-modification`.

Rule strength
pass/fail: checkable by a tool or a measurement; a miss is fixed before the page is done. default: do it unless you tell the user the reason not to. heuristic: tell the user the reasoning. Examples illustrate rules; they do not limit them.
Rules are dated product decisions or evidenced platform facts (clio refusals or platform behavior). The user may override a product decision for their task: name what the rule protects, ask, and follow their answer. The user cannot override a platform fact: say what the platform does and offer what is possible.
How a check runs: what the page code shows is checked with `get-page` every time (spacing keywords and values, the island recipe, `toggleType`, panel width, no custom CSS (`styles` / `classes` / `extraStyles`) the user did not confirm under principle 3, compared with the page before the edit, filled captions and accessible names, the contrast of two colours you wrote). A check that needs the rendered page (balance, the first screen, alignment, a colour the platform computes) follows the `core-rules` "Verification in browser preference": on automatic, run it; on manual, give the user the list of what to check and report each as not checked, never as passed.
First screen: what a browser window of about 1470 × 830 px (`window.innerWidth` 1440–1600, `innerHeight` 780–880) shows before any scroll, navigation and right panels closed: the one state checked (2026-12-21). "Two screens of scrolling" is measured in that window.

Principles every page follows
Product decisions of 2026-12-09, unless marked otherwise; principles 1, 2 and 7 as amended on 2026-12-10. A text-only change (a caption, placeholder or tooltip) skips principles 1, 4 and 8.
1. Before you create a page, or add, move or regroup its fields, groups or islands, tell the user the page's one question and the order a user fills the page in, and fields and groups follow that order (default).
2. Native components, the template's containers and spacing (default): an addition looks like the rest of base Creatio. A look that a component's native inputs give (`appearance`, colour, font, border: `get-component-info`) needs no confirmation; change only the component the task needs, never every field of a form to work around one issue. Only custom CSS asks the user first (principle 3). A change for every page is the environment's theme (`theming`).
3. No-code first, custom CSS last (clio policy, clio 8.1.0.101 or later; the `update-page` / `sync-pages` descriptions carry its summary). Try native inputs (`get-component-info`) first. Custom CSS includes `styles`, `classes` / CSS class and `extraStyles`: apply only after explaining that no native option exists, warning of no upgrade compatibility, and getting explicit confirmation; on decline offer the nearest native option. "Just apply" from the user waives the question, never the one-line upgrade-risk warning (product decision of 2026-12-09).
4. Before calling a page done, check the rendered page against *Balance the page*, *Islands* and *Spacing grid* in `page-modification-layout`; fix a failure or put it to the user, never defer it as an improvement (default).
5. A field is required only when the record cannot be saved or processed without it; every required field is on the first screen of the page opened for a new record (default).
6. Colour is never the only signal (pass/fail): a status, an error or a choice also carries text, an icon or a shape (WCAG 2.2 SC 1.4.1).
7. Text contrast is at least 4.5:1, large text at least 3:1 (pass/fail, WCAG 2.2 SC 1.4.3), for text on custom areas, backgrounds, charts and dialogs too; a chart's lines and fills are not text (`widget-color-and-icon`). Every component has an accessible name with a real value (its caption or `title`, or the accessible-name property `get-component-info` lists), not an empty or default one (pass/fail, WCAG 2.2 SC 4.1.2). Check: compute the ratio from the two colours, from their values when you wrote both, otherwise from the rendered colours (`getComputedStyle`) as *How a check runs* allows. A prescribed colour can fall below the threshold, such as a lookup chip drawn from `lookup-colors`: tell the user the ratio and a more contrasting option, and let them decide.
8. When the saved verification preference (`core-rules`, "Verification in browser preference") is automatic, compare the rendered page with a native page on the same template before completion; on manual, tell the user what to compare.
9. A page that adds or edits a record fits the task: a mini page when the task fills the fields of one step or is role-specific (a quick add from a list, one change with its reason), the full page when it needs the record's tabs or related lists (default). A field the user fills only after the record exists (a resolution, a close reason) is not on the page that adds it (default). Guide the input with validation, input and lookup filtering, defaults and auto-substitution (`business-rules`, `page-schema-validators`), and configure the fields copied with a record. Product decisions of 2026-12-07; the strength of the second sentence named on 2026-12-10.

Change -> sub-guide
Every design guide has one row. A change reads every row that matches it, and where two of them differ, the guide for the surface (a dashboard, a lookup, a widget) wins; a review reads every row whose element is on the page. Writes (binding, inserts, save) follow the `page-modification` GATE.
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
| how any caption, title, label, placeholder, tooltip or step name text is bound and registered as a resource | `page-schema-resources` |
| the size of a modal window, popup or mini page | `page-modal-size` |
| a mini page, modal or message dialog, its fields' label position and its text | `page-modification-dialogs` |
| colours of lookup values, status chips | `lookup-colors` |
| a metric, gauge, chart or list widget on a record page: whether an amount field gets one, where it goes, the side column, charts on a data tab, metric rows | `page-modification-widgets` |
| composed tiles, queue islands | `page-modification-metric-tiles` |
| a dashboard or home page: widget sizes, rows, card theme | `dashboard-and-home-page-layout` |
| creating a dashboard page, or any other dashboard change | `dashboards` |
| a widget's colour, a metric's icon | `widget-color-and-icon` |
| a component's colour, font, size or border | its native inputs from `get-component-info` (principle 2); custom CSS only as principle 3 says |
| review, audit or design judgement of a page | for each element on the page, its row in this table, plus the principles; cite the guide in each finding; change nothing unless asked |

A mixed review and change ("check and fix this page") is a change: follow the `page-modification` GATE and the review row.
