clio MCP dashboard design guide

Use this guide for the DASHBOARD-SPECIFIC part of widget design: the auto-generated hidden page data
source (`DashboardDS`) that a dashboard's widgets filter by. A dashboard is a standalone analytics
screen the user opens from the Dashboards section to monitor — the analytics are the destination,
not part of working a record. To CREATE a dashboard page (the `BaseDashboardTemplate` schema and its
link-back properties) read `dashboard-creation`.

For the GENERAL layout, sizing, grouping, and styling of analytical widgets read
`dashboard-and-home-page-layout`; for widget colors and metric icons read `widget-color-and-icon`. This
guide does not restate them. It adds only what is unique to a dashboard: the `DashboardDS` binding
below.

## The dashboard's hidden page data source (`DashboardDS`)

A dashboard auto-generates a HIDDEN page-level data source at runtime from the schema's
`DashboardsEntitySchemaName` optional property, exposed as `DashboardDS` (scope `page`). It is NOT
written in the schema body, so do NOT conclude "this dashboard has no page record source" from a
static body with no `primaryDataSourceName`. Read `DashboardsEntitySchemaName` from the
`optionalProperties` array in the `bundle.json` that `get-page` writes (it is NOT in the `get-page`
response or `meta.json`). To SET it when creating a dashboard, see `dashboard-creation`.

`DashboardDS` exists so a widget can be filtered by the dashboard's page data. A widget opts in by
BINDING to it with a `dependencies` entry (the "Apply filter by page data" toggle) — the same
declarative mechanism as record-page details (see `related-list`), with `DashboardDS` as the master
instead of `PDS`.

MANDATORY: whenever the dashboard declares a `DashboardsEntitySchemaName` you MUST add this binding to
EVERY data-bound widget you add — on LIST hosts exactly as on FORM hosts (a list host filters widgets by the
list's active filter, a form host by the current record). It is the easiest step to forget: a widget
left unbound silently ignores the host filter and always shows unfiltered data. Treat any unbound
data-bound widget as a defect — the dashboard is NOT done until every one you added is bound. A widget
that was unbound before this task: report it and bind it only after a yes, because its numbers change
for everyone (`page-modification-design`, principle 2).

The binding entry is `{ "attributePath": <col>, "relationPath": "DashboardDS.Id" }`:
- `relationPath` is ALWAYS `"DashboardDS.Id"`.
- `attributePath` is `"Id"` when the widget's entity EQUALS `DashboardsEntitySchemaName` (Id = Id);
  otherwise the widget entity's bare FK column pointing at that entity (never the `...Id` form —
  resolve via `get-app-info` / `get-entity-schema-properties`).

Its placement and exact shape are widget-specific — read each widget's contract via
`get-component-info`.

## A widget on a record page

A widget placed on a record (form) page shows the OPEN record through the same binding, with the page's own
data source as the master: `{ "attributePath": <col>, "relationPath": "PDS.Id" }` (`PDS` is the page's
`primaryDataSourceName`; `chart-widget` has the series form). NEVER filter such a widget by a literal record id:
a filter on one sample record (typically left by a dashboard that was set up on one record) shows that record
on every page. When the widget really is about one fixed record, ask the user before keeping the literal.

Every element id you generate for a widget (`columns[].id`, an expression schema's `uId`) is unique: create it
once with `crypto.randomUUID()` and keep it on every later save of the page. Never type ids by hand or in
sequence, where two widgets end up with the same id.

## Finish checklist (dashboard-specific)

- If the dashboard has a `DashboardsEntitySchemaName`, every data-bound widget you added has a
  `dependencies` entry to `DashboardDS.Id` (`attributePath` = `Id` when the widget entity matches it, else
  its FK column), and each older unbound one is reported to the user.
- For the general layout/sizing/styling checklist, see `dashboard-and-home-page-layout`.