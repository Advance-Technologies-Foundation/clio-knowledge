clio MCP page-schema handlers guide - choosing and wiring requests

Split out of `page-schema-handlers`, which keeps the business-rules-first triage, the decision tree, the
non-negotiables (including "Custom namespace"), the chain-control rules and the save checklist. Read it first
when authoring a handler.
This article is the authoritative owner of how to refresh an open record page and which request a page action
uses: the direct request decision table, the `crt.CreateRecordRequest` page-resolution note, the request
selection hints, the built-in request catalog and the handler parameter catalog. How handler code dispatches a
request, and `crt.ShowDialogRequest`:
`page-schema-handlers-dispatch`.

Server-side changes to an open record page
- If the open page already picks up server-side changes on its own, do not change anything for automatic refresh.
- When a business process or an integration updates the record open on a Freedom UI web page through the entity
  layer (an OData update, an entity-based process element such as Modify data), enable live data update on the object
  for automatic refresh. See `get-guidance name=app-modeling-details` for the object setting and readback.
- Live data update is pushed from entity save events. A write below the entity layer (a `Terrasoft.Core.DB`
  `Update` / `Insert` or raw SQL in a Script task) raises none, so the page stays stale with the setting on. For
  those writes, use **Refresh data** below, or make the process write through the entity layer.
  Only the OData path was observed on a stand; process writes were not tested.
- For a user-triggered refresh, use the Designer's **Refresh data** action. Resolve `crt.LoadDataRequest` with
  `get-request-info` before wiring the button or menu item. The complete binding uses only `refreshDataConfig`
  in `params`:
  `{"request":"crt.LoadDataRequest","params":{"refreshDataConfig":{"mode":"RefreshAll"}}}`
- A stand check on Creatio Studio 10.3.1294 observed both paths refresh the record's fields and status and redraw
  its DCM stage bar. For the observed latency of automatic changes, see `get-guidance name=app-modeling-details`.
- Do NOT add a custom reload request or handler, call `window.location.reload()`, or reload a list from a handler
  to refresh the open record. For the primary data source (`PDS`) load safeguard, see
  `get-guidance name=page-schema-handlers`.

Direct request decision table
- Prefer built-in request wiring for simple one-step actions. Do NOT create a custom handler when a direct request already matches the requirement.
- This table covers direct triggers from page config. You may still intercept the same built-in request in `SCHEMA_HANDLERS` when custom logic must run before or after the base behavior.
  | Requirement pattern | Prefer | Section or API | Custom handler needed |
  | --- | --- | --- | --- |
  | open a related page or mini page | `crt.OpenPageRequest` | button/menu `clicked.request` | no |
  | create a related record from current context | `crt.CreateRecordRequest` | button/menu `clicked.request` | no |
  | save the current task or mini page from a button/menu trigger | `crt.SaveRecordRequest` | button/menu `clicked.request` | no |
  | set fixed column values of the current record and save it in one click (for example "Complete" of an activity) | `crt.SaveRecordRequest` with `values` | button `clicked.request` | no |
  | cancel unsaved edits on the current page | `crt.CancelRecordChangesRequest` | button/menu `clicked.request` | no |
  | delete the current or selected record | `crt.DeleteRecordRequest` | button/menu `clicked.request` | no |
  | launch a business process | `crt.RunBusinessProcessRequest` | button/menu `clicked.request` | no |
  | compose an email from current context | `crt.CreateEmailRequest` | button/menu `clicked.request` | no |
  | copy a prepared literal value to clipboard | `crt.CopyClipboardRequest` | button/menu `clicked.request` | no |
  | copy a page attribute value to clipboard | `crt.CopyInputToClipboardRequest` | button/menu `clicked.request` | no |
  | print the current or selected record(s) | `crt.PrintablesRequest` | button/menu `clicked.request` | no |
  | open the printables management page | `crt.GoToPrintablesRequest` | button/menu `clicked.request` | no |
  | export list data to Excel | `crt.ExportDataGridToExcelRequest` | button/menu `clicked.request` | no |
  | import data for an entity | `crt.ImportDataRequest` | button/menu `clicked.request` | no |
  | delete multiple selected records from a list | `crt.DeleteRecordsRequest` | button/menu `clicked.request` | no |
  | duplicate a record | `crt.CopyRecordRequest` | button/menu `clicked.request` | no |
  | page init, destroy, attribute-change orchestration, editor interaction, or domain-specific workflow | handler in `SCHEMA_HANDLERS` | handlers runtime | yes |

crt.CreateRecordRequest page-resolution note
- Decision rule: use `crt.CreateRecordRequest` when the action should open a new record. Use
  `entityPageName` when the request must select a specific add `FormPage`; it is a supported,
  non-deprecated navigation parameter and takes priority for page resolution. This is especially
  appropriate when the entity has no registered section add page. Still provide `entityName` or
  `itemsAttributeName` when the entity must be resolved from the list/context — `entityPageName`
  does not replace that entity-resolution input.
- A button/menu wired to `crt.CreateRecordRequest` opens the target entity's navigation/edit page,
  which the runtime resolves from the entity's REGISTERED page. For a standalone detail/child
  entity with NO section (no registered edit page) the click throws this exact toast:
  "There is no page for new or existing record. System administrator must check the button settings in the Freedom UI." (even
  though `update-page` reported `success: true` — the break surfaces only on click in the browser).
  Pass an explicit `entityPageName` in `params` naming an existing FormPage schema, or register a
  section page (`create-app-section`). To simply ADD rows to a related list, prefer INLINE grid add
  (`features.editable.itemsCreation`) — no page needed; see get-guidance `related-list`.
- Typed-page menu caveat: the runtime preprocessor examines every `crt.Button` whose clicked
  request is `crt.CreateRecordRequest` and has `params`. It resolves the entity from `entityName`
  or, when omitted, from `itemsAttributeName`, loads the entity's eligible add pages, and when
  more than one exists it changes the button to `clickMode: "menu"` and prepends one typed menu
  item per page — unless `params.defaultValues` already contains the entity structure's actual
  type-column attribute with a value. `entityPageName` does not suppress this preprocessor.
- To open one specific typed new-record flow without the dropdown, keep the direct
  `crt.CreateRecordRequest` and supply `defaultValues` for the actual type column, using the
  intended page/type UId as its value, for example:
  `"defaultValues": [{ "attributeName": "<TypeColumnAttribute>", "value": "<IntendedPageOrTypeUId>" }]`.
  Do not replace the button or add a custom handler solely to remove this generated menu.

Request selection hints
- Use `crt.HandleViewModelInitRequest` for initial state preparation.
- Use `crt.HandleViewModelResumeRequest` when the page must restore runtime subscriptions or reinitialize transient state after returning to the page.
- Use `crt.HandleViewModelPauseRequest` when the page must stop temporary runtime work before the page is resumed or destroyed.
- Use `crt.HandleViewModelDestroyRequest` for cleanup when the page closes.
- Use `crt.HandleViewModelAttributeChangeRequest` when one field should update dependent page state.
- Use `crt.LoadDataRequest` when the handler must prepare or refresh backing collections/data.
- Use `crt.CancelRecordChangesRequest` when the page must discard unsaved edits and return to the clean state.
- Use `crt.PrintablesRequest` when a button should generate a printable document for the current record or selected records from a data source.
- Use `crt.GoToPrintablesRequest` when a button should navigate to the printables management page.
- Use `crt.ExportDataGridToExcelRequest` when a button should export list data to an Excel file.
- Use `crt.ImportDataRequest` when a button should open the import wizard for a given entity.
- Use `crt.DeleteRecordsRequest` for bulk deletion of multiple selected records from a list (with optional filter or recordIds).
- Use `crt.CopyRecordRequest` to duplicate an existing record.
- When dispatching another request imperatively from a handler, pass both `$context: request.$context` and `scopes: [...request.scopes]` unless the target request intentionally changes scope.
- Use a custom request (named per "Custom namespace" in `page-schema-handlers`) only when no built-in request type matches the domain workflow.

Standard built-in handler catalog
- Built-in handlers and related user-available request names include:
  - `crt.CreateRecordRequest`
  - `crt.UpdateRecordRequest`
  - `crt.OpenPageRequest`
  - `crt.LoadDataRequest`
  - `crt.SaveRecordRequest`
  - `crt.DeleteRecordRequest`
  - `crt.CancelRecordChangesRequest`
  - `crt.RunBusinessProcessRequest`
  - `crt.CreateEmailRequest`
  - `crt.CopyClipboardRequest`
  - `crt.CopyInputToClipboardRequest`
  - `crt.ClosePageRequest`
  - `crt.HandleViewModelInitRequest`
  - `crt.HandleViewModelResumeRequest`
  - `crt.HandleViewModelAttributeChangeRequest`
  - `crt.HandleViewModelPauseRequest`
  - `crt.HandleViewModelDestroyRequest`
  - `crt.HandleSidebarOpenRequest`
  - `crt.HandleSidebarCloseRequest`
  - `crt.SidebarInitRequest`
  - `crt.ShowSidebarNotificationMarkRequest`
  - `crt.HideSidebarNotificationMarkRequest`
  - `crt.OpenSidebarRequest`
  - `crt.CloseSidebarRequest`
  - `crt.GetSidebarStateRequest`
  - `crt.PrintablesRequest`
  - `crt.GoToPrintablesRequest`
  - `crt.ExportDataGridToExcelRequest`
  - `crt.ImportDataRequest`
  - `crt.DeleteRecordsRequest`
  - `crt.CopyRecordRequest`
  - `crt.ShowDialogRequest`
- Treat this catalog as the first place to look before inventing a custom request name.
- Prefer the exact built-in request name from this catalog when the requirement matches it directly.

Standard handler parameter catalog
- AUTHORITATIVE contracts live in the request catalog: call `get-request-info <type>` first —
  when a request is cataloged there (e.g. crt.PrintablesRequest, crt.RunBusinessProcessRequest,
  crt.ClosePageRequest, crt.CancelRecordChangesRequest), its `parameters` (required flags, valid
  values, valueSource probe annotations) and `documentation` override the rows below. This table
  stays as the fallback index for requests not yet cataloged. See `when-to-use-requests` for the
  selection and probe discipline.
- Read this catalog as the MCP-safe payload contract extracted from `creatio-ui` source.
- `config` means fields you author in direct request wiring or `sdk.HandlerChainService.instance.process(...)`.
- `runtime` means fields the platform injects before your handler receives the request.
- `none` means there are no meaningful custom fields beyond base request/context.
- Core page/action requests:
  | Request | Kind | Params for AI authoring | Notes |
  | --- | --- | --- | --- |
  | `crt.CreateRecordRequest` | config | `entityName?`, `defaultValues?`, `itemsAttributeName?`, `entityPageName?`, `skipUnsavedData?` | create page/record flow |
  | `crt.UpdateRecordRequest` | config | `entityName?`, `recordId?`, `itemsAttributeName?`, `replaceHistoryState?` | update existing record |
  | `crt.OpenPageRequest` | config | `schemaName` required, `packageUId?`, `modelInitConfigs?`, `parameters?`, `skipUnsavedData?` | standard open-page request |
  | `crt.LoadDataRequest` | config | `refreshDataConfig` for the page-refresh scenario (see "Server-side changes to an open record page"); `dataSourceName` + `config` for a programmatic single-source load. Full parameter contract: get-request-info `crt.LoadDataRequest` | A refresh button carries `refreshDataConfig` and nothing else. Authoring `dataSourceName` for a "refresh the page" requirement reloads only the named source. A binding with neither key loads nothing. Resolve the scenario with get-request-info `crt.LoadDataRequest` before authoring the button. |
  | `crt.SaveRecordRequest` | config | `preventCardClose?`, `preventCardStateChange?`, `showSuccessMessage?`, `messageTextAfterCompletion?`, `reloadSavedRecord?`, `showErrorMessage?`, `values?` | save current page/task. `values` is `[{ attributeName, value }]`, the shape of `crt.CreateRecordRequest.defaultValues`: the columns are set on the primary record right before the save, the column does not have to be on the page, a lookup `value` is the record Id. Use `values` only when get-request-info `crt.SaveRecordRequest` lists it: a Creatio version without it ignores the parameter and saves without setting the columns |
  | `crt.DeleteRecordRequest` | config | `recordId`, `itemsAttributeName` | delete one record; source handler converts it into `crt.DeleteRecordsRequest` |
  | `crt.CancelRecordChangesRequest` | config | `none` | cancel edits |
  | `crt.RunBusinessProcessRequest` | config | `processName` + `processRunType` required — FULL parameter contract lives in the request catalog: get-request-info `crt.RunBusinessProcessRequest` (single source of truth); the `run-process-button` guide carries the authoring recipe around it | Keys in `processParameters` / `parameterMappings` / `recordIdProcessParameterName` are process parameter CODES, NOT captions — a wrong code is silently dropped. Resolve with `get-process-signature` and get-request-info `crt.RunBusinessProcessRequest` before authoring this button |
  | `crt.CreateEmailRequest` | config | `recordId?`, `bindingColumns?` | compose an email from current context |
  | `crt.CopyClipboardRequest` | config | `value` required | copy a prepared literal value |
  | `crt.CopyInputToClipboardRequest` | config | `attribute` required, `successMessageArea?` | copy the value of a page attribute |
  | `crt.ClosePageRequest` | config | `none` | close current page |
  | `crt.PrintablesRequest` | config | `dataSourceName` required, `templateId?`, `printableCaption?`, `convertInPDF?`, `filters?` | generate printable document for current or selected record(s) |
  | `crt.GoToPrintablesRequest` | config | `none` | open printables management page in a new tab |
  | `crt.ExportDataGridToExcelRequest` | config | `viewName` required, `filters?` | export list data to Excel |
  | `crt.ImportDataRequest` | config | `entitySchemaName` required | open import wizard for an entity |
  | `crt.DeleteRecordsRequest` | config | `dataSourceName` required, `filters?`, `recordIds?`, `skipConfirmation?` | delete multiple records; prefer over `crt.DeleteRecordRequest` for list-based bulk delete |
  | `crt.CopyRecordRequest` | config | `recordId` required, `itemsAttributeName?`, `entityName?` | duplicate a record |
  | `crt.CompleteProcessElementRequest` | runtime | `processElementUId` | appended by the runtime to the buttons a Pre-configured page process element stores; never wire it by hand (`process-preconfigured-page`) |
- Lifecycle and attribute-change requests:
  | Request | Kind | Params visible in handler | Notes |
  | --- | --- | --- | --- |
  | `crt.HandleViewModelInitRequest` | runtime | `none` | use `request.$context` |
  | `crt.HandleViewModelResumeRequest` | runtime | `none` | use `request.$context` |
  | `crt.HandleViewModelAttributeChangeRequest` | runtime | `attributeName`, `value`, `oldValue`, `silent` (deprecated), `preventAttributeChangeRequest`, `preventStateChange`, `preventRunBusinessRules` | author handlers against these runtime fields |
  | `crt.HandleViewModelPauseRequest` | runtime | `none` | use `request.$context` |
  | `crt.HandleViewModelDestroyRequest` | runtime | `none` | use `request.$context`; keep cleanup synchronous when possible |
- Sidebar requests:
  | Request | Kind | Params | Notes |
  | --- | --- | --- | --- |
  | `crt.HandleSidebarOpenRequest` | runtime | `sidebarCode` | event payload when sidebar opens |
  | `crt.HandleSidebarCloseRequest` | runtime | `sidebarCode` | event payload when sidebar closes |
  | `crt.SidebarInitRequest` | runtime | `none` | sidebar init lifecycle |
  | `crt.ShowSidebarNotificationMarkRequest` | config | `sidebarCode` | direct request |
  | `crt.HideSidebarNotificationMarkRequest` | config | `sidebarCode` | direct request |
  | `crt.OpenSidebarRequest` | config | `sidebarCode` | direct request |
  | `crt.CloseSidebarRequest` | config | `containerName?` | direct request |
  | `crt.GetSidebarStateRequest` | config | `sidebarCode` | direct request |
