clio MCP page modification lookup order guide

This is a sub-guide of `page-modification`, split out of `page-modification-field-contract`. It owns how a Freedom UI
page sets the order of a lookup's values in a dropdown. Read it when the user asks for a business order of those
values (ranges, stages, priorities) instead of by name. How the combobox binds its column is
`page-modification-field-contract`.

Lookup: order of the dropdown values
- A dropdown lists the lookup's values by its display column (`Name`) unless the page sets another order. For a
  business order (ranges such as 2-4, 5-10, 11-20; stages; priorities), sort by a lookup column that holds it, usually
  an Integer `Position`. A lookup without such a column needs one first (a schema change, `app-modeling`), and a value
  for each record.
- Set the order the way the Page Designer does: declare `<control attribute>_List` in `viewModelConfigDiff`, where
  `<control attribute>` is the attribute the combobox's `control` binds (`$EmployeesNumber` -> `EmployeesNumber_List`):
  `{"operation":"merge","path":["attributes"],"values":{"EmployeesNumber_List":{"isCollection":true,"modelConfig":{"sortingConfig":{"default":[{"columnName":"Position","direction":"asc"}]}}}}}`.
  The combobox gets no `items`: the platform builds the list attribute and its data source from the control
  attribute and keeps this sort. A combobox the body inserts takes the same attribute in the same body, next to its
  control attribute.
- You MUST NOT build the list yourself: a collection attribute of your own whose `modelConfig.path` names a
  `crt.EntityDataSource` you declare, bound through the combobox's `items`. Tested shape: the data source with
  `scope: "viewElement"` and the lookup's columns, the combobox inserted beside the page's own field for the same
  column. The save succeeds, but the page no longer renders: the work area stays empty and the console shows
  `Cannot read properties of undefined (reading 'embeddedModel')`.
- Check the order in a browser session that has not opened the page before: open the dropdown and compare it with
  the column. When the order did not change, stop and tell the user that this site does not take the setting; do
  not fall back to a list of your own.
- Evidence: Creatio build 10.3.1119 (core 10.2.1119.0, .NET 10, PostgreSQL), 2026-12-18, `Accounts_FormPage`,
  lookup `AccountEmployeesNumber` with its `Position` column. The page's own "No. of employees" listed 101-200, 11-20,
  2-4, ... Private entrepreneur. After an `update-page` save of the merge above it listed Private entrepreneur, 2-4,
  5-10, ... More than 1000. A combobox inserted by an `append` body with its control attribute and its `_List` in
  that body listed the same order, while the page's own field beside it stayed alphabetical. The own-collection shape
  left the page empty with that error, after a reload too, and the page rendered again once the body was removed.
  Earlier Creatio versions were not checked.
