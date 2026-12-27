clio MCP file system mode (FSM) guide

Scope
- Owns switching a registered Creatio environment's file design mode (FSM) on and off through
  `get-fsm-mode`/`set-fsm-mode`, and the ordering rules for combining that switch with
  `link-from-repository-*` package linking. `core-rules` cites this article for FSM's
  workspace-specific build/deploy rules; this article is their owner.
- Owns the fast edit-and-look loop for client (JavaScript) schema bodies in both modes, file system
  and database: see "Fast loop for client schema bodies".
- For package compilation itself once FSM is on, follow the canonical DLL activation cycle owned
  by `core-rules`; this article does not restate it.

Check state before switching
- Call `get-fsm-mode` before `set-fsm-mode`. Do not assume an environment's current mode from
  this session's history — another process or operator may have changed it since.

Complete local package flow
- Before export, identify the package and preserve any repository edits. Export is database-to-filesystem; `pkg-to-db` is filesystem-to-database. Neither direction is a merge of competing edits.
- Exporting in a shared workspace: `pkg-to-file-system` has no package filter, so it exports the whole environment, not one package, and deletes on-disk items the database lacks; `set-fsm-mode on` and the preparation step of `link-from-repository-*` export the same way. When several sessions or agents work in one workspace, one session's on-disk-only work (a schema edit not yet imported with `pkg-to-db`, a binding folder written locally) is deleted by another session's export. Observed with clio 8.1.0.146: a parallel session's export deleted another session's on-disk-only `SysSettings_*` / `SysSettingsValue_*` binding folders. MUST NOT export while another session may hold on-disk-only work: confirm with the user that none does, or have every session import (`pkg-to-db`) or commit first. To put one DB-first data binding on disk, use the single-binding route in `get-guidance name=data-bindings` instead of an export.
  Evidence: [`LoadPackagesToFileSystemCommand.cs`](https://github.com/Advance-Technologies-Foundation/clio/blob/38f48025490a34f1d9c58ce089d97150e64cfe93/clio/Command/LoadPackagesToFileSystemCommand.cs) (no package option; the platform's `LoadPackagesToFileSystem` call is environment-wide).
- Enable FSM and verify its effective state. Unlock the intended editable package when required, complete `pkg-to-file-system`, and verify its `descriptor.json`, `Schemas/` and resources actually exist. A folder containing only generated source/binaries is not a complete editable package export.
- Preserve the exported package in the intended repository before linking it. Check `repoPath`, package selection and resolved environment path with the link tool's dry run, then verify the resulting link target. Follow the unlink/export rules below whenever exporting again.
- Edit the linked source and import package definitions with `clio pkg-to-db -e <ENV>`. The one edit that is live before the import is the body (`.js`) of an existing client schema (see "Fast loop for client schema bodies"); resources, metadata, descriptors and new schemas are not. Import before you hand over, so the database matches the disk. `pkg-to-db` has no package filter: it imports every package over the database. First bring work that exists only in the database to disk (data bindings: `data-bindings`). If you use `pkg-to-file-system` for that, MUST commit the on-disk edits before it, then review `git diff` and restore the committed edits it reverted or removed, keeping what it brought from the database, before `pkg-to-db`. The export overwrites resources edited on disk and removes schemas the database does not have; only the changed body of an existing client or C# schema stays as it is on disk. Without the restore, the import loads the old captions and no new schema. Read the schema back to prove the expected edit reached the environment. This imports definitions, not package data rows; use the package installation/data-binding workflow for data (`data-bindings` owns why a DB-first binding write in FSM does not reach the package folder and how to bring it there).
- Client-only edits require a browser reload and readback, not a C# compile and not a restart; which reload shows the edit depends on how it was saved (next section). For changed backend source use the workspace's supported build/deploy path and the activation cycle in `core-rules`; a successful metadata import does not build or activate a DLL. For disagreements read `backend-deployment-troubleshooting`.
- Deleting a schema in FSM: the platform delete removes database rows only, and the item's folders (`Schemas/<name>/`, `Resources/<name>.*/`; `Data/<name>/` for a data binding) stay in the package folder. Leftovers break the next publish of ANOTHER schema (`Item with name "<deleted>" not found`), and the next `pkg-to-db` registers the deleted item again. A `Data/<name>/` that git leaves holding only ignored `Localization/` files has no `descriptor.json` and fails the next `push-workspace` install with `Invalid descriptor:`. clio 8.1.0.139 and earlier report the delete and say nothing about the folders. Later builds that clean up remove them when clio knows the site folder (the environment's `EnvironmentPath`, or `--ep`; with `--uri` only `--ep`), and otherwise list the folders left behind in the result. In both cases remove any such folder still on disk before the next schema publish, `pkg-to-db` or `push-workspace`. MUST: remove only the folders named for the deleted item, after confirming their exact paths with the user and checking (`git status`) that they hold no uncommitted work — the package folder is usually linked into the user's repository.
- Before deleting a disposable environment, remove its repository link and restore the real package directory so cleanup cannot traverse into preserved repository content.

Fast loop for client schema bodies
- For the body of an EXISTING client schema (a Freedom UI page or a JavaScript module), do not run `push-workspace`, a compile or a restart just to look at the edit. Save it one of these ways, then reload the browser tab:

  | Mode | Save the body with | Then |
  |---|---|---|
  | Database or FSM | `update-page` / `update-client-unit-schema` | normal reload |
  | FSM | edit `Schemas/<name>/<name>.js` on disk | reload with the DevTools Network option "Disable cache" on |
  | FSM | the same edit, then `pkg-to-db` | normal reload |

- An edit on disk alone does not change the URL of the schema, and the browser may keep that URL for a year. A normal reload and a hard reload both keep showing the old body, because the page scripts load dynamically after the reload. An old body in the browser is therefore not proof that the edit failed: turn "Disable cache" on, or import. A save through clio and an import both change the URL.
- Until the import, an edit on disk does not change the checksum in the database either, so the conflict check of `update-page` / `update-client-unit-schema` does not notice it. After such an edit MUST read the body again (`get-page`, or `get-client-unit-schema` through `clio-run`) before saving that schema through clio: in FSM the read returns the body from disk, while a body based on an earlier read overwrites the edit without a conflict.
- MUST reload the tab. Leaving the page and opening it again inside the application keeps the old body in both modes, even though the server announces the change.
- In FSM a save through `update-page` / `update-client-unit-schema` also writes the schema on disk (its `Schemas/<name>/` folder, and `Resources/<name>.ClientUnit/` for captions passed in `resources`), so no `pkg-to-file-system` is needed after it. In database mode the save reaches the database only.
- To keep the workspace in step, save from its own file:
  - First read the current body and its checksum (`get-page`, or `get-client-unit-schema` through `clio-run`).
  - MUST check that `packages/<PKG>/Schemas/<name>/<name>.js` matches that body. If it does not, bring the file up to date before editing, because the save replaces the whole body and a stale file silently drops newer changes.
  - Then edit the file and pass its absolute path as `body-file` with the checksum you just read as `checksum` (`update-page` in the default `replace` mode); without `checksum`, `update-client-unit-schema` compares nothing. The workspace then already holds the saved body.
  - When you add new operations to a page that already has its own, follow the write modes in `page-modification-overview`: it sends only the new operations with `append` (a body in the full `viewModelConfig` / `modelConfig` form needs `replace`), and an `append` save needs the capture below.
- Capture the save with `restore-workspace` when the workspace does not hold it:
  - If the body came from anywhere else, or the save changed resources (`resources`, or the `Usr*` keys that `update-page` registers itself and lists in `registeredResourceKeys`), run `restore-workspace` before the next `push-workspace` of that package or `body-file` save of that schema, or the push or save restores the old body or captions.
  - `restore-workspace` overwrites the local files of EVERY package listed in the workspace, so commit local edits first, then review `git diff` and re-apply the edits that were not on the environment yet before you push (`app-modeling`).
- Resources (captions), metadata, descriptors and new schemas edited on disk need `pkg-to-db`; a caption changed in `resource.<culture>.xml` stays old until then.
- Evidence: Creatio 10.3.1447, .NET, PostgreSQL, clio 8.1.0.180, Chrome, December 2026: one page and one module it requires, a new version marker for each step. Each row of the table, the failed normal, hard and in-application reopen cases, and the caption case were observed; no restart took place between a save and its reload. Not measured: .NET Framework, and metadata or new schemas edited on disk (the import rule for them is the general one above). What `pkg-to-file-system` overwrites, removes and leaves alone, and that the checksum misses an edit on disk, was read from the source code, not measured.

Turning FSM on/off (`set-fsm-mode`)
- The two directions fail differently because the configuration write and the package
  load/export are not one atomic step:
  - `on` writes the configuration FIRST, then exports packages. A non-zero result can mean FSM is
    already enabled while the export did not happen. Re-check with `get-fsm-mode`; if it reports
    `on`, finish the export instead of calling `set-fsm-mode` again.
  - `off` imports packages FIRST, then writes the configuration. A non-zero result means the
    configuration was NOT changed and the environment is still in FSM. An environment that
    already reports FSM as off is not an error for `off`.
- On a .NET Core / .NET8 host, do NOT restart the application yourself before or after
  `set-fsm-mode on`. The tool restarts the application and retries login for up to 90 seconds on
  its own; a manual restart races it and is redundant.
  Evidence: [`TurnFsmCommand.cs`](https://github.com/Advance-Technologies-Foundation/clio/blob/9e730f01b24ff90798b8262775776ad7d4167fb9/clio/Command/TurnFsmCommand.cs).

Packages linked from a repository (`link-from-repository-*`)
- MUST unlink packages linked with `link-from-repository-*` (restore the real package directory
  or remove the symlink) BEFORE calling `set-fsm-mode on` on that environment, or before any
  standalone file-system export. The export writes generated files into whatever the package
  folder currently is, with no check for a symlink, so an environment whose packages are still
  linked has its export written straight into the linked repository's working tree instead of
  into the environment. Re-link with `link-from-repository-*` after the export completes.
  Evidence: [`LoadPackagesToFileSystemCommand.cs`](https://github.com/Advance-Technologies-Foundation/clio/blob/9e730f01b24ff90798b8262775776ad7d4167fb9/clio/Command/LoadPackagesToFileSystemCommand.cs),
  [`Link4RepoCommand.cs`](https://github.com/Advance-Technologies-Foundation/clio/blob/9e730f01b24ff90798b8262775776ad7d4167fb9/clio/Command/Link4RepoCommand.cs).
- `link-from-repository-by-environment` and `link-from-repository-by-env-package-path` run an
  automatic preparation step (Maintainer check, unlock, 2fs sync) before linking unless
  `skipPreparation` is set. Preparation is normal; its log lines are not an error. Pass
  `skipPreparation: true` only when preparation already ran in a prior call against the same
  packages — skipping it against packages that were never exported leaves symlinks pointing at
  content that does not exist yet.
- Compiling a package while its directory is linked into a repository regenerates that package's
  `.csproj` on every compile, which shows as repository churn (observed: on the order of 2,500
  changed lines for one package). This is expected platform behavior, not something the agent's
  own edits caused. If the user maintains the linked repository under git, suggest
  `git update-index --skip-worktree` on the generated `.csproj` and adding the package's
  `Assemblies/` output folder to `.gitignore`, rather than treating the diff as a regression to
  investigate.

Startup latency after switching FSM on
- An environment's first successful response after `set-fsm-mode on` (or a restart while FSM is
  on) has been observed to take roughly a minute longer than the same environment starting in
  database mode, because FSM resolves package content from disk — including through any linked
  package directories — instead of from pre-loaded database rows. `set-fsm-mode` already retries
  login through this window; when polling readiness yourself (for example after a manual
  `restart-by-environment-name` on an FSM environment), allow materially more time than a
  DB-mode environment before treating a non-responsive site as failed. Do not restart again to
  "unstick" it — restarting during this window compounds the wait instead of shortening it.

Disposable acceptance
- Creatio 10.1.585, .NET 8, PostgreSQL; clio source revision `e53009498`: switching on returned a partial-success error after writing configuration; a later `get-fsm-mode` reported on. After unlocking the package and completing export, schema metadata was present. Copied the exported package into a local repository, linked it with preparation already complete, edited one client schema on disk, ran `pkg-to-db`, and read the new body through `get-client-unit-schema`. Restored the physical package directory before teardown.
- This proves switch recovery, complete export, link and definition import. It does not claim package data installation or backend DLL activation from `pkg-to-db`. Evidence: the disposable run above, September 2026.
