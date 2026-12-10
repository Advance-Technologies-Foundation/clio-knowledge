clio MCP page companions and dialogs details

This is the details article of `page-modification-companions-and-dialogs`, split out of it. Read
`page-modification-companions-and-dialogs` first; read this article when you need the source of a registry or
measured value in that guide, what it marks as not verified, or the date of one of its product decisions. It does not
own component contracts: resolve every component, its properties and enums with `get-component-info` on the target
environment. Section names below are sections of `page-modification-companions-and-dialogs`.

Evidence
- `labelPosition` takes `left`, `right`, `above`, `hidden` and `auto` (default); `auto` puts the label on the left on
  a field wider than 320 px; the Designer omits `auto` on save. `appearance` takes `legacy` (default) and `outline`.
  Component registry (`crt.Input`, `crt.ComboBox`), read on 2026-12-10 from the catalog that is not tied to a version.
- `labelType` values, `labelColor` (a CSS colour or a theme token) and `labelThickness`: registry (`crt.Label`), same
  read.
- Muted and disabled text: the platform's theme files give `--crt-color-text-muted` as palette neutral 600 (`#606060`)
  and `--crt-color-text-disabled` as palette neutral 500 (`#757575`) in the default and bright themes (front-end
  source of 2026-10-07, read on 2026-12-10; the Creatio version it shipped in is not recorded).
- `crt.Timer` (`control`, caption, state colours, `negativeTextValue`, the `Cases_FormPage` example),
  `crt.Stepper` and `crt.AdvancedRadioGroup`: registry, same read; confirm on the target with `environment-name`.
- The save message: the shipped `Leads_FormPage` saves with `crt.SaveRecordRequest` and
  `params: { showSuccessMessage: true }`, and its title is a `crt.Label` named `PageTitle` (captured with
  `get-page` on 2026-08-26; the Creatio version is not recorded). That a mini page's title element has the same name
  is not verified.
- Not verified: shipped mini pages write `above` on each field with the default appearance, against the `crt.Input`
  registry doc's advice to switch to `outline`; check a shipped mini page on the target with `get-page` before relying
  on it.
- Product decisions of 2026-12-07: every default and heuristic rule of `page-modification-companions-and-dialogs`
  not listed below.
- Product decisions of 2026-12-10: the working horizon named in the plan; the reasons for non-required mini page
  fields named in the plan; the two-column condition; the two-line threshold of a text-heavy dialog; a scrolling
  dialog as the sign for a full page; a handler message never repeats a platform notification; the strength
  (default) named on the rules that had none: dialog styling, explanatory text first, dialog errors, the add page
  without later fields.
