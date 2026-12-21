clio MCP schema-deletion guide — deleting one schema with delete-schema

This article is the authoritative owner of deleting one schema from an environment with `delete-schema`: what it deletes and leaves behind, its two modes, which layer it picks, the guard arguments, and file system mode. `core-rules` owns the confirmation every destructive call needs; it is restated below as a MUST because this article is where the delete happens. Other deletes have their own owners: an app section `existing-app-maintenance`, a DCM case `process-dynamic-case`, a system setting `sys-settings-delete`, a package dependency `package-dependencies`.

What it deletes
- One layer of one schema, of any workspace item type: entity, client unit (Freedom UI and Classic pages, modules), source code, process, DCM, process user task, campaign, service, add-on, Copilot intent, localization schema, SQL script, data binding, assembly.
- It cannot be undone. Deleting an entity schema removes its metadata only: the database table, its columns and its data stay (clio 8.1.0.140 or later says so in the result). Tell the user before the call.
- `delete-schema` is a long-tail tool: call it through `clio-run`. CLI: `clio delete-schema <SchemaName> -e <env>` with `--remote`, `--package-name`, `--schema-uid`, `--checksum`. From clio 8.1.0.163 an argument the tool does not know refuses the call; an older clio ignores it without a word.

MUST before the call
- Name the exact schema, its package and the environment to the user, say that the delete cannot be undone (for an entity, that the table and data stay), and get an explicit yes in chat for THIS schema on THIS environment. The host's approval of the call is not the user's yes, and an auto-approve mode skips it.
- A schema name is not a unique target. A replacing schema has one layer per package that changes it, and each layer is a separate schema with the same name. Decide which package's layer goes before you ask, and name it.

Two modes
- Workspace mode (the default, `remote` false or absent): `workspace-path`, the absolute path of the local workspace, is required. The schema must be stored in one of the packages that workspace lists, else the call fails with `Schema '<name>' is not part of the current workspace`. A name stored in more than one workspace package is refused as ambiguous.
- Remote mode (`remote: true`): deletes by name directly from the environment, with no workspace. Pass `schema-name` and `environment-name`. Without guard arguments it deletes the FIRST layer with that name that the platform lists, whatever package holds it, so a name with layers in several packages can lose another package's layer.

Guard arguments (clio 8.1.0.163 or later)
- MUST: before relying on a guard, confirm that `get-tool-contract` lists `package-name` for `delete-schema`. An older clio does not know the guards and ignores them without a word, so a "guarded" remote delete there still deletes the first layer with the name.
- `package-name`: delete only the layer stored in this package. `schema-uid`: only the layer with this UId. `checksum`: only while the stored `SysSchema` checksum still equals the one you read or saved (for a page, `editable.checksum` from `get-page`).
- In remote mode, pass `package-name` with the package the user agreed to: a wrong guess then becomes a refusal that lists the layers found, instead of a deleted layer. To undo a schema you created in this task, pass all three, taken from your own create or save result.
- Every precondition is checked before anything is deleted. A refusal starts with `Delete refused (conflict: <reason>)` and says `Nothing was deleted.`:
  - `package-mismatch` or `schema-uid-mismatch`: no layer matches; the message lists the layers it found. Tell the user and ask again; never retry with another package on your own.
  - `ambiguous-target`: more than one layer still matches; add `schema-uid` and `package-name`.
  - `checksum-mismatch`: the schema changed since you read it. Never retry with the checksum the error reports without the user's confirmation.
  - `checksum-unavailable`: the stored checksum is empty or unreadable, so the delete cannot be checked; it is never skipped.
- On a clio before 8.1.0.163 there are no guards. For a remote delete, confirm first that the name has one layer (for a page, the `get-page` `hierarchy`); when it has more, use workspace mode or ask the user to delete the layer in the Configuration section.

File system mode
- The platform delete removes database records only. When the environment is in file system mode, clio 8.1.0.140 or later also removes the item's folders (`Schemas/<name>/`, `Resources/<name>.*/`, `Data/<name>/`, `SqlScripts/<name>/`, `Assemblies/<name>/`) from the package folder under the environment's registered `EnvironmentPath`, or from the linked repository for a package linked with `link-from-repository`.
- When clio cannot remove them, or cannot read the mode, the result carries a warning that lists the folders left behind. Remove them by hand: otherwise the next `pkg-to-db` registers the item again, and a later publish can fail with `Item with name "<name>" not found`.

After the call
- A success names the deleted layer's package and UId; relay them. A refusal deleted nothing. Any other failure carries the platform's or the transport's message, and after a transport error the outcome is unknown: read the layers again before any retry. After a success, a retry only fails with `not found`.
