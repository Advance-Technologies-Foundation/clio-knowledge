clio MCP page modification labels and text guide

This is a design sub-guide of `page-modification`, reached through the `page-modification-design` card. Read it
before you write or change any string a user sees on a Freedom UI page: a button or menu caption, a field label, a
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
| dialog "Delete 3 invoices?" | OK | OK (keep) | it answers the question above it |
| approval page, no question on it | OK | Approve | nothing around it says what *OK* agrees to |
| last step of a stepper | Finish | Create | says what completing the steps does |

- **Keep it to one or two words (heuristic):** a verb, and its object only when the act is unclear without it. Do
  not repeat what the page already shows: *Submit* on a request, not *Submit for approval*; *Add request*, not *New
  purchase request*. A caption of three words or more is a sign to cut, not a hard limit.
- **Start with a verb and drop the article (pass/fail):** *Add contact*, not *Add a contact*.
- **Keep the platform's own captions (pass/fail).** Buttons and actions the template or the platform provides
  (*Save*, *Cancel*, *Close*, the standard delete, *Print*) keep their standard caption, so the same function has the
  same name on every page (consistent identification, WCAG 2.2 SC 3.2.4). Check with `get-page`: the values of the
  template's keys (`SaveButton`, `CancelButton`) in `bundle.resources.strings` are the same as before the edit. Write
  outcome captions for the buttons you add.
- **Two different acts get two captions (default).** When a page has *Save* and also an action that sends, publishes
  or posts the record, caption the second by its outcome (*Send*, *Post*), never a second *Save*.
- **Step navigation stays generic; the button that commits does not (default).** *Previous* and *Next* between the
  steps of a stepper are navigation and stay the same on every step; the button that finally creates, sends or
  submits says what it creates or sends (`page-modification-labels-and-text-details`).
- **An icon-only button's tooltip is its caption (default)** and follows the same rule: *Add contact*, *Refresh
  balance*, never *Button 1* or the icon's name. On a `crt.Button` with `iconPosition: "only-icon"` the caption is
  hidden and the text goes in `title` (`get-component-info crt.Button`; the registry does not say how `title`
  renders: that it shows as the tooltip is not verified on a stand). That the button has an accessible name at all is
  principle 7 of `page-modification-design`.
- **Menu items follow the same verb-plus-object rule and do not repeat the menu's own word (default):** under
  *Actions*, write *Archive*, not *Action: archive*.
- Author every caption you add as a localizable string (*Writing for localisation*).

Terminology
This section is about which word to use; the case and the wording style are in *Style basics*.
- **Use the business's words, not the schema's (default).** If the organisation says *claim* and the object's code
  name is `UsrReimbursementRequest`, every caption says *Claim*. A code name is for the schema (`app-modeling`); the
  caption the user reads is a separate, localizable value, written for the user.
- **Set the word on the object, not on one page (default).** A field's label normally comes from the column caption on
  the object (the auto-provided caption in `page-schema-resources`), and lists, filters, exports and other pages reuse
  that caption. Fix a wrong word on the column caption, its `title-localizations` (`app-modeling`), so every place
  that binds it agrees; overriding the label on a single page creates a second word for the same thing. A column of an
  object from another package changes every page and app that shows it: list the caption and ask the user before you
  change it, as `page-schema-translation` does for a column title.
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
  - **Cancel**: on Creatio dialogs and mini pages *Cancel* closes without saving; keep that platform meaning. A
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
  is still text: principle 7 of `page-modification-design` holds for it (4.5:1). Never hide a label and let the
  placeholder stand in for it. Use the placeholder for a format or a sample value, with the label present; the one
  exception is the *Add …* invitation on an optional field left empty on a saved record (*Add revenue*).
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
Moved to `page-modification-labels-and-text-details`: read it before you write the step header, a step caption or the
final button of a page with a `crt.Stepper`.

Writing for localisation
- **Every user-visible string is a localizable string (pass/fail):** captions, button and menu labels, tooltips,
  placeholders, description and helper lines, validator messages, dialog titles, bodies and buttons, empty-state and
  status text. Column captions are localized on the object (*Set the word on the object*). An inline literal shows the
  same untranslated text to every culture. How to bind and register each one, which literals `update-page` refuses,
  and the one property that takes a literal: `page-schema-resources`.
- **Name a resource key you register after its role, not its wording (default):** `DiscountField_tooltip`, not a key
  built from the sentence it holds, so rewording the text does not leave a misleading key. A data-bound label's key is
  not yours to choose: it is the attribute name (`page-schema-resources`, KEY NAMING).
- **Never build a sentence by concatenation (pass/fail).** *"You have " + n + " item(s)"* breaks in every language
  with grammatical number. Keep each sentence one whole string, and keep a value that changes out of it: word the
  text so it holds for any number and show the value beside it (*Selected: 12*, *Invoices to post: 240*). No guide
  yet documents a placeholder for a value inside a page string; do not invent one.
- **Leave room (default).** Translations commonly run a third longer than English, and some much more. Never shorten
  the English to make a fixed width fit, and never give an element that holds a caption a fixed width.
- **No idiom, wordplay or humour (default).** It has no translation and reads badly in a business system.
- **Do not put meaning in word order a translator cannot keep (default)**, for example a sentence split across a label
  and the field after it.
- **Keep sentences short and single-clause (default)**: easier to read, easier to translate, better for people
  working in a second language.
- **Dates, numbers and currency are never written into a string by hand (pass/fail).** Show them in a field of their
  type, which the platform formats from the user's culture (platform behaviour, not measured for this guide). A date
  field with the date picker gets no format placeholder; a field that takes typed text in a format shows, in its hint,
  the format of the user's culture.

Style basics
- **Sentence case for labels, captions and headings (default):** only the first word is capitalized unless grammar or
  a proper noun requires otherwise. No Title Case or all-caps headings, on fields, groups, tabs, lists and dialogs. A
  multi-word caption that arrives in Title Case, from the platform or from a column title, is rewritten (a column title
  on the object: *Set the word on the object*).
- **No full stop after the last sentence of helper text, a caption, a button or dialog copy (default)**, unless the
  environment's own style guide requires one.
- **Typical wording (default).** Short, result-oriented button captions in the words existing Creatio interfaces use
  (*Submit*, not *Click here*).
- **A non-obvious section or tab gets one short helper line under its heading (default):** one sentence before the
  controls saying what the area does, as a localizable string, in muted body text: a `crt.Label` with
  `labelType: "body"` and `labelColor: "var(--crt-color-text-muted)"` (the registry lists `labelColor` as a CSS colour
  or theme token; this variable is not verified on a stand). Non-obvious: the title alone does not tell a new user what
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
What `get-page` shows is checked every time: each string you wrote in `bundle.resources.strings` (the cover test, no
colon, no article, sentence case, no emoji, no concatenated pieces), every user-visible property bound to a resource,
and the template's own keys unchanged. What only the rendered page shows (a caption the platform draws, a caption cut
off in a longer culture) follows *How a check runs* in `page-modification-design`.

Typical mistakes
- A long caption that narrates (*Click here to…*), or *OK* where no question says what it agrees to -> *Buttons and
  actions*.
- *Delete invoice* on an invoice page: the caption repeats what the page names -> *Buttons and actions*.
- *Is critical?* on a checkbox, *Status:* with a colon, *(required)* in a caption -> *Field labels and helper text*.
- A label overridden on one page instead of on the column caption -> *Set the word on the object*.
- A tab captioned *Details* or *Other* -> *Tabs and groups are named by what they hold*.
- *"You have " + n + " items"* built in a handler -> *Writing for localisation*.
- *Next* or *Finish* on the last step, *Fill in the fields* as a step header ->
  `page-modification-labels-and-text-details`.
