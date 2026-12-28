clio MCP page modification actions details guide

This guide continues `page-modification-actions`; read that guide first. It holds the evidence for the measured
values of that guide and the dates of its product decisions. Rule strengths and the principles:
`page-modification-design`.

Evidence
- Panel header with a list's own action at the right end: the `ValuesPanel` of the shipped `SysSettings_FormPage`
  (*Values for users and roles*), read with `get-page` and rendered on Creatio 10.3.1281 (2026-12-04):
  `fullWidthHeader: true`, `titleWidth: 18` (the title 277 px of a 1553 px header), the two `tools` columns and the
  flex containers as the recipe gives them, the button `color: "outline"`.
- With `fullWidthHeader: false` the platform ignores `titleWidth`: the title is as wide as its text and the tools
  start 5 px after it (the Participants panel of `Tasks_FormPage`, Creatio 10.3.1281, 2026-12-04).
- An icon-only button's tooltip and accessible name: with `iconPosition: "only-icon"` the rendered `crt.Button`
  carries its `caption` in its title and ARIA label attributes (Creatio 10.3.1395, 2026-12-11).
- The page group the templates ship: Save, Cancel, Close and the lock (`SetRecordRightsButton`) in the headers of
  `BasePageFreedomTemplate`, `PageWithTabsFreedomTemplate`, `PageWithAreaFreedomTemplate`,
  `PageWithTopAreaAndTabsFreedomTemplate` and `PageWithRightAreaAndTabsFreedomTemplate` (Creatio 10.3.1281,
  2026-12-04).
- The standard list icons: the *Expanded list* recipe (`get-component-info composite='Expanded list'`, the catalog
  not tied to a Creatio version, read on 2026-12-21) writes add, refresh and settings as `crt.Button` with `icon`,
  `iconPosition: "only-icon"`, `color: "default"` and no `displayType`. The same buttons written with
  `displayType: "text"` rendered glued together, and an *Actions* menu button with the unregistered icon
  `chevron-down-button-icon` rendered an empty square, on a blind app build of 2026-12-21 (Creatio version not
  recorded).
- Product decisions (sections of `page-modification-actions`) of 2026-11-28: the button rules of *Where an action goes* not listed below (flex containers since
  2026-06-25), the split button, Print, *Icons*. Of 2026-11-29: a place per action. Of 2026-12-02: trimming moves
  actions, *Lists*. Of 2026-12-03: *The record page header*, the action in a profile island, one Focus button per
  context and dialog colours. Of 2026-12-04: an action that changes one field is that field, *Actions in a panel
  header*. Of 2026-12-06: a yes/no fact is a checkbox. Of 2026-12-11: the one-click shortcut, a panel-header button's
  look. Of 2026-12-17: a button beside an existing one takes its `size`. Of
  2026-12-21: the *Actions* button without an icon, an icon name taken never invented, the standard list icons as the
  *Expanded list* recipe writes them.
