clio MCP page design guide

ENTRY card for how a Freedom UI page looks: read it before you add, move or restyle anything the user sees on a web page, and before you review, audit or judge the design of a page. It owns the design principles below and the rule strengths. It owns no detailed rule: after it, read the ONE sub-guide in "Change -> sub-guide" for your change (a review: every row whose element is on the page). Mobile pages: `mobile-page-modification`.

Rule strength
Every design rule in this card and its sub-guides has one strength, named next to the rule when it is not obvious:
- pass/fail - checkable with a tool or a measurement; a miss is a defect, fixed before the page is called done.
- default - do it unless your plan names the reason not to.
- heuristic - a signal for judgement; state your reasoning in the plan.
An example inside a rule (a field, a template, a caption, a value) shows the rule on one case; the rule is the sentence around it.
A rule is either a product decision (marked with its date) or a platform fact (what clio refuses, or what the platform does, with its evidence). The user may override a product decision for their task: name what the rule protects, ask, and follow their answer. The user cannot override a platform fact: say what the platform does and offer what is possible.

Principles every page follows
Product decisions of 2026-12-09, unless marked otherwise.
1. Design for the person who uses the page (default). Before placing anything, state the page's one question and how a real user fills the page in and works with it: the order they enter data, what they look at most, what would slow them down. A page is done when it is easy to complete and use, not when every field exists.
2. The native look (default). A page reads as part of base Creatio: native components, the template's containers and its spacing, no restyling of components across a form for one detail. Prefer it over a distinctive look that other design guidance asks for; the environment's theme (`theming`) is not a restyle.
3. No-code first, custom CSS last (platform rule of clio 8.1.0.101 or later, stated in the `update-page` and `sync-pages` tool descriptions, which own it). A visual requirement is met with a component's native inputs (`get-component-info`) first. A `styles` object, a `classes` / CSS class or an `extraStyles` hook is custom CSS: apply it only after telling the user no native option exists, warning that it is not covered by upgrade compatibility, and getting their explicit confirmation; on a decline, offer the nearest native option.
4. A dense or overloaded layout is a fix or a question to the user, never a later improvement (default).
5. Required fields are the real minimum, and they sit on the first screen (default).
6. Colour is never the only signal (pass/fail): a status, an error or a choice also carries text, an icon or a shape (WCAG 2.2 SC 1.4.1).
7. Text contrast is at least 4.5:1, large text at least 3:1 (pass/fail, WCAG 2.2 SC 1.4.3), on custom areas, backgrounds, charts and dialogs too. Every component has an accessible name with a real value, not an empty or default one (pass/fail, WCAG 2.2 SC 4.1.2).
8. Judge the rendered page, not the schema (default). Empty or unbalanced islands, missing group headers, cut values and spacing defects do not show in the body: check the page in a browser against a native page on the same template before calling it done.

Change -> sub-guide
| Your change, or what a review looks at | get-guidance name |
| --- | --- |
| an island, a panel or field group's place and look, spacing, columns, page balance, tab or progress-bar colours | `page-modification-layout` |
| which container a component goes into (`parentName`, grid coordinates) | `page-modification-containers` |
| insert a data-bound field | `page-modification-field-contract` |
| any user-visible string: label, caption, title, tooltip, placeholder, message | `page-schema-resources` (how to register it) |
| colours of lookup values, status chips | `lookup-colors` |
| a related list (detail) on a record page | `related-list` |
| metrics and charts: sizes, rows, card theme | `dashboard-and-home-page-layout` |
| the size of a modal window or mini page | `page-modal-size` |
| a component's colour, font, size or border | its native inputs from `get-component-info`; custom CSS only as principle 3 says |
| review, audit or design judgement of a page | every row above whose element is on the page, plus the principles; report findings that cite the guide, and change nothing unless the user asks |

A request that mixes review and change ("check this page and fix it") is a change: `page-modification` and its GATE apply, and the review row decides which sub-guides you read.
