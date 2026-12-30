clio MCP process routing map

The process rows of `routing`, split out of it so the map read on every run stays small. Reached from the
`routing` row "Business processes (BPMN)", which owns the entry rule: request name=process-digest ALONE and
FIRST, in a call of its own, and read it before any other process article. This article owns no rule; it maps a
process task or need to the ONE article to read (get-guidance name=...). The reading convention of `routing`
applies here too: a backticked sibling guide name is a get-guidance topic to fetch.

- Business processes (BPMN), after process-digest:
  - process-digest is the BUILD CARD: the recipe, the D1/D2/D4 check, N1-N10 and the buildable types
    in short (owners `process-modeling`, `process-sub-process-when`, `process-naming`,
    `process-element-catalog`), and a table naming the ONE article per element. For an ordinary build do
    NOT open those four; after the card read ONLY the articles of the elements you use:
  - which elements exist beyond the card's buildable list, and how a data-id maps to a build type ->
    name=process-element-catalog
    - the element catalog (data-id -> label -> purpose), to read an existing process or reason about an
      element the card does not list -> name=process-element-catalog-details
  - BUILDING A NEW PROCESS, or making an existing one do work for EACH item of a set -> check the D1,
    D2 and D4 triggers in process-digest BEFORE you plan the graph, every time, and read
    name=process-sub-process-when itself when one fires: it decides how many processes the request
    becomes. One by default; the exceptions (the same work per item of a set, a fragment repeated in the
    plan, two or more long human stages) are easy to miss, so never skip the check
  - where the diagram puts an element, how connectors are routed, what `describe` reports about the
    picture, and the refusal an edit that would RE-DRAW a hand-arranged diagram gets ->
    name=process-diagram-layout
  - name the process, its elements, or its parameters (the N1-N10 rules, in short on process-digest)
    -> name=process-naming when the card sends you there
  - start a process on a record add/modify/delete, or modify data ->
    name=process-data-elements
  - SEVERAL record starts that run the same steps (one shared chain, one record Id) ->
    name=process-multi-start
  - WAIT inside a run (a delay, one record's change, another process's signal), THROW a signal to other processes (confirm first),
    or hand over between parallel branches with a message: the intermediate events (`timerWait`, `signalWait`,
    `signalThrow`, `messageWait`, `messageThrow`) -> name=process-intermediate-events
    then, for a message start (`messageStart`: a second branch of the SAME run, started by a throw; an e-mail, a chat or
    another process never starts it), the name rules, reading one back, a message pair with an event sub-process or the evidence ->
    name=process-intermediate-events-details
  - READ records from inside a process (one record, a collection, a count or an aggregate) ->
    name=process-read-data
  - add data (create records from a process, one or one per filtered selection) -> name=process-add-data
  - DELETE records from inside a process -> name=process-delete-data (read it BEFORE planning the step:
    the element is irreversible and the article carries the confirmation you owe the user)
  - restrict WHICH records an element acts on -- the `filter`: comparisons, right-hand value sources,
    several values of one column ("status is A or B"), the relative-date macros, the signal-start
    restriction -> name=process-data-source-filters
  - process parameters, element-parameter mappings, type compatibility, or a date/time/lookup default
    value -> name=process-parameters
    - a COLLECTION parameter's shape (mirror an output, declare `itemProperties`, refresh, re-send one described)
      -> name=process-parameters-reference (after name=process-parameters)
  - a parameter or mapping that carries FILES (type File or FileCollection, a file collection bound at both
    levels, one sub-process run per file) -> name=process-files (after name=process-parameters)
  - a Process file element (`fileProcessing`: copy a record's attachments or a process's files, or hand them to
    the next elements) -> name=process-files
    - a GENERATED REPORT (its report group: the printable, the records, the file names, temporary files) ->
      name=process-files-report (after name=process-files)
    - copy the files the PROCESS holds to a record's attachments (its `files` group: the one source, both levels,
      a single File) -> name=process-files-parameter (after name=process-files)
  - compute a value with a FORMULA (an `expression` mapping source) -> name=process-formulas
  - verify a stored formula or condition, match a formula refusal message to its fix, or a formula refusal
    about the CrtProcessBuilder version -> name=process-formulas-details (after name=process-formulas)
  - decide a BRANCH with a condition on a flow, set or clear one, or reason about which branch wins ->
    name=process-branch-conditions (and name=process-formulas for the expression itself)
    - a parallel-split NOTICE or a package-version refusal on a branch build, or the evidence behind a branch
      rule -> name=process-branch-conditions-details
  - branch on WHICH RESULT an activity was completed with - an approval's verdict, a perform task's
    result, a page's completing button - a SELECTION and not a formula -> name=process-activity-result-branches
  - the Perform task element - a human step, what it produces, its parameter table ->
    name=process-perform-task
  - WHO performs a task: assign it to a team or a role, to a contact's manager, or to one named person ->
    name=process-task-performer
  - a "Task category" field showing a raw Guid, a results dropdown offering the wrong set, or HOW a
    category or priority must be mapped -> name=process-task-category
  - an ActivityCategory / ActivityPriority mapping REFUSED ("a Lookup constant is a formula token, not a
    plain value", or a package-convergence message) -> name=process-perform-task for the refusal texts,
    the remedy and the ids; the fix the refusal itself suggests is not the safe one -- read
    name=process-task-category before following it
  - show a record's edit page to a user and wait - collect or confirm field values on a form, in add or
    edit mode, optionally gated on a completion condition -> name=process-open-edit-page
    - a step that will not complete although its condition is met, the evidence behind its defaults, or
      feeding its `describe` read-back into a write -> name=process-open-edit-page-details
  - grant or revoke RECORD permissions from a process (the Change access rights element) ->
    name=process-access-rights; add name=process-access-rights-details only when the environment's
    CrtProcessBuilder (or the one your clio bundles) may predate 1.6.0.2, or to decide what a MISSING
    read-back warning proves
  - the Send email element - mode, sender, recipients, subject, the custom HTML body and its macros, `ignoreErrors`
    and what a failed send does to the run ->
    name=process-send-email
    - PROCESS DATA in a custom message body - the `[[param:…]]` / `[[element:…]]` macros, a lookup column, an
      unescaped or an empty value -> name=process-send-email-body (after name=process-send-email)
    - the evidence behind a Send email rule, or a result that contradicts one (a no-mode element running as a
      template, the designer-removal exceptions) -> name=process-send-email-details
  - a Send email element that sends an existing EMAIL TEMPLATE - the template, the record its macros resolve
    against, the refusals, the subject override, switching modes -> name=process-send-email-template
  - FILES a Send email element attaches (`email.attachments`; send it only when the FULL contract names
    `attachments`): a Process file element's output, a FileCollection or a File, the order rule, replacing the list
    on modify, which files an existing email sends (its rows vs the designer), an email that arrives without its
    files ->
    name=process-send-email-attachments (after name=process-send-email)
  - the Approval element - the record under approval, who approves, delegation, the two notifications ->
    name=process-approval
  - CALL a REST or SOAP web service registered in Studio > Web services from a process: the Call web service element
    (`webService`; build it only when the FULL contract names it): service, method, values, response, retarget ->
    name=process-web-service; rare cases -> name=process-web-service-details; no service fits and clio lists
    `register-web-service` -> register it first by name=web-service-registration;
    writing a C# configuration web service that Creatio exposes is not this -> name=configuration-webservice (tests:
    name=configuration-webservice-tests; portal routes: name=portal-service-routing)
  - SEND a chat message (Telegram, WhatsApp, SMS and the like) to ONE contact, from a process or now - the Send chat message
    element (`sendChatMessage`; the default create contract lists it): channel, recipient, chat template or
    custom text, `ignoreErrors` and the send status -> name=process-send-chat-message
  - CALL a Creatio.ai Sub-agent (an AI Skill) from a process, hand it values or files, branch on its outcome - the
    Call Creatio.ai element (`callCreatioAi`; the default create contract lists it): which Sub-agent, inputs,
    outputs, status branches, files, re-sync -> name=process-call-creatio-ai; Sub-agent list recipes, the shipped
    caller recipe, rare cases -> name=process-call-creatio-ai-details; no Sub-agent fits, or the Sub-agent itself
    must change (prompt, parameters, status) -> name=sub-agent-authoring
  - run ANOTHER process from this one and pass values in and out - the Sub-process element / BPMN call
    activity, and how to build it -> name=process-sub-process
  - run that called process ONCE PER ITEM of a collection - "for each record", "iterate", multi-instance:
    converting an element, where the callee's contract moves to -> name=process-sub-process (and name=process-sub-process-when for whether a loop is needed at all,
    and which execution mode it takes)
  - a called process CHANGED its parameters and the CALLERS have to be fixed -> name=process-parameters-details
    (after name=process-parameters)
  - show a user a Freedom UI page mid-process and wait for a completing button ->
    name=process-preconfigured-page
  - WHICH processes open a page (retire, replace or delete it), or move steps from a Classic UI page to a
    Freedom UI page -> name=process-page-swap: `clio-run` with
    `find-process-page-usages` finds the steps, never a search by process names
  - the "Connected to" links of the activity a task creates -> name=process-activity-connections
  - plan or validate a graph against the R1-R20 connection rules, a validate-process-graph finding names an
    R rule, a described connection is refused on re-apply, or the designer does not show a connection you
    registered -> name=process-activity-connections-details
  - includes "create a task/activity attached to THIS record": that is a connection, and for a custom entity it
    needs a data-model step first - name=process-activity-connections carries the three-step recipe
  - which VERSION of a process you are reading or which one runs (not a DCM: first row), or editing or launching ANY existing process -> name=process-versions first (a handed code is usually the family root, which does not
    run); to edit, add name=process-modeling. NOT existing: a family YOU created in THIS task. Fix,
    re-save or run it from name=process-digest, with no isActiveVersion confirmation, unless you activate
    it, or it is active and any of its runs, from any start (record, timer, message, signal, manual), can
    read or write data you did not create (then name=process-version-writes). Unsure: existing
  - save a change as a NEW version, take a restore point, make a version actual, or a rollback request ->
    name=process-version-writes; add name=process-versions for the model it assumes and
    name=process-modeling for the operation reference
  - the evidence or version history behind a build-lifecycle rule, or a stranded Sub-process mapping row ->
    name=process-modeling-details
  - the evidence or reasoning behind a rule, after the article itself: record trigger and Modify data ->
    name=process-data-elements-details; Perform task -> name=process-perform-task-details; the version
    model -> name=process-versions-details; ScriptTask -> name=process-script-task-details
  - CODE that several processes will use (a check, a calculation, a conversion), or a change of such a step ->
    name=process-custom-user-task
  - add a process ScriptTask, or write or repair its C# -> name=process-script-task; add name=esq-filters-backend when the code builds an EntitySchemaQuery
  - a process run failed or returned a wrong value and you need the VALUES its elements saw, or switch process
    tracing on or off -> name=process-tracing
  - enable or disable (turn on, turn off, activate, deactivate) a whole business process, not one version of it
    and not a dynamic case -> name=process-versions-details
