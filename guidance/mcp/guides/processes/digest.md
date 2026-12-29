Part of the process guide set. Owners win.
0. A request produces ONE process (an asked split is built as asked); split only on D1 (per item, unless one set-based element does all), D2 (3+ elements, 2+ places), D4 (2+ long phases): `process-sub-process-when`. Never restructure an existing process without being asked (D1 only, per item).
1. ONE START PER TRIGGER (add+change: 2 `signalStart`s; shared chain: `process-multi-start`).
2. `validate-process-graph`; fix errors.
3. `list-user-tasks`->`userTaskName`; key on the schema NAME (retired: `CallUserTask`, `EmailUserTask`, `SendEmailUserTask`).
4. ONE `get-target-package` (named/app `package`); `success: false`: ask. `create-business-process`: descriptor as the JSON object itself, {name,caption,packageName,elements[{name,type,caption,block}],flows[{source,target,kind,condition,label}],parameters,mappings}.
5. `describe-business-process mode=full`; compile only if save says to.
No/old CrtProcessBuilder: STOP and ask the user before `install-process-builder`.
Set only what was asked; ask only an unsaid approver/performer/recipient.
Types (else `process-element-catalog`): startEvent signalStart endEvent exclusiveGateway parallelGateway formulaTask(1.6.3.16+) subProcess(1.6.3.26+) scriptTask(1.6.6.30+) sendChatMessage(1.6.6.186+); sendEmail approval openEditPage preconfiguredPage fileProcessing (never as a userTask); userTask+userTaskName or alias type readData changeData addData deleteData performTask changeAccessRights.
== Names (`process-naming`: relabel, clash) ==
Process `<prefix><Object>_<Action>` (`get-schema-name-prefix`); a callee ends in `SubProcess`. Captions (process, EVERY element): sentence case; element <= 60 chars, activity verb-first, event noun phrase.
Element `name` = caption in PascalCase minus only a/an/the/is/are/was/were/be/been/has/have/had; punctuation splits words; `<X>Start`, `<X>Signal`, `End<X>`; never against the type (no `EndNormal`), no `UserTask` postfix, counter or GUID.
Parameter: PascalCase plus a `Parameter` suffix, caption without. LABEL EVERY CONDITIONAL AND DEFAULT ARM; leave an ordinary continuation bare.
== Articles ==
`process-read-data` `process-add-data` `process-delete-data` (confirm first) `process-perform-task` `process-task-performer` `process-send-email` `process-send-chat-message` `process-approval` `process-script-task` `process-custom-user-task` (shared C#) `process-open-edit-page` `process-preconfigured-page` `process-sub-process` `process-formulas` `process-parameters` (state directions; helper `Internal`) `process-access-rights` (confirm first) `process-data-source-filters` `process-branch-conditions`; record trigger/Modify data `process-data-elements`; result branches `process-activity-result-branches`; Connected to `process-activity-connections`; waits/messages `process-intermediate-events`
- edit/run YOUR family from THIS task: no `isActiveVersion` ask, unless activating, or active with any run (any start) on others' data (`process-version-writes`). Else/unsure: `process-versions`, `process-modeling`.
