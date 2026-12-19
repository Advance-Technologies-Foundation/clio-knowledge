clio MCP agent execution guide

Scope
- This guide owns the executable mechanics for an agent that executes an already-approved plan against clio MCP.
- Business policy (gates, approvals, BA structure, model decisions) stays in the consumer repository.
- For canonical app-modeling and page-flow semantics, follow `docs://mcp/guides/app-modeling` and the per-task guides referenced from there.
- For diagnostic-first behavior in support runs, follow `docs://mcp/guides/support-mode`.

Availability and prerequisites
- Check that clio MCP is usable once, before the first clio operation, instead of finding a missing or dead server mid-run. It is usable when the host surfaces clio's resident tools as native tool-calls and a call to `get-tool-contract` answers. Another Creatio MCP server that lacks the clio app-modeling tools is not clio.
- A host that runs clio locally over stdio needs, on the developer's machine: the .NET runtime clio requires; clio itself (`dotnet tool install clio -g`, or the installed binary on PATH or named in the host's MCP server entry); and clio connected to the coding agent as a native stdio MCP server that runs `clio mcp-server`. A host that reaches clio over HTTP needs a reachable, compatible clio MCP endpoint instead.
- When a prerequisite is missing, or the server is configured but does not answer, report the missing prerequisite to the developer and stop. A target environment that is not registered yet is not a missing prerequisite: once clio answers, resolve it as in Environment targeting. The agent MUST NOT install .NET or clio, change the PowerShell execution policy, edit the host's MCP configuration, register environments without being asked, or start its own `clio mcp-server` to work around a missing native connection: these are the developer's fixes. How a host registers an MCP server differs by host and changes over time, so point to the host's own documentation instead of repeating its steps.
- On most hosts a newly connected MCP server becomes available only after the session reloads, so the run continues in a new session.

MCP transport rules
- clio MCP is a stdio MCP server that the host starts and reaches through its native tool-calls. Do not drive it with raw curl or a hand-written stdio client.
- Prefer a clio MCP tool for any operation that has one; run the local `clio` CLI through a shell only for an operation with no MCP equivalent, and return to MCP on the next call. Do not parse CLI text output where an MCP tool returns the same data as structured fields.
- On a local stdio host, the native clio MCP and every local `clio` CLI call MUST resolve the same clio binary, so they share one configuration and one list of registered environments. If a native call reports that an environment is not found while the CLI resolves it, reconcile which clio each side runs before going on; do not register a duplicate environment to work around it.
- Wrap tool arguments under the top-level `args` JSON object exactly as advertised by the tool schema (for example `{"args": {"environment-name": "...", "package-name": "..."}}`). Do not flatten, rename, or hoist canonical fields.
- Pass boolean MCP parameters as booleans, not strings.
- Use kebab-case JSON argument names exactly as advertised by the discovered tool contract (for example `environment-name`, `package-name`, `schema-name`).
- Always read the executable contract through `get-tool-contract` before the first invocation of any MCP tool in a workflow. The contract specifies exact parameter names, aliases, required fields, defaults, and response shapes.

Execution order
1. Verify MCP reachability with a native call to the resident `get-tool-contract` (see Availability and prerequisites).
2. Call `tools/list` and verify required tools exist for the planned steps. Long-tail (non-resident) tools such as the DataForge family are intentionally absent from `tools/list`; confirm them through `get-tool-contract` (`resident: false`) instead and invoke them via `clio-run` — do not treat their absence as missing.
3. Resolve executable contract metadata through `get-tool-contract` for each tool the plan invokes.
4. Resolve the execution branch (new-app vs existing-app) through the current clio contract and the relevant guidance resources.
5. Execute the approved schema mutation step using the current clio-owned preferred or fallback tool path.
6. Run the post-mutation refresh step required by the current clio guidance (for example `get-app-info` after `create-app` or `sync-schemas`).
7. If the plan requires page sync, execute the current clio-owned page inspection/write/verify flow.
8. Validate the final normalized result against the success/failure contract.
9. Report the implementation summary in conversation, citing only evidence returned by clio MCP.

Environment targeting
- `environment-name` is the name of a registered clio environment, never a URL. List the registered names with `list-environments`, and register a missing one with `reg-web-app` (through clio MCP, or the CLI where no MCP tool answers), passing the full application URL including its path. Whether a registration needs the developer's confirmation is the consumer workflow's decision.
- `reg-web-app` detects whether the instance runs on .NET or .NET Framework and stores it in the environment's `IsNetCore` value; do not detect or set it yourself unless detection fails.
- When several registered environments point at the same normalized URL, the choice is ambiguous: ask which name to use instead of picking one from an earlier run, an active-environment flag, or a familiar alias.
- If registration or login fails, report the error; do not retry with guessed credentials.
- Check a registered connection with `clio healthcheck -e <name>`.

Branching rules
- If `create-app` reports that the app or configuration schema already exists, stop the create flow and switch to the existing-app discovery flow (`list-apps` -> `get-app-info` -> `create-app-section`).
- Treat `create-app` as a DataForge-assisted create step. Do not add an automatic standalone `dataforge-status` or `dataforge-context` preflight in the standard new-app branch.
- Surface which branch actually ran in the persisted evidence and final report.
- Do not reinterpret `reuse` / `extend` / `create` decisions during execution. Execute the model decisions already recorded in the plan.
- If a requested schema step is not fully covered by recorded model decisions, stop with a blocker instead of improvising a new entity or lookup.
- If a requested schema step contradicts a final `reuse` or `extend` decision, stop with a blocker instead of honoring stale BA assumptions.

Schema sync recovery patterns
- When a `create-app-section` reuse step fails, read the actual error instead of assuming an entity-binding conflict: Creatio allows several sections per entity, so reusing an `entity-schema-name` that already backs a section is normally valid. A `does not exist` error means the `entity-schema-name` is wrong — fix the object name. A failure that asks for an explicit code means the caption is non-Latin — pass a Latin `code` (for example `Contacts` for caption `Контакти`). A detail-less `Failed to create section ...` rejection usually means a section with that code already exists — change the caption or `code`, or run `list-app-sections` to find and reuse the existing section. Do not fabricate a substitute entity that duplicates an existing schema's fields.
- When `create-app-section` returns `success: false` due to a metadata readback timeout (the error reports the section `was created but its metadata could not be loaded`, not a `Failed to create section` insert rejection) and `list-app-sections` confirms the section was actually created, proceed with the recovery path but first verify the auto-generated greenfield entity from `create-app`. Call `get-entity-schema-properties` on the app entity (for example `UsrTaskManagementApp`). If it still inherits from `BaseEntity` with only the auto-generated `UsrName` column and the section's `entity-schema-name` is a different entity, delete the orphaned entity using `delete-schema` before proceeding to page sync. If `delete-schema` fails, log a warning with the entity name and failure reason and continue to page sync. Record this cleanup attempt as a recovery action in the implementation evidence.
- Treat schema work as successful only when refreshed metadata is available immediately and no schema is left in `Database update required` state.
- If post-mutation refresh fails, stop with a blocker.
- Use `update-entity-schema` semantics inside `sync-schemas` to extend an existing main entity. Use `create-entity-schema` only for additional business objects with distinct meaning.
- Create lookup entities before entities that reference them.
- Prefer batched lookup seeding inside `sync-schemas`. Use `create-data-binding-db` only when the run explicitly needs a separate binding artifact, custom filter, or cross-package reference.
- `sync-schemas` retries transient network failures (DNS/reset/timeout/gateway) per operation on its own — do NOT wrap the whole call in your own retry for a transient flap.
- After an ambiguous `sync-schemas` failure (the request may have reached the server but the response was lost) or an `in-progress` answer, check the clio generation first. On clio after 8.1.0.175 (`get-tool-contract` for `sync-schemas` mentions `run-again`) send the SAME batch unchanged: it is not applied again, it answers that run's stored result (`earlier-run`) or `outcome-unknown`, so do not set `run-again` for it. On an older clio the same batch is applied again: after an `in-progress` answer follow its note; otherwise send it verbatim only when it contains ONLY schema operations, which are convergent (`create-lookup`, `create-entity`, `update-entity` come back `already-satisfied`/`reconciled` with no duplicate mutation); if the batch also seeds data or the response carried a `resume-plan`, follow the next bullet, because `seed-data` is not replay-safe. A durable collision surfaces as `success: false` + `outcome: collision` + `collision-info`: fix that real cause rather than reconstructing a partial batch.
- After a real failure whose cause you fixed, send ONLY `resume-plan.operations` (the failed op plus the not-run ops, already in re-submittable shape; a post-create seed failure becomes a standalone `seed-data` op instead of recreating the schema). It is required for `seed-data`, which is NOT replay-safe: a row with neither a `Name` nor an `Id` is inserted again. On clio after 8.1.0.175 the unchanged batch only answers its stored failure: when `resume-plan.operations` equals the batch you sent, or no `resume-plan` came back, send that batch with `run-again: true`, and only when every `seed-data` row carries a `Name` or an `Id`. `app-modeling-details` owns the full rule, `outcome-unknown` included.

Default value rules
- Seed rows create data only. A requirement like "defaults to New" still needs an explicit schema default or UI default in addition to the seed row.
- For lookup-backed field defaults, resolve the executable schema-side or page-side mechanism from the live contract and current page/runtime context. Do not guess field-level request shape from repo docs.
- Either mechanism must be in the page-sync plan and executed; never mark lookup defaults as `manualCheckPending` without evidence.

Page sync rules
- Page sync is mandatory when the run creates a new app or extends the main section entity with approved business fields.
- Read live page bodies through `get-page` and use `files.bodyFile` paths instead of manually parsing the raw response.
- Send the full `raw.body` string back to `sync-pages` or `update-page`. Do not send `bundle` or `bundle.viewConfig` fragments as the body payload.
- Use `sync-pages` for multi-page or plan-driven page writes. Use `update-page` only for a single-page save or dry-run workflow.
- For additive page edits that should not overwrite existing customizations, use `update-page` with `mode: "append"`.
- Validate page bodies with `validate-page` before persisting.
- For new apps or extended main entities, perform page edits after `sync-schemas` and the post-mutation refresh so that page bindings reference materialized columns.

Evidence and reporting
- Track execution evidence using these status buckets: `implemented`, `machineChecked`, `manualCheckPending`.
- Final user-facing status must be derived from the tool execution evidence reported in the conversation. Do not report planned items as implemented without confirmed evidence.
- If `create-app` returns a top-level `dataforge` block, treat it as advisory execution diagnostics. Do not treat degraded coverage or warnings as a blocker when the app shell itself was created successfully.
- Never claim UI acceptance is verified unless the corresponding evidence was returned by MCP tools.

Retry and failure policy
- Retry transient MCP transport failures up to 3 attempts with a short delay before fail-fast classification.
- `sync-schemas` already performs this per-operation transient retry internally and returns a `resume-plan` on a mid-batch abort; consume the resume-plan instead of re-running the whole batch (see Schema sync recovery patterns).
- For transient site reachability errors (DNS resolution failures, connect timeouts, temporary host-unreachable), retry the same registration/healthcheck path up to 3 additional attempts with 15-second delays before fail-fast classification.
- If required tools are missing in `tools/list`, stop with a blocker — but first check whether the tool is long-tail (non-resident): DataForge and other `resident: false` tools are expected to be absent from `tools/list` and are reached via `clio-run`, so their absence is not a blocker.
- If `get-tool-contract` cannot provide executable metadata, stop with a blocker.
- If any normalized tool result is unsuccessful, stop with a blocker and persist the raw evidence.
- Use standalone `dataforge-status`, `dataforge-context`, `dataforge-initialize`, and `dataforge-update` only in explicit inspection or remediation branches. Do not use them as automatic retries for the standard create flow.
- If the plan tries to create a second `BaseEntity` for the same primary record type as the resolved main section entity, stop with a blocker instead of executing it.

Completion criteria
- MCP reachability and contract discovery succeeded.
- All required schema sync steps executed and canonical context refreshed.
- No created or updated schema is left in `Database update required` state.
- Page sync executed and verified for every run that required it.
- Implementation summary reported in conversation from MCP evidence with explicit `implemented` / `machineChecked` / `manualCheckPending` buckets.