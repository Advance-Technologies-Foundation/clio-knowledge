clio MCP sub-agent-authoring guide - create and change a Creatio.ai Sub-agent (create-sub-agent, modify-sub-agent)

Scope
This guide owns `create-sub-agent` and `modify-sub-agent`: creating and changing a Workflows Sub-agent, the
Creatio.ai Skill with Where to use = Workflows that a business process calls with the Call Creatio.ai element. Calling
it from a process (the element, its mappings and branches, which Sub-agent a process may select) is
`process-call-creatio-ai`. A Prompt agents (chat) Sub-agent, a Prompt agent and a Workflow agent are out of scope: no
clio tool creates or changes them; the user does that in Creatio.ai.

Boundary: both tools need clio <CLIO-SUB-AGENT-TBD> or later. If `get-tool-contract` has neither, or `clio-run`
answers `unknown tool` for one, stop and tell the user to update clio. Do NOT write a Sub-agent through OData, data,
`call-service`, `create-schema` or SQL tools instead: the designer service these tools use also writes the default
rights and keeps the Workflows mode.

== Calling the tools ==
Both are long-tail tools: call them through `clio-run` (read the contract with `get-tool-contract` first):
clio-run { command: "create-sub-agent", args: { environment-name: "<env>", package-name: "Custom", code: "UsrAddressSplitter", caption: "Address splitter", prompt: "Split [#FullAddress#] into zip code and city.", description: "Splits a postal address into its zip code and city.", inputs: [ { name: "FullAddress", type: "MaxSizeText" } ], outputs: [ { name: "Zip", type: "LongText" }, { name: "City", type: "LongText" } ] } }
clio-run { command: "modify-sub-agent", args: { environment-name: "<env>", code: "UsrAddressSplitter", status: "Deactivated" } }
CLI: `clio create-sub-agent` and `clio modify-sub-agent` take the same arguments as kebab-case options; `--inputs`
and `--outputs` take the JSON array as a string.

== Create or modify ==
- Before creating, look for a Sub-agent that already does the job (`process-call-creatio-ai`, == Which Sub-agent ==,
  FINDING ONE, owns the read). One fits: use it, or change it with `modify-sub-agent`. Several fit: ASK the user.
- `create-sub-agent`: a NEW Sub-agent under a new code. A code any schema already uses is refused; never invent a
  second code to get round that refusal for the same job.
- `modify-sub-agent`: an EXISTING Workflows Sub-agent, found by `code`. A product Sub-agent (in a
  Creatio-maintained package) is changed through a replacement (== A product Sub-agent ==), never by creating a copy
  under a new code, unless the user asks for a separate Sub-agent.
- Creating a Sub-agent does not call it: build the Call Creatio.ai element afterwards (`process-call-creatio-ai`).

== create-sub-agent: required fields ==
`environment-name`, `package-name`, `code`, `caption`, `prompt`, `description`. Optional: `status`, `inputs`,
`outputs`, `culture`.
- `package-name`: an existing WRITABLE package, e.g. `Custom` (its maintainer is the `Maintainer` system setting and it
  was not installed from an archive). A Creatio-maintained package is refused. Never pick one for the user: ask when
  the task names none.
- `code`: starts with the environment's schema-name prefix, case-sensitive (`Usr` by default): a letter, then letters,
  digits or `_`, at most 41 characters. No schema may use it, in any package and of any type: the platform refuses
  only a duplicate among Sub-agents, but two schemas of one name in a package break the package export.
- `caption`: the title in the element's Sub-agent list.
- `prompt`: the instructions the model follows; reference an input as `[#Name#]`.
- `description`: what the Sub-agent does; the model reads it to decide when the Sub-agent applies. Write it for the
  model, not as a label.
- `status`: `Active` (default), `InDevelopment` or `Deactivated`.
- `culture`: the culture the captions are written in, an ACTIVE culture of the environment; default `en-US`. Another
  culture is refused: a value in an inactive culture is stored where no user sees it.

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
The page's own names (`Text (500)`, `Unlimited text`, `Decimal`, `Currency`, `Unique identifier`, `Collection`) and
the type UIds are accepted too. A bare `Text` is REFUSED as ambiguous: choose `LongText` or `MaxSizeText`.
A name the Call Creatio.ai element reserves (its fixed parameters, `Files<N>`) makes the element refuse the
Sub-agent later: `process-call-creatio-ai` lists them.

== modify-sub-agent: full-replace semantics ==
Pass `code` and at least one of `caption`, `prompt`, `description`, `status`, `inputs`, `outputs`; `package-name` only
for a product Sub-agent. An empty `prompt` or `description` is refused.
- The designer's save replaces the WHOLE Sub-agent, so the tool reads the stored one, changes only the fields you send
  and saves it whole. Where to use, the LLM model, the JSON response schema and the captions of other cultures stay.
- `inputs` and `outputs` are COMPLETE lists, not patches: a stored parameter you leave out is REMOVED, `[]` removes
  all, an omitted list keeps them. To add one parameter, send every existing one plus the new one. Read the stored
  parameters first (`process-call-creatio-ai`, FINDING ONE, step 3).
- A listed parameter is matched to the stored one by name, ignoring case. Without `type` it keeps its stored type,
  `Text` included (which a new parameter cannot take); a new parameter needs a type from the list above.
- `caption` is written in `culture`; the caption rule above applies to the new caption and to a change of status to
  Active or In development.
- MUST: before removing or retyping a parameter, deactivating, or changing a Sub-agent you did not create in this task,
  tell the user that every process calling it is affected and get a yes. Deactivating sends every caller down its
  failure branch (outcome `InactiveIntent`).

== A product Sub-agent: the replacement ==
A Sub-agent in a Creatio-maintained package cannot be saved where it is. `modify-sub-agent` changes it as the
Sub-agent page does: it saves a REPLACEMENT in the writable package `package-name` names (required here; an existing
replacement in that package is updated in place).
- Every process that calls the product Sub-agent then runs the replacement, product processes included.
- The save makes `package-name` depend on the product package. The answer's `replacement` names
  `{uid, package, updated-in-place, dependency}`; tell the user about the dependency.
- MUST: get the user's yes for the replacement and the package before the call; name both.
- Undo: delete the replacement in the package the answer named (it carries the product Sub-agent's code, so check the
  package before deleting), then remove the dependency with `remove-package-dependency`. Do both only on the user's
  yes.
- A Sub-agent that already has a replacement in ANOTHER package is reported with a notice, and that replacement's
  callers are listed too: a process may run that replacement rather than your change. Tell the user.

== Callers: re-check them ==
When inputs or outputs change, the Sub-agent is deactivated or a replacement is saved, `callers` lists every process
version that calls it, in all packages: `{process, caption, package, version, active, writable, elements}`. A process
whose metadata cannot be read, or whose element takes the Sub-agent from a parameter, is listed too.
- For each caller: `describe-business-process` (`process-name` with `element=<name>`) and read `inSync` and `drift` of
  its `creatioAi` block. Re-sync a writable caller's element as `process-call-creatio-ai` (== Changing it ==) says;
  its reader guard decides whether a removed or retyped parameter can go. Report a caller that is not writable to
  the user: it keeps its stale parameters until its owner re-syncs it.
- `callers` lists versions: which one to edit is `process-versions`.
- A notice that the callers are UNKNOWN (the scan failed) is not "none": tell the user, and do not report the change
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
- In development: saved, but only users with the `CanDevelopAISkills` operation can select or run it (a run under a
  user without it ends `InactiveIntent`); on an environment without that operation nobody can. Tell the user to
  activate it before a process that calls it goes live.
- The element's Sub-agent list fails after the save: the Call Creatio.ai element cannot list Sub-agents for anyone.
  Tell the user; a duplicate caption is the usual cause.
- A step after the save failed (the list read, the rights check, the caller scan, the read-back): the Sub-agent is
  saved; the notice says what is unknown.
- The platform's answer to the create was lost and the code was then found stored: created. When it was not found,
  the outcome is reported as UNKNOWN, not refused: look for the code (`process-call-creatio-ai`, FINDING ONE, step 2)
  before any retry.
- The replacement's package dependency, a replacement in another package, callers to re-sync: above.

Evidence: clio <CLIO-SUB-AGENT-TBD> unit tests and MCP end-to-end tests; measured Dec 2026 on Creatio 10.3
(.NET Framework, MSSQL): create, the code, caption, package and inactive-culture refusals, modify, the In development
notice, deactivation, and a product Sub-agent changed through a replacement in a custom package, then deleted with
its dependency removed. .NET 8 and PostgreSQL: not measured.
