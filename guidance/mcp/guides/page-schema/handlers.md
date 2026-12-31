clio MCP page-schema handlers guide

Scope
- Use this guide when the task changes the `handlers` section of a Freedom UI page body returned by `get-page`.
- Resolve exact MCP tool contracts through `get-tool-contract` before any write workflow.
- If the handler body adds or edits `@creatio-devkit/common`, or if the handler reads data, system settings, model rows, processes, or backend services, you MUST read `page-schema-creatio-devkit-common` before touching `SCHEMA_DEPS`, `SCHEMA_ARGS`, SDK services, or raw service calls.
- Keep runtime page-body handler work inside clio-owned guidance instead of depending on repository-local notes from another workspace.
- A handler that does more than route (reads or writes data, checks rights, sets a lock flag, catches errors): also read `page-schema-code-architecture`, which owns where that code lives and its shape.

Split articles (each owns what it lists; this one keeps triage, non-negotiables, chain control and the checklist):
- `page-schema-handlers-context` - page state in a handler (`request.value`, `$context`, the control bound to the
  attribute a handler writes, the EXPERIMENTAL read-only) and the canonical templates. Read it BEFORE writing any
  handler body.
- `page-schema-handlers-dispatch` - dispatching a request from handler code (`process(...)` with `scopes`, the lint
  warnings, orchestration) and `crt.ShowDialogRequest` for any user-facing message.
- `page-schema-handlers-requests` - which built-in request to wire from page config (the decision table,
  `crt.CreateRecordRequest` page resolution), selection hints, and the request and parameter catalogs.
- `page-schema-list-row-changes` - react to a changed, added or deleted row of a list (recalculate a stored total). Read it
  BEFORE writing such a handler: a list reload does not tell the page.

Canonical runtime flow
- Prefer `list-pages -> get-page -> sync-pages -> get-page` for deployed page-schema handler edits.
- Use the `raw.body` field from the `get-page` response as the editable source of truth and preserve the outer AMD module structure.
- `SCHEMA_HANDLERS` must remain a JavaScript array section, not a JSON-only payload.
- Handler entries may contain async functions, closures, `await next?.handle(request)`, and request-specific branching.
- Mandatory routing rule: when the handler requirement includes any data access, system setting read/write, process execution, model query, or backend/external service call, stop and read `page-schema-creatio-devkit-common` before choosing between `sdk.HandlerChainService.instance.process(...)`, SDK services, `sdk.Model`, or `fetch`.

BUSINESS RULES FIRST — mandatory triage before authoring any handler
- Before writing a handler, check whether the task can be closed with a business rule. If it can, CLOSE IT WITH A BUSINESS RULE — do NOT write a handler. A handler is only justified when no business rule covers the requirement.
- Business rules are not limited to show/hide/enable/require. They can also WRITE values into columns and CLEAR columns (the `set-values` action; an empty value clears the column). This is the most common case for two interdependent fields — when changing field A should auto-fill or wipe field B, that is a business rule, not an attribute-change handler.
- Do NOT mentally narrow business rules to "visibility/editability/required" and fall back to a handler for value population/clearing. Resist reaching for `crt.HandleViewModelAttributeChangeRequest` + `$context.set(...)` when a `set-values` business rule does the same job declaratively.
- A business-rule condition is NOT limited to field values: it can also test the current user (CurrentUser / CurrentUserContact / CurrentUserAccount), the user's roles (CurrentUserRoles CONTAIN / NOT_CONTAIN a role), or the current date/time (CurrentDate / CurrentTime / CurrentDateTime). Such a check is a business-rule CONDITION, not handler "data access" — do NOT reach for `crt.HandleViewModelInitRequest` (or `sdk.RightsService` / `sdk.Model`) to gate a field by role, user, or date; close it with a business rule.

Decision tree
- If the requirement is conditional field/element visibility, editability, or required state based on another field's value (e.g. "when Status is Closed, hide field X" or "when Type is Internal, make Description required"), this is a BUSINESS RULE, not a handler. Use `create-page-business-rules` or `create-entity-business-rules`. Call `get-guidance` with name `business-rules` first.
- If the requirement is show/hide (or editable/required) based on whether another field is FILLED or EMPTY ("hidden until a value is entered"), this is a BUSINESS RULE, not a handler. Use `create-page-business-rules` with show-element/hide-element on `is-filled-in` / `is-not-filled-in`. Do NOT toggle a bound `visible` attribute from a handler. Call `get-guidance` with name `business-rules` first.
- If the requirement is conditional visibility, editability, or required state based on the current user's ROLE, the current user's identity, or the current DATE/TIME (e.g. "Resolved visible only for administrators", "Assignee group visible only for the Supervisor contact", "show this label only on 2026-06-09"), this is a BUSINESS RULE, not a handler. Put the system variable in the condition: CurrentUserRoles CONTAIN / NOT_CONTAIN a role id; CurrentUser / CurrentUserContact / CurrentUserAccount equal a target id; or a CurrentDate / CurrentDateTime comparison. Use `create-page-business-rules` or `create-entity-business-rules` and call `get-guidance` with name `business-rules` first. Do NOT write a `crt.HandleViewModelInitRequest` handler, and do NOT treat the role/user/date check as "data access".
- If the requirement is writing a value into a column or clearing a column when another field changes (e.g. "when Type=Personal, clear Company"; "when Country=USA, set Currency=USD"; two interdependent fields where one drives the other's value), this is a BUSINESS RULE with the `set-values` action, not a handler. Use `create-entity-business-rules` and call `get-guidance` with name `business-rules` first. Do NOT implement this as a `crt.HandleViewModelAttributeChangeRequest` handler.
- If the requirement is field-value validation, stop and read `page-schema-validators`.
- If the requirement is max/min/length/range/regex validation whose threshold comes from a system setting, SDK lookup, or other async read, it is still validator work. Do NOT default to an init handler that only sets `maxLength` or another UI-only property.
- Else if the requirement is a pure value transform for bound data, use `SCHEMA_CONVERTERS`, not `SCHEMA_HANDLERS`.
- Else if the requirement is a one-step built-in page action, prefer direct request wiring from the page config instead of a custom handler (the decision table: `page-schema-handlers-requests`).
- Else if the handler must read or write data, syssettings, processes, or backend services, stop and read `page-schema-creatio-devkit-common` before authoring the handler body.
- Else use `SCHEMA_HANDLERS` for lifecycle events, attribute changes, cross-field orchestration, editor events, request guards, or domain-specific workflows.

Server-side compilation
- Handlers live in the Freedom UI page body, which is an AMD module served at runtime. After `update-page` or `sync-pages` your changes are live.
- Do NOT call `compile-creatio` — it is for C# schema changes, not page-body JavaScript. Compilation forces a runtime reload, breaks the active session, and is never required as a follow-up to a page-body edit.

NON-NEGOTIABLES
- Use handler signatures like `async (request, next) => { ... }` only inside `SCHEMA_HANDLERS`.
- `handlers` is an ARRAY, not an object.
- Call `next` intentionally and return its result on every path where it ran (`const result = await next?.handle(request); ...; return result;` or `return next?.handle(request);`). A `return` or `throw` BEFORE the call is a deliberate chain break, only to stop the request or replace the built-in behavior on purpose. Dropping the result, a bare `return;` after the call, or running off the end silently ends the chain for later handlers and the caller; clio's page lint warns `handler-without-next`.
- Prefer built-in `crt.*Request` names before inventing a custom request (named per "Custom namespace" below).
- Custom namespace (this rule owns it for requests, converters and validators): name every custom request, converter and validator with the namespace the target package's existing pages already use for their own custom names (for example `acme.SetDiscountRequest` when the package's pages use `acme.`). Use `usr.` only when the package has no custom namespace yet. Never use `crt.`, the namespace of Creatio built-ins. Read the namespace from the package's own pages with `get-page` before inventing a name. `usr.` in the examples of these guides is that default, not a requirement: the runtime registers converters and validators under any key (creatio-ui commit `cc78bd8be9b`, `schema-initializer.service.ts`), and clio rejects only a `crt.` converter key.
- Keep field validation in validators and simple value transforms in converters, not in handlers.
- Read and write page state through `request.$context`.
- Keep handler edits minimal and coupled: usually `SCHEMA_HANDLERS`, the triggering `viewConfigDiff` action, and `SCHEMA_DEPS` / `SCHEMA_ARGS` only when imports are actually required.

Rules enforced by the AST lint pass (run automatically on every `update-page` / `sync-pages` web body)
- The pass WARNS (the write still proceeds) on `request.$context.executeRequest(...)`
  (`handler-uses-context-execute-request`) and on a `process({ ... })` literal without `scopes`
  (`handler-process-without-scopes`); what each means and when to keep a working call: `page-schema-handlers-dispatch`.
- Fix the underlying body to clear any finding; do not strip the offending block to silence the diagnostic.

Page-body runtime shape
- The deployed page-body handler shape is an array of objects like:
  handlers: /**SCHEMA_HANDLERS*/[
    {
      request: "crt.HandleViewModelInitRequest",
      handler: async (request, next) => {
        const result = await next?.handle(request);
        const { $context } = request;
        await $context.set("UsrReady", true);
        return result;
      }
    }
  ]/**SCHEMA_HANDLERS*/
- Use `request` for the current request payload and `next` for the downstream handler chain.
- Do not guess the `next` placement. Choose it from the chain-control rules below.

Chain-control rules
- `next` placement is part of the behavior contract, not a formatting detail.
  | Intent | `next` placement | Why |
  | --- | --- | --- |
  | extend a built-in lifecycle flow and depend on the platform's default work (`init`, `resume`, `destroy`) | `const result = await next?.handle(request);` first, `return result;` last | preserve base loading/binding behavior before custom follow-up logic |
  | inspect or validate a request before the downstream chain decides what to do | run custom logic first; stop with a `return` before the call when the request may not continue, otherwise `return next?.handle(request);` | short-circuit invalid or unsupported cases early |
  | add a side effect only after the base behavior succeeds | `const result = await next?.handle(request);` first, then the side effect, then `return result;` | avoid firing post-success logic before the platform finishes |
  | fully replace or intentionally stop the built-in behavior | do NOT call `next`; return before it | break the chain only on purpose |
- `crt.HandleViewModelInitRequest` is the main example where omitting `next` can break built-in page loading.
- When the handler is pure pass-through for non-matching branches, prefer `return next?.handle(request);` so the downstream result is preserved explicitly.

Safe editing rules
- This guide is only for deployed page-body handlers inside the schema body returned by `get-page`.
- Prefer direct request wiring for simple open/create/save/delete/process/output actions.
- When the handler body needs `@creatio-devkit/common`, or when the task touches data access, system settings, process execution, or backend service calls, read `page-schema-creatio-devkit-common` first and then follow its AMD dependency, public-API, and fallback rules.
- Add `@creatio-devkit/common` to `SCHEMA_DEPS` and the matching alias to `SCHEMA_ARGS` only when the handler body actually needs SDK services or request execution helpers.
- Preserve the exact `/**SCHEMA_HANDLERS*/` comment markers around the handlers array; clio uses them to locate and validate the editable section.
- For page-body work, reuse the live SDK alias already present in the schema body when imports are required.
- Verify the edited body is syntactically valid JavaScript before calling `sync-pages`.
- Do not rewrite unrelated handlers or reorder the whole array unless the task specifically requires that refactor.

Anti-patterns
- Do NOT write `handlers: { ... }`; `handlers` must remain an array.
- Do NOT invent a custom request when an existing `crt.*Request` already matches the workflow.
- Do NOT choose raw `fetch(...)` to a platform endpoint before checking `page-schema-creatio-devkit-common` for a canonical `crt.*Request`, SDK service, or `sdk.Model` pattern.
- Do NOT invent placeholder SDK services such as `<Service>.subscribe(...)`; when SDK-based subscriptions are required, use a concrete service such as `sdk.MessageChannelService` and keep `SCHEMA_DEPS` / `SCHEMA_ARGS` aligned.
- Do NOT write `type: "crt.ShowDialog"` in imperative request code; use `type: "crt.ShowDialogRequest"`.
- Do NOT use `alert(...)`, `window.alert(...)`, `confirm(...)`, or `prompt(...)` to show a message from a handler; dispatch `crt.ShowDialogRequest` instead (message/actions under `dialogConfig.data`).
- Do NOT use `request.viewModel`, `request.sender`, `.$get(...)`, `.$set(...)`, or `request.$context.get(...)` in deployed page-body handlers.
- Do NOT omit `$context` or `scopes` when forwarding a request from one handler into another page-scoped handler chain.
- Do NOT reload a form page's `PDS` with `crt.LoadDataRequest` `dataSourceName: "PDS"` without an explicit `config.useLastLoadParameters: true`: it can drop the record filter and show another record. Use `refreshDataConfig` `RefreshSpecific` with `targetDataSourceNames: ["PDS"]` — see get-request-info `crt.LoadDataRequest`.
- For stale fields, status or stages on an open record page, follow the refresh decision in `get-guidance name=page-schema-handlers-requests`.
- Do NOT mutate unrelated request fields; only use documented control flags such as `preventAttributeChangeRequest` when that request type explicitly supports them.
- Do NOT parallelize multiple `$context.set(...)` calls with `Promise.all(...)` unless order independence is proven.

BEFORE SAVE CHECKLIST
- Does the requirement truly need a handler instead of a BUSINESS RULE, direct built-in request, validator, or converter?
- If this handler touches data access, syssettings, processes, or backend services, did you read `page-schema-creatio-devkit-common` before choosing the implementation pattern?
- Are the exact `/**SCHEMA_HANDLERS*/` markers still present around the handlers array?
- Is `SCHEMA_HANDLERS` still a JavaScript array section?
- Is every handler entry still an object with string `request` and `handler` fields?
- Do attribute-name guards use strict equality / inequality (`===` / `!==`) unless coercion is intentional?
- Is the `next` placement intentional (`before`, `after`, or omitted) for this exact workflow?
- Were built-in request names preferred before introducing any custom request, and does it use the package's namespace?
- Are `$context` and `scopes` forwarded in every imperative follow-up request that stays on the live page scope?
- If `fetch(...)` is still used, is there an explicit reason why no canonical `crt.*Request`, SDK service, or `sdk.Model` pattern from `page-schema-creatio-devkit-common` covers the scenario?
- Does page-state writeback use `await request.$context.set(...)` unless the task explicitly matches a compatibility pattern already present in the schema?
- Is this edit still using the canonical page-body API (`request.value`, `await request.$context["Attr"]`, `await request.$context.set(...)`) rather than a compatibility form?
- Was any new SDK import added through `SCHEMA_DEPS` / `SCHEMA_ARGS` using the existing page aliasing style?
