# Freedom UI page code architecture

Owns the shape of the JavaScript a Freedom UI **web** page runs: what a handler holds and what goes into a client
module, which requests a page defines, how it reads and writes data, how it treats a failure, how it reads operation
rights and how it sets a lock or permission flag. Read it before writing a handler that does more than one short step.
Other guides own the mechanics, and this one does not restate them:

- `page-schema-handlers`: the handler API and the `next` chain (every handler returns the result of
  `next?.handle(request)`), and `page-schema-handlers-context` for page state in a handler.
- `shared-client-logic`: creating, importing (`SCHEMA_DEPS` / `SCHEMA_ARGS`) and saving a client module, and
  why code never goes into the page factory body.
- `page-schema-handlers-dispatch`: dispatching a request, and `crt.ShowDialogRequest` for any message to the user.
- `page-schema-creatio-devkit-common`: the `@creatio-devkit/common` API (`sdk.Model`, `sdk.RightsService`).
- `esq`: the aggregation column and its enums; `related-list`: scoping a list on the page.

Mobile page bodies are not AMD web pages; follow `mobile-page-modification` for those.

## 1. A platform handler only routes

A `crt.*` handler (`crt.HandleViewModelInitRequest`, `crt.HandleViewModelAttributeChangeRequest`,
`crt.SaveRecordRequest`, ...) holds the condition it reacts to, the `next` call and a call into a module function.
It holds no business logic and declares no functions of its own. A handler that grows long or nests functions
is doing a module's work: move each piece into a module function named for what it does.

Several handlers on the same request are legal, and all of them run in the order the schema lists them. Give
each feature its own handler instead of merging a second feature into an existing one.

## 2. The logic lives in a client module

- A page whose handlers do more than route SHOULD keep that logic in a client module of its own, imported
  through `SCHEMA_DEPS` / `SCHEMA_ARGS` (`shared-client-logic` has the steps). A one-line handler needs none.
- Code that two pages use MUST live in ONE shared module that both import: a helper, a constant, a record id,
  a status list. Code that does what another module's code does with another value (another entity, column
  or page name) is the same code: make the value a parameter and keep one function.
- A module function receives what it needs: `request.$context`, and `request.scopes` when it dispatches a
  request. A module keeps no page or record state in module-level variables.
- Export only what a page or another module calls.

## 3. Custom requests only for what the page fires

Define a custom request (`<namespace>.<Name>Request`, named by `page-schema-handlers`, "Custom namespace") only
where the page itself fires one: a button's or menu item's `clicked`, or one component calling another. Its
handler follows rule 1. Do not wrap a plain function call in a custom request to give it a name; call the
module function.

## 4. Reads

- Independent reads run together with `Promise.all`; await in sequence only when a read needs the result of
  the one before it.
- A value reachable through a path of the page's data source (`PDS.Account.Owner`) is read from the page
  model, not loaded with a second request.
- A list is scoped declaratively (`dependencies` or a filter on its data source, `related-list`), never by
  filtering rows in a handler.
- A total (sum, count, minimum, maximum) over records is ONE aggregate query, never a loop that pages through
  rows and adds them up in the browser: such a loop reads every row on every call and grows with the data.
  Recalculate a total when a record it counts changes (saved, deleted), not on every list load or page open.

## 5. Writes report their outcome

A module function that writes (an insert, an update, a delete, a system setting, a process start) returns an
outcome its caller checks: `true` / `false`, or `{ success, ... }`. The caller tells the USER about a failure
with a dialog or notification whose text is a localizable string, never only the console.

- A step after a successful main write that fails (a recalculated total, a log row, a reload) is reported
  too: "Posted, but the contract amount was not recalculated". A silent failure leaves stale data that looks
  correct.
- A bulk action over selected records goes on past a failed record, counts the failures and reports how many
  of how many failed; then it reloads the list once.

## 6. A catch keeps the error

A `catch` rethrows the error, shows it to the user, or logs it together with the fallback it returns
(`catch (e) { console.error(e); return { success: false }; }`). An empty catch, or one that only logs and goes on as
if nothing failed, hides the failure; one that returns a fallback without the error leaves nobody able to tell why.

## 7. Operation rights are read in one batch

Read every operation right the page needs once, when it opens, with one call
(`new sdk.RightsService().getCanExecuteOperations(["<Code1>", "<Code2>"])`, which answers an array in the same
order), and keep the answers in page attributes. One `getCanExecuteOperation` per right, or a rights helper
called from several handlers, asks the server once per call.

## 8. Lock and permission flags fail closed

A flag that locks fields, hides an action or grants an operation (`CanEditFields`, `IsReadOnly`, `CanApprove`)
starts at its RESTRICTIVE value and becomes permissive only after a check returns a clear positive answer. When
the check throws, is denied or returns nothing (no record, no right to read it, an empty response), the flag
stays restrictive and the page tells the user why. A failed read must never leave a page editable. Other reads
(a tooltip, a counter, a default value) may fail without locking anything. Such a flag is presentation only:
the data itself is protected by object or column permissions or a back-end check (`page-schema-handlers-context`).

A `readonly` bound to an attribute in the view config is fragile in the Designer: a Read-only edit of the element
writes a fixed value over it (`page-modification-overview`, "What survives an Interface Designer save").

## Example

The page routes; its module holds the logic. Placeholders in angle brackets are yours to fill; the page's other
sections are left out.

```javascript
define("UsrOrder_FormPage", /**SCHEMA_DEPS*/["UsrOrderPageModule"]/**SCHEMA_DEPS*/,
    function/**SCHEMA_ARGS*/(orderPage)/**SCHEMA_ARGS*/ {
        return {
            viewModelConfigDiff: /**SCHEMA_VIEW_MODEL_CONFIG_DIFF*/[
                {
                    "operation": "merge",
                    "path": ["attributes"],
                    "values": {
                        "CanEditFields": { "value": false },
                        "CanApprove": { "value": false },
                        "OrderTotal": { "value": 0 },
                        "OpenLineCount": { "value": 0 }
                    }
                }
            ]/**SCHEMA_VIEW_MODEL_CONFIG_DIFF*/,
            handlers: /**SCHEMA_HANDLERS*/[
                {
                    request: "crt.HandleViewModelInitRequest",
                    handler: async (request, next) => {
                        const result = await next?.handle(request);
                        await orderPage.readRights(request);
                        return result;
                    }
                },
                {
                    request: "crt.HandleViewModelAttributeChangeRequest",
                    handler: async (request, next) => {
                        if (request.attributeName !== "PDS_UsrStatus") {
                            return next?.handle(request);
                        }
                        const result = await next?.handle(request);
                        await orderPage.refreshOrder(request);
                        return result;
                    }
                },
                {
                    request: "usr.CloseOpenLinesRequest",
                    handler: async (request, next) => {
                        await orderPage.closeOpenLines(request);
                        return next?.handle(request);
                    }
                }
            ]/**SCHEMA_HANDLERS*/
        };
    });
```

```javascript
define("UsrOrderPageModule", ["@creatio-devkit/common"], function(sdk) {
    const EDITABLE_STATUSES = Object.freeze(["<DraftStatusId>", "<ReviewStatusId>"]);
    const OPEN_LINE_STATUS = "<OpenLineStatusId>";
    const CLOSED_LINE_STATUS = "<ClosedLineStatusId>";
    const OPERATIONS = Object.freeze(["UsrCanEditOrders", "UsrCanApproveOrders"]);

    async function showMessage(request, key) {
        const message = await request.$context.Resources.Strings[key];
        await sdk.HandlerChainService.instance.process({
            type: "crt.ShowDialogRequest",
            dialogConfig: { data: { message, actions: [{ key: "ok", config: { color: "primary", caption: "OK" } }] } },
            $context: request.$context,
            scopes: [...request.scopes]
        });
    }

    function lineFilter(orderId) {
        const filters = new sdk.FilterGroup();
        filters.addSchemaColumnFilterWithParameter(sdk.ComparisonType.Equal, "UsrOrder", orderId);
        return filters;
    }

    // Rule 4: one aggregate query per total; the server does the counting.
    async function aggregateLines(orderId, path, aggregation) {
        const model = await sdk.Model.create("UsrOrderLine");
        const rows = await model.load({
            attributes: [{
                name: "Value",
                path,
                type: "function",
                functionConfig: { type: "aggregation", aggregation, aggregationEval: "all" }
            }],
            parameters: [{ type: sdk.ModelParameterType.Filter, value: lineFilter(orderId) }]
        });
        return rows[0]?.Value ?? 0;
    }

    // Rules 7 and 8: every right in one call; a flag turns permissive only on a clear yes.
    async function readRights(request) {
        const $context = request.$context;
        try {
            const [canEdit, canApprove] = await new sdk.RightsService().getCanExecuteOperations(OPERATIONS);
            $context.UsrCanEditOrders = canEdit === true;
            $context.CanApprove = canApprove === true;
        } catch (error) {
            await showMessage(request, "UsrRightsCheckFailed");
        }
    }

    // Rules 4 and 8: independent reads together; the lock stays closed unless status and right allow editing.
    async function refreshOrder(request) {
        const $context = request.$context;
        const orderId = await $context.Id;
        const status = await $context.PDS_UsrStatus;
        $context.CanEditFields = false;
        try {
            const [total, openLines] = await Promise.all([
                aggregateLines(orderId, "UsrAmount", sdk.AggregationFunction.Sum),
                aggregateLines(orderId, "Id", sdk.AggregationFunction.Count)
            ]);
            $context.OrderTotal = total;
            $context.OpenLineCount = openLines;
            $context.CanEditFields = (await $context.UsrCanEditOrders) === true
                && EDITABLE_STATUSES.includes(status?.value);
        } catch (error) {
            await showMessage(request, "UsrOrderCheckFailed");
        }
    }

    // Rules 5 and 6: each failure is counted and logged, the user is told, the caller gets the outcome.
    async function closeOpenLines(request) {
        const orderId = await request.$context.Id;
        const model = await sdk.Model.create("UsrOrderLine");
        const filters = lineFilter(orderId);
        filters.addSchemaColumnFilterWithParameter(sdk.ComparisonType.Equal, "UsrStatus", OPEN_LINE_STATUS);
        const lines = await model.load({
            attributes: ["Id"],
            parameters: [{ type: sdk.ModelParameterType.Filter, value: filters }]
        });
        let failed = 0;
        for (const line of lines) {
            try {
                await model.update({ UsrStatus: CLOSED_LINE_STATUS }, [{ type: "primaryColumnValue", value: line.Id }]);
            } catch (error) {
                console.error(error);
                failed++;
            }
        }
        if (failed > 0) {
            await showMessage(request, "UsrLinesNotClosed");
        }
        return { success: failed === 0, failed, total: lines.length };
    }

    return { readRights, refreshOrder, closeOpenLines };
});
```

The status values, the line statuses and the operation codes are named constants. Each total is one query; the
two run together. `CanEditFields` starts `false` and is set to `true` only from a positive answer: a failed read
leaves it closed and shows a message (`UsrRightsCheckFailed`, `UsrOrderCheckFailed` and `UsrLinesNotClosed` are
localizable strings of the page, `page-schema-resources`). `PDS_UsrStatus` is the attribute the page binds the
status column to; the record's attributes are loaded when it changes, which is why the order is read there and not
in the init handler (`related-list`, "Common mistakes").

## What clio's page lint reports

`update-page`, `sync-pages`, `validate-page` and every `update-client-unit-schema` save run a code-quality pass
over the page and the client modules it imports. Its findings are warnings; the write still proceeds.

| Rule | What it reports |
| --- | --- |
| `handler-without-next` | a handler that runs `next` and does not return its result (`page-schema-handlers`) |
| `function-too-long`, `handler-too-many-nested-functions` | a function over 60 lines; a handler with 3 or more nested functions (rule 1) |
| `duplicate-function-in-page` | the same function written twice in one page (rule 2) |
| `sequential-independent-awaits` | 2 or more independent awaits in sequence (rule 4) |
| `catch-log-only`, `catch-discards-error` | a catch that only logs or is empty; a catch that drops the error (rule 6) |
| `rights-read-not-batched` | rights read with two or more server requests in one source (rule 7) |
| `designer-readonly-binding` | each `readonly` bound to an attribute (rule 8) |
| `numeric-comparison-type`, `guid-literal-data-reference`, `classic-api-in-freedom-code` | a bare number for `comparisonType`; a record id in code instead of a named constant; a DataService path or the Classic `Terrasoft` global |

Fix the code to clear a finding; do not reword it until the check stops matching.

## Evidence boundary

Both example bodies pass clio 8.1.0.161 `validate-page` with no warning; the same lint reports
`catch-discards-error` when the module's `console.error(error)` is removed and `handler-without-next` when the
custom-request handler drops `next`'s result. The aggregate shape is the one creatio-ui's own record-count
converter passes to the data-source query builder that `sdk.Model.load` uses (creatio-ui commit `7a5fcd5577e`,
`base-to-collection-items-count.converter.ts`); the SelectQuery it produces (a function column with
`functionType: 2`) returned one row with the value under the column alias on Creatio 10.2.959.0 / MSSQL,
2026-12-02. The SDK names and signatures are from the published `@creatio-devkit/common` 0.1001.0 typings.
