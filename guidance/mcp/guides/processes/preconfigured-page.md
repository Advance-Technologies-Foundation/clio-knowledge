clio MCP process-preconfigured-page guide — the Pre-configured page element (PreconfiguredPageUserTask)

Part of the process guide set. A build starts at `process-digest`; open `process-modeling` only when
the card or this article sends you there.
This article is the authoritative owner of the Pre-configured page element: the page facts you must read
before building one, the completing buttons, the data sources and the record they carry, the performer and
its showPage rule, and what a later edit re-synchronizes. A rule that lives in another article is cited by
its article NAME and never repeated here, so a name in backticks is a get-guidance topic to fetch, not a
section to scroll to.

== Element: Pre-configured page (preconfiguredPage -> PreconfiguredPageUserTask) ==
- `preconfiguredPage` — Pre-configured page: shows a Freedom UI page to a user and resumes when the user
  presses a completing button. It is the only page element that can hand a user a purpose-built page.
  Build it ONLY as `type:"preconfiguredPage"` with its `preconfiguredPage` block. A generic `userTask` naming
  `PreconfiguredPageUserTask` cannot carry the block, so it could only build a page-less element that fails
  at run time, and it is REFUSED. An existing element with no page is repaired with `setElement` and the same
  block.
  CRITICAL: the page's buttons and data sources are FACTS you must read first, not values you may invent —
  a page inherits its buttons from its template chain, so they are only knowable from the merged page and
  the server cannot see them. Call `get-process-page-facts --schema-name <page>` and pass its
  `completingButtonCandidates` / `dataSources` entries through unchanged. This is ENFORCED, not advice:
  clio checks both against the page and REFUSES a name the page does not have — on a build and on a
  `setElement` alike — because neither mistake fails visibly. An invented button is stored as a tag no
  button on the page ever raises; an invented data source makes the completing button abandon the
  completion. Either way the process builds green, saves green, reads back `inSync: true`, and the step
  then waits forever.
    * An EMPTY `completingButtonCandidates` is NOT a clean answer, and it arrives with `success: true`
      plus a `warnings` line saying so: either the page genuinely has no buttons, or its merged bundle had
      a shape the projection did not recognise. Verify in the page designer before building on that page —
      an element with no completing button can never finish at run time.
    * `{"type":"preconfiguredPage","name":"ApproveRequest","caption":"Approve the request","preconfiguredPage":{
      "page":"UsrRequestReview_FormPage",
      "performer":{"type":"user|manager|role","contact":"…","role":"…","showPage":true},
      "buttons":[{"name":"SaveButton","caption":"Save | SaveButton","event":"clicked","validate":true}],
      "dataSources":[{"name":"PDS","entitySchemaName":"UsrRequest"}],
      "recommendation":"single line"}}`
    * NO SUITABLE PAGE? The element is NEVER built without one, and the server NEVER creates a page for you —
      a build naming a page that does not exist is refused, and so is one naming a Classic UI page. Creating the
      page is a SEPARATE, EARLIER step: propose it to the user (name + which fields it needs), and once they
      agree use the existing create-page flow, then build the element referencing the new page. Do not create a
      page unprompted: it is a lasting artifact in the user's app, it must be named to the no-code standards, and
      only the user knows which fields belong on it. When the only candidates are Classic UI pages, say so and
      recommend a new Freedom UI page — but leave the choice to the user.
    * A PAGE BUILT FOR THE STEP must look like a page. `BlankPageTemplate` has no heading and no margins: put
      everything into one `crt.FlexContainer` with
      `"padding":{"top":"large","right":"large","bottom":"large","left":"large"}` and begin it with a heading. In a
      template with a content area, put the fields INTO that container: left empty, it stays on the page as a large
      white block. `TopAreaProfileContainer` of `PageWithAreaFreedomTemplate` is a grid of 10 narrow columns: give each
      text `"colSpan":10` and each field at least 5 in its `layoutConfig`, or the text breaks after every word.
    * AT LEAST ONE completing button is REQUIRED on a BUILD and is not defaulted for you — the server now
      REFUSES a new Freedom UI element whose `buttons` is missing or empty, naming the field. The visual
      designer leaves a newly discovered button unselected, so an element built without one would pass
      validation in the designer and then hang forever at run time, which nothing downstream catches.
      Choose from the candidates the facts tool returned. (On `setElement` the same omission still means
      "keep the buttons the element already has" — the refusal is build-only.)
    * A NAME THE PAGE DOES NOT CARRY is refused; a name it carries which is not a completing CANDIDATE is
      only a warning. The asymmetry is deliberate: the candidate rule admits a handler issuing a completing
      request or declaring none, and a custom button that finishes the step in its own code satisfies
      neither while being perfectly legitimate — so refusing it would block correct work on a heuristic.
      Read the warning: it says the step will wait after that button is pressed unless the button's own code
      completes it.
    * BRANCHING ON WHICH BUTTON WAS PRESSED uses the designer's RESULT-SELECTION editor, not a formula:
      the completing buttons of this element ARE its result set, so its outgoing conditional connectors open
      that editor as soon as at least one COMPLETING button is stored (7.8.0 designer). On a Freedom page
      every stored button is one; a Classic-page element can store buttons that are not, and its set is
      then empty, which brings the formula field back. A formula written
      there is REFUSED: it would run while the designer showed an empty panel and never the text —
      write the completing buttons as `flows[].results` instead.
      `process-activity-result-branches` owns the rule.
    * HOW A STORED BUTTON ENDS THE STEP: when the page opens for the step, the runtime appends
      `crt.CompleteProcessElementRequest` to each button the element stores, after the button's own requests and
      with the element's `validate` flag (creatio-ui `execution-data-preprocessor.ts`). So the page's code cannot end
      the step by itself, never wire `crt.CompleteProcessElementRequest` by hand, and a completing button may send
      `crt.SaveRecordRequest`, `crt.CancelRecordChangesRequest` (only on a full page of an existing record, see the
      next rule) or no request of its own.
    * NO `crt.ClosePageRequest` ON A COMPLETING BUTTON of a page the user edits. The server accepts it, but closing
      asks about unsaved changes first: once the user has changed a field, the button shows that question instead of
      completing the step at once (seen on Creatio 10.2.437, on a page built only for the process). Give the button no
      request of its own, `crt.SaveRecordRequest` when it has to save the record, or `crt.CancelRecordChangesRequest`
      when it has to drop the user's changes to an EXISTING record on a full page. On a mini page that request becomes
      `crt.ClosePageRequest`, and on a page that adds a record it closes the page (both code-read): declare no request there.
    * ONE BUTTON THAT MUST COMPLETE ONE STEP AND ONLY CLOSE THE PAGE IN ANOTHER is two buttons: the completing one, and
      one with `crt.ClosePageRequest` that no step stores as completing (the template's `BackButton` is one). A button this
      step does not store does not end it, so hide the completing one there by a page parameter the process
      sets. Do not use the template's `SaveButton` as the completing one: the runtime shows it on every page a step
      opens, whatever its `visible` says. Remove it and add a button of your own.
    * A PAGE BUILT ONLY FOR THE PROCESS (no object behind it) has no primary data source: create it without an
      entity, declare no `PDS`, and bind its fields to the page parameters the process maps. A list on it that the
      user edits in place keeps the edits in the page until something saves them: a row Save panel
      (`features.editable.floatingEditPanel: true`, each row saved on its own) or the page's save. When no stored
      button saves the page, give such a list a row Save panel or make it read-only
      (`features.editable.enable: false`), and ask the user which; a button that completes the step without
      `crt.SaveRecordRequest` saves no list edits.
    * `performer` OMITTED on a build defaults to the CURRENT USER — the server writes the same performer the
      designer's card does for a new element, so you do not have to send one. Send it when the task belongs
      to somebody else.
    * `showPage` is accepted ONLY for a `user` performer. The runtime ignores it when the task runs for
      somebody else or in background mode, so it is refused for `role`/`manager` rather than stored inert.
      Omit it and the page IS still shown automatically: that is the task's own default and the designer
      leaves it inherited, so DO NOT send `showPage: true` to "make sure" — sending it stores a value where a
      designer-built element stores none.
    * `recommendation` must be a single line — a line break is rejected, because the platform renders the
      text as one line regardless of syntax.
    * The page's PARAMETERS are deliberately absent from the descriptor: the server reads them from the page
      itself and copies them onto the element, where they can then be set or mapped like any element
      parameter. They are bidirectional — a value you set pre-fills the page, and what the user entered is
      readable downstream. A page that lacks one gets it from `update-page` `page-parameters`; its fields bind
      it as `PageParameters.<name>`. A `crt.ComboBox` on a Lookup parameter gets no `items`: the platform builds
      the list itself in `<control attribute>_List`, and a page with its own list attribute there does not open.
      To FILTER that list, declare two attributes and nothing else (no list data source):
      `"<control attribute>_List": {"isCollection": true, "modelConfig": {"filterAttributes": [{"name": "<X>Filter",
      "loadOnChange": true}]}}` and `"<X>Filter": {"value": <filter group with rootSchemaName of the lookup>}`.
      For a field "shown only when", read guide `business-rules` first: a `show-element` rule changes nothing
      while the page itself shows the field. When the `update-page` contract
      has no such argument, the user adds the parameter in the page designer. Do it BEFORE the element is built or
      its `page` is set.
    * WHICH RECORD did the user save? Each data source gets its OWN element parameter carrying that record's
      id, and `describe-business-process` reports it inside `preconfiguredPage.dataSources` as
      `{name, entitySchemaName, parameter}` — take the name from `parameter` (it looks like
      `DataSource_PDS_Id`) and NEVER compose it yourself. It is bidirectional like the page parameters: map
      something INTO it and the page opens on that record for editing; read it AFTER the step and you have the
      record the user saved. An element built without `dataSources` has no such parameter at all.
    * A page or data-source parameter MISSING from the element's own `parameters` in a describe is not proof
      that the element lacks it: an older server lists only the parameters that carry a value. Read `inSync`.
    * Change it later with `setElement` → `elementUpdate.preconfiguredPage`; every field is optional there.
      OMITTING `buttons` or `dataSources` means "leave them alone", NOT "the page has none" — with TWO
      exceptions, both when `page` changes TO a Freedom UI page: `buttons` is REQUIRED in the same call (the
      stored buttons name the PREVIOUS page's buttons, so the operation is refused rather than carried
      across), and `dataSources` is REQUIRED whenever the element carries data sources of the previous page
      (the refusal names them). Re-read `get-process-page-facts` for the new page first and pass both through
      unchanged; pass `dataSources: []` when the new page declares none. Changing `page` to a Classic UI page
      is refused outright: the contract cannot configure one. An element that already references a Classic UI
      page keeps that reference (re-asserting the SAME page is fine) and is edited within the fields both page
      types share.
    * A PAGE CHANGE RECONCILES DATA SOURCES, from CrtProcessBuilder 1.6.0.1 — this is the one rule here worth
      reading twice, and `modify-business-process` requires that version for it, so you either get this
      behaviour or get refused before the call. The `dataSources` you pass are the new page's WHOLE set:
      every data-source parameter the call does not re-declare is REMOVED and reported (the same Warning line as a page parameter the page stopped declaring); a
      re-declared one keeps the SAME parameter, so anything mapped from it stays valid; and the removal is
      REFUSED — naming the dependents — while any other parameter still maps from the parameter being dropped.
      Re-map or remove those first, or keep the element on its page. On the SAME page an omitted or partial
      `dataSources` still leaves the others alone. Why it is this strict: a data-source parameter naming a
      source the CURRENT page does not declare stops the step from ever completing — at run time the stored
      name is resolved against the page the element is now on, resolves to nothing, and the completion is
      abandoned silently (the page stays open with no error and no validation message, the instance never
      leaves `Running`) while `describe-business-process` still reports `inSync: true`. Refused rather than
      silently cleared, because only the caller can read the new page's sources, and a parameter dropped
      behind the caller's back breaks whatever maps from it as quietly as the hang breaks completion.
    * RE-SYNC: any `setElement` touching the element re-reads the page and reconciles its parameters —
      added ones appear, values and mappings for unchanged ones survive, a renamed parameter keeps its
      value, and a parameter whose data type changed loses its value and is reported. This mirrors the
      designer refreshing the element when its card is opened. `describe-business-process` reports
      `preconfiguredPage.inSync` and never fixes drift itself.
    * `inSync: true` means "nothing left to synchronize", NOT "the element carries every page parameter". A page
      parameter whose NAME collides with one the element already owns (its own `Title`, `Buttons`, a
      `DataSource_*`) is SKIPPED — it is never copied onto the element, and a re-sync would skip it again, so it
      is correctly not drift. Read `preconfiguredPage.shadowedPageParameters` beside `inSync`: anything listed
      there is NOT reachable, and a mapping naming it would silently hit the element's own parameter instead.
      The fix is on the page — rename the parameter there. Both fields go NULL together when the page's
      parameters could not be read: `null` is "unknown", never "nothing is shadowed".
    * DRIFT IS REPORTED as `message-type: "Warning"` entries in `execution-log-messages` — on a MODIFY and on a
      BUILD alike. There is NO separate `warnings` field on the response, so looking for one and finding nothing
      is not evidence there were none. A cleared value, a removed parameter, a rename, and a page that could not
      be read each raise one line naming the element and the parameters — a data-source parameter dropped by a
      page change is reported as a removed parameter the same way. clio adds its own validation
      warnings to the same channel: a button that exists but is not a completing candidate, a data source the
      page declares outside its page-scoped entity sources, and an `entitySchemaName` that disagrees with the
      page's own (that last one still completes the step — the parameter is simply typed to the wrong
      entity's primary column, so the record id never arrives). Read them: the operation SUCCEEDS, so a
      mapping invalidated by a page change is visible ONLY there. A page that could not be read removes NOTHING —
      the element keeps a stale parameter list rather than a pruned one, and the line says so.
    * Creating a Pre-configured page on a CLASSIC UI page is not supported. An element that already
      references one keeps it: `describe-business-process` reports it (including `connectedObject` and
      `connectedObjectRecord`) and never rewrites it, and `setElement` is limited to the fields both page
      types share. Say so rather than silently switching page type.

== Show another page in steps that exist ==
`process-page-swap` owns it: finding every step that opens the page (`find-process-page-usages`, never a search by
process names), the operations, and what to check afterwards.
