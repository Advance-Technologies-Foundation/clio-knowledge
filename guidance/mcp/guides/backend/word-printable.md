clio MCP word-printable guide — build, change, show and ship an MS Word printable

Scope
This guide owns building and changing an MS Word printable: its `SysModuleReport` row, its `SysModuleReportTable`
rows (table parts), its .docx template, where it is offered, and how it reaches another environment in a package.
- The template itself (merge fields, names, detail tables, images, PDF, out-of-the-box tokens, a custom
  `IExpressionConverter`): `get-guidance name=word-printable-template`.
- A printable that fails, prints blank or wrong, or ignores PDF: `get-guidance name=word-printable-troubleshooting`.
- A business requirement without a converter (totals, filtered or sorted lists, conditional blocks, images from an
  image lookup) and the generator's limits (one record per report, no pivot, file name):
  `get-guidance name=word-printable-patterns`.
- Generating a printable from a business process (the Process file element): `get-guidance name=process-files-report`.
- A page button that prints: the `crt.PrintablesRequest` parameters come from `get-request-info`, and `templateId`
  only from `list-printables` (`get-guidance name=when-to-use-requests`). This guide does not restate them.
- FastReport (`SysModuleReport.Type` `8def0f6d-…`) and DevExpress (`32f72c9c-…`) are different engines. Stop and say
  so; nothing here applies to them. The Process file element generates MS Word printables only: for a process step,
  offer a Word printable and MUST NOT suggest building a FastReport or DevExpress report for it.

Applicability: read in the configuration source of Creatio 10.2.444 and 10.3.1152 (the generator, design service and
report service are identical in both) and measured on a 10.3.1152 .NET Framework / MSSQL environment. Creatio 8.x
behaviour is not verified; on .NET 8 only shipping and the clio printable tools were measured (10.1.38).

== What a printable is ==
One `SysModuleReport` row (Type = MS Word, `8bc259ef-4276-4906-b7a6-23dc59be7fe2`), zero or more
`SysModuleReportTable` rows, and the .docx in `SysModuleReport.File`. The generator ships with the product; a project
owns the rows, the template and any custom converter.

| `SysModuleReport` column | Holds |
|---|---|
| `Caption` | the name users see and the generated file name (localizable) |
| `Type` | the engine; Word is the Id above |
| `SysEntitySchema` | the object the printable reads (the entity schema UId, portable across environments) |
| `SysModule` | a section; generation, Freedom UI and process generation use it only when `SysEntitySchema` is empty. The designer overwrites it from the object on every save (measured) |
| `File` | the .docx template, the only one the generator reads |
| `MacrosSettings` | the configured columns: an array of `{caption, metaPath, metaPathCaption, …}`, where `metaPath` is the column UId, or `<lookupColumnUId>.<targetColumnUId>` for a lookup path. The designer writes it with unquoted keys; strict JSON is read the same way (measured) |
| `MacrosList` | legacy column list, read only when feature `Use7xFiltersForWordReports` (shipped on) is off or `MacrosSettings` is empty |
| `ShowInCard` / `ShowInSection` | offered on a record page / on a list |
| `ConvertInPDF` | the default PDF flag (PDF in `get-guidance name=word-printable-template`) |
| `TypeColumnValue` | Classic UI only: offered only for records of this type |

`SysModuleReportTable`, one row per table part: `Caption` (what the template writes before the dot, no `.` in it),
`ObjectId` (the detail object's UId), `ReferenceColumn` / `ObjectColumnPath` (the link back to the record),
`MacrosSettings`, `FilterSettings`, `IsEmptyTableHide`.

The template binds to the column **captions** in `MacrosSettings`, exactly and case-sensitively. A caption is a
contract between the row and the .docx: renaming one breaks every field that spells it.

== 1. Read what exists ==
Read before you change anything, and keep what you read as the baseline and the rollback.
1. `list-printables` with `entity-name` (through `clio-run`): `templateId`, `printableCaption`, `convertInPDF`,
   `showInCard`, `showInSection`.
2. The rows: `odata-read` on `SysModuleReport` (by `Id`) and on `SysModuleReportTable` (filter field
   `SysModuleReport/Id`; `SysModuleReportId` is not a filterable name there, clio 8.1.0.160, measured). Record every
   column caption, every table part caption and its object, and where the object comes from: `SysEntitySchema`, or
   `SysModule` when `SysEntitySchema` is empty (the product Invoice, Contract and Quotation rows, measured on 10.3.1152). Say which.
3. The field list the template may use, run in every read: `clio call-service -e <env> --service-path
   rest/WordReportingDesignService/GetWordReportSettings -b '{"reportId":"<templateId>"}'` (CLI) returns the object
   and table parts with their `MacrosCollection` (captions and paths). An unknown id answers HTTP 404 with an empty
   body, which `clio call-service` shows as no output at all with exit code 0 (clio 8.1.0.130, measured): empty output
   means a wrong id, so take it from `list-printables`. Without the CLI, do not skip it: the field list is the
   `caption` / `metaPathCaption` values of the `MacrosSettings` rows read in step 2.
4. The template: `download-printable-template` (clio 8.1.0.168 and later). On an older clio, `GET
   /0/rest/WordReportingDesignService/DownloadReportTemplate/<templateId>` returns `File` as `<Caption>.docx`. MUST
   NOT download it with `clio call-service`: it decodes the body as text and the saved file is not a valid .docx
   (measured). Use an HTTP client from a shell, or ask the user to click Download template in the designer. Prefer a
   session from the clio MCP tool `get-browser-session` (forms login only): it returns a storageState file path, never
   cookie values. A script reads its cookies at run time, sends `BPMCSRF` as a header, and keeps the session cookies
   (`BPMSESSIONID`, `CRT_SESSIONID`) the first response sets: the file has none, and the `CreateReport` key lives in
   the session (download, generation, file read measured on clio 8.1.0.160, Creatio 10.3.1152, 2026-12-02). Without
   that tool (an older clio, no MCP) and with a login and password in the registration, log in through
   `ServiceModel/AuthService.svc/Login`: run the login from a script that reads the registered clio environment
   settings at run time, never from the conversation or a command line that carries the password. OAuth-only (no
   password; `get-browser-session` answers `success=false`): no scripted session (a bearer token on these endpoints is
   not measured), so ask the user to download the template or print the report and share the file; MUST NOT look for a
   password. Never print or store the password, session cookies or `BPMCSRF`.
5. Whether a package already ships the row: `execute-esq` on `SysPackageSchemaData` filtered by `Name` starting with
   `SysModuleReport` (product printables ship as `SysModuleReport_<Name>` / `SysModuleReportTable_<Name>`).

== 2. Configure the rows in the designer ==
- The designer is System Designer -> Report setup, which opens the Printables page (`/0/ClientApp/#/Printables`; a
  printable opens at `#/Printables/<typeId>/<templateId>`). It sets the name, object and type, the
  columns (Set up report data), the table parts (Set up report tables), the two Show flags, and uploads or downloads
  the template. Once columns or table parts exist, the object is locked: clear them to change it.
- MUST configure columns and table parts in the designer whenever a user can open it. MUST NOT hand-edit
  `MacrosSettings` for a printable that already works: every entry carries column UIds, and one stale UId fails the
  report as soon as the template uses that column (`ItemNotFoundException` naming the UId; measured).
- A column's caption is what the template spells. When the user picks columns, tell them which captions the
  template expects, or read the captions back afterwards (step 1.3) before you write fields.
- Rights: the operation `CanManageReports` only shows the Report setup entry. Saving the row and uploading the
  template are entity writes on `SysModuleReport` / `SysModuleReportTable`, and the product grants only read on them
  to All employees (read in source; authoring as a non-administrator was not measured). If a user with
  `CanManageReports` cannot save, the missing piece is edit rights on those objects: tell the user, and grant them
  only after the owner's explicit yes. Both objects are administered by operations (`administratedByOperations`,
  measured on 10.3.1152), so those rights come from system operations: `get-guidance name=entity-operation-access`.

Without a designer (shell only, measured on 10.3.1152): when no user can open the designer and you have an HTTP
client, a printable can be created and filled by API. Use it only then, and say that you did.
1. Column UIds: `clio call-service -e <env> --service-path DataService/json/SyncReply/RuntimeEntitySchemaRequest -b
   '{"Name":"<Object>"}'` (CLI) -> `schema.columns.Items[*].uId` (clio 8.1.0.130, measured). clio has no MCP tool that
   returns column UIds.
2. The row: `odata-create` on `SysModuleReport` with `Caption`, `TypeId` (Word), `SysEntitySchemaId` (the object's
   UId), `ShowInCard` / `ShowInSection`, and `MacrosSettings` with one entry per column:
   `{"caption":"<Caption>","metaPath":"<colUId>[.<colUId>]","metaPathCaption":"<Caption>","aggregationType":"None",
   "dataValueType":"Text"}`. `caption` and `metaPathCaption` are both required. A sum or count of a detail is an
   aggregate entry; a table part's filter and sort live in its own row (`word-printable-patterns`).
3. The template: `upload-printable-template` (clio 8.1.0.168 and later; forms login only). On an older clio, `POST
   /0/rest/WordReportingDesignService/UploadReportTemplate` with the raw .docx as the body, headers `BPMCSRF`,
   `Content-Type: application/octet-stream` and `Content-Range: bytes 0-<length-1>/<length>`, and the query
   `reportId=<templateId>`, `fileId=<new GUID>`, `entitySchemaName=SysReportTemplate`, `columnName=File`,
   `parentColumnName=Id`, `parentColumnValue=<the same fileId>`, `fileName`, `totalFileLength`,
   `additionalParams={"ReportId":"<templateId>"}`. Success is HTTP 201 with `{"success":true}`. Without
   `Content-Range` it answers HTTP 500 with `errorInfo.errorCode` 405 (other errors: `word-printable-troubleshooting`).
   The upload deletes other users' temporary upload rows of the last day: do not run it while someone else uploads.
4. Read it back: download the template and compare the bytes, then generate once (Prove it, below).
The designer opens such a row unchanged; saving it there rewrites `MacrosSettings` in its own format and sets
`SysModule` from the object, and the report still generates (measured).

== 3. Author the template ==
Read `get-guidance name=word-printable-template` before you write or edit a single field. The rules that fail
silently: a field without a switch prints blank; binding is exact and case-sensitive; no space before `[#`;
`[#…#]` template tokens are not process-formula macros.

== 4. Offer it to users ==
- Freedom UI: a button wired to `crt.PrintablesRequest`. In menu mode it lists every Word printable of the data
  source's object, `ShowInCard` ones for a record data source and `ShowInSection` ones for a list. The list is cached
  for the browser session: reload the page after adding or changing a printable. `TypeColumnValue` is ignored.
- Classic UI: the card and section print menus list Word printables found by the type **name** `MS Word`, narrowed
  by `TypeColumnValue`, and cached per object in the browser.
- A condition on WHEN users may print ("only in stage X and only if approved") is not a printable setting: it is the
  visibility of the page's print button (`get-guidance name=business-rules`).
- Every generation reads with the generating user's rights, so a user without read on `SysModuleReport` sees no
  printables, and fields come out blank for columns that user cannot read.

== 5. Ship it in a package ==
The designer and the upload write the environment only; nothing is added to a package. Ship a printable as data
bindings, the way the product ships its own (`SysModuleReport_Invoice` and others). Moving a printable to another
environment IS shipping it: MUST NOT recreate the row on the target with `odata-create` and an upload (the
shell-only route in section 2 builds a printable where no designer exists; it does not move one).
- Bind it with `bind-printable` (clio 8.1.0.168 and later): `package-name`, and `printable-id` (array) or
  `entity-name`. Per entity it saves `SysModuleReport_<Entity>` and `SysModuleReportTable_<Entity>` (key `Id`,
  InstallType 0) with the row, its table parts and the template, every column but `Id` and the report's `Caption`
  force-updated. A re-run adds ids and never drops one. It re-saves the binding's other printables: relay
  `carried-printables` if present.
- Before any save it refuses a package that is not editable (`data-bindings`), a printable bound in another editable
  package or only in non-editable packages the target does not depend on, a schema or column defined only outside its
  dependencies, an unbound module row and an empty or non-.docx template; each refusal names the package.
  `entity-name` skips a printable bound only in non-editable packages; to ship a changed product printable, name it in
  `printable-id` from a package that depends on them. Relay its warnings and its package-dependency difference, failures included (a
  failed save can still add dependencies).
- A refusal is the user's call. A package to depend on: ask first, naming it and the target, even when the request
  named the target; only after the yes run `add-package-dependency` and re-run `bind-printable`. A non-editable target
  cannot carry it: making it editable (`unlock-package`, reinstall, conversion) is never an option, for you or for the
  user to do. Offer a package of the user's own that depends on it. Trust the package a refusal names; MUST NOT infer
  it from binding names.
- Any new package dependency is the user's call: ask before a step that adds one (a print button saved on another
  package's page), and report each one gained.
- Quote each printable's `template-sha256` in full: it proves the stored template (checked against the live one).
  Receipt times are UTC.
- No `bind-printable` (`clio-run` answers unknown tool): tell the user to update clio and stop.
- Refresh: the package export carries the binding's copy as of its last save, not the current `File` (measured). After
  every template upload or column change, re-run `bind-printable` with the same ids (it also binds a new table part)
  or `create-data-binding-db` with `refresh` on each changed binding, or the next install puts the old template back.
- Removal: `delete-data-binding-db` on both bindings (never a live record), then `bind-printable` with the ids to
  keep; targets keep what they have (install never deletes rows). MUST NOT use `remove-data-binding-row-db`: it
  deletes the live printable and leaves its table parts bound.
- The install (`push-pkg`, measured on .NET Framework and .NET 8; more in `word-printable-troubleshooting`):
  - a row that exists takes ONLY the force-update columns: the new template, fields and table parts arrive, and a
    caption edited on the target is kept;
  - an archive whose binding has the same `ModifiedOnUtc` as the installed one applies nothing, forced or not;
  - a product printable bound this way kept the user's template after a product re-install (.NET Framework;
    parallel schema-data installation not measured).
  General rules (force update, `ModifiedOnUtc`, file system mode): `get-guidance name=data-bindings`.
- `MacrosSettings` holds column UIds. A column recreated with a new UId on the target breaks the printable there.

== 6. Prove it ==
- Generate it for a real record and open the file: every field filled, one table row per detail record, images in
  place, PDF when PDF was asked for. By API: `generate-printable` (clio 8.1.0.168 and later). On an older clio, `POST
  /0/rest/ReportService/CreateReport` with `templateId` and `recordId` (other string members empty) returns a key;
  `GET /0/rest/ReportService/GetReportFile/<key>` returns the file once (the key lives in the session and is removed
  on first read; session: step 1.4; measured on 10.3.1152, clio 8.1.0.160). Without an HTTP client, or on an
  OAuth-only environment, ask the user to print it.
- Generate it as a user who will print, not only as an administrator: the generator reads with that user's rights.
  How to do that without that user's password is owned by `word-printable-troubleshooting` (Reproduce first).
- On the target after delivery, download the template before calling the new template delivered.

== Hazards ==
- The type name `MS Word`: Classic print menus, the template design service and process generation find Word
  printables by the lookup's **name**, not its Id. Do not rename it. The product ships translations that do not match
  in some cultures (ar-SA, he-IL, hu-HU, zh-TW); for users in those cultures those paths may find nothing (read in
  source and data; not measured).
- A printable has no record-level history: before overwriting a template or `MacrosSettings`, keep the downloaded
  template and the row you read in step 1.
