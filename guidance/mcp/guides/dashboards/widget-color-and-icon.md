clio MCP widget color and icon guide

Use this guide whenever you choose a color for a Freedom UI ANALYTICAL widget (a metric/indicator or a
chart), or an icon for a metric tile on a DASHBOARD or HOME PAGE, new or existing, so the widget is
readable on its white card and looks like Creatio's own product dashboards. For metric icons on record
pages, follow `page-modification-widgets`.

This guide is the single owner of the widget color palette and the metric icon rule on dashboards and home
pages. It does NOT own where a widget goes, how big it is, its card theme or its title and text: for a
dashboard or home page those are in `dashboard-and-home-page-layout`; for a record page see
`page-modification-widgets`. For the rest of the runtime payload read `indicator-widget`
(`crt.IndicatorWidget`) or `chart-widget` (`crt.ChartWidget`) and call `get-component-info`.

Evidence: the colors and icons below were read with `get-page` from the 9 stock analytics dashboards and
4 stock home pages of a Sales/Service Enterprise environment on 2026-10-15, and re-read unchanged on
Creatio 10.3.1163.0 on 2026-11-18.

## Color

Applies to every widget: a metric's `config.layout.color`, a chart's `config.color` and its
`series[*].color`. The number is the WCAG 2 contrast ratio of the preset's swatch color in the widget
color picker against the white card.

- MUST NOT use in any widget (below 3:1, unreadable on white): `orange-red` 2.39, `turquoise` 2.33,
  `orange` 1.88, `light-green` 1.61.
- DEFAULT choice (4.5:1 or more): `dark-blue` 13.83, `navy-blue` 7.21, `forest-green` 6.73,
  `burnt-coral` 6.01, `vivid-purple` 5.79, `steel-blue` 5.78, `blue` 5.77, `violet` 5.30,
  `cadmium-red` 5.01, `dark-turquoise` 4.50.
- Allowed (3:1 to 4.5:1): `celestial-blue` 4.05, `coral` 3.65, `red` 3.50, `purple` 3.08, `green` 3.05,
  `rusty-orange` 3.03, `light-blue` 3.03, `bright-red` 3.02, `dark-green` 3.01.

Color follows MEANING, never variety; the same meaning keeps the same color on one page. As on the
stock dashboards:

| Meaning | Color | Stock example |
|---|---|---|
| Neutral count, amount or time | `steel-blue` | Number of accounts |
| Negative: overdue, missing data, expiring, inactive | `cadmium-red` | Accounts without primary contact |
| New, this month, inflow | `dark-turquoise` | New contacts this month |
| Attention: waiting, reopened | `burnt-coral` | Reopened cases |
| Good result | `forest-green` | First contact resolution |
| A separate category | `vivid-purple` or `navy-blue` | Emails, calls |

**Metric meaning (MUST; product decision of 2026-11-28; fixed color at zero, 2026-12-04).** A metric
signaling a problem (overdue, failed, over the limit) takes a negative or attention color; a neutral
count never does. A tile has one color, fixed in `config.layout.color`, not one per value: a problem
count keeps that color at zero. Different tiles may have different colors from the palette above. The
title carries the meaning too.

**Status series (DEFAULT; product decision of 2026-12-03).** When chart series represent values of a status-like
lookup, align each series with its status chip color: a bar stacked by status or a line per health value
should not draw Red in green. For the lookup's chip colors, read `get-guidance name=lookup-colors`.
When no lookup colors are set, use the default widget palette above. A chart with status on its axis,
such as requests by status, has one series in one color; don't recolor its bars per value. The stock
Accounts analytics dashboard's series use `blue` and `burnt-coral`.

Chip colors and widget presets are different palettes. The chart designer offers named series colors
rather than an arbitrary chip color (observed on Creatio 10.3.1446, 2026-12-15). Choose an allowed
widget color with the same meaning when an exact match is unavailable or fails the widget contrast
rules above, and tell the user about the mismatch. Preset-colored chart types that ignore
`series[*].color` cannot follow this series rule; see `get-guidance name=chart-widget`.

## Icon

On a dashboard or home page, every metric tile MUST carry an icon (`config.layout.icon.iconName`) chosen by meaning; every metric on
the stock dashboards has one. Examples:

| Meaning | `iconName` |
|---|---|
| Accounts, contacts, orders | `work-icon`, `contact-group-icon`, `trolley-icon` |
| Amounts | `coins-icon`, `money-icon` |
| Elapsed or waiting time: response time, inactive, overdue by a date | `hourglass-icon` |
| Duration, resolution time | `clock-icon` |
| SLA breached: response overdue, resolution overdue | `message-warning-icon`, `problem-icon` |
| Waiting, reopened | `bell-icon` |
| Expiring | `fire-icon` |
| Missing data, contracts | `document-edit-icon`, `document-icon` |
| Goal, open opportunities, first contact resolution | `goal-icon` |
| Calls, emails | `phone-icon`, `mail-icon` |
| Satisfaction | `like-icon` |
| Resolved, closed | `checkmark-filled-icon` |
| New this month, in progress | `diagram-icon`, `level-icon` |

## Finish checklist

- No `orange-red`, `orange`, `light-green` or `turquoise` in any widget; every color follows meaning and
  one meaning keeps one color on the page.
- Every dashboard or home page metric tile has an icon chosen by meaning.
