clio MCP dashboards router

Pick the dashboard guide that matches the task (a dashboard is a page inheriting
`BaseDashboardTemplate`) and read it with get-guidance before planning or mutating:

- CREATE a dashboard page — the `BaseDashboardTemplate` schema and its link-back optional properties
  (`DashboardsEntitySchemaName`, `DashboardsElementName`, `DashboardsClientUnitSchemaUId`),
  including how to retrieve each value -> get-guidance name=dashboard-creation
- LAY OUT / size / group / style the analytical widgets, on a new or an existing page ->
  get-guidance name=dashboard-and-home-page-layout
- COLOR a widget or pick a metric icon -> get-guidance name=widget-color-and-icon
- FILTER a dashboard's widgets by its page data (the hidden `DashboardDS` source) ->
  get-guidance name=dashboard-design
- A single widget's runtime payload — get-guidance name=indicator-widget (metrics) or
  name=chart-widget (charts), plus get-component-info for its exact contract
- READ or CHANGE who can access a dashboard (grant/revoke read/edit/delete), and ship those grants
  with the dashboard's package so they survive a transfer -> get-guidance name=dashboard-rights
- SHOW a list of records -> `crt.ListWidget`, not a custom component unless the user asks for one;
  its binding or cloning -> get-guidance name=list-widget
