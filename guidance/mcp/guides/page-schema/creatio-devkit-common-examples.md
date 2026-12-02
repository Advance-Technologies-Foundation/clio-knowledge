clio MCP page-schema sdk common guide - examples

Split out of `page-schema-creatio-devkit-common`, which keeps the scope, the canonical dependency pattern, the public
API catalog, the Model and Collection API tables, the dispatch and dialog rules, the anti-patterns and the save
checklist; read that first, and follow its rules over anything an example here omits. This article holds the
complete examples that article points to: an async validator reading a system setting, the collection listener
and item-attribute watcher lifecycles in handlers, ProcessEngineService with model query helpers, and a `crt.ShowDialogRequest` dispatch, plus a table of the less common public names (aggregation and filter enums, `LicenseService`, `SchemaModalService`, `SysValuesService`, more `FilterGroup` methods). It owns no
rule of its own.

Page-body examples
- Async validator with SysSettingsService:
  define("UsrSome_FormPage", /**SCHEMA_DEPS*/["@creatio-devkit/common"]/**SCHEMA_DEPS*/, function/**SCHEMA_ARGS*/(sdk)/**SCHEMA_ARGS*/ {
    return {
      validators: /**SCHEMA_VALIDATORS*/{
        "usr.MaxLengthFromSysSettingValidator": {
          "validator": function(config) {
            return async function(control) {
              const value = control.value;
              if (!value) {
                return null;
              }
              const sysSettingsService = new sdk.SysSettingsService();
              const maxLength = await sysSettingsService.getByCode(config.settingCode);
              return value.length > Number(maxLength.value)
                ? { "usr.MaxLengthFromSysSettingValidator": { message: config.message } }
                : null;
            };
          },
          "params": [{ "name": "settingCode" }, { "name": "message" }],
          "async": true
        }
      }/**SCHEMA_VALIDATORS*/
    };
  });

- Inner handler/body snippet only: ProcessEngineService with model query helpers:
  const processService = new sdk.ProcessEngineService();
  const processResult = await processService.executeProcessByName("UsrDemoProcess", { RunMode: 1 }); // result metadata may include fields such as `processId`
  const processLogModel = await sdk.Model.create("SysProcessElementLog");
  const filters = new sdk.FilterGroup();
  await filters.addSchemaColumnFilterWithParameter(sdk.ComparisonType.Equal, "SysProcess", processResult.processId);
  const rows = await processLogModel.load({
    attributes: ["Id"], // project only the model attributes you actually need from the query result
    parameters: [{
      type: sdk.ModelParameterType.Filter,
      value: filters
    }]
  });

- Collection lifecycle templates (Collection API in schema body):
  - Collection listener lifecycle in a handler:
    define("UsrSome_FormPage", /**SCHEMA_DEPS*/["@creatio-devkit/common"]/**SCHEMA_DEPS*/, function/**SCHEMA_ARGS*/(sdk)/**SCHEMA_ARGS*/ {
      return {
        handlers: /**SCHEMA_HANDLERS*/[
          {
            request: "crt.HandleViewModelInitRequest",
            handler: async (request, next) => {
              const result = await next?.handle(request);
              const collection = await request.$context["Items"];
              request.$context.onAdd = async changes => { // transient runtime callback reference, not a page attribute
                await request.$context.set("UsrLastAddedCount", changes.affectedElements.length);
              };
              collection.registerOnCollectionChangeCallback(request.$context.onAdd, sdk.ViewModelCollectionActionType.Add);
              return result;
            }
          },
          {
            request: "crt.HandleViewModelDestroyRequest",
            handler: async (request, next) => {
              const collection = await request.$context["Items"];
              if (request.$context.onAdd) {
                collection.unregisterOnCollectionChangeCallback(request.$context.onAdd, sdk.ViewModelCollectionActionType.Add);
                request.$context.onAdd = null; // clear transient runtime callback reference
              }
              return next?.handle(request);
            }
          }
        ]/**SCHEMA_HANDLERS*/
      };
    });
  - Collection item-attribute watcher in a handler:
    define("UsrSome_FormPage", /**SCHEMA_DEPS*/["@creatio-devkit/common"]/**SCHEMA_DEPS*/, function/**SCHEMA_ARGS*/(sdk)/**SCHEMA_ARGS*/ {
      return {
        handlers: /**SCHEMA_HANDLERS*/[
          {
            request: "crt.HandleViewModelInitRequest",
            handler: async (request, next) => {
              const result = await next?.handle(request);
              const collection = await request.$context["Items"];
              request.$context.onCollectionItemChanged = async item => { // transient runtime callback reference, not a page attribute
                const name = await item["Name"];
                await request.$context.set("UsrLastChangedItemName", name);
              };
              collection.registerOnItemAttributesChangesCallback(request.$context.onCollectionItemChanged);
              return result;
            }
          },
          {
            request: "crt.HandleViewModelDestroyRequest",
            handler: async (request, next) => {
              const collection = await request.$context["Items"];
              if (request.$context.onCollectionItemChanged) {
                collection.unregisterOnItemAttributesChangesCallback(request.$context.onCollectionItemChanged);
                request.$context.onCollectionItemChanged = null; // clear transient runtime callback reference
              }
              return next?.handle(request);
            }
          }
        ]/**SCHEMA_HANDLERS*/
      };
    });

- `crt.ShowDialogRequest` dispatch from a handler (message and actions under `dialogConfig.data`):
  return await sdk.HandlerChainService.instance.process({
    type: "crt.ShowDialogRequest",
    dialogConfig: {
      data: {
        message: "Approved.",
        actions: [
          {
            key: "ok",
            config: {
              color: "primary",
              caption: "OK"
            }
          }
        ]
      }
    },
    $context: request.$context,
    scopes: [...request.scopes]
  });

Less common public names
- Checked against the published `@creatio-devkit/common` 0.1001.0 typings and the `@creatio/base` 0.1001.0 package
  they re-export from. Each is public API under the same `sdk` alias; prefer the services and helpers of
  `page-schema-creatio-devkit-common` when one of them covers the task.
  | Name | What it is | Members / values |
  | --- | --- | --- |
  | `sdk.AggregationFunction` | the aggregation of a `sdk.Model.load` function attribute (`functionConfig: { type: "aggregation", aggregation: sdk.AggregationFunction.Sum, aggregationEval: "all" }`; `page-schema-code-architecture` has the example) | `Count`, `Sum`, `Avg`, `Min`, `Max` (string values) |
  | `sdk.AggregationType` | the numeric aggregation code of an ESQ column or sub-query (`aggregationType` in `esq`) | `None` 0, `Count` 1, `Sum` 2, `Avg` 3, `Min` 4, `Max` 5 |
  | `sdk.AggregationEvalType` | whether an ESQ aggregation counts all or distinct values | `None` 0, `All` 1, `Distinct` 2 |
  | `sdk.FilterType` | the numeric `filterType` of an ESQ filter node (`esq-filters-frontend`) | `Compare` 1, `IsNull` 2, `Between` 3, `In` 4, `Exists` 5, `FilterGroup` 6 |
  | `sdk.LogicalOperatorType` | how a filter group joins its items (`logicalOperation`) | `And` 0, `Or` 1 |
  | `sdk.LicenseService` | license operation statuses | `new sdk.LicenseService().getExplicitLicenseOperationStatuses(["<Code>"])`, `getLicenseOperationStatuses([...])` |
  | `sdk.SchemaModalService` | open a page schema in a modal window | `new sdk.SchemaModalService().show({ schemaName, recordId?, parameters? })` |
  | `sdk.SysValuesService` | the current user and system values | `new sdk.SysValuesService().loadSysValues()` gives `user`, `userContact`, `userCulture`, `primaryCulture`, `coreVersion`, ... |
- More `sdk.FilterGroup` methods (all return nothing; `filterKey` is an optional last argument):
  - `filters.addSchemaColumnInFilterWithParameters(sdk.ComparisonType.Equal, "<Column>", [<value1>, <value2>]);`
  - `filters.addSchemaColumnIsNullFilter("<Column>");`
  - `filters.addSchemaColumnIsNotNullFilter("<Column>");`
  - `filters.addSchemaColumnBetweenFilterWithParameters("<Column>", <lessValue>, <greaterValue>);` (a `Date` or a number)
- `new sdk.RightsService().getCanExecuteOperations(["<Code1>", "<Code2>"])` reads several operation rights in one
  call and answers an array of booleans in the same order (`page-schema-code-architecture`, rule 7).
