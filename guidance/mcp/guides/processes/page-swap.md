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
  * KEEP THE TYPE OF THE STEP. An Open edit page step gets its new page with `setElement` and
    `"openEditPage":{"page":"<new page>"}` (`process-open-edit-page`), and keeps the rest. Made into a Pre-configured page, it
    loses the settings of its activity and completes on a button, not on the saved record. If the new page is refused because no
    section registers it, let the user choose: register the page, or change the type of the step and lose those settings.
  * For a Pre-configured page step, CHANGE THE PAGE AND ITS BRANCHES IN ONE REQUEST: `setElement` with `page`,
    `buttons` and `dataSources`, then `setFlowResults` for each branch an old button chose
    (`process-activity-result-branches`). The new page's buttons are new results, so a request that leaves such a
    branch as it was is refused. The operations of a step with an Approve and a Reject button:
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
  * A Classic UI button can send a SIGNAL when it is pressed (`describe-business-process mode=full` shows it on the button).
    A Freedom UI button does not. Add a throw signal to each branch that needs it
    (`process-intermediate-events`; it owes a confirmation).
  * A Classic UI page opens the record of its connected object. A Freedom UI page does not: map the record id into
    the data source's `parameter`: `{"op":"addMapping","mapping":{"elementName":"CheckRequest",
    "elementParameter":"DataSource_PDS_Id","processParameter":"RequestParameter"}}`.
  * CHECK THE TEXTS THE USER READS: `recommendation`, and `hint` of an Open edit page step. They can name a tab, a field or a
    button of the old page ("Go to the History tab"). Look for each on the new page (`get-page`). Correct a text that names what is not
    there, or tell the user which text is wrong; never leave it without a word.
  * READ THE WARNINGS of the call and repair what they name before you say the step is done.
  * To make the new version of each process run: `process-version-writes`.
