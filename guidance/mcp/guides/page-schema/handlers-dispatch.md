clio MCP page-schema handlers guide - dispatching requests from handler code

Split out of `page-schema-handlers`, which keeps the business-rules-first triage, the decision tree, the
non-negotiables (including "Custom namespace"), the chain-control rules and the save checklist; read that first.
This article is the authoritative owner of how handler code dispatches a request: the declarative vs imperative shape, the
API choice rules (`sdk.HandlerChainService.instance.process(...)` and `scopes`), the AST lint pass findings,
orchestration, and `crt.ShowDialogRequest` for any user-facing message. Which request to choose:
`page-schema-handlers-requests`.

Request shape quick reference
- Do NOT mix the declarative page-config shape with the imperative runtime-dispatch shape.
  | Use case | Shape | Canonical example |
  | --- | --- | --- |
  | declarative page config | `request` + `params` | `"clicked": { "request": "usr.AlertRequest", "params": { "message": "$AlertMessage" } }` |
  | imperative dispatch from handler code | `type` + flat payload fields + `$context` + usually `scopes` | `await sdk.HandlerChainService.instance.process({ type: "usr.AlertRequest", message: "Handler Chain works!", $context: request.$context, scopes: [...request.scopes] });` |
- API choice rules:
  | Context | Prefer | Why |
  | --- | --- | --- |
  | new dispatch code in a deployed page-body handler in `SCHEMA_HANDLERS` | `await sdk.HandlerChainService.instance.process({ type, $context: request.$context, scopes: [...request.scopes] })` | this is the documented `@creatio-devkit/common` dispatcher used uniformly by Creatio Academy SCHEMA_HANDLERS examples; `request.$context.executeRequest(...)` is not declared in the typed `@creatio-devkit/common` surface |
  | existing handler that already calls `request.$context.executeRequest(...)` and works | keep it; do not rewrite working code only to change the dispatcher | `executeRequest` dispatches through the same handler chain and fills in the page's scopes when the request carries none; shipped Creatio pages use both forms |
- Write new dispatch code with `sdk.HandlerChainService.instance.process(...)`, not `request.$context.executeRequest(...)`. Add `"@creatio-devkit/common"` to `SCHEMA_DEPS` and bind the import as `sdk` in `SCHEMA_ARGS`.
- Pass `scopes: [...request.scopes]` to every `process(...)` call unless the target request intentionally changes scope — including when converting an `executeRequest` call, which never needed it. A handler registered with scopes runs only for a request whose `scopes` contain one of them, and every `SCHEMA_HANDLERS` entry is registered with its page's scope, as are many platform handlers (for example the card-level `crt.SaveRecordRequest` and `crt.OpenPageRequest` handlers). Without `scopes`, `process(...)` reaches only handlers registered without scopes: a request handled by the page's own `SCHEMA_HANDLERS` never reaches its handler and resolves to `undefined` with no error, and a platform request runs only the unscoped part of its handler chain. Measured on Creatio 10.1.37 / .NET Framework in October 2026: from a page handler, `process({ type, $context })` to a request handled on the same page resolved to `undefined` without calling the handler, while `request.$context.executeRequest({ type, $context })` and `process({ type, $context, scopes: [...request.scopes] })` both called it with the same scopes. `[...request.scopes]` is safe inside a `SCHEMA_HANDLERS` handler: the handler itself runs only for requests that carry its page's scopes.

Rules enforced by the AST lint pass (run automatically on every `update-page` / `sync-pages` web body)
- Note: anti-shape detection that overlaps the existing regex content validators is handled by the regex layer with its own established wording, NOT by the lint pass. Handler-side examples already covered by the regex layer (and therefore NOT in the lint catalogue): `handlers` written as an object literal, and the forbidden handler-API patterns `request.viewModel` / `request.sender` / `request.$context.get(...)` / `request.$get(...)` / `request.$set(...)` (all five are rejected with their own Errors by `SchemaHandlerValidationService.ForbiddenHandlerApiRules`).
- WARNING (reported alongside the response, write still proceeds): `request.$context.executeRequest(...)` is flagged with `handler-uses-context-execute-request`. The call works; the warning is about the typed public API. Use `sdk.HandlerChainService.instance.process({ type, $context, scopes })` in new code, and keep `scopes` if you convert an existing call (see the API choice rules above).
- WARNING (write still proceeds): `sdk.HandlerChainService.instance.process({ ... })` whose object literal has no `scopes` property is flagged with `handler-process-without-scopes`. Add `scopes: [...request.scopes]`. clio 8.1.0.140 and earlier do not report this rule, so its absence there does NOT mean `scopes` is present. The rule reads only an object literal written inside the call; a request object built in a variable is not checked.
- Fix the underlying body to clear any finding; do not strip the offending block to silence the diagnostic. One exception: `handler-uses-context-execute-request` on an existing call that works is a recommendation for new code, not a defect — keep that call (see the API choice rules above).

Orchestration patterns
- Use `await sdk.HandlerChainService.instance.process({ type, $context, scopes })` when a deployed page-body handler forwards into another page-scoped request. This is the canonical SCHEMA_HANDLERS dispatcher per Creatio Academy.
- Use SDK/domain services such as `sdk.ProcessEngineService` when the task is direct service orchestration rather than request forwarding.

Dialogs from a handler
- Dialog and special cases:
- To show ANY user-facing message from a handler - a short confirmation, info, success, or error popup such as "Approved." or "Saved." - dispatch `crt.ShowDialogRequest` (shape below). "just show a short confirmation message" is a `crt.ShowDialogRequest`, NOT a browser dialog. This needs `@creatio-devkit/common` in `SCHEMA_DEPS` and the `sdk` alias in `SCHEMA_ARGS`. NEVER use `alert(...)`, `window.alert(...)`, `confirm(...)`, or `prompt(...)`: they are raw browser primitives, not the Freedom UI dialog, and are not acceptable in deployed page-body handlers.
  | User-visible name | Source reality | Params | Notes |
  | --- | --- | --- | --- |
  | `crt.ShowDialog` | source request is `crt.ShowDialogRequest`, handled by `crt.ShowDialogHandler` | `dialogConfig.data` with `message`, `actions`, optional `title` | in code author `type: "crt.ShowDialogRequest"`; `crt.ShowDialog` is the user-visible catalog label |
- Minimal `dialogConfig` shape - `message`, `actions`, and `title` go under `dialogConfig.data`, NOT directly on `dialogConfig` (it is a `MessageDialogConfig`; the platform renders `dialogConfig.data.message` / `dialogConfig.data.actions`). Placing them on `dialogConfig` directly opens an empty dialog with only the default OK button:
  await sdk.HandlerChainService.instance.process({
    type: "crt.ShowDialogRequest",
    dialogConfig: {
      data: {
        title: "<OptionalTitle>",
        message: "<MessageText>",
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

- Structure text longer than a line or two so the rendered dialog shows the conclusion first, followed by labelled lines, bullets for lists, and important numbers set apart. Put the conclusion in `title`; avoid a run-on paragraph that buries it.
- On Creatio 10.3.1338, `data.message` supports a string or an array of parts. For a simple string, use `\n` for a new line, a blank line between blocks, and a literal `•` at the start of a list item:

  ```js
  message: "Total: 3\n\nItems:\n• First\n• Second"
  ```

  For a text-heavy message, use the parts array to make the hierarchy explicit. A `divider` draws a line and a `block` displays a caption with its content indented beneath it:

  ```js
  title: "Review complete",
  message: [
    { type: "plain-text", message: "3 items checked" },
    { type: "divider" },
    { type: "block", title: "Items", content: [
      { type: "plain-text", message: "• First\n• Second" }
    ] }
  ]
  ```

  HTML is not rendered on 10.3.1338: tags such as `<b>` and `<ul>` appear as literal text, so they do not produce bold or real lists. Verify the rendered dialog. If it still shows one paragraph regardless of the supplied form, or the content cannot be expressed with these forms, use a modal page with labelled fields instead. Applicability to other Creatio versions is unverified.
