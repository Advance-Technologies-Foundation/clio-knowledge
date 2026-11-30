clio MCP process-naming guide — name a business process, its elements and its parameters

Part of the process guide set. A build starts at `process-digest`; open `process-modeling` only when
the card or this article sends you there.
This article is the authoritative owner of the N1-N10 rules for the process caption and code, element captions and codes, parameter codes, and sequence-flow labels.

== Naming and codes (N1-N10) ==
(AUTHORING rules for the names and codes you choose. They are numbered N-, deliberately NOT R-: nothing
pre-checks them — `validate-process-graph` enforces a subset of the R1–R20 connection rules (which live
in `process-activity-connections-details`) and enforces none of these. The reader they are written for is a no-code team opening the result in the Process
Designer, so a generated process has to read as though a person named it.)
Field map — each rule below names the descriptor field it governs:
  process title    -> `caption` (top level)
  process code     -> `name` (top level)
  element label    -> `elements[].caption`
  element code     -> `elements[].name` — also the flow `source`/`target` and the mapping `elementName` handle
  parameter code   -> `parameters[].name`
  parameter label  -> `parameters[].caption`
  flow label       -> `flows[].label` (and `label` on the `addFlow` / `setFlow` operations)
N1  Process `caption`: SENTENCE CASE — first word capitalized, the rest lower case except proper nouns.
    "Corporate customer onboarding", NOT "Corporate Customer Onboarding".
N2  Process `name`: `<prefix><Object>_<Action>` in PascalCase segments — `UsrAccount_Onboard`,
    `UsrOrder_Approve`. The prefix is NOT applied for you, and WHICH prefix to apply is not this guide's
    to decide: `app-modeling` owns it, in the bullet that reads "use the `schema-name-prefix` value from
    `create-app` (or from `get-schema-name-prefix`) as the prefix for ALL custom schema codes" — whose
    enumeration names business-process codes. Read the prefix from there and apply what it yields:
    * The environment DECLARES a prefix -> the server REFUSES a code without it, with `The
      "Account_Onboard" code of the "<caption>" object must start with the "Usr" prefix` (observed
      2026-08-19 on a 7.8.0 stand whose `SchemaNamePrefix` is `Usr`; the refusal names whatever
      prefix THAT environment declares, so never hard-code `Usr`).
    * The environment declares an EMPTY prefix -> add none, as `app-modeling` states outright. The
      refusal above is evidence about a prefix-declaring environment only; an empty-prefix stand was not
      probed, so do not read it as "the platform always demands a prefix".
    After the prefix use two `_`-separated PascalCase segments, the object then the action. A further
    `_<Qualifier>` segment IS accepted — `UsrProbe_Check_Naming` saved on a 7.8.0 stand (probed
    2026-08-20) — but add one only when the action genuinely needs it: of 427 process schemas on
    that stand, 90 carry exactly one `_` and NONE carry two, so two segments is the house shape. Add the
    package name only to break a real collision, never as blanket disambiguation. NO autonumber, NO
    random suffix, NO GUID fragment — the designer's own `Process_3d0825b` shape is what this prevents.
N3  A process meant to be CALLED as a sub-process ends its code with `SubProcess`
    (`UsrInvoice_ValidateSubProcess`), so a caller can tell what it is from the code alone; a helper made
    for ONE caller also starts with that caller's code (`process-sub-process-when` owns that part). It matters
    more now that the calling element is buildable (CrtProcessBuilder 1.6.3.26): the callee is named by
    schema name or display caption, and an ambiguous caption is refused rather than guessed — see
    `process-element-catalog` for that resolution rule — so a self-describing code is what makes the
    reference unambiguous the first time. (The CALLER's element caption is N4's subject: name what the
    call achieves, "Approve the discount", not the process it runs.)
N4  `elements[].caption`: ALWAYS set one explicitly on EVERY element — never leave it to a default.
    Sentence case, <= 60 characters, short enough to read inside the diagram box. The SHAPE follows what
    the element IS:
    * ACTIVITIES (`userTask` / `performTask` / `readData`, `sendEmail`) — VERB FIRST, the action the
      process performs: "Read primary contact", NOT "Read the account's primary contact" (padded) and
      NOT "Primary contact reading" (nominalized).
    * EVENTS (`startEvent`, `signalStart`, `endEvent`) — the TRIGGER or the OUTCOME, a noun phrase:
      "Record is modified", "Order amount or status changed", "Onboarding handed off". Verb-first
      MISDESCRIBES an event: "Modify record" reads as an action the process performs rather than the
      condition that starts it, and a Terminate end performs no action at all.
    Prefer the plainest statement of the action or the outcome over a stylistic variant. The element CODE
    is derived from this caption (N5), so the caption is the only free choice in the pair and a reworded
    caption drags its code with it — which is why N9's stability rule reaches back to this one.
    LENGTH HAS A SECOND, PHYSICAL REASON on a GATEWAY: the designer draws a caption UNDER the shape, wrapped
    to roughly 22 characters a line, and the rows of the generated diagram are 130 px apart. A 55-px rhomb
    plus three caption lines fills that gap, so a third line touches the connector label of the branch
    leaving for the next row. Keep a gateway caption to TWO lines (~44 characters) and the picture stays
    readable; nothing refuses a longer one, it just collides. The numbers are the CLIENT's, not estimates:
    the wrap width (130 px) and the line box (14.39 px) were read off the running designer and the row
    pitch off the shipped corpus, and all three are constants in `CrtProcessBuilder`
    (`ProcessDesignConstants.Layout`); ~22 characters is 130 px through that package's own per-glyph width
    table (`Layout/CaptionMetrics`), so it varies with the actual letters.
    This is the only text a no-code reviewer sees on the diagram, so an unset or padded caption is what
    makes a generated process unreviewable.
    EVERY element type accepts one — verified across the whole buildable slice, events included:
    `startEvent`, `signalStart`, `endEvent`, `userTask` (incl. `performTask` / `readData`) and `sendEmail`
    were each built WITH a caption and each read the caption back verbatim through
    `describe-business-process` (probed 2026-08-20 on a 7.8.0 stand). So there is no element
    on which this rule is dead text. OMIT a caption and the platform falls back to THE ELEMENT CODE as the
    caption — the same graph built without captions read back `"caption": "ProbeStart"` on its start event
    — so an unset caption is not a friendly default: it puts a raw code on the diagram, which is exactly
    how `Start1` reaches a no-code reviewer's screen.
N5  `elements[].name`: PascalCase, a meaningful verb+object, no spaces. NO autonumber and NO random
    suffix — `StartSignal1` and `Task2` are the failure this rule names. Do not pad a code with the
    element's type name either. Events: a `signalStart` is `<Trigger>Signal` (`AccountAddedSignal`), a
    `startEvent` is `<Reason>Start` (`OnboardingRequestedStart`), an end event is `End<Reason>`
    (`EndOnboardingStarted`). A shape is a prefix or a suffix, NOT a licence to reword: it is added to
    what the derivation below produces, and never replaces it.
    DERIVE the code from the element's own `caption`, do not compose it separately. The derivation, in
    order:
    (1) take the caption's words in order;
    (2) drop ONLY these words: `a`, `an`, `the`, `is`, `are`, `was`, `were`, `be`, `been`, `has`,
        `have`, `had`. That list is EXHAUSTIVE — KEEP every other word, including `and`, `or`, `to`,
        `of`, `for` and numerals, so "Contact has been created" is `EndContactCreated` and "Order
        amount or status changed" is `OrderAmountOrStatusChangedSignal`;
    (3) treat every punctuation mark as a WORD BOUNDARY: the mark itself is removed, but the words on
        BOTH sides of it are capitalized separately — "Follow-up" is `FollowUp`, never `Followup`;
    (4) PascalCase what remains, then add only the prefix or suffix the shape above requires.
    "Account is added" -> `AccountAddedSignal`; "Create the follow-up task" -> `CreateFollowUpTask`;
    "Follow-up task created" -> `EndFollowUpTaskCreated`. Do NOT paraphrase, abbreviate, or drop a
    content word on the way. Two independent runs of one request wrote the SAME caption "Follow-up task
    created" and produced `EndFollowUpTaskCreated` and `EndFollowUpCreated`
    (clean-room re-run 2026-08-21) — the drift came from shortening, and it is what makes
    two generations of the same request undiffable. Every element example across the process guides is derivable
    this way, and `GuideExamples_ShouldDeriveEveryElementCodeFromItsCaption` holds them to it — where a
    caption and a code disagree, the caption is the input and the code is what is wrong.
N6  An element code MUST NOT contradict the element's RUNTIME type. `endEvent` currently builds a
    `ProcessSchemaTerminateEvent` — a Terminate end, not a Simple end — so `EndNormal` on one is a lie the
    code tells about the element (a baseline agent run produced exactly that). The element catalog in
    `process-element-catalog` lists `endEvent` as "End/Terminate" because BPMN has both; what THIS API
    builds today is Terminate.
    SCOPE: the rule forbids only a code that ASSERTS a type — `EndNormal` on a Terminate end, or
    `Terminate…` on an element that is not one. It does NOT ban the `End<Reason>` shape N5 prescribes:
    `EndOnboardingStarted` names the REASON, not the type, and is correct on a Terminate end. Read the
    runtime type back with `describe-business-process` (`type`) and name the element after what it IS.
N7  The `UserTask` postfix belongs to a user-task SCHEMA you author, NEVER to an element code. At runtime
    Read data, Perform task, Send email and Modify data are all user tasks, so applying the postfix to
    element codes would put it on nearly every element. `CallTask` is right, `CallTaskUserTask` is wrong.
N8  `parameters[].name`: PascalCase plus a `Parameter` suffix — `TargetAccountParameter`,
    `CallDueDaysParameter`. The `caption` carries NO suffix ("Target account"). EXCLUSION: the parameters
    the platform auto-creates on an ELEMENT (`Duration`, `ShowInScheduler`, `RemindBefore`,
    `ResultEntity`, ...) belong to the task, not to you — never rename them, never expect the suffix on
    them. The rule governs `parameters[]`, the process-level list you author.
N9  Codes are STABLE: regenerating from the same request must yield the same codes. Never derive a code
    from the clock, a GUID, a counter, or anything else that varies between runs — stability is what
    makes two generations diffable and a review repeatable.
    Stability is not a hope, it FOLLOWS from N5's derivation rule: a code that is a function of the
    caption cannot drift unless the caption does. Measured on one request across two independent runs,
    every code backed by a formula was byte-identical — the process code (N2's `Object_Action`) and the
    start-event code (N5's `<Trigger>Signal`) — while the one rule that gives a shape and leaves the
    wording free, `End<Reason>`, drifted (agent re-run, 2026-08-21). So the caption wording is part of
    what this rule constrains: a drifting caption drags its derived code with it, and N4 owns the rule
    that keeps it still (prefer the plainest statement of the action or the outcome).
    SCOPE: N9 governs the codes of elements and parameters PRESENT IN BOTH runs. Two runs may
    legitimately model one request with different process parameters — that is a modelling choice, not
    naming drift, as long as each code obeys N8. But nothing in N1-N10 constrains that structural
    choice: this catalog governs NAMES, so a structural difference between two runs is OUT OF SCOPE
    here rather than approved here, and two runs whose parameter sets differ stay hard to diff for a
    reason no naming rule can fix.
N10 Sequence-flow labels — `flows[].label`, and on a BRANCH this is not optional advice. A label is the
    text the designer draws ON the connector, and it is the difference between a decision a reader can
    follow and two identical unlabelled arrows they have to open one by one. Measured over the 1 710
    shipped 7.8.0 schemas containing flows: 84.9% of conditional flows carry a label (1 193 of 1 405)
    and 25.5% of default flows do (193 of 757), against 0.7% of plain sequence flows (50 of 7 599).
    (Population, stated because the number invites over-reading. Those are the 1 710 schemas whose
    metadata is JSON and which contain flows; the 1 405 is conditional flows within them. Other rules
    quote 1 406 from a scan of every schema - a denominator difference, not a disagreement. NOT counted:
    389 further 7.8.0 schemas holding their metadata in the legacy key-value format, carrying roughly
    2 280 sequence and 138 conditional flows, of which 364 are entity-EVENT processes embedded in an
    entity schema rather than anything built in the designer. Counting them would push the sequence
    share further DOWN, since auto-generated plumbing carries no labels.) So
    LABEL EVERY CONDITIONAL AND DEFAULT ARM, and leave an ordinary continuation bare — a label on every
    flow is as much noise as no labels at all.
    Name the OUTCOME in the reader's language, never the condition. The shipped corpus is business
    phrases, verbatim: `Information received`, `Create order`, `User Not Found`, `Proceed to order`,
    `If job does not exist`, `Prediction enabled` / `Prediction disabled`, `Closed with negative
    result`, `no record found`, `Distribute later`, `Complete`, `Default flow`, and plain `Yes` / `No`.
    Repeating the expression is the thing to avoid: it is already one click away on the flow itself, and
    `Budget > 10 000` on the connector tells a no-code reader nothing the diagram did not already imply.
    KEEP IT SHORT for a physical reason as well: the designer centres a connector's label on the middle of
    the arrow, and several branches leaving one gateway put their labels on parallel segments about 65 px
    apart. A label of roughly 20 characters sits inside that; a sentence spills across the neighbouring
    arrow. The corpus phrases above are all in that range, which is not a coincidence. The 65 px is half
    the 130-px row pitch measured on the shipped corpus (`ProcessDesignConstants.Layout.BranchStep`), and
    ~20 characters is that width through the same per-glyph table as N4's figure.
    The field is `flows[].label` on `create-business-process` and a `label` argument on `addFlow` /
    `setFlow`; the member first shipped in `CrtProcessBuilder` **1.6.0.8**. Read that as provenance, not
    as a check to run: an archive cut from a line that never carried the member can hold a HIGHER number
    and still discard the field, so a version cannot tell you whether the capability is there. This rule
    owns the WORDING; `process-branch-conditions` owns the flow-EDIT contract — the three states of the
    `label` argument, what a relabel must echo back, and the pair-addressing refusals — and
    `process-modeling` owns `removeFlow`. Go there before editing a flow: an EMPTY `label` CLEARS a
    designer's caption.
    READ BEFORE YOU WRITE. `describe-business-process element=<name>` of the source element lists its
    outgoing flows (`flowsOut`) with `label`, and that field is
    the only way to learn a human's label exists: a flow's caption is a `LocalizableString`, so it lives
    in the schema's RESOURCES (`BaseElements.<FlowName>.Caption`) and not in the metadata — a metadata
    diff between two processes says nothing at all about their labels. An archive predating the member
    DISCARDS it silently on write and reports nothing on read — and ABSENT IS AMBIGUOUS: measured on a
    1.6.0.8 stand, the server omits `label` for a flow that carries none exactly as an archive without
    the member omits it for every flow, so the two are the same bytes. An all-unlabelled read is
    therefore NOT evidence that a designer-authored process has no labels, and the installed version
    cannot settle it either, for the reason above. Treat an all-absent read as uninformative rather
    than as proof.
    "Connections" in a naming review means these SEQUENCE FLOWS. The Activity "Connected to" links are a
    different feature with its own article (`process-activity-connections`) and no naming surface at all.
