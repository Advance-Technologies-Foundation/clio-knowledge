clio MCP custom (remote) Freedom UI component guide

Scope
- Use this guide when a task creates, changes, styles, reviews or migrates a custom (remote) Freedom UI component: an Angular component in a UI project scaffolded by `new-ui-project`, registered with `@CrtViewElement` and loaded by Freedom UI as a remote module. That includes "make it look native / like Freedom UI", accessibility, its Interface Designer toolbox icon, and moving its remote entry from eager bootstrap to the deferred remote contract.
- Not a component: handler, validator or converter code in a page body that calls `sdk.*` services -> `page-schema-creatio-devkit-common`. A component's `@CrtOutput()` that must trigger a page request -> `page-modification-components`. Scaffolding or testing the project -> `ui-project`. Whether a custom component is needed at all, keeping it package-local, the AMD declaration and the delivery path -> `creatio-composable-app-development`.
- This guide owns where the `@creatio-devkit/common` AI guides are and when to read them, the version rule, the 8.3.x/10.0 token list, the platform-control rule and the verification step. It does NOT restate the devkit guides: owned by the devkit team, they are the source of truth for component code, styling, tokens, accessibility, icons and migration.

1. Find the Creatio version first
- Call `describe-environment` on the target environment and read `coreVersion` (`describe-environment` owns that report). No environment registered: ask the user which Creatio version the component targets. The guides to read depend on it, and the Creatio version decides the token set, not the devkit version.
- Then read the devkit version the project actually has: `version` in `node_modules/@creatio-devkit/common/package.json`, and the range in the project's own `package.json`. When `node_modules` is missing and a lockfile exists, run `npm ci`: it installs what the lockfile pins and changes no dependency. With no lockfile, ask the user before installing, because the install writes a new lockfile.

2. Read the devkit guides before the first edit
- They are in `<workspaceDirectory>/projects/<projectName>/node_modules/@creatio-devkit/common/`. Read `AI_GUIDES_INDEX.md` first and follow its decision flow.
- Every guide the index marks mandatory for the task MUST be read before the first code edit: the styling guide for any template or `.scss` visuals, the WCAG guide for any user-facing component. Read each in full or every section relevant to the task; its first bytes alone (`head -c`, a partial range) do not count. Your reply covers what step 4 lists.
- Read as the index directs: `REMOTE_COMPONENT_RUNTIME_AI_GUIDE.md` (runtime part), `REMOTE_COMPONENT_STYLING_AI_GUIDE.md` and `DESIGN_TOKENS_AI_GUIDE.md` (visuals, tokens), `WCAG_ACCESSIBILITY_AI_GUIDE.md` (user-facing work), `ICON_REQUIREMENTS_AI_GUIDE.md` (a component shown in Interface Designer), `DEFERRED_REMOTE_MIGRATION_AI_GUIDE.md` (a remote still on `main.ts -> bootstrap.ts -> AppModule` whose entry the task changes: read it before touching the entry).
- No UI project yet: scaffold it through `ui-project` first, install it, then read the guides from the new project.
- Step 3 says what to do when the installed package lacks a guide.

3. Version rule
- MUST NOT change an existing project's dependencies (`package.json`, the lockfile, `npm install <package>@<version>`) without the user's consent, in any row below.
- The Creatio version picks the row and the token source. The legacy and below-8.3.4 rows only add steps to that row.
- Creatio 10.1 or later, installed `@creatio-devkit/common` 0.1001.0 or later: read the styling and token guides from the project; tokens come from `DESIGN_TOKENS_AI_GUIDE.md` only.
- Creatio 10.1 or later, older devkit installed (for example 0.1000.3 or 0.834.0): the installed package has no `REMOTE_COMPONENT_STYLING_AI_GUIDE.md` and no `DESIGN_TOKENS_AI_GUIDE.md`. Do not edit `package.json` on your own. Before the first edit, MUST stop and ask: tell the user that the project's SDK has no styling guide or token catalog, propose raising `@creatio-devkit/common` and `@creatio/interface-designer` to `^0.1001.0` (it adds both), and say that it changes the SDK the component builds against, so the build and tests may need attention. Then end your turn and wait for the answer: edit no file and do not take the fallback below until the user has answered. Raise them only if the user agrees; then install, build, run the tests, and read the guides from the project.
  - Only if the user declined: read `REMOTE_COMPONENT_STYLING_AI_GUIDE.md` and `DESIGN_TOKENS_AI_GUIDE.md` read-only from the latest published package, `https://unpkg.com/@creatio-devkit/common@<version>/<FILE>` (`npm view @creatio-devkit/common version` gives `<version>`; 0.1001.0 on 8 Dec 2026), take tokens from that `DESIGN_TOKENS_AI_GUIDE.md`, and leave the dependencies as they are. The latest package can be built for a newer Creatio line than the target: verify each token is declared (Verification).
- Creatio 10.0 or 8.3.x, whatever devkit is installed: the catalog in `DESIGN_TOKENS_AI_GUIDE.md` was written for the 10.1 token set; Creatio 8.3.x declares none of its `--crt-color-*`, `--crt-spacing-*` or `--crt-radius-*` tokens. Take no token from any `DESIGN_TOKENS_AI_GUIDE.md`, and do not change or propose to change the dependencies. Use only the tokens in "Tokens common to Creatio 8.3.4 and 10.0" below, each as `var(--crt-..., <fallback>)`, and never a name that list marks removed. Read the other guides (runtime, WCAG, icon, deferred migration) from the project: the installed package has them from 0.834.0. MUST say the step-4 sentence.
- Legacy templates (`@creatio-devkit/common` `^0.808.0` and older; no `AI_GUIDES_INDEX.md` in `node_modules`), in addition to the Creatio-version row, whose token source applies (on 10.1 or later the raise question comes first, and this row applies only if the user declined): before the first edit, MUST read `AI_GUIDES_INDEX.md` read-only from the latest published package through the same unpkg URL, then the guides it marks mandatory for the task: at least the runtime guide, and the WCAG guide for user-facing work. MUST say the step-4 sentence, and before using an API those guides name, check that the installed typings (`node_modules/@creatio-devkit/common/**/*.d.ts`) declare it. `package.json` stays unchanged.
- Creatio below 8.3.4, in addition to the row that applies above: the token list was derived from 8.3.4 and 10.0 only: verify each token is declared (Verification).

4. Say in your reply
- Which guides you read, and from where: the project's `node_modules`, or unpkg read-only.
- Every sentence below that applies, as written, placeholders filled:
  - Creatio 10.0 or 8.3.x, no `REMOTE_COMPONENT_STYLING_AI_GUIDE.md` in `node_modules`: "Your project's SDK (@creatio-devkit/common <installed version>) has no styling guide, so the component uses only the --crt-* tokens common to Creatio 8.3.4 and 10.0."
  - Creatio 10.0 or 8.3.x with that guide: "The component uses only the --crt-* tokens common to Creatio 8.3.4 and 10.0."
  - Legacy template: "Your project's SDK (@creatio-devkit/common <installed version>) is older than the guides I read (<version> from unpkg); I checked every API they name against the installed typings."
- Creatio 10.1 or later, older devkit: the raise question, asked before the first edit (step 3).

Tokens common to Creatio 8.3.4 and 10.0
- Use only these 135 names:
  - `--crt-palette-{primary|secondary|error|success}-{50|100|200|300|400|500|600|700|800|900}` (40)
  - `--crt-glass-color-{dark|light}-{50|100|200|300|400|500|600|700|800|900}` (20)
  - `--crt-{body-1|body-2|caption|button|button-small|overline|headline-1|headline-2|headline-3|headline-4|headline-5|large-1|large-2|large-3|large-4}-{font-family|font-size|font-weight|line-height|letter-spacing}`, the typography roles (75)
- Removed in 10.0 without an alias; MUST NOT be used, also on 8.3.x where they still exist, because the component would lose them on upgrade:
  - the palettes `background`, `border`, `disabled`, `foreground`, `label`, `link`, `interaction`, `navigation-primary`, `navigation-secondary`, and every `*-contrast-*` shade, those of `primary`, `secondary`, `error` and `success` included;
  - `*-text-transform`, `caption-large-*`, `placeholder-*`, `placeholder-large-*`, `blankslate-*` and `--crt-font-family`.
- Every text element the component renders (label, value, status line, message) MUST take its font from one typography role, for example `body-1`, `body-2` or `caption` (`--crt-<role>-font-family`, `-font-size`, `-font-weight`, `-line-height`), and set `color` explicitly to a token in this list: body text `--crt-palette-secondary-900` unless the design names another. Leave nothing to inherit from the host container or to browser defaults.
- The fallback in `var(--crt-..., <fallback>)` is the value the same token computes to on a shipped page of the target version: read it there, do not invent it.
- Tokens are declared on `:root` and on the active theme's class on `body`, so they inherit into a `ViewEncapsulation.ShadowDom` component and follow the theme.
- Evidence: `--crt-*` names declared in creatio-ui `libs/studio-enterprise/styling/themes/prebuilt-themes/freedom.scss` on `creatio-branches/8.3.4` at `59bec3265c0` (395), intersected with `freedom.scss` and `primitives.scss` on `creatio-branches/10.0.0` at `12fdd9ed875` (356), read 8 Dec 2026; no removed name is declared elsewhere in the 10.0 styles. Text colour: `--crt-palette-secondary-900` is `#031225` (8.3.4) and `#001b37` (10.0) in the Freedom theme and `#fcedda` in the dark theme of both. The page's grey body text comes from `--foreground-text`, which is not on the list; `--crt-glass-color-dark-800` is closer on white but ignores the theme on 10.0.

Platform controls
- Platform controls (`crt-checkbox`, `crt-button`, `crt-input`, ...) MUST NOT be placed in the component's own template. They are Angular components compiled into the Freedom UI shell, not custom elements (`customElements.get('crt-checkbox')` is `undefined`), so a remote component cannot render them.
- Asked for "the standard Freedom UI checkbox inside my component", say so plainly and offer:
  - a page-level child element: declare a content slot in the component's `@CrtViewElement` registration (`contentSlots`, public in `@creatio-devkit/common` on 8.3.4 and 10.0) and let the page `viewConfig` place the platform element into that slot;
  - otherwise rebuild the element in the component on tokens, per the version rule, and verify it.
- Evidence (same creatio-ui commits): `crt-checkbox` is the Angular selector in `libs/studio-enterprise/ui/components/src/lib/checkbox/components/checkbox.component.ts`, and no `customElements.define` registers it; `customElements.get('crt-checkbox')` was `undefined` on a Creatio 10.3 page on 8 Dec 2026. `contentSlots` is declared in `libs/devkit/common/src/lib/public/models/view-element/base-view-element-registration-config.ts` on both branches. Custom properties inherit across a shadow root.

Verification
- After deploying (the delivery path is in `creatio-composable-app-development`), open the component in the browser under the active theme and check with `getComputedStyle` that the colours and fonts of every text element and styled part, not only those you changed, come from the `--crt-*` tokens of the target version: no hard-coded value and no browser default, so they follow the theme.
- Unless the tokens come from the project's own `DESIGN_TOKENS_AI_GUIDE.md`, also check that every token the component uses is declared on the page (`getComputedStyle(document.body).getPropertyValue('--crt-...')` is not empty), so no fallback is in effect.
- A failed check is a defect to fix before you report the component done. Making the component match a platform control's size, border, radius or states is not part of this guide.
