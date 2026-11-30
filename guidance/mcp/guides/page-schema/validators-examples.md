clio MCP page-schema validators guide - worked examples

Split out of `page-schema-validators`, which keeps the decision tree, the standard validator table, the
non-negotiables, the CRITICAL binding, resource-string, async and error-return rules, the minimal canonical template
and the save checklist; read that first. This article is the authoritative owner of the worked examples below: the
complete page-body example, the static `viewModelConfig` variant, the regex validator, the async validator template,
the dynamic message from a sys-setting with its evidence, and the frontend-source pattern. The "Minimal canonical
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

Frontend-source pattern
- Ignore this section unless the task explicitly targets frontend source modules instead of runtime page bodies.
- For frontend-source modules, the public SDK registration pattern is `@CrtValidator({ type: 'usr.MyValidator' })` from `@creatio-devkit/common`.
- The public validator helpers include `BaseValidator`, `CrtControlState`, `CrtInject`, `CrtValidationErrors`, `CrtValidator`, `ValidatorConfig`, and `ValidatorParametersValues`.

