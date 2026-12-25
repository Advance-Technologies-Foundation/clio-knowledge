clio MCP sales-forecast-setup guide — setting up a Sales Forecast (Forecast Management app)

Set up a working Sales Forecast end to end: the forecast hierarchy, the forecast configuration (period, cadence,
data updates, columns, permissions) and its tab on the Sales forecasts page, through clio MCP and a browser.
It does not cover building the app, writing its code or seeding source data. Read `core-rules` first.
This article is the authoritative owner of the forecast setup: the setup model, the order of the steps, the
value of each setup field, the read-back of each step and the records an agent must not write.

Applies to Creatio 10.3 with the Forecast Management packages `CrtForecastMgmtApp`, `CrtForecastMgmtInSales`
and `CrtForecastMgmtInLeadOppMgmt` that ship in it. Observed on Creatio 10.3.1516 (Sales Enterprise,
Marketing, Service Enterprise; .NET 8; PostgreSQL) in December 2026: one run by an agent without this
article and two by fresh agents following it, each checked cell by cell against values computed from the
source records ("observed" below). Other versions, runtimes and databases: unknown.

== The model ==
A forecast answers three questions. Each is set up in exactly ONE place, and most setup mistakes put an answer
in the wrong place:
- WHO the rows are (people, accounts, territories): the Hierarchy builder (source, relation field, hierarchy
  filter); `ForecastHierarchy` (`EntitySchemaId`, `HierarchyColumnName`, `FilterData`) and its
  `ForecastHierarchyRow` records.
- WHAT each column shows (which records, which value): the Layout tab of the forecast configuration;
  `ForecastColumn` (`Type`, `Settings` JSON).
- WHEN (the time slice): Forecast period on General setup, and each column's Period field;
  `ForecastSheet.PeriodType` and `periodColumnPath` in the column settings.
`ForecastSheet` is the forecast itself (its page is titled "Forecast configuration"); its `FilterData` holds
the forecast's PERMISSIONS, not a row or record filter. A forecast is shown where a `crt.ForecastGrid` element
on a Freedom UI page names it in `forecastSheetId`.

== Before you start ==
- The environment is registered from a terminal (`clio reg-web-app`), so credentials never pass through the
  chat. Work as a system administrator. Read-backs read records through OData in the signed-in browser
  (`/odata/<Entity>` on .NET 8, `/0/odata/<Entity>` on .NET Framework) and never write.
- `CrtForecastMgmtApp` is in the package list, and the source data exists: the hierarchy records (contacts
  with a manager) and the records the columns count (opportunities with an owner, amount, due date, stage and
  forecast category). Count them first: a forecast over empty data looks exactly like a broken setup.
- **Agree the plan before the first change.** Write it down as the three answers of the model plus, per
  column, its title, type and, for Value from object, its object, link field, period field, function,
  indicator and conditions. A value the request does not determine is proposed to the user and approved,
  never invented.
- The setup sections open from "Search app..." or by URL `Shell/#Section/<list page>`: Forecast hierarchies
  (`ForecastHierarchies_ListPage`), Sales forecasts configuration (`ForecastSheets_ListPage`), Sales
  forecasts (`SalesForecasts_ListPage`). Create records with the SECTION's "New" button; the global header's
  "New" opens the create menu of every object (observed: the agent without this article clicked it).
- **Act on lookup options, filter options and formula chips with a real click only.** Several are missing
  from the accessibility snapshot or marked "ignored": find them in a verbose snapshot or the DOM by text,
  then click. A scripted click on a lookup option can raise "t.forEach is not a function" and leave the value
  empty while the save still succeeds, so read back every save.
- After "Application server unavailable" during a save, wait, save again and read back; do not start over.
- `EnableForecastHierarchyRefreshFromSource` adds a "Refresh from source" button to the Hierarchy builder;
  `EnableForecastHierarchySelfRow` adds the Self-row switch (a manager's own row, "<name> (self)"). An
  environment can carry no record or state for the second; the switch is then hidden and a manager's own
  records count in their row's totals. Neither is needed: do NOT turn one on unless the user asks.

== Setup, in this order ==
A forecast cannot be saved without a hierarchy, and columns cannot be added before the forecast is saved.

1. **Hierarchy** (Forecast hierarchies, New): Name; Hierarchy source (Contact for a sales team, Account for a
   customer forecast; fixed after the first save, and a forecast computes only for an object with a forecast
   cell schema: Contact, Account, Product); Hierarchy relation field; Hierarchy filter; Self-row when shown;
   then apply the filter (or "Refresh from source") and check the tree and the "N of M" counter before Save.
   - The relation field is the lookup to the PARENT row: `Manager` for a sales team on Contact. `Owner`,
     `Created by` and `Modified by` are also self-references on Contact and build a tree of who created the
     record, not who reports to whom.
   - Picking the field offers an immediate rebuild. Decline it while the filter is empty, because it puts
     every record of the object into the tree (observed: 524 contacts on a run).
   - The hierarchy filter is the ONLY row filter. A column's conditions never decide the rows.
   - **The rows are built by the page itself, and no clio or data tool builds them.** An agent without a
     browser stops here and asks the user to do this step, naming the values. Never create
     `ForecastHierarchyRow` records.
   - Read back: `ForecastHierarchy` has the expected `EntitySchemaId` (the source schema UId),
     `HierarchyColumnName`, `UseSelfRows`, a non-empty `FilterData`, and `IncludedRecordCount` equal to the
     expected head count. `LastBuiltOn` can stay 0001-01-01 although the rows exist; do not judge by it.
2. **Forecast** (Sales forecasts configuration, New; General setup): name; Forecast hierarchy (fixed after
   the first save); Forecast period (default from the `CrtForecastDefaultPeriodType` system setting);
   Forecasting cadence (Frequency and week start day; it drives the submission status indicators only, not
   the time slice); "Set as active forecast"; Save. Leave "Forecast hierarchy drill-down to" empty when it
   offers nothing.
   - **Tick "Set as active forecast".** A forecast page shows an active forecast only; an inactive one shows
     "Forecast is not active." (observed: found by trial without this article). Ticking it changes no other
     forecast and turns Scheduled updates on with their default schedule; keep it unless the user asks.
   - **Never create the forecast as a raw record**, and never copy a shipped legacy forecast ("Forecast by
     customer", "Forecast by sales manager", "Forecast by product"). The page sets `UseNewGrid` and the
     default period, and its save fills `ForecastEntityId` and `ForecastEntityInCellUId`; a record without
     `UseNewGrid` is treated as a legacy forecast and never builds.
   - Read back: `ForecastSheet` has `UseNewGrid = true`, `IsActive = true`, the hierarchy, the period type,
     `FrequencyId`, `WeekStartDayId`, `IsSubmissionStatusVisible`, and non-empty `ForecastEntityId` and
     `ForecastEntityInCellUId`.
3. **Columns** (Layout tab), in display order, each with a title and a type:
   - Editable (values people type, such as Quota). Parent aggregation is required: Aggregation makes a
     manager's value the read-only team total (the usual choice for Quota), Editable lets managers type
     their own; stored as `allowEditingForAll` false and true.
   - Value from object (values counted from records). Advanced settings: Section (the object counted;
     Opportunity); Field in, labelled "Field in [Opportunity] for link with [Contact]" (the lookup on that
     object to the hierarchy object; it assigns each record to a row); Period (the date that puts a record
     into a period; `Closed on`); Function (Count, Sum, Average); Indicator (the number for Sum and Average;
     `Opportunity amount`); Coefficient (a percentage, 100 keeps the value); Conditions (WHICH records count).
     Period and Indicator are picked in a "Select field" dialog. **Field in on Opportunity is `Owner`, not
     `Contact`**, because `Contact` there is the customer's contact and every column would count nothing.
   - **Conditions filter by the field that carries the meaning**: a forecast category column by `Forecast
     category`, an open pipeline column by Stage › Final = No, never by a list of stage names, which misses a
     stage added later. Path: Add filter, "Explore related data", Related objects tab, Stage, Final, Select;
     the value starts as Yes, switch it to No. The dialog's search box takes typing only once it has focus.
   - Formula (computed from other columns of the row). The editor ("Column setting <title>", CANCEL and
     SAVE) shows columns as chips; digits are typed. It sets the row formula (`value`), such as
     `Quota - Closed won`; write a percentage as `A / B * 100`. Add the columns a formula uses first. A typed
     number is stored digit by digit (`100` as `1`, `0`, `0`), which is expected, and a division by a zero or
     empty column shows no value for that row. **The summary formula has no field**: the save writes
     `SUM(<this column>)`, so the summary of a ratio column (coverage, conversion) adds up ratios; tell the
     user it is not meaningful.
   - Forecast call (the number a person submits). Reference column for submissions prefills the submission
     (`submitReferenceColumnId`); it shows 0 for a person until they submit.
   - Read back each column right after its save, before columns build on it: `ForecastColumn` has the
     expected `Title`, `Type` and `Position`, and `Settings` holds `sourceUId`, `refColumnPath`,
     `periodColumnPath`, `funcCode` (`count`, `sum`, `avg`), `funcColumnPath`, `percentOperand` and
     `filter` (each condition enabled and holding its value), or the formula's `value`. Judge the order by
     `Position`: right after a save the Layout list can show a new column first (observed).
4. **Data updates** (General setup, Automatic updates): Live update (near real time; small and demo volumes),
   Scheduled updates (Run every, From, To, Time zone; large volumes), Snapshots (daily, to review past dates).
   After a setup change (hierarchy, columns, period) click "Update metrics" on the forecast page before you
   judge values: live update reacts to source records and cells, not to setup (observed).
   Read back: `ForecastSheet.IsLiveUpdateEnabled`; in `ForecastSheet.Setting`, `autoCalculation`
   (`isEnabled`, `cronExpression`), `timeZoneId`, `autoSnapshot` (`isEnabled`, `time`).
5. **Permissions** (Permissions tab): Forecast visibility, Quota management, Forecast submission. They are
   stored in `ForecastSheet.FilterData`, so set them on the tab only: writing that field overwrites them.
   - The tab is configurable only when "Use record permissions" is on for the hierarchy object; otherwise it
     says "Permissions can't be configured yet." and is read-only. Turning record permissions on changes
     access to that object across the whole system, so do it ONLY on the user's explicit request; without
     it the forecast works with no forecast-level restrictions.
   - Read back: `forecastManagementPermissions` in `ForecastSheet.FilterData`. Read it; never write it.
6. **The forecast's tab on the Sales forecasts page** (design time). The forecast goes on a tab of its own
   in the tab panel `ForecastGridTabPanel` of `SalesForecasts_ListPage`, next to the shipped "Quarterly sales
   forecast" tab; the page header buttons switch tabs and a new tab gets its button by itself. Not a page of
   its own (observed: one the agent built without this article opened by URL only), and never by rebinding
   the shipped tab's grid.
   - Open the section and click "Edit page": the designer opens at `ClientApp/#/PageDesigner/<page UId>` in
     a new browser tab. `Shell/#/PageDesigner/...` is not this page's designer.
   - Structure panel, tree item `ForecastGridTabPanel`, "Show actions" (⋮), Settings: "Toggle panel
     settings" lists the tabs; click "+" ("Add tab"). Clicking a tab button on the canvas selects that tab,
     not the panel, and offers no "Add tab".
   - Set the new tab's Title to the forecast's name and delete its "New label" element. Drag "Forecast grid"
     into the tab (it brings the hierarchy filter, the Period filter and "Update metrics"), select it and
     pick the forecast in "Forecast sheet"; that is stored as `forecastSheetId`.
   - Save. The designer stores a replacement of `SalesForecasts_ListPage` in the package shown in Page
     settings, "Package". **The save also rewrites settings of existing elements** (the shipped tab's
     filters and grid, the Dashboards refresh buttons): that is the designer's doing; tell the user and do
     not edit the page code to undo it (observed: five such merges on one save).
   - Read back with `get-page` `SalesForecasts_ListPage`: a new `crt.TabContainer` in
     `ForecastGridTabPanel` holds a `crt.ForecastGrid` whose `forecastSheetId` is this forecast's id, and the
     shipped grid keeps its own. When the reply lists element names only, read the page body it wrote, or
     leave the check to step 7.
7. **Verify in the UI** before you report the setup done. Open the section, click the forecast's header
   button, click "Update metrics" (the "Last updated" caption may not change; judge by the values). The grid
   opens on all periods of the year with the first in view: pick the period in the Period filter, or scroll
   to it, and expand every row. Then check that the rows are exactly the hierarchy's people, nested as the
   relation field says; one rep's and one manager's Value from object values equal the sum or count of their
   matching records in that period; each formula column equals its formula; a user without edit rights
   cannot change Quota and a manager's Quota is the team total under Aggregation. Quota starts at zero, so
   gap and coverage are negative until quotas are entered: for a demo, ask for each rep's quota and type it.
   Show the user a screenshot of the forecast with the period visible.

== What an agent must not do ==
- Write `ForecastHierarchyRow` records, `ForecastColumn.Settings` or `ForecastSheet.FilterData` directly. The
  pages write them and apply rules the records alone do not enforce.
- Change the shipped forecasts or the elements of the shipped tab; build next to them. The designer's own
  rewrites on saving a new tab (step 6) are reported, not undone.
- Turn on record permissions, or change a system setting or feature toggle, without the user's request.
