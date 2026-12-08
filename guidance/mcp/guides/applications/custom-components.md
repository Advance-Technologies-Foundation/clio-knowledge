clio MCP custom (remote) Freedom UI component guide

Scope
- Use this guide when a task creates, changes, styles, reviews or migrates a custom (remote) Freedom UI component: an Angular component in a UI project scaffolded by `new-ui-project`, registered with `@CrtViewElement` and loaded by Freedom UI as a remote module. That includes "make it look native / like Freedom UI", accessibility, its Interface Designer toolbox icon, and moving its remote entry from eager bootstrap to the deferred remote contract.
- Not a component: handler, validator or converter code in a page body that calls `sdk.*` services -> `page-schema-creatio-devkit-common`. A component's `@CrtOutput()` that must trigger a page request -> `page-modification-components`. Scaffolding or testing the project -> `ui-project`. Whether a custom component is needed at all, keeping it package-local, the AMD declaration and the delivery path -> `creatio-composable-app-development`.
- This guide owns: where the `@creatio-devkit/common` AI guides are and when to read them, the version rule, the token list for Creatio 8.3.x and 10.0, the platform-control rule, and the verification step. It does NOT restate the devkit guides: they are written and owned by the devkit team and are the source of truth for component code, styling, tokens, accessibility, icons and migration. Read them; do not answer from this guide where they apply.

1. Find the Creatio version first
- Call `describe-environment` on the target environment and read `coreVersion` (`describe-environment` owns that report). No environment registered: ask the user which Creatio version the component targets. The guides to read and the token set both depend on it, and the Creatio version decides the token set, not the devkit version.
- Then read the devkit version the project actually has: `version` in `node_modules/@creatio-devkit/common/package.json`, and the range in the project's own `package.json`. When `node_modules` is missing, install what `package.json` already declares (`npm ci` when a lockfile exists); that changes no dependency.

2. Read the devkit guides before the first edit
- They are in `<workspaceDirectory>/projects/<projectName>/node_modules/@creatio-devkit/common/`. Read `AI_GUIDES_INDEX.md` first and follow its decision flow.
- Every guide the index marks mandatory for the task MUST be read before the first code edit: the styling guide for any template or `.scss` visuals, the WCAG guide for any user-facing component. Say in your reply which guides you read.
- Read as the index directs: `REMOTE_COMPONENT_RUNTIME_AI_GUIDE.md` (create or change the runtime part), `REMOTE_COMPONENT_STYLING_AI_GUIDE.md` and `DESIGN_TOKENS_AI_GUIDE.md` (visuals, tokens), `WCAG_ACCESSIBILITY_AI_GUIDE.md` (user-facing work), `ICON_REQUIREMENTS_AI_GUIDE.md` (a component shown in Interface Designer), `DEFERRED_REMOTE_MIGRATION_AI_GUIDE.md` (a remote still on `main.ts -> bootstrap.ts -> AppModule` whose entry the task changes: read it before touching the entry).
- No UI project yet: scaffold it through `ui-project` first, install it, then read the guides from the new project.
- Which guides the installed package has depends on its version; step 3 says what to do when a guide is missing.

3. Version rule
- MUST NOT change an existing project's dependencies (`package.json`, the lockfile, `npm install <package>@<version>`) without the user's consent, in any row below.
- Creatio 10.1 or later, installed `@creatio-devkit/common` 0.1001.0 or later: read the styling and token guides from the project; tokens come from `DESIGN_TOKENS_AI_GUIDE.md` only.
- Creatio 10.1 or later, older devkit installed (for example 0.1000.3 or 0.834.0): the installed package has no `REMOTE_COMPONENT_STYLING_AI_GUIDE.md` and no `DESIGN_TOKENS_AI_GUIDE.md`. Do not edit `package.json` on your own. Tell the user that the project's SDK has no styling guide or token catalog, that raising `@creatio-devkit/common` and `@creatio/interface-designer` to `^0.1001.0` adds both, and that it changes the SDK the component builds against, so the build and tests may need attention. Ask, and raise them only if the user agrees; then install, build, run the tests, and read the guides from the project.
  - If the user declines or does not answer: read `REMOTE_COMPONENT_STYLING_AI_GUIDE.md` and `DESIGN_TOKENS_AI_GUIDE.md` read-only from the latest published package, `https://unpkg.com/@creatio-devkit/common@<version>/<FILE>` (`npm view @creatio-devkit/common version` gives `<version>`; 0.1001.0 on 8 Dec 2026), take tokens from that `DESIGN_TOKENS_AI_GUIDE.md`, and leave the dependencies as they are.
- Creatio 10.0 or 8.3.x: the installed devkit has no styling guide, and the catalog in `DESIGN_TOKENS_AI_GUIDE.md` was written for the 10.1 token set; Creatio 8.3.x declares none of its `--crt-color-*`, `--crt-spacing-*` or `--crt-radius-*` tokens. Do not take the catalog from the latest package and do not change or propose to change the dependencies. Use only the tokens in "Tokens common to Creatio 8.3.4 and 10.0" below, each as `var(--crt-..., <fallback>)`, and never a name that list marks removed. Tell the user that the project's SDK has no styling guide and that the component is styled on the token subset common to 8.3.4 and 10.0. Read the other guides (runtime, WCAG, icon, deferred migration) from the project: the installed package has them from 0.834.0.
- Legacy templates (`@creatio-devkit/common` `^0.808.0` and older; no `AI_GUIDES_INDEX.md` in `node_modules`): tokens as for 8.3.x. The other guides may be read read-only from the latest published package through the same unpkg URL, starting with its `AI_GUIDES_INDEX.md`. Tell the user about the version gap: those guides describe a newer SDK, so before using an API they name, check that the installed typings (`node_modules/@creatio-devkit/common/**/*.d.ts`) declare it. `package.json` stays unchanged.
- Creatio below 8.3.4: the token list was derived from 8.3.4 and 10.0 only. Before relying on a token there, check in the browser that `getComputedStyle(document.body).getPropertyValue('--crt-...')` is not empty.

Tokens common to Creatio 8.3.4 and 10.0
- Use only these 135 names:
  - `--crt-palette-{primary|secondary|error|success}-{50|100|200|300|400|500|600|700|800|900}` (40)
  - `--crt-glass-color-{dark|light}-{50|100|200|300|400|500|600|700|800|900}` (20)
  - `--crt-{body-1|body-2|caption|button|button-small|overline|headline-1|headline-2|headline-3|headline-4|headline-5|large-1|large-2|large-3|large-4}-{font-family|font-size|font-weight|line-height|letter-spacing}`, the typography roles (75)
- Removed in 10.0 without an alias; MUST NOT be used, also on 8.3.x where they still exist, because the component would lose them on upgrade:
  - the palettes `background`, `border`, `disabled`, `foreground`, `label`, `link`, `interaction`, `navigation-primary`, `navigation-secondary`, and every `*-contrast-*` shade, those of `primary`, `secondary`, `error` and `success` included;
  - `*-text-transform`, `caption-large-*`, `placeholder-*`, `placeholder-large-*`, `blankslate-*` and `--crt-font-family`.
- The fallback in `var(--crt-..., <fallback>)` is the value the same token computes to on a shipped page of the target version: read it there, do not invent it. Size, border width and radius have no common token: take them from the same standard element on a shipped page (see Verification).
- Tokens reach the component without a product change: they are declared on `:root` and on the active theme's class on `body`, so they inherit into a `ViewEncapsulation.ShadowDom` component and follow the active theme.
- Evidence: the `--crt-*` names declared in `libs/studio-enterprise/styling/themes/prebuilt-themes/freedom.scss` of creatio-ui `creatio-branches/8.3.4` at `59bec3265c0` (395 names), intersected with those of `freedom.scss` and `primitives.scss` of `creatio-branches/10.0.0` at `12fdd9ed875` (356 names), read on 8 Dec 2026; no removed name is declared anywhere else in the 10.0 styles.

Platform controls
- Platform controls (`crt-checkbox`, `crt-button`, `crt-input`, ...) MUST NOT be placed in the component's own template. They are Angular components compiled into the Freedom UI shell, not custom elements (`customElements.get('crt-checkbox')` is `undefined`), so a remote component cannot render them.
- When the user asks for "the standard Freedom UI checkbox inside my component", say this plainly and offer the two supported ways:
  - a page-level child element: declare a content slot in the component's `@CrtViewElement` registration (`contentSlots`, public in `@creatio-devkit/common` on 8.3.4 and 10.0) and let the page `viewConfig` place the platform element into that slot;
  - otherwise rebuild the element in the component on tokens, per the version rule, and verify it.

Verification
- After deploying (the delivery path is in `creatio-composable-app-development`), open in the browser a shipped page of the target version that shows the same standard element (checkbox, button, input, chip), under the active theme, and compare it with the rebuilt one: size, border width, radius, font, and the colours of the default, checked, hover, focus and disabled states.
- Compare computed styles (`getComputedStyle`), not screenshots by eye. A mismatch is a defect to fix before you report the component done.
