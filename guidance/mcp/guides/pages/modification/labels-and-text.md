clio MCP page modification labels and text guide

This is a design sub-guide of `page-modification`, reached through the `page-modification-design` card. Read
`page-modification` FIRST and follow its pre-edit GATE checklist. Read this guide before you write or change any string a user sees on a Freedom UI page: a button or menu caption, a field label, a
placeholder, a tooltip, a description or helper line, a tab or group caption, a step title or a step caption. It owns
what the string says. How a string is bound and registered as a resource is `page-schema-resources`; the language a
caption is written in is `core-rules` (profile culture); another culture is `page-schema-translation`. It does not own
component contracts: resolve every component, its properties and enums with `get-component-info` on the target
environment.

Rule strengths and what a product decision means: `page-modification-design`. Every rule here is a product decision
of 2026-12-10 unless it names a platform fact and its evidence. The through-line: **say what will happen, in the words
the business already uses.** A caption that hides the act in many words (*Click here to start the recalculation*) is a
defect even though the page saves and renders; a short one (*OK*) is judged by the page or dialog around it.

Buttons and actions
This section is about the caption itself; it holds for the buttons and menu items you add.
**A button caption says what the button does (default).** The test: read the caption with only the page title or the
dialog's question in view. If you cannot tell what happens when it is clicked, rewrite it; if a word repeats what the
title already names, cut it.

| Where | Before | After | Why |
|---|---|---|---|
| invoice page | Click here to start the recalculation | Recalculate | the act in one verb |
| invoice page | Delete invoice | Delete | the page already says which invoice |
| invoice page | Process | Recalculate | on an invoice, "process" may mean pay, post or recalculate |
| account list | Run reconciliation | Reconcile | one verb says it |
| dialog "Delete 3 invoices?" | OK | Delete | a destructive act is named; the question says what is deleted |
| message "Import finished: 240 records added" | OK | OK (keep) | it only acknowledges; nothing is decided |
| approval page, no question on it | OK | Approve | nothing around it says what *OK* agrees to |

- **Keep it to one or two words (heuristic):** a verb, and its object only when the act is unclear without it. Do
  not repeat what the page already shows: *Submit* on a request, not *Submit for approval*; *Add request*, not *New
  purchase request*. A caption of three words or more is a sign to cut, not a hard limit.
- **A caption that names an act starts with its verb (default); drop the article (pass/fail):** *Add contact*, not
  *Add a contact*.
- **Keep the platform's own captions (pass/fail).** Buttons and actions the template or the platform provides
  (*Save*, *Cancel*, *Close*, the standard delete, *Print*) keep their standard caption, so the same function has the
  same name on every page (consistent identification, WCAG 2.2 SC 3.2.4). Check with `get-page`: the values of the
  template's keys (`SaveButton`, `CancelButton`) in `bundle.resources.strings` are the same as before the edit. Write
  outcome captions for the buttons you add.
- **Two different acts get two captions (default).** When a page has *Save* and also an action that sends, publishes
  or posts the record, caption the second by its outcome (*Send*, *Post*), never a second *Save*.
- **An icon-only button's tooltip is its caption (default):** *Set up access rights*, *Back*, never *Button 1* or the
  icon's name. Write it in `caption`: with `iconPosition: "only-icon"` the button shows it as its tooltip and accessible
  name (measured on Creatio 10.3.1395 on 2026-12-11: the rendered button carries the caption as `title` and
  `aria-label`).
- **A menu item is captioned like a button and does not repeat the menu's own word (default):** under *Actions*,
  write *Archive*, not *Action: archive*.
- Author every caption you add as a localizable string (*Writing for localisation*).

Terminology
This section is about which word to use; the case and the wording style are in *Style basics*.
- **Use the business's words, not the schema's (default).** If the organisation says *claim* and the object's code
  name is `UsrReimbursementRequest`, every caption says *Claim*. A code name is for the schema (`app-modeling`); the
  caption the user reads is a separate, localizable value, written for the user.
- **Set the word on the object (default).** A field's label comes from the column caption (`title-localizations`,
  `app-modeling`), and lists, filters and exports reuse it (platform behaviour, not measured for this guide), so fix
  a wrong word there. Change the label on one page
  only when that page needs its own word. Before you change a column of another package's object, ask the user
  (`page-schema-translation`).
- **Labels name things; they never narrate (default).** A caption is what the application would call the field, not
  a description of what sits under it.

  | Before | After |
  |---|---|
  | Where the time has gone | Notes |
  | Breaches at | Deadline |
  | What the new card will do | Card settings |
  | Confirming it is you | Identity checks |

  Explanation belongs in the tooltip, the description line or a helper line under a heading, never in the caption.
- **Tabs and groups are named by what they hold (default).** A tab caption tells the user what they will find there,
  in the business's words: *Budget and payments*, *Schedule and tasks*, *Site and building*. Catch-all captions
  (*Details*, *Other*, *Misc*, *Info*, *Money*, *Additional*) say nothing; if the content has no common name, the
  grouping is wrong, not the caption.
- **One word per concept, across the app and with base Creatio (default).** Pick one of *client / customer /
  account*, one of *user / member / person*, and never mix them. When base Creatio already names a concept on a related
  page (the owner of a record, the account of a contact), reuse its word: the keys a page inherits from its template
  (`get-page`, `bundle.resources.strings`) show the platform's words. Two words for one thing make people look for a
  difference that does not exist.
- **Words that mean different things stay different (default):**
  - **Delete**: the record is gone.
  - **Remove**: taken out of this list or link; the record still exists elsewhere (removing a contact from an
    opportunity's contact list).
  - **Archive / deactivate**: out of the way, recoverable.
  - **Cancel**: on Creatio dialogs and mini pages *Cancel* closes without saving (platform behaviour, not measured for
    this guide); keep that platform meaning. A
    business action that cancels an order, a booking or a subscription is captioned with its object (*Cancel order*),
    and its counterpart is *Keep order* or *Close*, never a second bare *Cancel*.
- **Do not invent business terminology (default).** If the page needs a term the business does not use, ask the user
  (the product owner decides) instead of filling the gap with something plausible: an invented term spreads into
  training material and support scripts and is hard to pull back.
- **Keep configuration words out of end-user copy (default).** *Lookup*, *detail*, *entity*, *schema*, *business
  rule*, *record set* and *instance* are words for the people who configure Creatio. End users see *Contacts*, *Order
  lines*, *Status*.

Field labels and helper text
This section is how to word a field's label and guidance; the property that carries each one (`label`,
`placeholder`, `tooltip`, a description) is in `get-component-info` of the field's component.
- **Labels are short nouns in the business's words (default):** *Expected close date*, not *Date*; *Delivery
  address*, not *Address info*.
- **No colons and no articles in a label (pass/fail):** *Status*, not *Status:*; *Account*, not *The account*. The
  case is in *Style basics*.
- **A placeholder is not a label (default).** It disappears when typing starts and it is quieter than the label, but it
  is still text: principle 7 of `page-modification-design` holds for it. Never hide a label and let the
  placeholder stand in for it. Use the placeholder for a format or a sample value, with the label present.
- **State the rule before it is broken (default).** A tooltip or description line that says the limit up front beats a
  validation message afterwards.
- **Explain why where the rule is surprising (heuristic).** *Used to match payments on the bank statement* tells the
  user whether to be careful.
- **For a read-only or calculated field, name the source and the moment it changes (default).**
- **A checkbox is captioned with the state it sets, not as a code-style question (default).** *Critical project*,
  *Overdue*, *Permit required*, not *Is critical*, *Is overdue*, *Requires permit?* The same caption serves the field
  and the list column.
- **Mark required the way the platform does (pass/fail).** A required field carries the platform's own required
  marker; do not add *(required)* or *(optional)* to captions, and do not add a legend explaining the marker. Which
  fields are required: principle 5 of `page-modification-design`.

| Field | Before | After |
|---|---|---|
| Invoice number, placeholder | Enter number | INV-000123 |
| Discount, %, placeholder | Discount | 0–30 |
| Discount, %, tooltip | Discount for the order | Up to 30% applies at once. A higher discount sends the order for approval |
| Tax ID, description line | Tax ID of the company | 10 digits, no spaces. Used to match payments on the bank statement |
| Score (calculated), tooltip | Read-only field | Calculated from deal size, stage and last activity. Updates when the record is saved |
| Responsible, tooltip | Select responsible | Only employees of the account's region are listed |

Step header and captions
Moved to `page-modification-labels-and-text-details`: read it before you write the step header or a step caption of a
page with a `crt.Stepper`.

Writing for localisation
- **Every user-visible string is a localizable string (pass/fail).** A field's label comes from the column caption,
  localized on the object (*Set the word on the object*). Every other string (button and menu captions, tooltips,
  placeholders, description lines, validator messages, dialog texts, empty-state and status text) is a string of the
  page. An inline literal shows the same untranslated text to every culture. How to bind and register each one:
  `page-schema-resources`.
- **Never build a sentence by concatenation (pass/fail).** *"You have " + n + " item(s)"* breaks in every language
  with grammatical number. Keep each sentence one whole string, and keep a value that changes out of it: word the
  text so it holds for any number and show the value beside it (*Selected: 12*, *Invoices to post: 240*).
- **Leave room (default).** Translations commonly run a third longer than English. Never shorten
  the English to make a fixed width fit, and never give an element that holds a caption a fixed width.
- **No idiom, wordplay or humour (default).** It has no translation and reads badly in a business system.
- **Do not put meaning in word order a translator cannot keep (default)**, for example a sentence split across a label
  and the field after it.
- **Keep sentences single-clause (default)**: easier to read, easier to translate, better for people
  working in a second language.
- **Dates, numbers and currency are never written into a string by hand (pass/fail).** Show them in a field of their
  type, which the platform formats from the user's culture (platform behaviour, not measured for this guide). A date
  field with the date picker usually needs no format placeholder; a field that takes typed text in a format shows, in its hint,
  the format of the user's culture.

Style basics
- **Sentence case for labels, captions and headings (default):** only the first word is capitalized unless grammar or
  a proper noun requires otherwise. No Title Case or all-caps headings, on fields, groups, tabs, lists and dialogs. A
  multi-word caption that arrives in Title Case, from the platform or from a column title, is rewritten (a column title
  on the object: *Set the word on the object*).
- **No full stop after the last sentence of helper text, button or dialog copy (default)**, unless the
  environment's own style guide requires one.
- **A non-obvious section or tab gets one short helper line under its heading (default):** one sentence before the
  controls saying what the area does, as a localizable string, in muted body text: a `crt.Label` with
  `labelType: "body"` and `labelColor: "var(--crt-color-text-muted)"` (measured on Creatio 10.3.1395 on 2026-12-11:
  the theme defines the variable, `#606060` in the light theme, and the label renders in it). Non-obvious: the title alone does not tell a new user what
  the area does. A self-explanatory section gets none.
- **Error messages for administrators and regular users can differ (default)**; for a regular user, say what happened
  and how they can solve it themselves.
- **Check with a new user in mind (heuristic)**: without help from the project team, they understand what to do.
- **Active voice (default):** *The system couldn't reach the bank*, not *The bank could not be reached*.
- **Second person for the reader (default).** Keep the corporate *we* for cases where people really do something
  (*We'll email you when it's ready*).
- **Short words (default):** *use*, not *utilise*; *help*, not *assist*; *start*, not *initiate*.
- **Cut the words that do nothing (default):** *Please note that*, *In order to*, *You can now*, *Click here to*.
- **Contractions (heuristic)** read naturally (*can't* over *cannot*), but match the base product's copy in the same
  area, and keep them out of legal and regulatory text, where precision is the point.
- **No jargon the reader does not use (default)**, including Creatio's own configuration vocabulary (*Terminology*).
- **No emoji (pass/fail)** in captions, labels, empty states, dialogs or notifications.

How the words are checked
What `get-page` shows is checked every time: each string you wrote in `bundle.resources.strings` (a button or menu
caption: read with only the title or the question in view, no article; a label: no colon, no article; every string:
sentence case, no emoji, no concatenated pieces), every user-visible property bound to a resource,
and the template's own keys unchanged. What only the rendered page shows (a caption the platform draws, a caption cut
off in a longer culture) follows *How a check runs* in `page-modification-design`.

Typical mistakes
- A long caption that narrates (*Click here to…*), or *OK* on a click that decides something (*Delete*, *Approve*) ->
  *Buttons and actions*.
- *Delete invoice* on an invoice page: the caption repeats what the page names -> *Buttons and actions*.
- *Is critical?* on a checkbox, *Status:* with a colon, *(required)* in a caption -> *Field labels and helper text*.
- A wrong word fixed on one page while the column caption keeps it -> *Set the word on the object*.
- A tab captioned *Details* or *Other* -> *Tabs and groups are named by what they hold*.
- *"You have " + n + " items"* built in a handler -> *Writing for localisation*.
- *Fill in the fields* as a step header -> `page-modification-labels-and-text-details`.
