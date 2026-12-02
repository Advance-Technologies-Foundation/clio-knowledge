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
  request (`shared-client-logic`, step 4). Export only what a page or another module calls.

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
- A list is scoped on its data source, never by filtering rows in a handler (`related-list`).
- A total (sum, count, minimum, maximum) over records is an aggregate query, never a loop that pages through
  rows and adds them up in the browser: such a loop reads every row on every call and grows with the data.
  Totals over the same records come from ONE query with one aggregate column each. Read them when the record
  loads and again when a record they count changes, not on every list load.

## 5. Writes report their outcome

A module function that writes (an insert, an update, a delete, a system setting, a process start) returns an
outcome its caller checks: `true` / `false`, or `{ success, ... }`. An `sdk.Model` write fails in two ways: it
rejects, or it resolves with `success: false` and an `errorInfo`; check both. The caller tells the USER about a failure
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

Read every operation right the page needs once, when it opens, with one call (`getCanExecuteOperations`,
`page-schema-creatio-devkit-common`), and keep the answers in page attributes. One `getCanExecuteOperation` per
right, or a rights helper called from several handlers, asks the server once per call.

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
                        "CanEdit": { "value": false },
                        "CanEditFields": { "value": false },
                        "CanApprove": { "value": false },
                        "OrderTotal": { "value": 0 },
                        "LineCount": { "value": 0 }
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
                        const result = await next?.handle(request);
                        if (request.attributeName === "PDS_UsrStatus") {
                            await orderPage.refreshOrder(request);
                        }
                        return result;
                    }
                },
                {
                    request: "usr.CloseOpenLinesRequest",
                    handler: async (request, next) => {
                        const outcome = await orderPage.closeOpenLines(request);
                        await orderPage.reportClosedLines(request, outcome);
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

    async function dispatch(request, config) {
        await sdk.HandlerChainService.instance.process({ ...config, $context: request.$context, scopes: [...request.scopes] });
    }

    // A localizable string of the page; {0}, {1} are filled from values.
    async function showMessage(request, key, ...values) {
        const text = await request.$context.Resources.Strings[key];
        const message = values.reduce((result, value, index) => result.replace(`{${index}}`, value), text);
        await dispatch(request, {
            type: "crt.ShowDialogRequest",
            dialogConfig: { data: { message, actions: [{ key: "ok", config: { color: "primary", caption: "OK" } }] } }
        });
    }

    function lineFilter(orderId) {
        const filters = new sdk.FilterGroup();
        filters.addSchemaColumnFilterWithParameter(sdk.ComparisonType.Equal, "UsrOrder", orderId);
        return filters;
    }

    function aggregate(name, path, aggregation) {
        return { name, path, type: "function", functionConfig: { type: "aggregation", aggregation, aggregationEval: "all" } };
    }

    // Rule 4: both totals in one aggregate query; the server does the counting. A total is a counter:
    // its failure is reported and locks nothing (rule 8).
    async function refreshTotals(request) {
        const $context = request.$context;
        try {
            const model = await sdk.Model.create("UsrOrderLine");
            const [row] = await model.load({
                attributes: [
                    aggregate("Total", "UsrAmount", sdk.AggregationFunction.Sum),
                    aggregate("Lines", "Id", sdk.AggregationFunction.Count)
                ],
                parameters: [{ type: sdk.ModelParameterType.Filter, value: lineFilter(await $context.Id) }]
            });
            $context.OrderTotal = row?.Total ?? 0;
            $context.LineCount = row?.Lines ?? 0;
        } catch (error) {
            console.error(error);
            await showMessage(request, "UsrTotalsNotRead");
        }
    }

    // Rules 4 and 8: status and right read together; the lock opens only when both allow editing.
    async function refreshLock(request) {
        const $context = request.$context;
        $context.CanEditFields = false;
        try {
            const [status, canEdit] = await Promise.all([$context.PDS_UsrStatus, $context.CanEdit]);
            $context.CanEditFields = canEdit === true && EDITABLE_STATUSES.includes(status?.value);
        } catch (error) {
            console.error(error);
            await showMessage(request, "UsrOrderCheckFailed");
        }
    }

    // Rules 7 and 8: every right in one call; a flag turns permissive only on a clear yes. The lock is
    // recomputed here too, so it is right whether the rights or the record arrive first.
    async function readRights(request) {
        const $context = request.$context;
        try {
            const [canEdit, canApprove] = await new sdk.RightsService().getCanExecuteOperations(OPERATIONS);
            $context.CanEdit = canEdit === true;
            $context.CanApprove = canApprove === true;
        } catch (error) {
            console.error(error);
            await showMessage(request, "UsrRightsCheckFailed");
        }
        await refreshLock(request);
    }

    async function refreshOrder(request) {
        await Promise.all([refreshLock(request), refreshTotals(request)]);
    }

    // Rules 5 and 6: for a bounded selection (a large set belongs in a back-end process). The writes run
    // together, each failure is logged and counted, and the outcome goes back to the caller.
    async function closeOpenLines(request) {
        try {
            const model = await sdk.Model.create("UsrOrderLine");
            const filters = lineFilter(await request.$context.Id);
            filters.addSchemaColumnFilterWithParameter(sdk.ComparisonType.Equal, "UsrStatus", OPEN_LINE_STATUS);
            const lines = await model.load({
                attributes: ["Id"],
                parameters: [{ type: sdk.ModelParameterType.Filter, value: filters }]
            });
            const results = await Promise.allSettled(lines.map((line) =>
                model.update({ UsrStatus: CLOSED_LINE_STATUS }, [{ type: "primaryColumnValue", value: line.Id }])));
            // A write fails by rejecting or by resolving with success: false.
            const failures = results.filter((outcome) => outcome.status === "rejected" || outcome.value?.success !== true);
            failures.forEach((outcome) => console.error(outcome.reason ?? outcome.value?.errorInfo));
            return { success: failures.length === 0, failed: failures.length, total: lines.length };
        } catch (error) {
            console.error(error);
            return { success: false, failed: null, total: null };
        }
    }

    // Rule 5: the caller tells the user how many of how many failed, then recalculates the totals and
    // reloads the list once.
    async function reportClosedLines(request, outcome) {
        if (outcome.total === null) {
            await showMessage(request, "UsrLinesNotRead");
        } else if (!outcome.success) {
            await showMessage(request, "UsrLinesNotClosed", outcome.failed, outcome.total);
        }
        await Promise.all([
            refreshTotals(request),
            dispatch(request, { type: "crt.LoadDataRequest", dataSourceName: "UsrOrderLineDS", config: { loadType: "reload" } })
        ]);
    }

    return { readRights, refreshOrder, closeOpenLines, reportClosedLines };
});
```

`CanEditFields` starts `false` and turns `true` only on a positive answer; a failed status or rights read leaves it
closed and shows a message, a failed totals read locks nothing (the `Usr...` keys are localizable strings of the
page, `page-schema-resources`; `UsrLinesNotClosed` reads like "{0} of {1} lines were not closed"). The order is read
when `PDS_UsrStatus` changes, because the record's attributes are not loaded yet in the init handler
(`related-list`, "Common mistakes").

## What clio's page lint reports

`update-page`, `sync-pages`, `validate-page` and every `update-client-unit-schema` save run a code-quality pass
over the page and the client modules it imports. Its findings are warnings; the write still proceeds. The table
is clio 8.1.0.161 or later; an earlier build may lack a rule.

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

Both example bodies pass clio 8.1.0.161 `validate-page` with no warning. The aggregate attribute shape is the one
creatio-ui's record-count converter passes to `sdk.Model.load` (`base-to-collection-items-count.converter.ts`); a
SelectQuery with two such columns returned one row with both values under their aliases on Creatio 10.2.959.0 /
MSSQL. The SDK names are from the published `@creatio-devkit/common` 0.1001.0 typings.
