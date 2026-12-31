clio MCP page-schema validators guide - worked examples

Split out of `page-schema-validators`, which keeps the decision tree, the standard validator table, the
non-negotiables, the CRITICAL binding, resource-string, async and error-return rules, the minimal canonical template
and the save checklist; read that first. This article is the authoritative owner of the worked examples below: the
complete page-body example, the static `viewModelConfig` variant, the regex validator, the async validator template,
the dynamic message from a sys-setting with its evidence, the validators on a list (full example, switching
handler, evidence), and the frontend-source pattern. The "Minimal canonical
template" they build on is in `page-schema-validators`.

Complete page-body example (uppercase validator)
- Replace all placeholder identifiers consistently with live schema names.
  viewConfigDiff: /**SCHEMA_VIEW_CONFIG_DIFF*/[
    {
      "operation": "insert",
      "name": "UsrName",
      "values": {
        "type": "crt.Input",
        "label": "$Resources.Strings.UsrName",
        "control": "$UsrName"
      }
    }
  ]/**SCHEMA_VIEW_CONFIG_DIFF*/,
  viewModelConfigDiff: /**SCHEMA_VIEW_MODEL_CONFIG_DIFF*/[
    {
      "operation": "merge",
      "path": ["attributes"],
      "values": {
        "UsrName": {
          "modelConfig": { "path": "PDS.UsrName" },
          "validators": {
            "UpperCaseValidator": {
              "type": "usr.UpperCaseValidator",
              "params": { "message": "#ResourceString(UsrUpperCaseValidator_Message)#" }
            }
          }
        }
      }
    }
  ]/**SCHEMA_VIEW_MODEL_CONFIG_DIFF*/,
  validators: /**SCHEMA_VALIDATORS*/{
    "usr.UpperCaseValidator": {
      "validator": function (config) {
        return function (control) {
          const value = control.value;
          if (!value || value === value.toUpperCase()) return null;
          return { "usr.UpperCaseValidator": { message: config.message } };
        };
      },
      "params": [{ "name": "message" }],
      "async": false
    }
  }/**SCHEMA_VALIDATORS*/

Static `viewModelConfig` variant
- If the live page body already uses `viewModelConfig`, add `validators` directly under `attributes.<AttrName>`.
- The control MUST bind to that attribute — use the same declared attribute for both the control and the validators.
  viewModelConfig: /**SCHEMA_VIEW_MODEL_CONFIG*/{
    "attributes": {
      "UsrName": {
        "modelConfig": { "path": "PDS.UsrName" },
        "validators": {
          "UpperCaseValidator": {
            "type": "usr.UpperCaseValidator",
            "params": { "message": "#ResourceString(UsrUpperCaseValidator_Message)#" }
          }
        }
      }
    }
  }/**SCHEMA_VIEW_MODEL_CONFIG*/
- Correct: `"control": "$UsrName"`
- Wrong: validators are on `UsrNameForValidation`, but the control still uses `"control": "$UsrName"`

Regex/pattern validator example
- Use `Minimal canonical template` (`page-schema-validators`) for the binding structure, then change only the validator body for numeric or regex validation. Example:
  "usr.SsnValidator": {
    "validator": function (config) {
      return function (control) {
        const value = control.value;
        if (!value) return null;
        return /^\d{9}$/.test(value) ? null : {
          "usr.SsnValidator": { message: config.message }
        };
      };
    },
    "params": [{ "name": "message" }],
    "async": false
  }

Async validator template (SysSettingsService example)
- Use `Minimal canonical template` (`page-schema-validators`) for the base binding structure, then apply this async variant only when the validator must call an external service or SDK method with `await`.
- Before editing `SCHEMA_DEPS`, `SCHEMA_ARGS`, or SDK service usage here, read `page-schema-creatio-devkit-common`.
- `devkit` MUST be declared as an AMD dependency: add `"@creatio-devkit/common"` to `SCHEMA_DEPS` and `devkit` to the function args.
- The `viewConfigDiff` control binding still MUST target the same declared attribute that owns the validators.
  SCHEMA_DEPS / function args:
    define("UsrPage", /**SCHEMA_DEPS*/["@creatio-devkit/common"]/**SCHEMA_DEPS*/, function/**SCHEMA_ARGS*/(devkit)/**SCHEMA_ARGS*/ {
  validators: /**SCHEMA_VALIDATORS*/{
    "usr.MaxLengthFromSysSettingValidator": {
      "validator": function (config) {
        return async function (control) {
          const value = control.value;
          if (!value) return null;
          const sysSettingsService = new devkit.SysSettingsService();
          const maxLength = await sysSettingsService.getByCode(config.settingCode);
          if (maxLength?.value != null && value.length > Number(maxLength.value)) {
            return { "usr.MaxLengthFromSysSettingValidator": { message: config.message } };
          }
          return null;
        };
      },
      "params": [{ "name": "settingCode" }, { "name": "message" }],
      "async": true
    }
  }/**SCHEMA_VALIDATORS*/

Dynamic message from a sys-setting
- Start with the localized string `Minimum price is {0} USD` under resource key `UsrMinPrice_Message`; register it through the page write tool's `resources` parameter.
- Bind a numeric attribute to `usr.MinFromSysSettingValidator` with `params: { "settingCode": "UsrMinPrice", "message": "#ResourceString(UsrMinPrice_Message)#" }`. `UsrMinPrice` must be an existing numeric sys-setting. Keep the control bound to that same attribute.
- The resource macro is already resolved when the validator receives `config.message`. Capture that template before formatting, assign the formatted text back to `config.message`, then return the required error object. Formatting only the returned `message` leaves `{0}` in the tooltip.
- Keep the AMD `devkit` dependency from the async template above.

```js
"usr.MinFromSysSettingValidator": {
  validator: function (config) {
    const template = config.message;
    return async function (control) {
      const value = control.value;
      if (value == null || value === "") return null;
      const setting = await new devkit.SysSettingsService().getByCode(config.settingCode);
      const minValue = setting?.value;
      if (minValue == null || value >= minValue) return null;
      config.message = template.replace("{0}", minValue);
      return { "usr.MinFromSysSettingValidator": { message: config.message } };
    };
  },
  params: [{ name: "settingCode" }, { name: "message" }],
  async: true
}
```

- After replacement the formatted string has no `{0}`. Always format from the original template, not an already formatted message. For a setting that can change while the page is open, preserve an immutable template separately and retain the required `message` parameter; do not assume a factory-local copy survives factory recreation. `SysSettingsService` can cache values, so do not assume another `getByCode` observes an external update without reloading the page.
- Verify an invalid value in the rendered field: the tooltip must contain the setting value and no `{0}`. Verify a valid value clears the error.
- Evidence: a lab on disposable Creatio 10.2.301.0 / .NET 10.0.12 / PostgreSQL, October 2026. Async validators read the real `MoneyDisplayPrecision` setting (0): input -1 returned `Minimum price is 0 USD` but displayed the unresolved template until `config.message` was updated; input 0 cleared both errors. The platform's `SchemaValidatorFactory.validate` explains the message replacement and undeclared-param error. The missing-param case was source-traced; the originally reported .NET Framework/FSM combination and changing settings without a page reload were not independently exercised.

Validators on a list
- `page-schema-validators` ("Validators on a list") owns where to declare them, the minimum version, the caption and the limits. This section owns the full example, the switching handler and the evidence.
- Required list and row limit on the attribute a list binds through `"items": "$UsrContactGrid"`. Declare only the validators the task asks for:
  viewModelConfigDiff: /**SCHEMA_VIEW_MODEL_CONFIG_DIFF*/[
    {
      "operation": "merge",
      "path": ["attributes"],
      "values": {
        "UsrContactGrid": {
          "isCollection": true,
          "caption": "#ResourceString(UsrContactsPanel_title)#",
          "validators": {
            "required": { "type": "crt.Required", "disabled": true },
            "rowLimit": {
              "type": "crt.MaxLength",
              "params": { "maxLength": 1, "message": "#ResourceString(UsrContactGridLimit_Message)#" }
            }
          },
          "modelConfig": { "path": "UsrContactDS" },
          "viewModelConfig": { "attributes": { "UsrContactDS_Id": { "modelConfig": { "path": "UsrContactDS.Id" } } } }
        }
      }
    }
  ]/**SCHEMA_VIEW_MODEL_CONFIG_DIFF*/
- `"disabled": true` on `required` needs the handler below. `rowLimit` needs no handler.
- When the attribute is already in the body, add `caption` and `validators` to it and keep its `modelConfig` and `viewModelConfig`.
- Give `crt.MaxLength` on a list its own `message`: the default reads "Maximum text length exceeded (2/1)".

Required list: enable it on a saved record
- Adding the first row to a new record saves that record first, so a validator that is already on blocks the row and the user can never add it. Enable the validator only when `PrimaryModelMode` is `"update"` (the record exists in the database). The second argument is the key under `validators`, not the type:
  {
    request: "crt.HandleViewModelAttributeChangeRequest",
    handler: async (request, next) => {
      const result = await next?.handle(request);
      if (request.attributeName === "PrimaryModelMode") {
        if (request.value === "update") {
          request.$context.enableAttributeValidator("UsrContactGrid", "required");
        } else {
          request.$context.disableAttributeValidator("UsrContactGrid", "required");
        }
      }
      return result;
    }
  }
- Do not use `CardState` for this: after "New" in the list saves the record, it can still be "add", and the empty list is then saved without an error.
- Tell the user the trade-off: "Save" on a new record passes once with the list empty. From then on the page does not save until the list has a row.
- A button outside the list that adds a row through `crt.CreateRecordRequest` saves the page first when it has unsaved changes. On a saved record with an empty required list that save is blocked, so the button does nothing but show the error. "New" inside an editable list still works there, and so does the button when nothing is changed.

Required by a condition
- The same declaration and handler, with the condition added. Check both attributes, because either can change:
  {
    request: "crt.HandleViewModelAttributeChangeRequest",
    handler: async (request, next) => {
      const result = await next?.handle(request);
      if (["UsrType", "PrimaryModelMode"].includes(request.attributeName)) {
        const type = await request.$context.UsrType;
        const mode = await request.$context.PrimaryModelMode;
        if (mode === "update" && type?.value === "<CustomerTypeId>") {
          request.$context.enableAttributeValidator("UsrContactGrid", "required");
        } else {
          request.$context.disableAttributeValidator("UsrContactGrid", "required");
        }
      }
      return result;
    }
  }
- `request.$context.setAttributePropertyValue("UsrContactGrid", "required", <boolean>)` does the same for `crt.Required` only, and works without a declared validator.
- Verify in the browser: a new record (add the first row, remove it, save again), a record opened with the condition already met, and the field changed on the open page.

Evidence for validators on a list
- Checked in the UI on Creatio 10.3.1522 (.NET Framework, MSSQL), December 2026, including the block, the runtime switch, the row limit and the limits `page-schema-validators` lists, except the paged list, which follows from the source (`CollectionCrtControl`, creatio-ui commit `8e7567a2417`).
- The examples above, saved with `update-page` on Account pages with an editable contacts list, were checked in the UI on Creatio 10.3.1636 (.NET Framework, MSSQL), December 2026: the required list blocked the save and named the panel title, and saved after a contact was added; `rowLimit` showed its own `message`; the condition blocked only the Customer type, also on a record opened with that type.
- Same stand, a new record: a handler that checks only the type blocked "New" in the list; both handlers above let the row be added, and after the row was discarded the next save on the same page was blocked. With `CardState` instead of `PrimaryModelMode` that save passed with an empty list.

Frontend-source pattern
- Ignore this section unless the task explicitly targets frontend source modules instead of runtime page bodies.
- For frontend-source modules, the public SDK registration pattern is `@CrtValidator({ type: 'usr.MyValidator' })` from `@creatio-devkit/common`.
- The public validator helpers include `BaseValidator`, `CrtControlState`, `CrtInject`, `CrtValidationErrors`, `CrtValidator`, `ValidatorConfig`, and `ValidatorParametersValues`.

