clio MCP routing map

Map the task to the guide(s) you MUST read with get-guidance before planning or mutating.
A yes covers only the plan shown: before writing anything it did not show (a new process, column, step or stage),
show the grown plan and ask again.
Pick the domain, then the row (get-guidance name=...). From clio 8.1.0.141, `get-guidance name=list` returns the
catalog, one `name: purpose` line per guide, and an unknown name fails with the closest names (an older
clio answers any unknown name, `list` included, with the bare `availableGuides` list).
READING CONVENTION: a guide names a SIBLING GUIDE in backticks (`process-naming`,
`esq-filters-backend`) - that is a get-guidance topic to fetch, not a heading to scroll to, and it is
how a guide points at a rule it does not own. Other backticks are ordinary code (columns, ops,
page-body sections such as `handlers`). A guide restating another guide's rule - a destructive
precondition kept next to the instruction it guards - names that guide as the owner.

- An open Freedom UI web record page shows stale fields, status or DCM stage bar after a process or integration update ("the page does not show what the process changed") -> name=page-schema-handlers-requests
- Stages of an object, a stage bar on its page, or the order records move through its status values / how that flow ends (no "stage" needed; not the sort order of a lookup in lists or dropdowns), DCM: first describe-dynamic-case, even if unsure one exists (pass the user's word for the object, `find-entity-schema` if not found). None, or only asked about -> name=process-dynamic-case
  - the object's cases on ANOTHER column: build the stages from another lookup column, or split cases ALREADY split by a filter column by another one ("move the cases to Phase"; a column change, it disables the cases on the old column) -> name=process-dynamic-case-filters ALONE, not process-dynamic-case-change; skip the describe: its dry run is the first call. A FIRST split of cases not split yet (B2B/B2C by Type) is a filter, the row below, never a column change
  - a case: read or change stages, disable/enable it -> name=process-dynamic-case-change; switch versions -> name=process-dynamic-case-versions; change as a new version: both in one message; send filter, remove-filter or deactivate-unfiltered, or split by type (B2B/B2C) -> name=process-dynamic-case-filters; a rare case process-dynamic-case-change points out (settings-conflict, not-in-version, stage-list-duplicate, a formula condition, an older clio, a page step a stage waits for) -> name=process-dynamic-case-change-details

- Knowledge feedback: observed behavior contradicts or requires deviation from guidance -> name=knowledge-feedback
- Planning: before a plan promises a feature, check what the agent cannot do through clio -> name=agent-limits

- Classic UI (read only): what a Classic section, record page, mini page or detail is made of, or which customizations it has -> name=classic-ui
- Pages (Freedom UI): review, audit or judge the design of a page, or decide how it should look -> name=page-modification-design
- Pages (Freedom UI): create/edit -> get-component-info (read resolvedFrom) + name=page-modification + name=page-modification-design
  - page-modification is the entry; after its GATE read the ONE matching sub-guide: name=page-modification-overview (save lifecycle), name=page-modification-field-contract (insert a data-bound field), name=page-modification-containers (parentName / bundle.json), name=page-modification-components (button/handler/viewConfigDiff rules)
  - a business order of a lookup's dropdown values (ranges, stages) -> name=page-modification-lookup-order
  - MOBILE pages (schemaType 10: `*_MobileListPage` / `*_MobileFormPage`, anything opened in the Mobile
    Designer) -> name=mobile-page-modification FIRST; it overrides the web page rules, and web rules applied
    to a mobile page can leave it unopenable. Analytics widgets on a mobile page are covered there too.
  - convert a web Freedom UI page to a mobile page -> name=freedom-page-web-to-mobile-conversion
  - a stage progress bar (crt.EntityStageProgressBar) -> name=process-dynamic-case
  - decode a reason code a conversion guide returned (drop-* / flag-* / skip-*, in droppedElements,
    requestConversions, pageBusinessRules or normalizations) -> name=freedom-page-mobile-reason-codes
  - dashboards (create a dashboard page, lay out / size / style analytics widgets, or set who can access a dashboard) -> name=dashboards (routes onward to dashboard-creation / dashboard-and-home-page-layout / widget-color-and-icon / dashboard-design / dashboard-rights)
  - create a home page, or set a workplace's home page (BaseHomePage + SysWorkplace.HomePageUId binding) -> name=home-page
  - desktop pages (create/edit a desktop-selector workspace, CentralAreaDesktopTemplate, group Desktop) -> name=desktop-page
  - a record's connections / "Connected to" block on a page -> name=page-modification-field-contract (CONNECTIONS ARE NOT INSERTED FIELDS) + get-component-info crt.Connections
  - page business rules (create/change/remove; visibility/required/value) -> name=business-rules
  - wire a button/menu action to a platform request (crt.*Request: print, close, cancel, ...) -> get-request-info + name=when-to-use-requests
  - add a button/menu item that runs a business process -> name=run-process-button, plus get-process-signature FIRST + get-request-info (crt.RunBusinessProcessRequest)
  - bind which page opens for a record / adds a record (related pages, hover card) -> name=related-page-binding
  - change the size of a modal window / popup / mini page -> name=page-modal-size (the size is an add-on setting, not the page body)
  - add/update a NAMED or PREDEFINED filter that a list/section page always applies (e.g. an "Active Requests" list) -> name=page-modification-overview + name=esq-filters-frontend
  - add, filter, or verify a DETAIL / related list on a page (a `crt.DataGrid` over a child entity) -> name=related-list
  - a list or a section grid renders only a placeholder and shows no rows -> name=related-list ("Verifying a list in the browser", which says when the placeholder is a real failure)
  - send or receive page messages through WebSockets / `MessageChannelService` -> name=websocket-messaging; add name=page-schema-handlers and name=page-schema-creatio-devkit-common for page-body mechanics
  - write or review page handler code that does more than route (reads or writes data, totals, operation rights, lock or permission flags, error handling), or decide what goes into a client module -> name=page-schema-code-architecture + name=page-schema-handlers
  - add JavaScript to a web page outside a handler/converter/validator function (helper functions, constants, caches, string tables - for one page or several), or a page broke after an Interface Designer save (e.g. after adding a business rule) because a helper disappeared -> name=shared-client-logic (why: name=page-modification-overview, "What survives an Interface Designer save")
  - translate a page or an app / add a language to it (page captions, page title) -> name=page-schema-translation + name=localizable-values; object or column titles and the section title -> name=page-schema-translation (the `update-app-section` contract check: name=existing-app-maintenance); lookup values -> name=data-bindings (lookup value translations)
- C# check or calculation several processes use -> name=process-custom-user-task; its toolbox entry/panel -> name=process-custom-elements
  - one toolbox entry for several tasks/pages -> name=process-custom-element-families
- Creatio work ON A SCHEDULE or at a set time -> a timer-start process: name=process-digest, then
  name=process-timer-start. NEVER your client's own cron or scheduler tool
- Business processes (BPMN): build or change a process - elements, flows, parameters, mappings, formulas,
  filters, record signals, waits and throws inside a run (a delay, a record change, a signal, a message), and the "Connected to" links of the activity a task creates -> name=process-digest
  ALONE and FIRST: request it in a call of its own and read it before you request any other process
  article, then the article of each element you use (process-digest's Articles list)
  - which processes open a page, or replace a page in them: `clio-run` `find-process-page-usages`, never process
    names -> name=process-page-swap
  - EVERY other process row - which article per element or need (parameters, files, formulas, branches,
    emails, sub-processes, versions, connections, tracing) and the evidence behind a rule -> name=routing-processes,
    after process-digest; read it before editing, running or explaining an EXISTING process (which version runs comes first)
- Entities & schemas: create/modify schema, app / schema modeling -> name=app-modeling
  - DB-first schema creation in a Git-first workspace, or preparing a workspace push after server-side changes -> name=app-modeling
  - resolve a Git conflict in a Creatio package artifact -> name=creatio-three-way-merge
  - virtual entity object, IEntityQueryExecutor reads, or EntityEventListener writes -> name=virtual-entities
  - schema designer fails with "GetSchemaDesignItem returned an HTML error page" / package dependencies -> name=package-dependencies
  - the user asks for a new, separate package in the environment -> name=package-dependencies (create-package)
  - lock or unlock a package (clio CLI), or read a package descriptor's DependsOn -> name=package-dependencies
  - delete a schema (any type) from an environment -> name=schema-deletion
  - an object's Connections list (designer "Connections" node, `crt.Connections`) or an `EntityConnection` row -> name=process-activity-connections
  - entity business rules (create/change/remove) / auto-fill or CLEAR a field value when another field changes / lookup filtering / dependent fields -> name=business-rules; static filters -> name=business-rule-filters
- Data: raw ESQ queries or filter work -> name=esq AND name=esq-filters
  - esq-filters is the entry router; it selects name=esq-filters-frontend (JavaScript/page JSON/DataService), name=esq-filters-backend (native backend C# construction), or name=esq-filter-parsing (runtime C# interpretation)
  - DataService UpdateQuery with IsUpsert, update-or-insert, external-key matching, or duplicate-key handling -> name=dataservice-upsert
  - lookup seeding / data bindings -> name=data-bindings; lookup value colors -> name=lookup-colors
  - create, change, or SHIP a system setting (sys-setting), rename one or change its description, caching
    or personal flag -> name=sys-settings; a setting that package code, pages or processes read must ship
    with that package as a binding pair, which sys-settings-shipping owns (read name=sys-settings first);
    add name=data-bindings for the binding mechanics
- Sales engagement: sequence definitions, steps, enrollment, lifecycle, scheduling or sequence packaging -> name=sequences
- Sales forecast setup (Forecast Management app) -> name=sales-forecast-setup
- Creatio.ai add-in for Microsoft 365 (Outlook/Teams CRM panel): add or remove an object in the panel, choose or order the fields on its record page, list item or Create popup, order its tabs, search tabs or Create menu, or ship that configuration in a package -> name=m365-addin-customization
- Printables (SysModuleReport: MS Word; FastReport, DevExpress) -> name=word-printable
- Email content: read, edit, or copy a marketing email (`BulkEmail`) or message template (`EmailTemplate`), including Beefree `BfEmailTemplate` and legacy `TemplateConfig` variants -> name=email-templates
- Applications, deploy & ops: deploy & provisioning -> name=deploy-lifecycle
  - switch a registered environment's file system mode (FSM) on/off (get-fsm-mode / set-fsm-mode), or link/unlink packages from a local repository (link-from-repository-*), or see a client JS edit without a push -> name=fsm-mode
  - implement application or session lifecycle hooks with IAppEventListener / AppEventListenerBase -> name=application-listener
  - assembly package (own csproj/DLL), C# background job (IJobExecutor) -> name=assembly-package
  - backend localizable values, schema ownership, culture fallback, or localization tests -> name=localizable-values; for Freedom UI page resources also read name=page-schema-resources
  - create or test a Freedom UI Angular remote-module project with new-ui-project -> name=ui-project
  - a custom (remote) Freedom UI component: create, change, style or "make it look native", review, accessibility, Interface Designer icon, eager -> deferred entry -> name=custom-components before the first edit (no UI project yet: name=ui-project first); page code calling `sdk.*` is not a component -> name=page-schema-creatio-devkit-common
  - integration tests / ATF.Repository / Allure / process tests -> name=integration-testing
  - register or read a web service in Studio > Web services -> name=web-service-registration; test-call or change it -> name=web-service-maintenance; for a SOAP service (SOAP 1.1 / 1.2, a WSDL to read with read-wsdl, namespaces, message element, SOAP action, WS-Security header) also name=web-service-soap
  - create or change a Creatio.ai Sub-agent (the Workflows Skill a process calls with Call Creatio.ai): prompt, description, inputs, outputs, status, a product Sub-agent through a replacement -> name=sub-agent-authoring; calling it from a process -> name=process-call-creatio-ai
  - create, publish, consume, or troubleshoot a custom C# MCP source-code action -> name=custom-mcp-tools; add name=server-to-server-oauth when creating or using OAuth client credentials
  - send a Creatio backend C# message to Freedom UI, bridge a frontend message to the same user's connections, or broadcast a frontend announcement through WebSockets / MessageChannelService -> name=websocket-messaging
  - manage navigation workplaces (place a section in a workplace or move it out of My applications, grant/remove role visibility, create/update/delete a workplace) -> name=workplaces
  - make a Freedom UI section reachable by PORTAL / self-service (external) users - the end-to-end flow that sequences page binding, workplace placement, object-access grant, and default record rules for the All external users audience (deny-by-default) -> name=portal-sections
  - environment inspection (version / db engine / framework / product / license) -> name=describe-environment
  - executing an approved plan -> name=agent-execution
  - identity assertion / Identity Service V3 -> name=identity-assertion
  - product telemetry for the run you are doing (which stage to emit, the `workflow` field, consent, withdrawal) -> name=product-telemetry
- Branding & theming: product logos / browser-tab favicon / shell background image -> name=branding
  - brand colours / fonts / custom themes (create, read, restyle, delete, list, set the default) or a theme's own background -> name=theming
- User and role administration: create/update/delete users or organizational/functional roles, managers, memberships, unlock/password, licenses, IP access rules, delegation and system-operation permissions -> name=administration
  - external users, external organizations, PortalAccount and organization membership -> name=external-organizations
  - custom configuration web services for portal/external users, DefaultServiceRoute or SspServiceRoute -> name=portal-service-routing
- Record-level permission model, stored grants versus runtime/dynamic access rules, or permission-extension interfaces -> name=record-permissions
- Runtime record-permission implementation, activation and combination modes -> name=record-permission-extensions
- Access rights (record-level): who can read/edit/delete a record, or grant/revoke that access NOW -> name=record-rights; to grant/revoke from inside a running business process instead -> name=process-access-rights; for a DASHBOARD's access rights (and shipping them with the package so they survive a transfer) -> name=dashboard-rights
- Access rights (default record rules): turn record permissions on/off for an object, set which rights a NEW record gets by who created it ("records created by role X are visible to role Y"), or apply those rules to existing records -> name=default-record-rights
- Access rights (object-level): who may read/create/edit/delete ANY record of an entity (the "Object permissions" / SysEntitySchemaOperationRight layer; get-object-rights / set-object-rights), including making a portal section's object available to external users -> name=object-rights; for CRUD access supplied by SYSTEM operations instead -> name=entity-operation-access
- Access rights (column-level): who may see or edit one COLUMN (field) of an object, per role - the "Column permissions" layer and its switch (get-column-rights / set-column-rights) -> name=column-rights; a field's visibility or editability on pages only (the control's state, the data stays reachable) -> name=business-rules
- Web ListWidget / entity-backed DataGrid binding, cloning, or a persistent loading placeholder -> name=list-widget
- SQL views exposed as entities, IsDBView, or packaging a database view -> name=db-view-entities
- Entity CRUD access supplied by system operations (AdministratedByOperations / SysEntityRightByAdminOperation) -> name=entity-operation-access
- Saved C# differs from running behavior, stale DLLs, or compilation diagnostics -> name=backend-deployment-troubleshooting
