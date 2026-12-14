clio MCP step-by-step page design guide

This design sub-guide of `page-modification` owns the design and placement of step-by-step task pages. Read `page-modification` and follow its pre-edit GATE before editing. Rule strengths and checks: `page-modification-design`. Resolve components and properties with `get-component-info` on the target environment; the component registry owns their contracts. Page template selection: `page-creation`.

Step-by-step page
- **Applies to** a page that leads the user through the ordered stages of one task (a configurator, an onboarding, a
  multi-stage request). A record's ordered process state is the DCM stage progress bar (`process-dynamic-case`; its
  template: `page-creation`), not a stepper; areas the user switches freely are tabs.
- **The frame stays the same on every step (default).** Only the step content changes; a block several steps share
  (a running summary, a selected-items panel) keeps its position and width on each of them. The stepper island fills
  the page area's height, so a short step does not end halfway down an empty page (checked on the rendered page).
- **Each step is page content inside the ordinary shell (default)**, not a modal. A consequential either/or choice
  inside a step is card options (`crt.AdvancedRadioGroup`).
- **A wizard configures; pages maintain (default).** Every value the wizard sets stays changeable on the record or
  settings page without re-running the wizard.

Composition and placement
- A stepper consists of `crt.Stepper`, its `crt.StepperItem` steps and a separate `crt.StepperIndicator` linked by `for`. Place the indicator once outside the steps, and use one set of navigation buttons for all steps. The component contracts, slots, navigation attributes and requests: `get-component-info` for each component.
- **Default placement:** put the horizontal indicator alone in a full-width standard island directly below the page header, above all step content, with `titlePosition: "below"`. It adapts to the available width.
- Put the stepper in a second full-width standard island below, separated by the page's usual island gap. Put step content in plain inner grids; add no padding to the step content, header or footer. For the standard island recipe and spacing: `page-modification-layout`.
- **The indicator island is only as tall as the indicator (pass/fail).** Put both islands in a `crt.FlexContainer` with `direction: "column"`. In a grid with equal-height rows, inspect row sizing with `get-page` and size the indicator row to its content.
- **Alternatives on the user's request:** the indicator can go in any container outside the steps, for example in a side column with `orientation: "vertical"`. To make the indicator and stepper read as one component, put both in the same container, indicator first.
- **Navigation buttons:** place Previous, Next and Finish once, by default in the stepper's `footer`: Previous at the start, Next and Finish at the end. Bind them to the generated navigation attributes and use the colours in the `get-component-info` recipe. The footer is a separate action context and keeps keyboard focus on step change. On the user's request, put the one set in the page header zone or elsewhere.
- **Step header arrangement:** the counter and title share a `crt.FlexContainer` row with `direction: "row"` and `alignItems: "baseline"`. The step header text, typography and step captions: `page-modification-labels-and-text-details`.

Typical mistakes
- Three steps whose fields fit one form on the first screen, or a step with one field: merge them.
- No way back to an earlier step without losing input; validation only at the end.

Evidence
- Wizard design decisions dated 2026-12-07 and the placement recipe are carried from the Freedom UI step-by-step page design reference. The reference is design guidance, not a runtime test; Creatio version is unknown. Confirm component contracts and available properties on the target environment with `get-component-info`.
