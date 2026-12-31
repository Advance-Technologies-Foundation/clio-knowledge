# React to a changed, added or deleted row of a list on a record page

Owns how a Freedom UI **web** record page notices that a row of one of its lists was changed, added or deleted, for
example to recalculate a total kept in the record. `page-schema-handlers` owns handler rules, `shared-client-logic` the
client module, `page-schema-code-architecture` the shape of the code in it.

## Decide first

- The total is only shown, not stored: use `crt.Summaries` above the list. It refreshes itself; write no handler.
- The stored total must be right after every write (an import, an integration, a process, another user): calculate it on
  the server. The page code below runs only in the page the user has open.
- The stored total follows what the user does with the rows on this page: use the handlers below.

## Which request tells the page

| The user | The page handles | Runs for |
|---|---|---|
| saves a row on its own page or mini page, adds a row, deletes one row (`crt.DeleteRecordRequest`) | `crt.HandleModelEventRequest` | `request.modelName` = the list's data source |
| deletes rows with the list's toolbar | `crt.DeleteRecordsRequest`, when `next` returned `true` | `request.dataSourceName` = the list's data source |
| edits rows in the list and presses **Save all** | `crt.SaveRecordsRequest`, when `next` returned a true value | `request.itemsAttributeName` = the list's attribute |
| edits rows in the list and saves the page | `crt.SaveRecordRequest`, when a row had unsaved values before `next` | the list's rows |

The platform sends NO model event for the last three. A delete of one row sends both the event and the delete request,
in either order: `isNewDelete` below keeps the total from being calculated twice. A page whose list is not edited in
place needs only the first two.

These do not work:

- Do NOT react to `crt.LoadDataRequest`. After a change the platform reads the row again with a request that has no
  `scopes`, so it never reaches the page's own handlers.
- Do NOT compare the list with what the page remembers of it (in `crt.HandleViewModelAttributeChangeRequest`). It misses
  rows edited in the list and costs a query for each change of the list attribute.

## The handlers

```javascript
{
    request: "crt.HandleModelEventRequest",
    handler: async (request, next) => {
        const result = await next?.handle(request);
        if (request.modelName === "OrderLinesDS" && await orderTotals.changesTotal(request)) {
            await orderTotals.recalculate(request);
        }
        return result;
    }
},
{
    request: "crt.DeleteRecordsRequest",
    handler: async (request, next) => {
        const deleted = await next?.handle(request);
        if (deleted && request.dataSourceName === "OrderLinesDS" && orderTotals.isNewDelete(request.recordIds)) {
            await orderTotals.recalculate(request);
        }
        return deleted;
    }
},
{
    request: "crt.SaveRecordsRequest",
    handler: async (request, next) => {
        const saved = await next?.handle(request);
        if (saved && request.itemsAttributeName === "OrderLines") {
            await orderTotals.recalculate(request);
        }
        return saved;
    }
},
{
    request: "crt.SaveRecordRequest",
    handler: async (request, next) => {
        const edited = await orderTotals.hasEditedRows(request);
        const saved = await next?.handle(request);
        if (saved && edited) {
            await orderTotals.recalculate(request);
        }
        return saved;
    }
}
```

The client module (`UsrOrderTotals`, imported as `orderTotals`):

```javascript
define("UsrOrderTotals", ["@creatio-devkit/common"], function(sdk) {
    const LINE = "UsrOrderLine", ORDER = "UsrOrder";
    const linesOf = (orderId) => {
        const filter = new sdk.FilterGroup();
        filter.addSchemaColumnFilterWithParameter(sdk.ComparisonType.Equal, "UsrOrder", orderId);
        return filter;
    };
    const byFilter = (value) => [{ type: sdk.ModelParameterType.Filter, value }];

    const deletedRows = new Set();

    // One deleted row sends the event and the delete request, in either order: true for the first of the two.
    // The toolbar deletes by filter and names no rows: always true.
    function isNewDelete(ids) {
        const isNew = !ids?.length || ids.some((id) => !deletedRows.has(id));
        ids?.forEach((id) => deletedRows.add(id));
        return isNew;
    }

    // False for an added row of another order: its event comes too. False for a delete that is already calculated.
    async function changesTotal(request) {
        const { type, payload } = request.modelEvent;
        const ids = (payload?.primaryAttributesValues || []).flat().map((key) => key.value);
        if (type === "delete") {
            return isNewDelete(ids);
        }
        if (type !== "create") {
            return true;
        }
        const filter = linesOf(await request.$context.Id);
        filter.addSchemaColumnInFilterWithParameters(sdk.ComparisonType.Equal, "Id", ids);
        const lines = await sdk.Model.create(LINE);
        return (await lines.load({ attributes: ["Id"], parameters: byFilter(filter) })).length > 0;
    }

    async function hasEditedRows(request) {
        const rows = [...(await request.$context.OrderLines || [])];
        return (await Promise.all(rows.map((row) => row.HasUnsavedData))).some(Boolean);
    }

    async function recalculate(request) {
        const orderId = await request.$context.Id;
        const lines = await sdk.Model.create(LINE);
        const [row] = await lines.load({
            attributes: [{ name: "Total", path: "UsrAmount", type: "function",
                functionConfig: { type: "aggregation", aggregation: sdk.AggregationFunction.Sum, aggregationEval: "all" } }],
            parameters: byFilter(linesOf(orderId))
        });
        const total = row?.Total || 0;
        const orders = await sdk.Model.create(ORDER);
        await orders.update({ UsrTotal: total }, [{ type: "primaryColumnValue", value: orderId }]);
        await request.$context.set("PDS_UsrTotal", total, { silent: true });
    }

    return { changesTotal, isNewDelete, hasEditedRows, recalculate };
});
```

- Always check `modelName`. Writing the total sends the event for the record itself (`PDS`): a handler that answers
  every event calls itself again and again.
- `request.modelEvent.modelId` is NOT the row's `Id`. Take the `Id` from `modelEvent.payload.primaryAttributesValues`.
- Read the total from the database, not from the list: the list holds only the loaded pages of rows.
- `set(..., { silent: true })` shows the total without making the page unsaved.
- Do not reload the list, also not after a client-model update of its rows: the page reads the changed rows again itself.
- Add the error handling of `page-schema-code-architecture` (check the result of `update`, tell the user).

`validate-page` warns `undocumented-platform-api` for `crt.HandleModelEventRequest` and `crt.SaveRecordsRequest`: they are
not in the request catalog, and the platform may change them without notice. For this use no documented request does the
same, so keep them, tell the user about the dependency, and repeat the check below after a platform update.

## Check it live

Open the record, make ONE change as the first action, and compare the total on the page and in the database with the sum
of the rows; then open the record again and compare once more. Repeat for a row changed on its page, added, deleted with
the list's toolbar and, when the list is edited in place, changed there. A total that is right after several changes
proves nothing about each of them.

## Evidence boundary

Tried on Creatio 10.2.959.0 (.NET Framework, MSSQL) in Chrome, 2026-12-31, with this code in a client module. Each trial made
one change and compared the total on the page and in the database with the rows, at once and after opening the record
again. Every total was right and calculated once:

| Change | Trials |
|---|---|
| a row added | 2 |
| a row saved on its page; on its mini page | 1; 1 |
| one row deleted by a button of the page; with the row's menu | 2; 3 |
| deleted with the list's toolbar: one row; two rows; all rows | 2; 2; 1 |
| a row edited in the list: **Save all**; saved with the page | 2; 2 |
| a row added to another record (the total must not change) | 1 |

Seventeen earlier trials had the same steps inside the page's handlers: every total was right there too.

Both approaches under "These do not work" ran beside it: the reload was wrong after each change, the comparison after both
edits in the list. Why the reload never arrives was read in creatio-ui 10.2 (commit `3307c7ad529`).

Not verified, so do not report them as working: a delete where the platform refuses some rows, a sorted list, rows changed
by the server or by another user, other platform versions, mobile pages.
