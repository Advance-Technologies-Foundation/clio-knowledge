clio MCP page modification layout details

This is the details article of `page-modification-layout`, split out of it. Read `page-modification-layout` first;
read this article before you set or review a colour behind text or a data mark on a Freedom UI page, and when you
need the source of a measured value or the date of a product decision in that guide. It owns the colour contrast
check and the evidence of `page-modification-layout`. It does not own component contracts: resolve every component,
its properties and enums with `get-component-info` on the target environment.

Creatio colours
**Every colour behind text or a data mark is checked as a pair (pass/fail):** text as principle 7 of
`page-modification-design` says; a non-text mark (a stage, a chart segment, a chevron) 3:1 against what is next to
it (WCAG 2.2 SC 1.4.11), on tab headers, area backgrounds and stage bars alike. Light and bright backgrounds fail
most often; no colour, black, gray or white included, passes in every component until its pair is measured. This
article owns the non-text check and where each colour is set, with its allowed values:
- tabs: the `styleType` (`default`, `partiallyColored`, `fullyColored`), `headerBackgroundColor`,
  `underlineSelectedTabColor`, `tabTitleColor`, `selectedTabTitleColor` and `bodyBackgroundColor` of `crt.TabPanel`,
  each with its own token list: `get-component-info crt.TabPanel`. The title colours take theme tokens only. Left at
  `auto` (every stock record page), the inactive titles are the theme's primary blue and the active one dark grey;
  `"tabTitleColor": "label-500"` draws the inactive titles and their icons grey (`#757575`, 4.6:1 on white), and the
  accent stays on the active tab's underline;
- metric and chart colours, and the palette to pick them from: `widget-color-and-icon`; which chart types colour
  their segments themselves: `chart-widget`;
- lookup value chips: `lookup-colors`;
- the stage bar (`crt.EntityStageProgressBar`) has no colour input on the page: each stage arrives with its own colour
  (`get-component-info crt.EntityStageProgressBar`); the stages themselves: `process-dynamic-case`.

Evidence
Section names in this list are sections of `page-modification-layout`.
- Template gap between side islands, 8 px (`small`): measured between the three side islands of the shipped
  `Tasks_FormPage` on `PageWithTabsFreedomTemplate`, Creatio 10.3.1281, and again on 10.3.1404 (2026-12-10).
- Spacing keywords (`none` 0, `extra-small` 4 px, `small` 8 px, `medium` 16 px, `large` 24 px): the platform's
  container classes, measured on the rendered page, Creatio 10.3.1281, and again on 10.3.1404 (2026-12-10).
- Grid and flex `padding`, `gap` and colour (*Spacing grid*): measured in the side column of `Tasks_FormPage`, Creatio
  10.3.1404 (Studio, 2026-12-10). On `crt.GridContainer` and `crt.FlexContainer` a number in `padding` and `gap`
  rendered as pixels (12 and 32 px) and a hex colour applied.
- Island colour (*Islands*): the side islands of the shipped `Tasks_FormPage` write `color: "primary"`, rendered
  white on Creatio 10.3.1404 (2026-12-10); a colour picked in the Designer's colour field is written as a hex value.
- Tab panel card (*Islands*): on a record page tab, the `crt.ExpansionPanel` host paints the base colour with an
  8 px radius, and a `borderRadius` keyword on the panel adds a 1 px border inside that card; measured on Creatio
  10.3.1338 (December 2026).
- Profile components (*Balance the page*): `crt.ContactCompactProfile` and `crt.AccountCompactProfile` show the
  photo, name, country, city and time zone, no phone, email or job title, and need `CrtCustomer360App`: the component
  registry (`get-component-info search='profile'`), read on 2026-12-11 from the catalog that is not tied to a version;
  confirm on the target with `environment-name`.
- Contrast thresholds: WCAG 2.2, success criteria 1.4.3 (text) and 1.4.11 (non-text marks).
- Tab title colours: on Creatio 10.3.1313 (Sales and Service Enterprise, 2026-12-22) 17 of the 22 stock tab panels
  read with `get-page` write `styleType` `default` and `auto` for every colour and the other 5 write none; the
  inactive titles of the stock Account page rendered `rgb(0, 79, 214)`, the active one `rgb(68, 68, 68)`; on a test
  page `tabTitleColor` `label-500` rendered the inactive title `rgb(117, 117, 117)`.
- Tab colour inputs and their tokens, and the stage colour carried by each stage: the component registry
  (`get-component-info crt.TabPanel`, `crt.EntityStageProgressBar`), read on 2026-12-10 from the catalog that is not
  tied to a version; confirm on the target with `environment-name`.
- Product decisions of 2026-12-07: every default and heuristic rule of `page-modification-layout` not listed below,
  the spacing scale, panels at full width, one chevron per page, the collapsible side-column island recipe and the 2px
  alignment tolerance.
- Product decisions of 2026-12-10: *Precedence* (stand and guide); the field grid (Row spacing None, Column spacing
  Large); *Balance the page* for any template with a side column; the profile island and short islands usually stay
  open (heuristic); a Contact or Account field gets that record's profile island; an empty side column goes by an
  in-place redesign or a new page, the user choosing; two tabs never show the same fields; colours reduced to the
  contrast check with pointers to their owners; a step or value off the scale is told to the user.
- Product decisions of 2026-12-11: a related-record profile island holds the profile component and three or more key
  fields of the linked record, read-only (one field or none fails, two are told to the user), and so does the island
  built by hand when `CrtCustomer360App` is not installed.
- Product decisions of 2026-12-21: a field group or related list on a tab is a plain panel, not an island, with no
  `borderRadius`, `color` or island padding unless the native page on the same template draws them.
