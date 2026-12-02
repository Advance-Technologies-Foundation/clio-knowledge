clio MCP word-printable-patterns guide — no-code patterns and limits for a business document

Scope
This guide owns the shapes that turn a business requirement into an MS Word printable WITHOUT a custom converter:
aggregate columns, table part filters and sort, conditional blocks, pictures from an image lookup, and the limits of
the generator (one record per report, no pivot, file name). The rows and shipping are owned by
`get-guidance name=word-printable`; fields, tokens and converters by `get-guidance name=word-printable-template`;
failures by `get-guidance name=word-printable-troubleshooting`. Read `word-printable` and `word-printable-template`
first.

Applicability: built through the shell-only route of `word-printable` on Creatio 10.3.1200 .NET Framework / MSSQL
(2026-11-30) and on 10.3.1152 (2026-12-01), each generated and its `word/document.xml` read. Creatio 8.x is not
verified. Try a pattern here before you propose a converter: a converter costs a compile and a developer.

== Table part filter ==
`SysModuleReportTable.FilterSettings` is a serialized `Terrasoft.FilterGroup`; its items narrow the table part's
records, and an empty group takes all. A filter "the column `UsrOrder` is less than or equal to 3" (measured):
{"className":"Terrasoft.FilterGroup","logicalOperation":0,"isEnabled":true,"filterType":6,"key":"",
 "items":{"f0":{"className":"Terrasoft.CompareFilter","filterType":1,"comparisonType":6,"isEnabled":true,
  "trimDateTimeParameterToDate":false,
  "leftExpression":{"className":"Terrasoft.ColumnExpression","expressionType":0,"columnPath":"UsrOrder"},
  "rightExpression":{"className":"Terrasoft.ParameterExpression","expressionType":2,
   "parameter":{"className":"Terrasoft.Parameter","dataValueType":4,"value":3}}}}}
`comparisonType` and `dataValueType` take the frontend filter values (`get-guidance name=esq-filters-frontend`).

== Table part sort ==
Without a sort a table part's query has no ORDER BY, so its rows come in whatever order the database returns.
To sort, add `"sort":"Ascending"` or `"sort":"Descending"` to that column's entry in the table part's
`MacrosSettings`; several sorted columns apply in the order of the entries (measured on 10.3.1152: three
communication rows printed descending, then ascending). The column must also be printed by the template: the sort is
attached to the query column the template's field asks for (read in source). Keys such as `orderDirection` or
`orderPosition` are not read (measured on 10.3.1200).

== Patterns ==
| Requirement | Shape (measured on 10.3.1200 unless noted) |
|---|---|
| Max N records ("up to 10 photos") | a position column on the detail and a table part filter "position <= N"; there is no row-limit setting |
| A deterministic "first" record for a field outside a table | a table part filtered to exactly one row (for example "order = 1"); pass 3 then takes that row instead of an arbitrary one |
| A block shown only when a lookup is filled ("this request replaces «Replaced.Number»") | a table part on the lookup's TARGET object (the printable's own object when the lookup points to it): `ReferenceColumn` = the target's `Id`, `ObjectColumnPath` = the lookup column on the printable's object, `IsEmptyTableHide` on (measured on 10.3.1152: Contact printable, table part on Account, `Account.Id` / `Contact.Account`); a one-cell Word table holds the text, and its `<TableCaption>.<Caption>` fields read the looked-up record. Empty lookup, no row, no block |
| A heading that disappears with its list | put the heading in the FIRST row of the table part's Word table; `IsEmptyTableHide` removes heading and rows together |
| One of two values (a company or a person, by client type) | two fields side by side; only the one filled for the record prints |
| An image from an image lookup (`Contact.Photo`, `Account.AccountLogo`) | the lookup itself prints its file name. Bind a picture to the path `<lookupColumnUId>.<SysImage.Data UId>`, `dataValueType` `Binary` (caption for example `Photo.Data`); it prints the image |
| A picture per detail row (visit photos) | a picture named `<TableCaption>.<Caption>` in the table row, bound to the `Data` column of a file detail; one picture per row; with the filter above, 10 of 12 photos printed |
| Totals of related records with no table ("orders this year / last year / count") | aggregate columns, below |
| A multi-line text with one item per line | a multi-line text column prints with its line breaks |

== Aggregate columns ==
A `MacrosSettings` entry on the printable itself can sum or count a detail, with a filter, and print it as one field
(measured on 10.3.1200; the product Quotation printable uses this shape for "Total amount", read on 10.3.1152):
{"caption":"Orders this year","metaPath":"[<detailSchemaUId>:<detailLinkColumnUId>].<detailColumnUId>",
 "metaPathCaption":"Orders this year","aggregationType":"Sum","dataValueType":"Float",
 "subFilters":"<a serialized Terrasoft.FilterGroup with \"rootSchemaName\":\"<DetailSchema>\">"}
- `aggregationType`: `Sum` and `Count` measured; `None` is a plain column.
- `<detailLinkColumnUId>` is the detail's lookup column that points to the printable's object.
- `subFilters` filters the detail rows before the aggregation; an empty group takes all. Two entries on the same
  column with different filters give two sums.
- Format the number with `NumberDigit` or a converter (`word-printable-template`).

== Limits ==
- One report is one record. `ReportService.CreateReportsList` returns one key, so one file, per record (read in
  source, 2 files measured). For one document over several records, make the printable on their common parent (the
  account) with a table part of the records; the details of each record cannot be nested inside it. One file or one
  archive for many records needs code.
- No pivot: a table part clones ROWS only. Years or visits as COLUMNS need fixed columns per period (one field or one
  filtered aggregate each) or a converter.
- One table part per Word table (`word-printable-template`, Detail tables): two lists need two tables.
- The downloaded file is named after `SysModuleReport.Caption` (measured); `CreateReport` has no file-name parameter
  (read in source).
  A name from the record is possible only when a process attaches the file: `fileNameSuffixColumn` of the Process file
  element (`get-guidance name=process-files-report`).
- Field-level conditions ("☐ if the value is X, else No aplica"), today's date, the printing user, dates and amounts in
  words in other languages, and money with thousands separators need a converter today: there is no built-in token
  for them. Write one generic converter with several tokens and compile once for all printables that need it.
