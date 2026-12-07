clio MCP page-schema handlers guide - page state and handler templates

Split out of `page-schema-handlers`, which keeps the business-rules-first triage, the decision tree, the
non-negotiables (including "Custom namespace"), the chain-control rules and the save checklist; read that first.
This article is the authoritative owner of reading and writing page state from a deployed page-body handler (the
context read/write patterns below, including the control-to-attribute binding rule and the EXPERIMENTAL read-only)
and the canonical handler templates. Dispatching another request from a handler: `page-schema-handlers-dispatch`.

Context read/write patterns
- If the task reached handler logic from validator reasoning about dynamic `required`, `visible`, or `readonly` state, stop and use the canonical handler API in this section before writing code.
- Use `request.value` / `request.oldValue` for the field that triggered `crt.HandleViewModelAttributeChangeRequest`.
- Use `await request.$context["<AttributeName>"]` to read any other page attribute in deployed page-body handlers.
- Use `await request.$context.set("<AttributeName>", <value>)` to write back into the live ViewModel.
- Direct property assignment on `request.$context` is allowed only for transient runtime references such as subscriptions or service handles; page attributes still use `await request.$context.set(...)`.
- Prefer `request.value` over re-reading the triggering attribute through the view-model context.
- EXPERIMENTAL — read-only decided by page code (an operation right, a feature toggle, a computed value; `business-rules`, "Conditions a page rule cannot express"): after `await next?.handle(request)` in `crt.HandleViewModelInitRequest`, call `request.$context.setAttributePropertyValue("<ControlAttribute>", "readonly", <boolean>)`, where `<ControlAttribute>` is the attribute the element's `control` binds; repeat it in `crt.HandleViewModelAttributeChangeRequest` when the condition can change while the page is open. Do NOT bind the element's `readonly` to a page attribute instead: a Designer Read-only edit flattens it (`page-modification-overview`). This read-only is presentation only, not access control: the server, other pages, lists, DataService and imports still accept the write, so enforce an operation right with object or column permissions or a back-end check, and tell the user which one protects the data.
  - Evidence and limits: on Creatio 10.2.959.0 (.NET Framework, MSSQL), 2026-11-23, the init handler locked the field, and after a Designer Read-only toggle and save the handler stayed in the body and the field stayed locked. Only locking (`true`) was observed: unlocking (`false`) on an element that carries a Designer-written literal `"readonly": true` was not tested, and which of the two wins is unknown. The platform sets read-only the same way (`copilot-page-disable-code-field.handler.ts`, creatio-ui commit `cc78bd8be9b`). It is not confirmed as public devkit API for configuration pages; only `readonly` and the init handler were tested.
- Do NOT use `request.viewModel`, `request.sender`, `.$get(...)`, `.$set(...)`, or `request.$context.get(...)` in deployed page-body handlers.
- Canonical rule for `crt.HandleViewModelAttributeChangeRequest`: use `request.value` for the triggering attribute, not `request.viewModel.get(...)`.
- A field control MUST bind to the same declared view-model attribute that handlers read or write through `$context.set("<AttributeName>", ...)`.
- Default page bodies already bind field controls to attributes declared in `viewModelConfig` / `viewModelConfigDiff`. Keep using that declared attribute unless you intentionally create a different one.
- If you create a new attribute for handler-driven logic on the same field, rebind the control to that new attribute. Do NOT leave the control on the old attribute while handlers update the new one.
- Do NOT infer the correct binding from naming patterns such as `$PDS_*`. Data-source-backed attributes may use any declared attribute name.
- Rule: when handlers write attribute `UsrName` through `$context.set("UsrName", ...)`, the matching `viewConfigDiff` control MUST use `"control": "$UsrName"`.
- Correct: handler writes `UsrName` and the control uses `"control": "$UsrName"`.
- Wrong: handler writes `UsrNameForHandler`, but the control still uses `"control": "$UsrName"`.
- If the current schema already has a local `insert` or `merge` for that control, edit that existing local operation directly.
- If the control is inherited from a parent schema and is absent from the current schema's `viewConfigDiff`, add one local `merge` operation for that inherited control name.
- Do NOT add a second local patch merge when the current schema already has a local operation for the same control.
- Inherited-control example:
  {
    "operation": "merge",
    "name": "RoleDescription",
    "values": {
      "control": "$RoleDescription"
    }
  }
- Minimal read pattern:
  const currentStatus = await request.$context["UsrStatus"];
  if (currentStatus === "Active") {
    await request.$context.set("UsrCanProceed", true);
  }

Minimal canonical templates
- Lifecycle init handler:
  handlers: /**SCHEMA_HANDLERS*/[
    {
      request: "crt.HandleViewModelInitRequest",
      handler: async (request, next) => {
        const result = await next?.handle(request);
        const { $context } = request;
        await $context.set("<AttributeName>", <value>);
        return result;
      }
    }
  ]/**SCHEMA_HANDLERS*/

- Attribute-change orchestration handler:
  handlers: /**SCHEMA_HANDLERS*/[
    {
      request: "crt.HandleViewModelAttributeChangeRequest",
      handler: async (request, next) => {
        const { $context, attributeName, value } = request;
        if (attributeName !== "<AttributeName>") {
          return next?.handle(request);
        }

        const currentMode = await $context["<ModeAttribute>"];
        if (currentMode === "<BlockedMode>") {
          request.preventAttributeChangeRequest = true;
          request.preventRunBusinessRules = true;
          return; // intentional chain break: block downstream handlers and business rules
        }

        const result = await next?.handle(request);
        await $context.set("<DependentAttribute>", value);
        return result;
      }
    }
  ]/**SCHEMA_HANDLERS*/

- CAVEAT for the two value-sync templates below: a plain "copy/clear field B based on field A's value" requirement is a BUSINESS RULE (`set-values` action), not a handler — close it with `create-entity-business-rules`. Use these handler templates only when the sync needs logic a business rule cannot express (e.g. transforming the value before writing, multi-source computation, or conditional branching beyond a simple condition→value mapping).
- Mirror one text field into another on attribute change:
  handlers: /**SCHEMA_HANDLERS*/[
    {
      request: "crt.HandleViewModelAttributeChangeRequest",
      handler: async (request, next) => {
        if (request.attributeName !== "UsrSourceTextField") {
          return next?.handle(request);
        }

        const result = await next?.handle(request);
        await request.$context.set("UsrCopyTextField", request.value);
        return result;
      }
    }
  ]/**SCHEMA_HANDLERS*/

- Sync one field into another only when the target value actually differs:
  handlers: /**SCHEMA_HANDLERS*/[
    {
      request: "crt.HandleViewModelAttributeChangeRequest",
      handler: async (request, next) => {
        if (request.attributeName !== "<SourceAttribute>") {
          return next?.handle(request);
        }

        const value = request.value;
        const targetValue = await request.$context["<TargetAttribute>"];
        const result = await next?.handle(request);
        if (value !== undefined && targetValue !== value) {
          await request.$context.set("<TargetAttribute>", value);
        }

        return result;
      }
    }
  ]/**SCHEMA_HANDLERS*/

- NOTE: if the goal is to RUN A BUSINESS PROCESS when the record is saved, do NOT use this save
  handler. A record-triggered process is started by a Signal start element INSIDE the process
  (build it with `create-business-process`, start element type `signalStart`, `signal.entity` =
  the page object, `signal.on` = added|modified|deleted) — not by a page handler. Use the
  save-handler pattern below only for in-page logic (setting attributes, reloading data, etc.).
- Save handler that runs custom logic after the base save succeeds:
  handlers: /**SCHEMA_HANDLERS*/[
    {
      request: "crt.SaveRecordRequest",
      handler: async (request, next) => {
        const saveResult = await next?.handle(request);
        await sdk.HandlerChainService.instance.process({
          type: "usr.AfterSaveRequest",
          $context: request.$context,
          scopes: [...request.scopes]
        });
        return saveResult;
      }
    }
  ]/**SCHEMA_HANDLERS*/

- Custom button action that orchestrates built-in requests.
  Use this pattern only when the button starts a multi-step domain workflow that is not a single built-in `crt.*Request`.
  handlers: /**SCHEMA_HANDLERS*/[
    {
      request: "usr.RunCustomActionRequest",
      handler: async (request, next) => {
        await sdk.HandlerChainService.instance.process({
          type: "crt.RunBusinessProcessRequest",
          processName: "<ProcessName>",
          $context: request.$context,
          scopes: [...request.scopes]
        });
        const result = await next?.handle(request);
        return result;
      }
    }
  ]/**SCHEMA_HANDLERS*/

- For `MessageChannelService` subscription lifecycle, MUST read `websocket-messaging`. It owns the resolved-handle and pending-promise guards, rejected-subscription recovery, sender/body routing, and paired teardown pattern. Do not copy a second lifecycle template into this guide.

- Multiple handlers in one page-body array:
  handlers: /**SCHEMA_HANDLERS*/[
    {
      request: "crt.HandleViewModelInitRequest",
      handler: async (request, next) => {
        const result = await next?.handle(request);
        await request.$context.set("UsrReady", true);
        return result;
      }
    },
    {
      request: "crt.HandleViewModelAttributeChangeRequest",
      handler: async (request, next) => {
        if (request.attributeName !== "UsrStatus") {
          return next?.handle(request);
        }
        const result = await next?.handle(request);
        await request.$context.set("UsrStatusChanged", true);
        return result;
      }
    },
    {
      request: "usr.RunCustomActionRequest",
      handler: async (request, next) => {
        await sdk.HandlerChainService.instance.process({
          type: "crt.RunBusinessProcessRequest",
          processName: "<ProcessName>",
          $context: request.$context,
          scopes: [...request.scopes]
        });
        const result = await next?.handle(request);
        return result;
      }
    }
  ]/**SCHEMA_HANDLERS*/
- Keep each array item focused on one request contract. Add more entries instead of merging unrelated workflows into one handler body.
- Prefer a stable array order: lifecycle handlers first, attribute-change handlers next, and custom domain/action handlers after them.
- Compatibility note: existing product code may also use `request.$context.attributes[...]` or direct property assignment. Keep newly generated page-body handlers on the canonical pattern above unless the task explicitly requires matching local legacy style.

