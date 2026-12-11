clio MCP word-printable-troubleshooting guide — an MS Word printable fails, prints blank or wrong

Scope
This guide owns diagnosing an MS Word printable: where the error is recorded, the symptom-to-cause table, and the
settings and features that change generation. What a printable is and how it ships: `get-guidance name=word-printable`.
Template, field and converter rules: `get-guidance name=word-printable-template`. A printable generated from a business
process: `get-guidance name=process-files-report` first.

Applicability: read in the configuration source of Creatio 10.2.444 and 10.3.1152 and measured on a 10.3.1152 .NET
Framework / MSSQL environment. Creatio 8.x is not verified.

== Reproduce first ==
MUST reproduce with one record, AS the user who reported it (the generator reads with that user's rights), before
naming a cause, and keep the generated file. Reproduce without that user's password: ask the user to print the record and
share the file, or use an existing test user with the same roles; creating a user or giving one roles needs the owner's explicit
yes. MUST NOT ask for, reset or use another user's password. Unzip the file and read `word/document.xml`: an empty `w:fldSimple` where a value was expected is a field
the generator saw and could not fill; an untouched field with its placeholder is a field it never recognised.
A cause read only from the data (a record count, a flag, a column) is a hypothesis until a reproduction run in this
task, and its log lines, confirm it; log lines of earlier runs do not confirm a cause. With `EnableMSWordLog` on, the
run writes the count.
MUST generate the report BEFORE answering, even when the data already shows the cause: generating only reads (it
changes no record, setting or template), so it needs no yes. Do not offer it as a next step; an answer without a
generated file in this task names a hypothesis and says so.
How to run it by API: generate as in Prove it of `word-printable` (session and cookies in its step 1.4), then unzip
the file and read `word/document.xml`. On an OAuth-only environment there is no scripted session: ask the user to
print the record and share the file; MUST NOT look for a password. A scripted session is the account clio is registered
with: when you cannot run as the reporting user, run it anyway and say which account ran. A template, macro or
table-part filter cause reproduces as any user; only a rights cause needs that user's roles. For a table that prints
one empty row or is missing, the proof is that run's `Count of records for table part with Entity <TableCaption> is 0`
line (trace below; creating the feature changes the environment, so ask first), or, with no host log, the generated
file (the empty row, or no table) plus the detail records counted as an administrator (Symptoms).

== Where the error is ==
- A failed generation returns to the caller (a page shows an error; `ReportService/CreateReport` answers HTTP 400)
  and the exception is written to `Error.log` of the day's log folder (`%TEMP%\Creatio\<site>\0\Log\<yyyy_MM_dd>` on
  an on-site .NET Framework host). Read the exception and the name it gives (a column UId, a converter, a record Id).
  Generator errors do NOT go to `MSWordLog.log` (measured).
- `MSWordLog.log` is a trace, not an error log (verified on 10.2.444 and 10.3.1152 source and on a 10.3.1152 run;
  earlier versions unknown, an 8.2.3 boundary from another source was not verified: an empty or missing file there
  proves nothing). Create feature `EnableMSWordLog` (it is
  not shipped) and turn it on;
  a run then writes `Start generating report for template …` and `Finish generating report …`, and for each table
  part `Count of records for table part with Entity <TableCaption> is <n>` (all measured); image load failures are
  logged there too. A Start line with no Finish line means the run failed: read `Error.log` for the reason. A count
  of 0 means the table part query found no record the generating user can read. Turn the feature off again
  afterwards.
- On Creatio cloud there is no file to read: the logs go to the database log appender. Ask whoever operates the
  environment for the error entry.
- `Error.log` and the `MSWordLog` trace are files on the HOST. On a shared stand you often cannot read them, and the
  HTTP 400 answer carries no reason or error id. Say so early, ask the operator for the entry, and meanwhile narrow it
  down without a log, on a copy of the printable if users print this one now: keep a copy of the template, then
  upload a copy with one group removed at a time (pictures,
  header and footer content, macro fields, table parts) and generate once per copy; the group whose removal makes it
  generate holds the cause. Restore the kept template afterwards.

== Symptoms ==
| Symptom | Cause | Fix |
|---|---|---|
| `ItemNotFoundException` naming a column UId | a stale UId in `MacrosSettings` (any segment of a path), only when the template uses that column (measured) | re-pick the column in the designer, or remove the field |
| `ItemNotFoundException` naming the printable's Id | the row is missing on this environment, or the user cannot read `SysModuleReport` | check the row; for rights, see Rights below |
| `NullReferenceException` in `ExpressionConverterHelper.CreateExpressionConverter` | a converter that is not a top-level class in `Terrasoft.Configuration` (measured) | fix the namespace |
| `NullReferenceException` in `WordFieldUtility.FillWordFieldsInElement` | a converter returned `null` (measured), or a hand-written `MacrosSettings` entry lacks `caption` / `metaPathCaption` | return `""`; restore both keys |
| `ArgumentException` "An item with the same key has already been added" in `WordReportGenerator.AddColumnToEntitySchemaQuery` | a `<Caption> [#Token#]` field (a space before `[#`) after a bare `<Caption>` field (measured) | remove the space |
| `NullReferenceException` when printing several records | a list or filter generation with a missing template Id | pass a `templateId` from `list-printables` |
| error opening the template | `File` is empty or not a .docx | upload a .docx |
| HTTP 400 with no reason, and the template has a picture in a header or footer | the same picture name in a header and in the body (measured on 10.3.1200) | rename or remove the header picture; pictures bind in the body only (`word-printable-template`, Images) |
| a field prints nothing | no switch after the name; a caption that does not match exactly (case included); a space before `[#`; an unknown or mis-cased token first in a chain; a detail field with no records | compare the field with `GetWordReportSettings` captions and the token with the converter's attribute |
| a field stays a field with its placeholder | lower-case `mergefield`; a nested field; a field split by tracked changes, a hyperlink or a content control | re-insert it through the add-in or Insert -> Field |
| a table is missing from the document | `IsEmptyTableHide` is on and the table part found no record the user can read | as the row below; if 0 records is right, the hidden table is the configured behaviour |
| a table prints one empty template row | its table part found no record the user can read: the trace counts 0 (measured) | count the detail records as an administrator; if they exist, see Rights below |
| a field ignores the second macro | an unknown token later in a chain passes the value through | fix the token name |
| a macro argument is lost | the argument is only the second non-empty pipe-separated segment | use one segment; split values with another separator |
| values blank for a user, filled for an administrator | the generator reads the record, its joins and the table parts with the user's rights | name the objects and columns the user cannot read; see Rights below |
| table rows duplicated or growing | two table parts in one Word table, or a static picture in a field row | one table part per table; move pictures out of field rows |
| a detail value outside a table is wrong | pass 3 takes an arbitrary first record | put it in a table, filter the table part to one record, or set `DisableFillingTableFieldsOutsideTables` |
| an image does not print | its name does not equal a column caption; the column is an image LOOKUP (gives text); the value is empty (the picture is removed) | bind a binary column; rename the picture; check the value |
| an image is distorted | it is resized to its own pixel size and DPI | set `IgnorePictureAspectRatio` |
| PDF asked for, .docx delivered | no package binds `IPdfConverter` (synchronous paths fall back silently); in Classic with `AsyncPdfReportGeneration`, the FileConverter service (`ConvertServiceUrl`) | install a converter package, or fix the converter service |
| numbers misread by `NumberDigit` or a converter | `ReportDecimalSeparator` differs from the culture's separator | align them, or parse with an explicit culture |
| a converter works from a page and fails from a process | no HTTP context in the process run | null-check the context and fall back |
| a new converter has no effect | the package compile did not finish; it is not picked up yet (minutes, or a restart, on 10.3.1200); or another type already claimed the token | check the compile; generate again after a few minutes; search the packages for the token |
| the printable is missing from a Freedom page | the page has no button wired to `crt.PrintablesRequest` (the product Contact page has none, measured); the browser-session cache; the `ShowInCard` / `ShowInSection` flags (product printables ship with both off); or no read on `SysModuleReport` | add the button (Offer it to users in `word-printable`); reload; check the flags; for rights, see Rights below |
| missing from a Classic menu, or template download / upload fails with error code 404 | the `MS Word` type name was renamed, or the user's culture has a non-matching translation of it, or `TypeColumnValue` excludes the record | restore the name; clear or correct `TypeColumnValue` |
| writing the template through OData (`PUT odata/SysModuleReport(<id>)/File`) answers HTTP 400 "The [jar,apk] file extension is forbidden by security settings" | OData checks only the content, with no file name; a .docx is a zip, so its bytes also read as jar and apk, which `FileExtensionsDenyList` forbids (measured). The UI upload names the file and passes | use `upload-printable-template`; never write `SysModuleReport.File` through OData, and never edit `FileExtensionsDenyList` to get past it |
| the upload answers HTTP 500 with error code 405, or `upload-printable-template` says the environment could not save the template | the platform answers 405 for any failure of the save: most often the user has no right to change printables (measured with a non-administrator); for a hand-written upload also no `Content-Range` header, or `parentColumnValue` holding the printable id instead of the `fileId` with `additionalParams` missing (measured) | ask the user to upload it as a system administrator; MUST NOT change any user's rights, switch to another environment or login, or ask for credentials to get past it; otherwise use `upload-printable-template` (clio 8.1.0.168 and later), or send the header and the query of section 2 of `word-printable` |
| `bind-printable` refuses: "The Maintainer system setting could not be read" | the user has no system administrator rights, which binding a printable into a package needs | tell the user and ask them to run it as a system administrator; MUST NOT change any user's rights, switch to another environment or login, or ask for credentials to get past it |
| `generate-printable` refuses: "Record … was not found in '<entity>'" (an older clio wrote a document with every field blank) | the record does not exist, belongs to another entity, or the user cannot read it | pass a record of the printable's entity; for rights, see Rights below |
| `create-data-binding-db` on `SysModuleReport` warns "does not carry binary column(s) 'File'" | the binding was saved without the template column, so the package ships no template | bind the printable with `bind-printable` instead |
| any other upload failure (HTTP 500) | the reason is in the body's `errorInfo.errorCode`, not the status: 404 = row missing or not found as MS Word; a file over system setting `FileImportMaxFileSize` (MB) | read the body; fix the row, or shrink the file |
| the install reports success and the target printable did not change | the target's binding was edited locally: skipped with the warning `Unable to install SchemaData "<name>" … the element has been modified locally`; or the archive's binding has the same `ModifiedOnUtc` as the installed one | re-bind on the source and install again; on the target, find the local edit before overwriting it |
| a new printable on the target lacks a field or its caption | a missing row is inserted with every bound column and the template byte for byte (base64 in `data.json`, `Caption` in the binding's `Localization` files, measured), so the column was not bound | re-run `bind-printable` on the source and install again |
| the target still prints the old template | the binding does not force-update `File`; its `ModifiedOnUtc` did not change; the binding was not refreshed after the upload, so it carries the old copy; or the target edited the binding locally and the install skipped it | re-run `bind-printable` after the upload and install again (Ship it in a package in `get-guidance name=word-printable`); download the template on the target to confirm |
| the printable arrived on the target without its template | the binding has no `File`: clio 8.1.0.167 and earlier drop it from a `create-data-binding-db` save with no warning | bind it with `bind-printable` (Ship it in a package in `word-printable`) and install again |
| the printable arrived without its type or object | the binding lacks `Type` / `SysEntitySchema` (or `SysModule`): it was bound with a partial column list | bind it with `bind-printable`, which binds the full column list, and install again |

== Rights ==
A field that is blank only for some users is often the access model working as intended. MUST NOT widen object,
column or record rights to make a printable fill: report which objects and columns the user cannot read, ask the
owner whether that user should see them, and change rights only after an explicit yes. The owners: `object-rights`
(an object), `column-rights` (a column), `record-rights` (a record); `entity-operation-access` for an object
administered by operations, such as `SysModuleReport` itself.

== Settings and features that change generation ==
| Name | Kind | Effect |
|---|---|---|
| `Use7xFiltersForWordReports` | feature, shipped on | `MacrosSettings` / `FilterSettings` are authoritative; off, the legacy `MacrosList` is read |
| `EnableMSWordLog` | feature, not shipped | the trace in `MSWordLog.log`: start, finish, records per table part |
| `DisableUnusedFieldsRemoval` | feature | keeps the placeholder of an empty bound picture |
| `DisableFillingTableFieldsOutsideTables` | system setting, Boolean, not shipped | turns pass 3 off |
| `IgnorePictureAspectRatio` | system setting | keeps the template's picture size |
| `ReportDecimalSeparator` | system setting | decimal separator in values |
| `MoneyFieldDisplayPrecision` | system setting | rounding of two-decimal money values |
| `FileImportMaxFileSize` | system setting | template upload limit, MB |
| `AsyncPdfReportGeneration` | feature | Classic UI generates PDF through the FileConverter service |
