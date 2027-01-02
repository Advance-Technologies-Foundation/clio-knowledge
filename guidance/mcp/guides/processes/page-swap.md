clio MCP process-page-swap guide — show another page in process steps that exist

Part of the process guide set. A build starts at `process-digest`; open `process-modeling` only when
the card or this article sends you there.
This article owns the replacement of a page in steps that exist: finding every step that opens it, the operations, and what
to check afterwards. The elements themselves belong to `process-preconfigured-page` and `process-open-edit-page`: read the
one your step uses before you change it.

== Show another page in steps that exist ==
The usual case is a Classic UI page replaced by a Freedom UI page.
  * FIND EVERY STEP: `clio-run` with the command `find-process-page-usages` (`get-tool-contract` gives its
    arguments). Give the page, and for a record page its object too. Call it again with `continue-from` until `complete: true`, and
    tell the user when `unreadable-count` is above 0. Never answer "which processes open this page" from
    process names or from the few processes you read. To say how many steps there are, add up the `step-totals` of the replies
    when they have it. If clio does not have the command, say which processes you read and that the others were NOT checked.
    `active-version` does not say that a process runs: one that is switched off has an active version too. Name the processes with
    `enabled: false` apart from the others (without that field, `versions[].enabled` of `describe-business-process` says it), and ask
    whether to change them.
  * EVERY OLD PAGE OF A SITE, not one page: use `find-process-page-usages-to-file` with `active-only: true` and all the
    `element-types`, and give every call its own `output-file`. Join and count the files with a script. A large site takes dozens of
    calls: never copy a reply into a file by hand, that costs more than the search and loses lines. If clio does not have the command,
    `find-process-page-usages` returns the same in the reply. Then move ONE step of each type first and let the user look at it
    before the rest.
  * LINKS TO THE OLD PAGE are not steps, and the search does not find them: an address with the page name in the text of an email,
    in a formula or in a script. Search the `mode=full` description of each process you change for the name of the old page,
    and tell the user about each link and that email templates and other processes were not searched.
  * KEEP THE TYPE OF THE STEP. An Open edit page step gets its new page with `setElement` and
    `"openEditPage":{"page":"<new page>"}` (`process-open-edit-page`), and keeps the rest. Compare its `pageTypeUId` before and
    after: before CrtProcessBuilder 1.6.6.322 the record type can change with no warning, and the step then creates records of another type (an `Activity` gets its type from the value for `Type` in `defaultValues`, so compare that too). Made into a Pre-configured page, it
    loses the settings of its activity and completes on a button, not on the saved record. If the new page is refused because no
    section registers it, let the user choose: register the page, or change the type of the step and lose those settings.
  * A STEP THAT IS REPLACED TAKES ITS VALUES FROM THE SAME SOURCES. Read the old step in the `mode=full` description before
    you remove it, and give the new one the source it had for the record id and for the performer. Never a process parameter
    that seems to hold the same id: it can be filled on one branch only, and on the other the page opens EMPTY, with no error.
    A record id from an Add data step is `{"op":"addMapping","mapping":{"elementName":"ShowOrder","elementParameter":
    "DataSource_PDS_Id","sourceElement":"AddOrder","sourceElementParameter":"RecordId"}}`. The performer is
    the `performer` block (`process-task-performer`): left out, it is the current user. Then follow EVERY flow into the new
    step and check that each value is filled on it.
  * A NEW STEP DOES NOT TAKE THE SETTINGS OF THE OLD ONE. Compare these two in the old step, set what differs, and tell the user:
      - the ACTIVITY. A new Pre-configured page step creates none, and nothing warns about it: the user then has no task to come back
        to, and what looks for that activity finds nothing. When `CreateActivity` of the old step is `true`, add
        `{"op":"addMapping","mapping":{"elementName":"ShowOrder","elementParameter":"CreateActivity","value":"true"}}`;
      - WHETHER THE PAGE OPENS BY ITSELF. In a new step it does. When `ShowExecutionPage` of the old step is `false`, give the new one
        `"showPage":false` in its `performer` block; for a manager or a role the page never opens by itself.
  * WHAT READ THE REMOVED STEP must read the new one: search the `mode=full` description for the `uid` of the old step. The save refuses
    a value that reads a step that is gone, but NOT a record filter, nested groups included: the process is saved, and
    the run fails at that filter. Send the filter again with `setFilter` in the request that removes the step.
  * OPEN EDIT PAGE: THE STEP DOES NOT CHOOSE THE PAGE. At run time it passes the object, the record and the record type; its
    `page` is what the process designer shows. The application opens the page it uses for that object everywhere, so
    the unchanged process can already open the Freedom UI page. (A Pre-configured page step does open its own page.) So
    before you promise a new page, find out what the user gets now:
      - `odata-read` the entity `EntityEditPagesUITypes` for the row of the object, one read per object, with
        `"filters":{"all":[{"field":"EntitySchemaName","op":"eq","value":"<object>"}]}`: `FreedomId` applies in the
        Freedom UI shell, `EXTId` in the Classic UI shell. `f4d757e1-2aeb-496f-b751-3d5b39708ea3` means Freedom UI pages,
        `d823260d-75be-44ee-8e3a-669bb83a5ce4` Classic UI pages. On a large site the first `odata-read` of a session can end with
        a `transport` error, because the site builds its OData model for it: send the same call once more before you give up;
      - no row: the system settings `EditPagesUITypeForFreedomHost` and `EditPagesUITypeForEXTHost` decide, one for each shell
        (`get-sys-setting`, the same two ids);
      - Freedom UI pages are chosen but the object, or this record type of the object, has none: the Classic UI page opens.
        `list-entity-client-schemas` with `"entity-name":"<object>"` lists the pages; the Freedom UI page is the `cardSchema`
        of a section of kind `freedom`.
    Change the `page` of the step as asked, and tell the user which page opens today and that this change does not alter it.
    To alter it, the row or the setting has to change. That moves EVERY place that opens the object, not only this
    process: never do it on your own, let the user decide.
  * For a Pre-configured page step, FIRST find what reads the old page (FIND EVERYTHING below) and create the page parameters
    it needs. Then CHANGE THE PAGE AND ITS BRANCHES IN ONE REQUEST: `setElement` with `page`, `buttons` and `dataSources`,
    then `setFlowResults` for each branch an old button chose (`process-activity-result-branches`). The new page's
    buttons are new results, so a request that leaves such a branch as it was is refused.
    The operations of a step with an Approve and a Reject button:
    `[{"op":"setElement","elementName":"ReviewRequest","elementUpdate":{"preconfiguredPage":{"page":"UsrReview_FormPage",
      "buttons":[{"name":"ApproveButton","caption":"Approve | ApproveButton","event":"clicked"},
                 {"name":"RejectButton","caption":"Reject | RejectButton","event":"clicked"}],"dataSources":[]}}},
      {"op":"setFlowResults","source":"ReviewRequest","target":"EndRejected","results":["Reject | RejectButton"]}]`
    and one more `setFlowResults` for the Approve branch (`process-activity-result-branches`).
    `"dataSources":[]` is only for a page that declares none. Otherwise pass the list from
    `get-process-page-facts`, or the step cannot take a record.
    A button's result is its whole `caption` from `get-process-page-facts`: `Reject | RejectButton`, not `Reject`.
  * A NEW FLOW out of the step, for example to a step you put before `EndRejected`, takes the same captions:
    `addFlow` with `"kind":"conditional","results":["Reject | RejectButton"]`. A `condition` there is refused.
  * A condition further on that compares `PressedButtonCode` needs the new code: `<button name>_clicked`, for
    example `RejectButton_clicked`. The button name alone is never equal, and the branch is then never taken.
  * FIND EVERYTHING THAT READS THE OLD PAGE, not only the branches next to the step: conditions of flows further on, formulas and
    values of other steps. A Classic UI page returns its choice (for example `Result`) and the values the user entered in
    parameters of the step. Search the `mode=full` description for the `uid` of each of them.
      - A value the user enters: BEFORE the `setElement` that changes the page, give the new page
        a parameter with the SAME name and type (`process-preconfigured-page`) and bind the field to it. The step then keeps
        its parameter, and everything that reads it stays valid. Created after the change, it
        comes too late: the change has already removed the old one, and what read it has lost the value.
      - The choice: rewrite each reader to the pressed button, for example `[#ReviewRequest.Result#] != "Approve"` becomes
        `[#ReviewRequest.PressedButtonCode#] != "ApproveButton_clicked"`.
      - Otherwise a parameter linked to the old page is removed, and a Warning names what still read it. One that was added to
        the step itself STAYS, empty and with NO warning: a `!=` is then always true and a `==` never.
  * A Classic UI button can send a SIGNAL when it is pressed (`describe-business-process mode=full` shows it on the button).
    A Freedom UI button does not. Add a throw signal to each branch that needs it
    (`process-intermediate-events`; it owes a confirmation). Without that yes replace the page all the same only when the user
    accepts what the missing signal stops; name the step that waits for it.
  * A Classic UI page opens the record of its connected object. A Freedom UI page does not: map the record id into
    the data source's `parameter`: `{"op":"addMapping","mapping":{"elementName":"CheckRequest",
    "elementParameter":"DataSource_PDS_Id","processParameter":"RequestParameter"}}`.
  * A PAGE YOU BUILD FOR THE STEP: `process-preconfigured-page` says how it must look. Take the captions of buttons and fields
    from the old page as the user sees them; if you cannot read them, say which ones you worded yourself.
  * CHECK THE TEXTS THE USER READS: `recommendation`, and `hint` of an Open edit page step. They can name a tab, a field or a
    button of the old page ("Go to the History tab"). Look for each on the new page (`get-page`). Correct a text that names what is not
    there, or tell the user which text is wrong; never leave it without a word.
  * TELL THE USER THAT THE HINT DISAPPEARS. A Freedom UI page does not show the `hint` of the step, and shows `recommendation`
    only as the title of the browser tab; a Classic UI page shows both. Both texts stay in the process. If a step has a `hint`,
    quote it and ask whether the user still needs it.
  * NAME THE STEPS WITHOUT A `page`, never "every step was moved". The described process shows no page for them, so look for
    them by `userTaskName`, and tell the user what each opens today:
      - `ActivityUserTask` (Perform task) and the retired `CallUserTask` (Call customer) open the page of the object `Activity`
        for the type of the activity, chosen as for an Open edit page step: read the lookup for `Activity` too. As shipped,
        a task and an email have a Freedom UI page and a call has none. So the unchanged process can already open the new page
        of a task, while a call stays on the old page;
      - `UserQuestionUserTask` (User dialog, a question to the user) and `AutoGeneratedPageUserTask` (Auto-generated page) always
        open a Classic UI page, and that cannot be switched in the step. Such a step can be REPLACED by a Pre-configured page step
        with a Freedom UI page that has the same fields and buttons (`process-preconfigured-page`): move the branches and every
        parameter that reads the old step. Do it when the user asks for a new page in that step; otherwise offer it.
        A `value` with a `valueCulture` beside it is a text that exists only in that language: build the page with it and tell the
        user. An empty `Buttons`, `Elements` or `Question` with the source `ConstValue` is such a text on a site with an older
        `CrtProcessBuilder`: ask the user what the step shows, never take it for a page without buttons.
        The answers of a User dialog become buttons in a `crt.FlexContainer` of their own (`gap: "small"`, a column for three or
        more), never directly in the page's container, whose rows have no gap. Equal answers get one `color`, `outline`.
        Do not copy the old look, a list of answers with a Save button: its page returns the answer in a parameter, and every
        question then needs two more steps to branch on it.
      - NOT a User dialog whose `DecisionMode` is `1`: there the user can choose SEVERAL answers and several branches run, while a
        page is completed by ONE button. Leave the step and say why. Replace it only when the user agrees to one answer.
    When no step has anything to change, say so and save no version: a copy cannot be deleted.
  * DO NOT PROMISE that the task shows up in the "Business process tasks" panel: a site can have that list switched off. Say that the
    page opens for the user who runs the process, and let the user check the panel if they work from it.
  * READ THE WARNINGS of the call and repair what they name before you say the step is done.
  * TEST THE NEW VERSION by its own code, before it is made active (`process-versions`, "Launching a versioned process"). Two kinds
    of process do not start that way:
      - one that is switched off: `run-process` answers that the process is not active, for every version. Do not switch it on only for a
        test: its signals and timers then start the ACTIVE version on real records;
      - one with no Simple start (a signal, a timer or a message only): its trigger starts the active version, never the new one.
    Offer the user a separate test process with a Simple start and the changed step with the same page, buttons and values, and build it
    on their yes. Say that the rest of the version was not run. Before the test asks the user to pick a record, check with `odata-read`
    that the object has records: on a copy of a site it can be empty, and a required field then stops the test on its first page.
  * To make the new version of each process run: `process-version-writes`.
