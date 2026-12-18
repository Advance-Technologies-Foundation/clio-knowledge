clio MCP sub-agent-authoring guide - read, create and change a Creatio.ai Sub-agent (get-sub-agent, create-sub-agent, modify-sub-agent)

Scope
This guide owns `get-sub-agent`, `create-sub-agent` and `modify-sub-agent`: reading, creating and changing a Workflows Sub-agent, the
Creatio.ai Skill with Where to use = Workflows that a business process calls with the Call Creatio.ai element. Calling
it from a process (the element, its mappings and branches, which Sub-agent a process may select) is
`process-call-creatio-ai`. A Prompt agents (chat) Sub-agent, a Prompt agent and a Workflow agent are out of scope: no
clio tool creates or changes them; the user does that in Creatio.ai.

Boundary: the three tools need clio 8.1.0.176 or later. If `get-tool-contract` has none of them, or `clio-run`
answers `unknown tool` for one, stop and tell the user to update clio. Do NOT write a Sub-agent through OData, data,
`call-service`, `create-schema` or SQL tools instead: the designer service these tools use also writes the default
rights and keeps the Workflows mode.

== Calling the tools ==
All three are long-tail tools: call them through `clio-run` (read the contract with `get-tool-contract` first):
clio-run { command: "create-sub-agent", args: { environment-name: "<env>", package-name: "Custom", code: "UsrAddressSplitter", caption: "Address splitter", prompt: "Split [#FullAddress#] into zip code and city.", description: "Splits a postal address into its zip code and city.", inputs: [ { name: "FullAddress", type: "MaxSizeText" } ], outputs: [ { name: "Zip", type: "LongText" }, { name: "City", type: "LongText" } ] } }
clio-run { command: "modify-sub-agent", args: { environment-name: "<env>", code: "UsrAddressSplitter", status: "Deactivated" } }
clio-run { command: "get-sub-agent", args: { environment-name: "<env>", code: "UsrAddressSplitter" } }
CLI: `clio get-sub-agent`, `clio create-sub-agent` and `clio modify-sub-agent` take the same arguments as kebab-case options; `--inputs`
and `--outputs` take the JSON array as a string.

== Reading a Sub-agent: get-sub-agent ==
Read-only: it reads through DataService and writes nothing to the environment, so it is safe on a product Sub-agent (the designer's read
writes a rights row each time). Never read a Sub-agent through `execute-esq` or `odata-read` on `CopilotIntent`
instead: a filter on `Code` there is silently ignored.
- LIST, without `code`: `sub-agents` `[{code, caption, status, package, writable, description, replaced-in, inputs,
  outputs}]`, sorted by code, inputs and outputs as `[{name, type}]`, no prompt. The parameters are read once per
  Sub-agent, for the first 50 only (a notice says so; absent parameters are unknown, not none). Narrow it with `search` (text in the code or in a caption in any culture,
  case ignored), `package-name` (the Sub-agent's package or a package that replaces it) and `status` (`Active`,
  `InDevelopment`, `Deactivated`). A list over the reply budget is cut, with a notice saying how many were left out:
  narrow it, never conclude that a Sub-agent left out does not exist.
- ONE, with `code`: `sub-agent` `{code, uid, package, writable, caption, status, mode, description, prompt, inputs,
  outputs, replacements}` with the values IN EFFECT: for a replaced product Sub-agent, the replacement's caption,
  status, description, prompt, inputs and outputs, while `uid` and `package` stay the product's, and `replacements`
  `[{uid, package}]` with a notice. Tell the user the values shown are the replacement's. `writable: false`: a Creatio-maintained package, so
  `modify-sub-agent` needs a writable `package-name` (== A product Sub-agent ==). It also lists `callers`: every
  process version whose Call Creatio.ai elements call the Sub-agent or a replacement of it (== Callers ==), so you
  can show the user what a change affects BEFORE the change.
- Refused, nothing read: list filters sent together with `code`, an unknown `status`, a code that breaks the code
  rule, no such Sub-agent, a code of another kind of schema, of a Prompt agents (chat) Sub-agent, of a Creatio.ai
  Agent or of a system Creatio.ai skill (the error says which).

== Create or modify ==
- Before creating, look for a Sub-agent that already does the job (`get-sub-agent` with `search`). One fits: use it, or
  change it with `modify-sub-agent`. Several fit: ASK the user.
- `create-sub-agent`: a NEW Sub-agent under a new code. A code any schema already uses is refused; never invent a
  second code to get round that refusal for the same job.
- `modify-sub-agent`: an EXISTING Workflows Sub-agent, found by `code`. A product Sub-agent (in a
  Creatio-maintained package) is changed through a replacement (== A product Sub-agent ==), never by creating a copy
  under a new code, unless the user asks for a separate Sub-agent.
- Creating a Sub-agent does not call it: build the Call Creatio.ai element afterwards (`process-call-creatio-ai`).

== create-sub-agent: required fields ==
`environment-name`, `package-name`, `code`, `caption`, `prompt`, `description`. Optional: `status`, `inputs`,
`outputs`, `culture`.
- The tool itself checks the prefix, that no schema uses the code and that the package is writable, and a refusal
  names the prefix or the package: do NOT call `get-schema-name-prefix` or `get-target-package` first.
- `package-name`: an existing WRITABLE package, e.g. `Custom` (its maintainer is the `Maintainer` system setting and it
  was not installed from an archive). A Creatio-maintained package is refused. Never pick one for the user: ask when
  the task names none.
- `code`: starts with the environment's schema-name prefix, case-sensitive (`Usr` by default): a letter, then letters,
  digits or `_`, at most 41 characters. No schema may use it, in any package and of any type: the platform refuses
  only a duplicate among Sub-agents, but two schemas of one name in a package break the package export.
- `caption`: the title in the element's Sub-agent list; at most 250 characters (a longer one is refused).
- `prompt`: the instructions the model follows; reference an input as `[#Name#]`.
- `description`: what the Sub-agent does; the model reads it to decide when the Sub-agent applies. Write it for the
  model, not as a label.
- `status`: `Active` (default), `InDevelopment` or `Deactivated`.
- `culture`: the culture of the captions you send, an ACTIVE culture of the environment; default `en-US`. Another
  culture is refused: a value in an inactive culture is stored where no user sees it. `create-sub-agent` writes the
  caption and each parameter caption in EVERY active culture, `culture` first: the platform refuses a new Sub-agent
  whose caption lacks the connected user's culture.

== Caption uniqueness ==
REFUSED: a caption equal, trimmed and ignoring case, to that of another Active or In development Workflows Sub-agent
in ANY active culture, as a user of that culture sees it (the default culture's caption where the culture has none,
the code where there is none). The platform saves a duplicate, and then the Call Creatio.ai element's Sub-agent list
fails for EVERY user. A Deactivated Sub-agent is not compared. Pick another caption; never deactivate another
Sub-agent to free a caption without the user's yes.

== Inputs, outputs and their types ==
`inputs` and `outputs`: `[{name, type, caption?, description?}]`. A `name` follows the code rule (without the prefix)
and must be distinct among ALL inputs and outputs, ignoring case. The types are exactly those the Sub-agent page
offers:
`Date`, `Time`, `DateTime`, `Guid`, `Boolean`, `LongText` (text up to 500 characters), `MaxSizeText` (unlimited text),
`Integer`, `Float2`, `Money`, `CompositeObjectList` (a collection: INPUTS ONLY, never an output).
The page's own names (`Text (500 characters)`, `Unlimited length text`, `Text (500)`, `Unlimited text`, `Decimal`,
`Currency`, `Unique identifier`, `Collection`) and the type UIds are accepted too. A bare `Text` is REFUSED as ambiguous: choose `LongText` or `MaxSizeText`.
REFUSED: a name the Call Creatio.ai element already uses, ignoring case: `ExecutionStatus`, `ExecutionStatusId`,
`ErrorMessage`, `WarningMessage`, `ResponseText`, `IntentSchemaUId`, `CopilotSessionId`, `CopilotRootSessionId`, and
the files slots `Files1`, `Files2`, ... The process tools cannot call a Sub-agent that has such a parameter.

== modify-sub-agent: full-replace semantics ==
Pass `code` and at least one of `caption`, `prompt`, `description`, `status`, `inputs`, `outputs`; `package-name` only
for a product Sub-agent. An empty `prompt` or `description` is refused.
- The designer's save replaces the WHOLE Sub-agent, so the tool reads the stored one, changes only the fields you send
  and saves it whole. Where to use, the LLM model, the JSON response schema and the captions of other cultures stay.
- `inputs` and `outputs` are COMPLETE lists, not patches: a stored parameter you leave out is REMOVED, `[]` removes
  all, an omitted list keeps them. MUST: read the Sub-agent with `get-sub-agent` (`code`) first, and send every stored
  parameter you keep plus the new one. A notice names every stored parameter the list removed: relay it.
- `prompt` and `description` replace the whole stored text. To add to or change part of a prompt (a product
  Sub-agent's above all), read it with `get-sub-agent` and send the whole text with your
  change; never send only the new sentence.
- A listed parameter is matched to the stored one by name, ignoring case. Without `type` it keeps its stored type,
  `Text` included (which a new parameter cannot take); a new parameter needs a type from the list above.
- `caption` is written in `culture`; the caption rule above applies to the new caption and to a change of status to
  Active or In development.
- A Sub-agent that answers with a JSON structure (set on the Sub-agent page) keeps NO outputs: every save clears them.
  `outputs` with any output is REFUSED for it and nothing is saved. Do not switch it yourself; tell the user it is
  switched to output parameters on the Sub-agent page.
- MUST: before removing or retyping a parameter, changing the status, or changing a Sub-agent you did not create in
  this task, read it with `get-sub-agent` (`code`), show the user its `callers`, and get a yes. Deactivating sends
  every caller down its failure branch (outcome `InactiveIntent`); In development does the same for a caller that
  runs with the permissions of a user without `CanDevelopAISkills`.

== A product Sub-agent: the replacement ==
A Sub-agent in a Creatio-maintained package cannot be saved where it is. `modify-sub-agent` changes it as the
Sub-agent page does: it saves a REPLACEMENT in the writable package `package-name` names (required here; an existing
replacement in that package is updated in place).
- Every process that calls the product Sub-agent then runs the replacement, product processes included.
- The save makes `package-name` depend on the package of the schema the replacement extends: the product package, or,
  when a replacement already exists in another package, THAT package. The answer's `replacement` names
  `{uid, package, updated-in-place, dependency}`, where `dependency` is what the save added, read before and after
  it (absent when nothing was added or it could not be read; a notice says which). Tell the user about it.
- MUST: get the user's yes for the replacement and the package before the call; name both.
- Undo: delete the replacement by its UId and package, never by code alone: it carries the product Sub-agent's code.
  The notice gives the command (`delete-schema <code> --remote --schema-uid <uid> --package-name <package>`), and
  then remove the dependency with `remove-package-dependency`. Do both only on the user's yes.
- A replacement HIDES later product updates of the Sub-agent: the replacement keeps its own full copy (prompt, description,
  inputs, outputs) and still wins over the product package, so every process keeps running the replacement's values
  until the replacement is deleted. Tell the user when you save one; after an update, compare the replacement with
  the product Sub-agent before keeping it.
- A Sub-agent that already has a replacement in ANOTHER package is reported with a notice, and that replacement's
  callers are listed too: a process may run that replacement rather than your change, and deleting yours brings
  that one back, not the product Sub-agent. Tell the user.

== Another environment: access rights ==
A Sub-agent moved to another environment in a package (its own or a replacement) is not available to users there
until its access rights are bound to that package by hand; the Sub-agent page warns about it too. Neither tool binds
them. When the package is meant for another environment, tell the user to bind the rights before exporting it.

== Callers: re-check them ==
`get-sub-agent` with `code` lists them before a change. After one, when inputs or outputs change, the status changes or
a replacement is saved, `callers` lists every process version that calls it, in ALL packages (yours, other writable ones and Creatio-maintained ones) and every version,
not only the active one: `{process, caption, package, version, active, writable, elements}`. A process
whose metadata cannot be read, or whose element takes the Sub-agent from a parameter, is listed too.
- Only Call Creatio.ai elements of processes are scanned: a Freedom UI page or code (a script task, a user task, a
  service) that calls the Sub-agent is not listed. An empty `callers` is "no process element calls it", never "nothing
  calls it": say so to the user.
- For each caller: `describe-business-process` (`process-name` with `element=<name>`) and read `inSync` and `drift` of
  its `creatioAi` block. Re-sync a writable caller's element as `process-call-creatio-ai` (== Changing it ==) says;
  its reader guard decides whether a removed or retyped parameter can go. Report a caller that is not writable to
  the user: it keeps its stale parameters until its owner re-syncs it.
- `callers` lists versions: which one to edit is `process-versions`.
- A notice that the callers are UNKNOWN (the scan failed, or a read by code outlasted 60 seconds) is not "none": tell the user, and do not report the change
  as safe for callers.
- The first scan on an environment reads every process and can take tens of seconds; later scans read only processes
  changed since.

== The answer ==
`success: true` means the Sub-agent was saved; `sub-agent` is it as read back: code, uid, package, caption, status,
mode (Workflows), inputs and outputs. Tell the user the code, the package and the status.
`success: false` with `error`: nothing was saved; every check runs before the first write. Fix what `error` names;
never repeat the call unchanged.
Nothing is compiled and the site does not restart: a process can call the Sub-agent at once.

== Notices: the save stands ==
Every notice comes with `success: true`. Relay each one; never repeat the call because of one: a repeated save of a
product Sub-agent writes another rights row each time.
- In development: saved, but only users with the `CanDevelopAISkills` operation can select it in the Call Creatio.ai
  element; on an environment without that operation nobody can. A process that already calls it still runs it,
  unless the process runs with the permissions of a user without the operation: that call ends `InactiveIntent`. Tell
  the user to activate it before a process that calls it goes live.
- The element's Sub-agent list fails after the save: the Call Creatio.ai element cannot list Sub-agents for anyone.
  Tell the user; a duplicate caption is the usual cause.
- A step after the save failed (the list read, the rights check, the caller scan, the read-back): the Sub-agent is
  saved; the notice says what is unknown.
- The platform's answer to the create was lost and the code was then found stored: created. When it was not found,
  the outcome is reported as UNKNOWN, not refused: read the code with `get-sub-agent`
  before any retry.
- The replacement's package dependency, a replacement in another package, removed parameters, callers to re-sync:
  above.
- A read refused with "The platform refused to read CopilotIntent" while another Sub-agent is being saved: nothing was
  changed; repeat the call a few seconds later, once.

Evidence: clio unit and MCP end-to-end tests; measured Dec 2026 on Creatio 10.3 (.NET Framework, MSSQL): create,
its refusals (code, caption, package, inactive culture, reserved names), modify, In development, deactivation, a JSON
structure clearing outputs, product replacements in one and in three chained packages (each depending on the previous
replacement's package) deleted with their dependencies; seven isolated agent runs, where the ignored `Code` filter on
`CopilotIntent` was measured; an Agent and a system skill are not `CopilotIntent` rows; `CopilotIntentParameter`
serves one Sub-agent per read. QA retest Dec 2026 of the three tools on Creatio 10.3.1469 (.NET 8, PostgreSQL) and
10.3.1468 (.NET Framework, MSSQL): the earlier defects (4 major, 14 minor) confirmed fixed on both. Rights binding:
the Sub-agent page's own warning (CrtCopilot). Not measured: a replacement after a product update.
