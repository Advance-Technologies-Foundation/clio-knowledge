clio MCP sys-settings guide

Core contract
- Resolve the exact tool shape through `get-tool-contract` before the first invocation in a sys-setting workflow.
- Use `get-guidance` with `name` set to `sys-settings` to recall the rules below; do not copy schemas from consumer-repo docs.
- Shipping a setting with a package (the `SysSettings_<Code>` / `SysSettingsValue_<Code>` binding pair, setting the value before binding it, the bound-`Id` check, `SecureText` and Lookup values, changing a setting that already shipped) is owned by `get-guidance name=sys-settings-shipping`; read it before any `create-data-binding-db` for a setting.
- Deleting a setting: read `get-guidance name=sys-settings-delete` (clio 8.1.0.<CLIO-SYSSET-DELETE-TBD> or later) before any `delete-sys-setting`. MUST: send `confirm: true` only after the user's explicit yes in chat to its preview.
- Sys-settings expose these MCP tools: `list-sys-settings`, `get-sys-setting`, `create-sys-setting`, `update-sys-setting`, `update-sys-setting-definition` (clio 8.1.0.175 or later, see "Changing a setting's properties" below) and `delete-sys-setting`. The value tools operate on the All-Users default; per-user overrides are out of scope for this surface. `update-sys-setting-definition` changes a setting's properties, never its value.
- All tools accept named JSON arguments wrapped under `args`. Do not pass positional CLI-style arguments.
- None of them is advertised in `tools/list` — they are long-tail tools discoverable through `get-tool-contract` (each carries a `resident: false` flag); their absence from `tools/list` is expected, not a blocker.
- Invoke the read-only tools (`list-sys-settings`, `get-sys-setting`) through the `clio-run` executor: `{"command": "list-sys-settings", "args": { …target args… }}`. Invoke the destructive tools (`create-sys-setting`, `update-sys-setting`, `update-sys-setting-definition`, `delete-sys-setting`) through `clio-run` with the same shape (`clio-run-destructive` is a deprecated alias of it). Do not call any of them by bare name — strict/HTTP MCP clients cannot dispatch an unadvertised bare name.

Tool call shapes (the `args` payload below goes inside the executor's own `args` field unchanged)
- `list-sys-settings` — `{ "args": { "environment-name": "<env>" } }`
- `get-sys-setting` — `{ "args": { "environment-name": "<env>", "code": "<setting code>" } }`; an unknown code answers `success: false` with `error-category` `NotFound` (clio 8.1.0.<CLIO-SYSSET-DELETE-TBD> or later; older: `success: true` with an empty value); with no All employees value: `success: true`, empty value
- `update-sys-setting` — `{ "args": { "environment-name": "<env>", "code": "<setting code>", "value": "<new value>" } }` (optional `value-type-name` fallback when the setting cannot be located on the environment). For `Binary` settings pass `value-file-path` (a local file path) instead of `value`.
- `create-sys-setting` — `{ "args": { "environment-name": "<env>", "code": "<setting code>", "name": "<display name>", "value-type-name": "<type>", "value": "<initial>", "reference-schema-name": "<entity>" } }` (`value` and `reference-schema-name` are optional except where noted below)
- `update-sys-setting-definition` — `{ "args": { "environment-name": "<env>", "code": "<setting code>", "name": "<new name>" } }`: pass only the properties the user asked to change, any of `name`, `description` (`""` clears it), `is-cacheable`, `is-personal`; `dry-run: true` previews without writing.

Preferred workflows
- Discover then read: `list-sys-settings` → `get-sys-setting` when the code is unknown.
- Read then mutate: `get-sys-setting` → `update-sys-setting` for existing settings.
- Change properties: `get-sys-setting` → `update-sys-setting-definition` with only the properties the user asked for → read `changed`, `after` and `warnings` → when `package-bindings` is not empty, follow "After a definition change" in `get-guidance name=sys-settings-shipping`.
- Provision: `create-sys-setting`. When `value` is supplied, clio internally invokes `update-sys-setting` so the response already carries the read-back value.
- Provision for a package: `create-sys-setting` (with `value`, or then `update-sys-setting`) → read the two row ids → `create-data-binding-db` for `SysSettings` → `create-data-binding-db` for `SysSettingsValue` → `read-data-binding-db` for both. See `get-guidance name=sys-settings-shipping`, which owns that procedure.

Changing a setting's properties (clio 8.1.0.175 or later)
- Boundary: if `get-tool-contract` has no `update-sys-setting-definition`, or `clio-run` answers `unknown tool` for it, stop and tell the user to update clio. Do NOT change a definition through OData, data, `call-service` or SQL tools instead.
- The tool changes ONLY `name`, `description`, `is-cacheable` and `is-personal` of an existing setting found by `code`, and never the value: set the value with `update-sys-setting`. When every property you pass already has that value it answers `no-change` and writes nothing.
- It refuses to change the code or the value type, because the access rights stay on the old code and the stored values stay in the old type's column. It also refuses a Lookup's target schema and the portal flag. To change the code or the type, create a new setting with `create-sys-setting`, move every reader to its code, then stop using the old setting and tell the user. Do not delete the old setting through OData, SQL or `call-service`; delete it as `sys-settings-delete` says. MUST: only after the user's explicit yes to its preview.
- The name and the description are written in the connected user's profile culture only (the profile-culture rule in `core-rules`); other languages keep their text. Tell the user which culture was used.
- Caching: the tool refuses to turn caching on for `Binary`, `LongText`, `MaxSizeText`, `SecureText`, `Date`, `Time` and `DateTime`; passing `is-cacheable: true` to such a setting that is already cacheable answers `no-change` with the `cacheable-type` warning (a rename keeps it cached and does not warn), and `is-cacheable: false` turns it off. After any caching change, users with open sessions may need to log in again before they see the change.
- Personal flag: existing user and role values stay. With the flag on, a user's own value wins; with it off, the most recently added role or user value wins. To change `is-personal`, call with `dry-run: true` first: its `user-or-role-value-count` is the number of user and role values the flag decides between (`get-sys-setting` does not return it). When it is above 0, tell the user before the real call. With the flag on, a value saved in the Creatio system settings card becomes the saving user's own value, not the default: set the default with `update-sys-setting`.
- Verify with `get-sys-setting`. When `package-bindings` is not empty, follow "After a definition change" in `get-guidance name=sys-settings-shipping` before you report the change as done.

Supported value-type-name
- Text family: `Text`, `ShortText` (Text 50), `MediumText` (Text 250), `LongText` (Text 500), `MaxSizeText` (Unlimited), `SecureText` (Encrypted string).
- Scalars: `Boolean`, `DateTime`, `Date`, `Time`, `Integer`.
- Numerics: `Money` (canonical), `Float` (canonical). Aliases accepted: `Currency` → `Money`, `Decimal` → `Float`.
- `Lookup`: requires `reference-schema-name`. Pass the entity schema name (for example `Contact` or a custom `UsrPhoneFormat`).
- `Binary` (a value stored as blob data, e.g. the logo) supports file upload and file readback (when the download tool is present; see below). Set the value with `update-sys-setting` using `value-file-path`: clio reads the file and Base64-encodes it locally, then sends it through the same `PostSysSettingsValues` path as every other type. (`create-sys-setting` has no `value-file-path`; its optional initial `value` accepts inline Base64 only, so for a blob value create the setting first, then upload with `update-sys-setting`.) Do NOT inline the Base64 in `value` for large blobs — a logo is thousands of tokens; pass the file path instead. Uploads honor the environment's file-security policy (`FileSecurityMode` + `FileExtensionsAllowList`/`FileExtensionsDenyList` + `AllowFilesWithUnknownType`): a blocked extension is rejected client-side, and while a policy is active an inline Binary `value` (which has no extension to check) is refused — use `value-file-path`. There is a per-value size cap (default 10 MB) enforced on both file and inline input. `list-sys-settings` lists Binary codes with `<binary>` values; `get-sys-setting` still returns an empty scalar for them. To save bytes, first discover `download-sys-setting-file` with `get-tool-contract`. When present, invoke it through `clio-run` with `environment-name`, `code`, and a required absolute `file-name` on the MCP server host. The destination includes the caller's filename and must be absent in an existing directory. Clio copies decoded bytes exactly: it does not infer MIME type, extension, or text encoding and does not parse JSON/XML. Text files uploaded as Binary work; ordinary Text settings are rejected. ClioGate is required. This download reads the effective current-user value with the platform's default fallback, unlike the scalar All-Users read. It returns `file-name`, `byte-count`, `exit-code`, and execution diagnostics, never Base64. Empty/invalid values and values above 10 MB fail without publishing a destination. Existing files are never overwritten. On older Clio versions where discovery reports no download tool, upgrade before using this flow; do not guess a different command.

Lookup resolution rules
- On `create-sys-setting` with `value-type-name=Lookup`, `reference-schema-name` is mandatory.
- On `update-sys-setting` for an existing Lookup, `value` may be a GUID **or** a display name from the referenced entity. Display names are resolved before save; ambiguous matches (two or more rows sharing the same display name) are rejected with a structured error — pass the record GUID instead to disambiguate.
- The current All-Users default returned by `get-sys-setting` for a Lookup is the GUID of the selected record, not the display name.

SecureText masking semantics
- Stored SecureText values are encrypted by the platform.
- Every MCP read path masks the value before surfacing it: `list-sys-settings` shows `"***"` in the catalog row; `get-sys-setting`, `update-sys-setting` read-back, and `create-sys-setting` read-back all return `"***"`.
- Unconfigured SecureText settings (no All-Users row) return an empty string so callers can still distinguish "has secret" from "no secret".
- Read-back ≠ stored value for SecureText. After `update-sys-setting` with `value-type-name=SecureText` the response says `"***"` even though the write succeeded. Treat `success: true` as proof of the write, not the response value.

Date / Time / DateTime caveat
- On environments where the platform `DataService` returns DateTime in server-local TZ, `Date` and `Time` settings may round-trip with a single-day or single-hour delta (for example input `2026-12-31` reads back as `2026-12-30` on a server-local `+01:00` deployment).
- This is platform behaviour reproducible from the legacy CLI path; it is not a tool defect. Account for it in expectations; do not retry-loop chasing the delta.

Input validation guarantees
- Sys-setting codes are validated against the Creatio identifier pattern (`^[A-Za-z][A-Za-z0-9_]*$`) before any platform request is issued. Codes with quotes, control characters, whitespace, or other special characters are rejected client-side with a structured error.
- The `value` field may contain arbitrary printable characters including quotes, backslashes, and Unicode. clio escapes the value safely before it leaves the process — pass the raw string as-is, do not pre-escape.

Verification discipline
- Read back after write when correctness matters: use `get-sys-setting` for a single code, `list-sys-settings` for catalog confirmation.
- The structured `success: false` envelope carries an explicit error message — read it before retrying.
- For SecureText writes, the read-back masking means the plaintext cannot be confirmed through `get-sys-setting`; trust `success: true` from `create` / `update` instead.

Cross-references
- For application-level modeling context (when sys-settings supply default values for entity columns), see `app-modeling` guidance.
- For inspecting an existing app before mutating its sys-settings, see `existing-app-maintenance`.
- For lookup table seeding (creating the entries a Lookup sys-setting points at), see `data-bindings` guidance.

Anti-patterns
- Do not inline a large Binary blob (e.g. the logo) in `value`; pass `value-file-path` so clio encodes the file locally and the bytes stay out of the tool-call arguments.
- Do not expect a real `Binary` value from `get-sys-setting` / `list-sys-settings`; the row is listed for discovery but the value shows as `<binary>` (scalar get/list do not return Binary content).
- Do not call `update-sys-setting` for SecureText and then try to verify the plaintext through `get-sys-setting`. The response is masked.
- Do not retry Date/Time writes to "fix" a TZ delta on the read side; the platform-side conversion is consistent and orthogonal to the tool.
- Prefer the MCP `create-sys-setting` / `update-sys-setting` tools over shelling out to the legacy `clio set-syssetting` CLI through any shell-execution tool; the MCP path validates input, masks secrets, and returns structured errors.
