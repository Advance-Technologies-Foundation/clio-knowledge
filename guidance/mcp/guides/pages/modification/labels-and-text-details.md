clio MCP page modification labels and text details

This guide continues `page-modification-labels-and-text`; read that guide first. Read this one before you write the
step header, a step caption or the final button of a Freedom UI page with a `crt.Stepper`. Rule strengths and what a
product decision means: `page-modification-design`; every rule here is a product decision of 2026-12-10. It does not
own component contracts: resolve every component, its properties and enums with `get-component-info` on the target
environment.

Step header and captions
This section holds for a page with a `crt.Stepper`. The stepper's parts, slots, navigation and the typography of its
header: `get-component-info crt.Stepper`.
- **The step header says what to do on this step (default).** The step's `tools` slot is its header; the stepper adds
  no counter of its own, and a stepper dropped in the Designer puts the "Step N of M:" label and a title there as
  ordinary labels (`get-component-info crt.Stepper`). Under the title, add one or two short sentences, each a
  `crt.Label` in `tools` after the row with the counter and title, each with its own localizable string:
  - what to do on this step, as an action (*Add the products the customer orders; you can change quantities later in
    the quote*);
  - what happens next or what the result is used for, when that is not obvious (*Recommended products are picked from
    what you add here*).

  Write the text for the specific step, never a generic *Fill in the fields*.
- **Step captions are short sentence-case nouns (default)** (*Product selection*, *Price configuration*): the `caption`
  of each `crt.StepperItem`, a localizable string. A step needs one: the indicator shows it, and on a row too short for
  the captions shows it as the marker's tooltip; the step header does not show it (`get-component-info crt.Stepper`).
- **The final button names the result (default)**: *Create* or *Send*, not *Next* or *Finish*. It is the footer button
  that sends `crt.StepperFinishRequest`; *Previous* and *Next* stay generic (*Buttons and actions* in
  `page-modification-labels-and-text`).
- **Finished steps show a done state (default).** In linear mode the steps before the open one are Done; in non-linear
  mode only the steps in the generated `<StepperName>_DoneSteps` attribute are, and the default handler of
  `crt.StepperGoToStepRequest` writes it. So move between steps with that request (the Next button, the indicator),
  not by writing the attribute bound to `activeStep` from page code: a step left that way is not marked Done
  (`get-component-info crt.Stepper`, Navigation).

Typical mistakes
- *Next* or *Finish* on the last step -> *The final button names the result*.
- *Fill in the fields* as a step header, or a step header with the counter and title only -> *The step header says what
  to do on this step*.
- Steps switched by writing the `activeStep` attribute from page code, so finished steps never show Done -> *Finished
  steps show a done state*.
