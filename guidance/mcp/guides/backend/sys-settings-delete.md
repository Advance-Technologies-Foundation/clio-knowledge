clio MCP sys-settings-delete guide — deleting a system setting

A details article of the system settings guide, reached through `sys-settings`, which owns the other sys-settings tools, their call shapes and the value types. This article is the authoritative owner of deleting a setting with `delete-sys-setting`. `sys-settings-shipping` owns removing a setting from a package that ships it; `data-bindings` owns the binding rules cited here by name.

Boundary: `delete-sys-setting` needs clio 8.1.0.<CLIO-SYSSET-DELETE-TBD> or later. If `get-tool-contract` has no `delete-sys-setting`, or `clio-run` answers `unknown tool` for it, stop and tell the user to update clio. Do NOT delete a setting through OData, data, `call-service` or SQL tools instead.

What a delete removes
- One setting, found by its exact `code`, with every value it has (the All employees default and each user or role value), its names in every language and its access rights. It uses the platform call the System settings section uses. It is irreversible and local to this environment: other environments keep the setting.
- Whatever reads the setting by code fails afterwards: an entity column default taken from it, `[#SysSettings.<Code>#]` in a process formula or script, C# `SysSettings.GetValue`, client code. The tool cannot see those, so every preview carries the `usages-not-checked` warning. For a setting the user did not create in this session, search the workspace for the code and tell the user what you found before you ask.

Preview, the user's yes, then confirm
- Call `delete-sys-setting` through `clio-run` with `{ "args": { "environment-name": "<env>", "code": "<Code>" } }` and no `confirm` first. It changes nothing and answers `status: needs-user-confirmation` with `setting`, `values` (`all-employees`, `user-values`, `role-values` and the units by name and kind), `bindings`, `warnings` and `plan-checksum`.
- MUST: show that preview to the user with every warning (`values-of-other-units` says how many user and role values go with the setting; `portal-readable` says portal users read it) and get an explicit yes in chat for THIS setting on THIS environment. The host's approval of the call is not the user's yes, and an auto-approve mode skips it. Only then send the same call with `"confirm": true` and the preview's `plan-checksum`.
- `plan-changed`: the setting, its value rows or its bindings changed since the preview. Show the new preview it carries and ask again. `confirm: true` without `plan-checksum` answers `invalid-request`.
- CLI: `clio delete-sys-setting -e <env> --code <Code> --preview`, ask the user, then the same command with `--confirm --plan-checksum <value>`. Always pass `--plan-checksum`: without it `--confirm` deletes whatever the setting holds at that moment.

Refusals: nothing is deleted
- `bound-in-package`: a data binding in a package editable on this environment ships the setting; `bindings` lists each binding with its package. Relay them as they are and tell the user which packages ship the setting. Either the user removes it from those packages first (`sys-settings-shipping` owns that), or, only if the user explicitly agrees to delete it here while those packages keep shipping it (their next install, here or on another environment, creates it again), preview again with `keep-package-bindings: true` (CLI `--keep-package-bindings`) and confirm that preview. MUST: never set `keep-package-bindings` on your own; it is a separate yes, not part of the delete yes. A refusal is answered before the checksum is compared, so confirming a refused setting answers the refusal again.
- `foreign-package`: a binding in a package that cannot be edited on this environment ships the setting (created by a third-party publisher or installed from the file archive; `data-bindings` owns the rule). Stop and tell the user: the setting belongs to that package, and no option overrides it.
- `code-without-prefix`: no package ships the setting and its code lacks this environment's prefix, so it is treated as a product setting. Stop and tell the user. Create your own settings with the environment prefix, so they stay deletable.
- `forbidden`: the connected user lacks the `CanManageSysSettings` or the `CanManageSolution` operation. Tell the user.
- `not-found`: no setting has this exact code. `did-you-mean` names a code that differs only in case; use it only after the user confirms it is the setting they meant.
- Never work around a refusal with `odata-delete`, `remove-data-binding-row-db`, SQL or permission changes.

After the confirmed call
- `deleted` (`success: true`) is answered only when a read-back finds neither the setting nor any of its values. Verify: `get-sys-setting` answers `success: false` with `error-category` `NotFound` (`success: true` with an empty value means the setting still exists without an All employees value), and `list-sys-settings` no longer lists the code. Browser sessions that are already open read the code as not found too; no restart is needed.
- `delete-unverified`: the outcome is unknown, whether the call completed or failed. Check with `get-sys-setting` before any retry; never repeat the confirmed call blind.
- `delete-failed` or `unavailable`: read `error`, tell the user, and preview again before any retry.
- Warning `metadata-cache-stale`: the platform answered that it deleted nothing while the database has no row of the setting left. Follow the warning's `remedy`: read the setting with `get-sys-setting`, or, when clearing the cache failed too, restart the application only after the user agrees.

Evidence
- Measured through clio MCP and CLI on Creatio 10.3 (.NET Framework, MSSQL) on 2026-12-14: a Text setting deleted and then read as `NotFound`; a personal setting with one user value and one role value deleted with `values-removed: 3` and no value row left; an Integer (cached), a Date and a SecureText setting deleted while `QuerySysSettings` reported each code as not found in an open and in a new browser session; a setting bound in a scratch package refused with `bound-in-package`, then deleted with `keep-package-bindings: true` while both bindings stayed in the package; a code without the prefix refused; in a ru-RU profile the preview showed the ru-RU name and the delete left no name in any language. .NET 8 and PostgreSQL: not measured.
