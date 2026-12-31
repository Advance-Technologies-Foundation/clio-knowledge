clio MCP page-schema validators guide

Scope
- Use this guide when the task changes the `validators` section of a Freedom UI page body returned by `get-page`.
- Resolve exact MCP tool contracts through `get-tool-contract` before any write workflow.
- If the validator body adds or edits `@creatio-devkit/common`, also read `page-schema-creatio-devkit-common` before touching `SCHEMA_DEPS`, `SCHEMA_ARGS`, or SDK service calls.
- Keep validator work inside clio-owned page-body guidance instead of depending on an external repository.

Canonical runtime flow
- Prefer `list-pages -> get-page -> sync-pages -> get-page` for deployed page-schema validator edits.
- Use the `raw.body` field from the `get-page` response as the editable source of truth and preserve the outer AMD module structure.
- `SCHEMA_VALIDATORS` must contain an object section, not an array section.
- Treat `SCHEMA_VALIDATORS` as a JavaScript object section, not a strict JSON-only payload. Function-based validator entries are valid.

Decision tree
- If the requirement is field-value validation, continue here.
- If it is about a LIST ("at least one row", "at most N rows", a required Multiselect lookup), read "Validators on a list" below; do not write a save handler.
- If the requirement is dynamic `required`, `visible`, or `readonly` state of a field, stop validator authoring, read `page-schema-handlers-context`, and only then choose business rules or `setAttributePropertyValue(...)`.
- First inspect the live page body: if it uses `viewModelConfig`, edit that object directly; if it uses `viewModelConfigDiff`, edit the merge on `path: ["attributes"]`.
- If the validator body actually `await`s I/O, use `"async": true`; otherwise use `"async": false`.

Standard validator decision table
- Prefer a standard Creatio validator when it already matches the requirement. Do NOT create a custom validator when a standard validator is sufficient.
- Use this table as the first-match decision rule before creating any custom (non-`crt.`) validator.
  | Requirement pattern | Prefer | Parameters | Custom validator needed |
  | --- | --- | --- | --- |
  | field must be filled; on a list: at least one row | `crt.Required` | none | no |
  | field must not be whitespace-only | `crt.EmptyOrWhiteSpace` | none | no |
  | minimum string length | `crt.MinLength` | `minLength` | no |
  | maximum string length; on a list: maximum number of rows | `crt.MaxLength` | `maxLength` | no |
  | minimum numeric value | `crt.Min` | `min` | no |
  | maximum numeric value | `crt.Max` | `max` | no |
  | requirement is not covered by rows above | custom `<namespace>.*Validator` | custom | yes |
- Create a custom `<namespace>.*Validator` only when the requirement is not covered by `crt.Required`, `crt.EmptyOrWhiteSpace`, `crt.MinLength`, `crt.MaxLength`, `crt.Min`, or `crt.Max`, or when the validation logic is genuinely domain-specific.
- All `crt.*` validators accept an optional `message` param to override the built-in localized error text (e.g., `"message": "#ResourceString(SomeKey)#"`). Omit `message` to use the automatic built-in error text. Only add `message` when you specifically need to override the default error.

Server-side compilation
- Validators live in the Freedom UI page body, which is an AMD module served at runtime. After `update-page` or `sync-pages` your changes are live.
- Do NOT call `compile-creatio` — it is for C# schema changes, not page-body JavaScript. Compilation forces a runtime reload, breaks the active session, and is never required as a follow-up to a page-body edit.

NON-NEGOTIABLES
- Keep validators focused on field-value validation.
- Implement field validation as a validator entry, not as logic inside a handler.
- Name validator types with the package's custom namespace, PascalCase body, and `Validator` suffix, for example `usr.UpperCaseValidator`, or `acme.UpperCaseValidator` in a package whose pages use `acme.`. `page-schema-handlers` (NON-NEGOTIABLES, "Custom namespace") owns how to pick the namespace; `usr.` is only its default, and `crt.` is never used. The local alias in `validators` may omit the namespace.
- The `validators` property is an OBJECT, not an array.
- `validators.<Alias>.type` MUST equal the `SCHEMA_VALIDATORS` key.
- The validation error key MUST equal the validator type name.
- `"params"` MUST contain at minimum `{ "name": "message" }` — every custom validator requires a user-visible message. `"params": []` is NEVER valid.
- The error return MUST be `{ "<ValidatorType>": { message: config.message } }`. Never return `true`, `false`, `{}`, or a hardcoded string.
- Treat the binding-location, control-binding, resource-string, in-place-fix, and async CRITICAL sections below as hard requirements.

Rules enforced by the AST lint pass (run automatically on every `update-page` / `sync-pages` web body)
- Note: anti-shape detection that overlaps the existing regex content validators is handled by the regex layer with its own established wording, NOT by the lint pass. Validator-side examples already covered by the regex layer (and therefore NOT in the lint catalogue): `validators` written as an array literal (rejected by `ValidateMarkerContent` → `ValidateJavaScriptObjectMarkers`), `params: []` on a custom validator entry (rejected by `ValidateCustomValidatorParamCompleteness`), and the validator-binding-shape anti-patterns at the view-model attribute level (rejected by `ValidateValidatorBindingShape`).
- ERROR (blocks the save; body is NOT sent to Creatio):
  - `validator-bad-return-literal` — a validator-instance function (the function returned by the factory) returns literal `true`, `false`, a string, or empty `{}`. Returning `null` or `undefined` is allowed and signals "no error". The rule is bounded to the validator-instance function's own returns; nested helpers inside the factory body (e.g. `function isEmpty(v) { return false; }` or `[].filter(function(i){ return true; })` predicates) are not flagged.

CRITICAL — Validator binding location
- Validators MUST be bound to the model attribute in `viewModelConfig` or `viewModelConfigDiff`, NOT to the UI element in `viewConfigDiff`.
- Binding to the `crt.Input` (or any UI element) in `viewConfigDiff` with a `validators` array does NOT invoke the validator at runtime — Creatio ignores it.
- For `viewModelConfigDiff`, use a merge operation on `path: ["attributes"]`.
- For `viewModelConfig`, add the `validators` property directly to the attribute object.
- Do NOT add a `validators` property inside the UI element in `viewConfigDiff`. Remove it if present.

CRITICAL — UI control binding when validators are used
- When a validator is registered on attribute `UsrName`, the `crt.Input` control MUST bind to `"$UsrName"`.
- Rule: `control` in `viewConfigDiff` MUST reference the same declared attribute as the one holding the `validators` object.
- Default page bodies already bind controls to attributes declared in `viewModelConfig` / `viewModelConfigDiff`. Keep that binding unless you intentionally create a different attribute for validator logic.
- If you create a new attribute for validation on the same field, rebind the control to that new attribute. Do NOT leave the control on the old attribute while the validators live on the new one.
- Correct: `"control": "$UsrName"` when validators are declared on `UsrName`
- Wrong: validators are declared on `UsrNameForValidation`, but the control still uses `"control": "$UsrName"`
- A list has no `control`: its element binds the attribute through `items` (`"items": "$UsrContactGrid"`).

CRITICAL — Fix control binding in the original operation, never add a patch merge
- When the current schema already has a local `insert` or `merge` for that control, fix that EXISTING local operation directly.
- When the control is inherited from a parent schema and is absent from the current schema's `viewConfigDiff`, add one local `merge` operation for that inherited control name.
- NEVER add a second local `merge` operation with the same `name` when the current schema already has a local operation for that control. This creates duplicate entries and is rejected by clio validation.
- Anti-pattern (REJECTED by clio):
  viewConfigDiff: [
    { "operation": "insert", "name": "UsrName", "values": { "control": "$UsrName" } },
    { "operation": "merge", "name": "UsrName", "values": { "control": "$UsrNameForValidation" } }
  ]
- Correct — fix the original insert:
  viewConfigDiff: [
    { "operation": "insert", "name": "UsrName", "values": { "control": "$UsrNameForValidation" } }
  ]
- Correct — inherited control from parent schema, so add the first local merge:
  viewConfigDiff: [
    { "operation": "merge", "name": "RoleDescription", "values": { "control": "$RoleDescription" } }
  ]

CRITICAL — Resource string format in validator params
- Validator `params.message` MUST use `"#ResourceString(KeyName)#"` format.
- `"$Resources.Strings.KeyName"` is a reactive binding syntax for `viewConfigDiff` values and is NOT evaluated in validator params.
- Correct: `"params": { "message": "#ResourceString(UsrUpperCaseValidator_Message)#" }`
- Wrong: `"params": { "message": "$Resources.Strings.UsrUpperCaseValidator_Message" }`

CRITICAL — async vs sync validator
- Set `"async": false` when the validator body is a plain synchronous function: no `await`, no HTTP calls, no SDK lookups.
- Set `"async": true` ONLY when the inner function actually `await`s something.
- `async function` keyword alone does NOT require `"async": true` — if the function never awaits anything it is effectively synchronous and MUST use `"async": false`.

Validators on a list (collection attribute)
- Needs Creatio 10.3.1522 or later. Older versions ignore it without an error: tell the user.
- Declare `validators` on the attribute with `"isCollection": true`, never on the list element. An invalid list blocks the page save:
  "UsrContactGrid": {
    "isCollection": true,
    "caption": "#ResourceString(<Panel>_title)#",
    "validators": { "required": { "type": "crt.Required", "disabled": true } },
    ...existing modelConfig and viewModelConfig
  }
- The error names the list by `caption`, then the page string named after the attribute, then the object caption, then the attribute name. Always point `caption` at the panel title, or two lists over one object get one name.
- Required list: declare it `disabled` and enable it from a handler on a saved record (see the examples). On an unsaved record, a required empty list blocks adding its first row.
- Runtime switch: `enableAttributeValidator` / `disableAttributeValidator`, or `setAttributePropertyValue(<list>, "required", <boolean>)`, from a handler. The business rule designer does not offer lists for "Make required".
- Multiselect lookup: declare its collection attribute by hand, the component does not.
- Limits, tell the user those that apply: a new record can be saved once with the list empty; only loaded rows count (a paged list: its loaded pages); a new row failing its own validation is not counted; deleting from the row menu is immediate and unchecked; no required mark; stepper "Next" ignores list validators, only "Finish" blocks.
- Examples, evidence: `page-schema-validators-examples`.

Name mapping
- Local alias example: `validators["UpperCaseValidator"]`.
- Validator type example: `"type": "usr.UpperCaseValidator"`.
- `SCHEMA_VALIDATORS` entry example: `"usr.UpperCaseValidator": { ... }`.
- Error return example: `return { "usr.UpperCaseValidator": { message: config.message } };`.
- Anti-example: do NOT return `{ "UpperCaseValidator": { message: config.message } }` because the error key must equal the validator type, not the local alias.

CRITICAL — Error return and params shape
- The validator MUST declare `{ "name": "message" }` in `params` so the runtime can pass the localized message. The platform also reads this parameter itself: renaming it to `messageTemplate` without retaining a declared `message` causes `Property message is not defined in validator params config`, even when the returned error object has a `message`. This error is not limited to primitive returns.
- The inner function MUST return `{ "<ValidatorType>": { message: config.message } }` when invalid, and `null` when valid.
- When `config.message` is non-empty, Creatio replaces a non-null validation error with an error built from this parameter. The tooltip therefore displays `config.message`, not a different `message` supplied only in the returned object. This wrapper behavior applies to synchronous and asynchronous schema validators. Keep the prescribed return shape; for dynamic text, update `config.message` before returning the error (the dynamic-message example: `page-schema-validators-examples`).
- Wrong returns that clio validation WILL REJECT:
  - `return { "usr.OnlyDigits": true }` — unsupported primitive error value; use the required error-object shape
  - `return { "usr.OnlyDigits": {} }` — missing error message; do not rely on the platform wrapper to repair an unsupported return shape
  - `return { "usr.OnlyDigits": { message: "Only digits allowed" } }` with `params: []` — the wrapper reads undeclared `message` and throws; declaring a returned-object property does not declare a validator parameter
  - `"params": []` — ALWAYS wrong for a custom validator; use `[{ "name": "message" }]` at minimum
- Correct pattern (always use this shape):
    "params": [{ "name": "message" }],
    // in the inner function:
    return { "usr.MyValidator": { message: config.message } };

Minimal canonical template
- Replace all placeholder identifiers consistently: `<AttrName>`, `<PdsPath>`, `<Alias>`, `<ValidatorType>`, `<MessageResourceKey>`.
  viewConfigDiff: /**SCHEMA_VIEW_CONFIG_DIFF*/[
    {
      "operation": "insert",
      "name": "<AttrName>",
      "values": {
        "type": "crt.Input",
        "control": "$<AttrName>"
      }
    }
  ]/**SCHEMA_VIEW_CONFIG_DIFF*/,
  viewModelConfigDiff: /**SCHEMA_VIEW_MODEL_CONFIG_DIFF*/[
    {
      "operation": "merge",
      "path": ["attributes"],
      "values": {
        "<AttrName>": {
          "modelConfig": { "path": "<PdsPath>" },
          "validators": {
            "<Alias>": {
              "type": "<ValidatorType>",
              "params": { "message": "#ResourceString(<MessageResourceKey>)#" }
            }
          }
        }
      }
    }
  ]/**SCHEMA_VIEW_MODEL_CONFIG_DIFF*/,
  validators: /**SCHEMA_VALIDATORS*/{
    "<ValidatorType>": {
      "validator": function (config) {
        return function (control) {
          const value = control.value;
          if (!value) return null;
          const isValid = <isValidCondition>;
          return isValid ? null : { "<ValidatorType>": { message: config.message } };
        };
      },
      "params": [{ "name": "message" }],
      "async": false
    }
  }/**SCHEMA_VALIDATORS*/

Worked examples - moved to `page-schema-validators-examples`
- `page-schema-validators-examples` owns the complete page-body example, the static `viewModelConfig` variant, the
  regex validator, the ASYNC validator (an SDK or sys-setting read with `await`, the `devkit` AMD dependency), the
  dynamic message formatted from a sys-setting (format from the captured template and assign it back to
  `config.message`), and the frontend-source (`@CrtValidator`) pattern. Read it BEFORE writing an async validator, a
  validator whose message is formatted at run time, or one in a frontend-source module.

BEFORE SAVE CHECKLIST
- The live body format was detected first: `viewModelConfig` vs `viewModelConfigDiff`.
- The validator lives under model attributes, not under a UI element in `viewConfigDiff`.
- The attribute `validators` property is an object and `type` matches the `SCHEMA_VALIDATORS` key.
- The control binds to the same declared attribute as the validators.
- No duplicate patch `merge` was added to override an existing control binding.
- `params.message` uses `#ResourceString(...)#`. Dynamic text is assigned back to `config.message` before returning the error; formatting only the returned message does not change the tooltip.
- `"params"` contains `{ "name": "message" }` — NOT an empty array `[]`.
- The inner function returns `{ "<ValidatorType>": { message: config.message } }` — NOT `true`, NOT `{}`, NOT a hardcoded string.
- The returned error key equals the validator type name.
- `"async"` matches the actual implementation.

Safe editing rules
- Edit only the minimal coupled sections required for validator correctness: `SCHEMA_VALIDATORS`, the attribute binding section (`viewModelConfig` or `viewModelConfigDiff`), the matching `viewConfigDiff` control binding, and `SCHEMA_DEPS` / `SCHEMA_ARGS` only when imports are required.
- When validator code needs `@creatio-devkit/common`, read `page-schema-creatio-devkit-common` first and then follow its AMD dependency and public-API rules.
- For page-body work, reuse the live SDK alias already present in the schema body when imports are required.
- Verify the edited body is syntactically valid JavaScript before calling `sync-pages`.
- Keep validators free of navigation, data loading, save orchestration, or HTTP side effects.