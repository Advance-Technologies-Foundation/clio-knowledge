clio MCP app-modeling-details guide — failure handling, rare schema edits, and the evidence behind the app modeling rules

A details article of the application guide set. For application modeling, start with `app-modeling`.
This article is the authoritative owner of what each `create-app-section` `error-class` means (`app-modeling` owns how to handle each one), why sections in one app are created one at a time, the `sync-schemas` retry and resume behavior, the rare schema edits (live data update, primary-display column, relabeling an inherited column, redirecting an inherited lookup, `Color` columns), what clio does with an omitted or a sent `icon-background`, the Git-first capture rule's `export-schema` and tool-contract clauses, and the evidence, timings and reasoning behind the `app-modeling` rules. Split out of `app-modeling`, which keeps every rule needed on the common path of creating an app with its sections, entities and pages.

Core contract
- Why the navigation gate exists: `create-app` registers the section in the `My applications` workplace, which most users cannot see, so without the user's placement decision the app is not where users expect it.

Preferred workflow
- `sync-schemas` retry and resume: it retries transient network faults (DNS / reset / timeout / gateway) per operation and, on a mid-batch abort, returns a `resume-plan`. Because the schema operations are convergent, re-submitting the whole batch verbatim is safe for the SCHEMA operations only — they replay as `already-satisfied` / `reconciled`. When the batch includes `seed-data` or a `resume-plan` was returned, resubmit `resume-plan.operations` instead: `seed-data` is NOT replay-safe for rows without a `Name`, and the plan converts a post-create seed failure to a standalone op.

Application modeling guardrails
- The default section `create-app` creates is a record in `ApplicationSection`; it is not in the response manifest.
- Generated pages' default content: the auto-generated `{code}_FormPage` starts with `{prefix}Name` pre-inserted in `SideAreaProfileContainer` and Feed + AttachmentList tabs; the auto-generated `{code}_ListPage` starts with `{prefix}Name`, `CreatedOn`, `CreatedBy` as default DataTable columns (`{prefix}` is the response's `schema-name-prefix`). With `with-mobile-pages: false`, `create-app` leaves three web pages: `{code}_FormPage`, `{code}_ListPage`, `{code}_Detail`.
- Section code derivation: caption `Customer Profile` becomes entity `UsrCustomerProfile` when the prefix is `Usr`, or `AbcCustomerProfile` when it is `Abc`.
- Icon color (clio 8.1.0.5 or later): `icon-background` of `create-app` and of `create-app-section` takes the same 16 Freedom UI palette colors that `app-modeling` lists. When the argument is omitted, clio picks one of them at random, so an app or section never lacks a color and omitting it is the normal call. A sent value that is not `#RRGGBB`, or not one of the 16, is rejected before anything is created (`icon-background '<value>' is not a Freedom UI palette color. Use one of: ...`).
- Why sections in one app are created one at a time: each `create-app-section` is a long (~90–100 s) backend insert, so overlapping inserts against the same app contend server-side and abort with a detail-less `InsertQuery failed`. clio serializes creations per app in-process and auto-retries a detail-less rejection once with verification; the sequential rule in `app-modeling` still applies.
- Why a section list placeholder is waited out first: on the `create-app-section` path the usual cause is load latency, not the viewport — the generated grid sits at the top of the page, and was still empty ~20 s after load and full by ~45 s (Creatio 10.0.0.934, .NET Framework). Hence the order in `app-modeling`: wait for the `SelectQuery`, and only if it never appears bring the grid into its scroll container's viewport.
- What a failed `create-app-section` reports, per `error-class`; `section-created` reports the side-effect state (`true` / `false` / `unknown` / `in-progress`). `app-modeling` owns what to do about each class.
  - `transport` — the request never reached Creatio, so nothing was created.
  - `creatio-timeout` — Creatio produced no response within the budget, and the section may still be created server-side. With `section-created: in-progress` the creation exceeded the response deadline but is still running server-side on the long-lived clio MCP server.
  - `contention` — the insert was aborted without a detailed reason. The server returned no detail, so this may be parallel creation in the same app OR a server-side rejection unrelated to concurrency. No section was created (verified); clio already serializes creations per app and auto-retries a detail-less rejection once, which is why a sequential create that still fails points at the server rather than at concurrency.
  - `server-error` — Creatio rejected the operation with a real, detailed reason.
- `Date` / `Time` alias evidence: date-only and time-only intent is not preserved in the schema type. On Creatio 10.1.585.0 (.NET 8, PostgreSQL) in September 2026, `Date` and `Time` columns written through `sync-schemas` read back as `DateTime`; the `sync-schemas` contract states the alias from clio 8.1.0.127.
- Rare schema edits:
  - Live data update: in the object designer's **Behavior** group, turn on **Enable live data update** (`UseLiveEditing`)
    and save the object.
    Use `set-entity-schema-properties --use-live-editing true` only if `get-tool-contract` for
    `set-entity-schema-properties` exposes `use-live-editing`. If the option is absent, use the designer.
    Verify the effective setting with the merged read (`get-entity-schema-properties` without `--package`): its
    `use-live-editing` is the value the runtime uses. A package layer that depends on the package where the setting is
    `true` switches it off when it saves `false`; a layer that does not depend on that package does not switch it off.
    On Creatio 10.2.1166 and 10.3.1314 (2026-12-09) `false` saved on a package that depends on
    `CrtCustomer360App` made Account's merged read `false`, while `false` saved in a package depending only on
    `CrtCore` left it `true`.
    A merged `null` means the value is unknown (an older clio, or a site that does not compose the full package
    hierarchy); then use page behavior. A `--package <pkg>` read shows only that layer as its own dependencies see it,
    so a `false` there does not mean live data update is off.
    The change took effect without compiling or restarting in the designer on Creatio Studio 10.3.1294 and
    via `set-entity-schema-properties` on Creatio 10.2.1166 (2026-12-04). On a form opened after the change,
    a server-side OData update appeared within 5 seconds with the setting enabled on Creatio 10.2.1166, and in about
    8 seconds on Creatio Studio 10.3.1294. Disabling it stopped the updates.
    For which writes get a live update and the record-page refresh decision, see
    `get-guidance name=page-schema-handlers-requests`.
  - Primary-display column (the value shown in lookups and links): call `set-entity-schema-properties` with `primary-display-column` (an own or inherited column, resolved by name), and read it back via `get-entity-schema-properties` (`primary-display-column-name`). This is the only supported way to change the display column of an existing schema.
  - Relabeling an inherited column: to rebrand a base/inherited object without redefining columns (e.g. relabel a replacing schema's inherited fields), override just the caption/description of the inherited column through `modify-entity-schema-column` / `update-entity-schema` `title-localizations` / `description-localizations`. The override lives on the child schema and leaves the parent unchanged; an inherited column's name, type, and flags stay read-only and it cannot be removed. A lookup's reference schema is the one exception, in the next item.
  - Redirecting an inherited lookup (clio 8.1.0.141 or later): a schema whose parent declares a lookup to a virtual schema, for example `Folder` (-> `BaseFolder`) on a `BaseItemInFolder` child, MUST point that column at a concrete schema that inherits from it (`ContactFolder` for `ContactInFolder`). Do it in the same `create-entity-schema` call or `sync-schemas` `create-entity` operation, as a `columns` item: `{"name":"Folder","override":true,"reference-schema-name":"<Entity>Folder"}`; only `title-localizations` may be added. On an existing schema use `modify-entity-schema-column` or an `update-entity-schema` `modify` with `reference-schema-name`. Do NOT add a new column with the same name. clio refuses the override when the parent does not declare the column or it is not a lookup, the parent is not virtual, the schema replaces its parent, or the target does not exist, is virtual, or does not inherit from the reference the parent schema declares for the column.
  - `Color` columns (a swatch/hex value such as `#RRGGBB`): `create-entity-schema`, `modify-entity-schema-column` and `sync-schemas` accept the `Color` type. `Color` is not a text column: the text-only options (multiline / accent-insensitive / format-validated / masked) do not apply to it, and `get-entity-schema-properties` reads it back as the named `Color` type. Coloring lookup values with such a column: `get-guidance name=lookup-colors`.
  - Constant defaults: `Binary`, `Image` and `File` columns take no constant default — the entity-schema tools reject `Const` for them, as their tool contract states. Plan such a default as a UI default or another `default-value-config` source, or record that it cannot be set.

Git-first workspace: capture DB-first schemas before pushing
- `export-schema` is useful for a separately reviewable single-schema transfer, but its standalone bundle is consumed by `import-schema`; merely exporting it does NOT update the workspace package or make a subsequent `push-workspace` safe. Pull the affected package before pushing it.
- Read installed tool contracts for current arguments and defaults. Do not assume ordinary schemas are parentless by default or that creation accepts only one column.
- Evidence and scope: a user report confirmed on clio 8.1.0.130 (September 2026) that this ordering is still needed. As of clio 8.1.0.139, clio does not warn before `push-workspace` deletes DB-only schemas.
