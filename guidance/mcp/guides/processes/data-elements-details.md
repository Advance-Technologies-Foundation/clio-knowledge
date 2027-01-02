clio MCP process-data-elements-details guide — the run-time evidence for a Read data column as a source, and how describe reads such values back

A details article of the process guide set, reached through `process-data-elements`, which points here; a build starts at `process-digest`.
This article is the authoritative owner of the RUN-TIME EVIDENCE behind a column of a Read data record
used as a value source (the end-to-end run, the UId token measured in an `expression` mapping and a
Formula body, and the modify-path condition run), of HOW the server resolves such a source, of why a
record trigger is a signal start, of how to check that a page shows a column, and of how
`describe-business-process mode=full` reads back a column source and a Modify data value the write path would
refuse. Split out of `process-data-elements`, which keeps the record triggers, the Modify data block,
every form, refusal, version gate and MUST, and the read-back-proves-authoring-not-routing rule; read
that first. Nothing here relaxes a rule stated there.

== Trigger a process on a record event — why a signal start ==
`process-data-elements` makes a record-event process START with a Signal start element, not a page
save handler. The signal start is the platform-native, declarative trigger.

== Can the user see the column? — how to check ==
1. The page. `get-related-page-addon` of the object (`package-name`: the package of the process) returns a set. For a value
   that a process started by `added` reads: the entry with `isAdd`, or the `isDefault` one when there is none. For
   `modified`, and for a column that gets the answer: the `isDefault` entry. Several roles or types: the one the request is
   about. No entries: take the record page from `list-pages`. Records edited in a list (order lines): also that list on the
   page of the parent record.
2. Where to look. `get-page`, then its `bundle.json` (`files.bundleFile`), not `body.js`, which holds one layer only. The
   column is on the page when an attribute has the path `<data source>.<Column>` and a control is bound to it. The data
   source of the page is mostly `PDS`, but not always (`primaryDataSourceName` in `modelConfig`); a list has its own.
   Then look at `visible` of the control and of every container above it. `false` or a bound value: people see the field
   only under a condition, or never. Find the condition with `read-page-business-rules` and in the page handlers, compare
   it with the records that the process works on, and tell the user when people will not see the column.
3. Shown without such a path. These components show columns themselves. They show ONE record, the one in `referenceColumn`
   (`crt.CommunicationOptions`: `masterRecordColumnValue`). When it is the record of the page (an attribute with the path
   `<data source>.Id`, mostly `$Id`), its columns below count as shown: do not offer a second field. When it is a lookup,
   the component shows the linked contact or account, read-only, and says nothing about the columns of this object: the
   contact profile on a lead page does not show `Email` or `Country` of the lead.
   - `crt.ContactCompactProfile`: the full name, country; people fill in the parts of the name and the birth date.
   - `crt.AccountCompactProfile`: country; people fill in the name and the alternative name.
   - Both profiles use `City` only to show the local time there, so `City` itself is not shown.
   - `crt.CommunicationOptions`: e-mail, phones, web.
   - The list of addresses of this record: the address.
   With `readonly: true` people see the values and cannot fill them in.
   `crt.EntityStageProgressBar` is different: it shows and changes the stage column of the object of the page, for example
   `Status` of `Order` and of `Case`, `Stage` of `Opportunity`, `QualifyStatus` of `Lead`.
4. A Classic page, or still in doubt: ask the user whether the field is there. Do not say that it is missing.
Measured on 2 January 2027, Creatio 10.2.1214 (.NET Framework): `get-related-page-addon` of `Account` returned the same four
pages for the packages `Custom` and `CrtCustomer360App`; `Accounts_FormPage` has `PDS.AlternativeName` but no `Code` and no
`Notes`, both columns of the object, and no `PDS.Name`, which its profile component shows. Its control of
`PDS.LeadConversionScore` has `visible: false`; a page business rule shows it only for one account type.

== A column of a Read data record as a source — how it resolves ==
The server resolves a column source (`sourceElement` + `sourceColumn`) on the read object, type-checks it
against the target and writes the platform's three-segment meta path, so there are no UIds to find.

== A column of a Read data record as a source — evidence ==
- Verified at run time on Creatio 10.1.37 (.NET Framework, MSSQL), CrtProcessBuilder 1.6.6.27, 2026-09-25: one
  create call built signalStart (Contact added) -> readData (Id = RecordId) -> exclusiveGateway on
  `[#ReadContact.ResultEntity.DoNotUseCall#] == false` -> Perform task with `OwnerId` <- `sourceColumn: "Owner"`.
  A contact with `DoNotUseCall = false` ran the call branch and its Activity got the contact's owner (not the
  process starter); one with `true` ran the fallback.
- The UId form of a column reference, which the MODIFY path uses (`process-data-elements` states its spelling
  and checks), was measured in a raw `expression` mapping onto a process parameter and in a Formula body: that
  UId token (in its prefix-less form) delivered a Text (`Contact.Name`) and a Lookup (`Contact.Account`) column at run time
  (Creatio 10.1.37, .NET Framework, MSSQL; CrtProcessBuilder 1.6.6.22; 2026-09-24).
- A modify-path condition written by name was described and run with a matching and a non-matching record,
  for `Contact.DoNotUseCall` true/false, on Creatio 10.1.585 (.NET 8, PostgreSQL), clio 8.1.0.131, CrtProcessBuilder 1.6.2.24; 2026-09-21.

== A column of a Read data record as a source — read-back ==
`describe-business-process` reports such a value's `sourceElement` / `sourceElementParameter` /
`sourceColumn` beside the raw `value`, only when those names would re-apply to the identical value
(same spelling, a fitting type, a loaded column).

== Modify data element (changeData) — read-back of a value the write path would refuse ==
When `describe-business-process mode=full` reads a `changeData` block back, a stored value the write path would refuse —
a non-text or empty constant, or a binding that fails the type check — reads back as its COLUMN ALONE rather
than as something you cannot write back, and any other formula comes back as its raw `[#…#]` in `expression`.
