clio MCP classic-ui-patterns guide — recurring platform idioms in Classic page code, and where client code hands off

A details article of `classic-ui`, which owns finding the surface and states the clio boundary of both Classic tools. This article is the authoritative owner of what the recurring platform idioms in a Classic page's code mean and where to look next, and of the hand-offs where a client behavior continues in a server service, a process or data. `classic-ui-page-layers` owns the layer model and the name resolution order cited here.

Card-action relay (`onCardAction` + `tag`)
- Looks like: a diff `insert` whose values carry `"click": {"bindTo": "onCardAction"}` together with `"tag": "SomeMethodName"`.
- Means: the control cannot run the action on its own view model. `onCardAction` (`BaseDataView`, package `CrtUIPlatform7x`) publishes the sandbox message `OnCardAction` with the tag to the card module, and the subscriber (`BasePageV2`) runs `this[tag]()`. The tag is the name of the method to run on the record page's view model.
- Next: resolve the tag on the record page's chain and its mixins, not on the schema that declares the button.
- The same behavior can appear as two inserts: a control hosted by the section module uses the relay, while the card's equivalent binds `click` to the method directly. Two inserts in two schemas, one behavior. A page layer may also override `onCardAction` to accept an object (`{methodName, args}`) and call the parent otherwise.

Container names tell the host
- `CombinedMode…` and `SeparateMode…` containers belong to the section module's rendering of a record (the card beside the list, or opened from it); plain containers (`LeftContainer`, `ActionButtonsContainer`, tab containers) belong to the card module.
- A `remove` of a `SeparateMode…` element changes only that mode; its combined-mode twin may survive. Check both before saying a control is gone, and say which mode a statement covers.

Business rules
- Looks like: `rules` entries with `ruleType: BusinessRuleModule.enums.RuleType.<TYPE>`; a `BINDPARAMETER` rule has a `property` and `conditions[]` that compare an attribute with a value.
- Values (`BusinessRuleModule`, package `CrtNUI`): `RuleType` `DISABLED` -1, `BINDPARAMETER` 0, `FILTRATION` 1, `AUTOCOMPLETE` 2, `POPULATE_ATTRIBUTE` 3; `Property` `VISIBLE` 0, `ENABLED` 1, `REQUIRED` 2, `READONLY` 3. There is no visibility rule type: visibility is `BINDPARAMETER` with `property` `VISIBLE`.
- Means: a field's state driven declaratively by a view-model attribute; no imperative code runs. Next: find what sets that attribute (often an `init` doing a permission or setting lookup). The rule and its setter are one behavior.

Sandbox messages
- Looks like: `messages: { "X": { direction: SUBSCRIBE|PUBLISH, mode: PTP|BROADCAST } }` and `sandbox.subscribe("X", …)` / `sandbox.publish("X", …)` in methods. Cross-module wiring: a subscription changes this view model when another module says so; a publication informs others.
- Find the counterpart within the fetched surface. When it is absent, record the thread as unresolved; never guess who publishes or subscribes.

Server service call
- Looks like: `this.callService({ serviceName: "…", methodName: "…", data: {…} }, callback)`, usually with a body mask and a result dialog, sometimes with a long `timeout`.
- Means: the work happens on the server. The client part is the trigger, the payload, the wait indication and the result handling. A long timeout hints at heavy server work; it does not prove what the work is. Record the service and method names verbatim (see "Where client code hands off").

Process launch through a system setting
- Looks like: `Terrasoft.SysSettings.querySysSettings(["SomeProcessSetting"], …)` → a process id → a runner; on a Freedom UI page, `crt.RunBusinessProcessRequest` with `processName`.
- Means: the setting decides which process runs, and an empty setting is an error path with its own message. Record the setting's name as the indirection.

Mixin parameterized by entity
- Looks like: a mixin whose gate reads a setting named by convention (a fixed prefix, often a localizable string, plus `this.entitySchemaName`) and which exposes an empty hook (`someHook: this.Terrasoft.emptyFn`) that host layers override. The host layer adds only the mixin wiring, a lifecycle hook-in (the init or save chain) and the hook override with entity-specific values.
- Means: reusable machinery; the same mixin can drive the same behavior on any entity, each gated by its own `<Prefix><EntityName>` setting. The mixin members and the host layer's members are one behavior. Resolve the prefix string to state the setting's concrete name.
- The setting's value on a stand is data. Read `SysSettingsValue` (per-user and per-role values), not only the All employees default.

Feature flag gate
- `if (!this.getIsFeatureEnabled("SomeFeature")) { … }`: the behavior depends on a feature state and may be off on the stand you read. Name the flag; never state its state unless you queried it.

Operation permission check
- `this.checkCanExecuteOperation("SomeOperationCode", function(r) { this.set("X", r); })`, usually in `init`: the permission is resolved once and stored in an attribute. The behavior is whatever reads the attribute, often a business rule. A stored flag that nothing reads is a finding, not a behavior.

Print menus
- An ESQ over a related entity joined to `SysModuleReport`, building menu items that pass a report descriptor to `downloadPrintForm` and then `downloadReport`: the record's registered print forms become menu entries. The reports are data (`SysModuleReport` rows), not code. A print button whose menu a layer rebinds to its own collection does not read these rows (next idiom).

Rebinding an inherited element
- Looks like: a layer's diff `merge` on an element that a lower layer or the parent template inserts, binding one of its properties to a member the layer declares: `controlConfig.menu.items: {"bindTo": "SomeCollection"}`, or a `click`, `caption`, `visible` or `enabled` bound to the layer's attribute or method.
- Means: the layer replaces a standard behavior of an element it did not create. The element stays where the base put it; what it shows or does now comes from the layer's member.
- Describe both sides: the standard binding and what fills it (the base attribute, the base method that loads it and the data that method reads), found through the resolution order of `classic-ui-page-layers`; and the layer's member, the method that writes it (search the chains for `set("<Name>"`), its trigger and the data it reads.
- A section and its record page have different parent chains. The same `merge` copied into both changes only the host whose chain inserts the element; state for each host which case it is, read from that host's own chain. A button's combined-mode twin is a separate element and may have its own `merge`.

Detail wiring
- Looks like: a `details` entry (`schemaName`, `filter: { masterColumn, detailColumn }`, `defaultValues`) plus a diff `insert` with `itemType: DETAIL` into a tab container.
- Means: a related list filtered by the master record, with fields pre-filled on new child records. The filter column also sets a new child's link to the master, without `defaultValues`. `defaultValues` copy whatever the master holds at creation time, so an empty master field copies as empty.

Where client code hands off
- A client behavior that continues elsewhere ends on the client side at the hand-off. Reading the far side to describe the client side accurately is allowed; what you learn there supports the description and does not become a claim about code you did not read. C# schemas are `SourceCodeSchemaManager` rows of `SysSchema`, processes `ProcessSchemaManager`.
- What the client side shows, and what it does not:
  - a C# web service (`callService`): the service and method names, the payload and the result handling; not the server algorithm.
  - a business process (a runner, or a process id from a setting): how it starts, the setting's name, the error paths; not what the process creates.
  - a stored procedure named inside a service: its name; not what it transfers.
  - lookup rows and system setting values: that the behavior is data-driven, and the key; not a value you did not query.
  - reports (`SysModuleReport`): that registered print forms are surfaced; the reports themselves are data.
  - a package assembly or file content: that the implementation is not a configuration schema; not that it does not exist.
- Record every parameter a hand-off sends, with its value in every branch, including parameters always sent with a constant or empty value, and how the result is handled. A rebuild from a partial record drops what the record omits (observed: a process launched with the record id also always received a list parameter sent as an empty string meaning "all"; the rebuilt button dropped it and the process failed at its first read of it).
- A service named in client code may have no schema at all: it can ship as a package's file content (`Files/`) or be compiled into a package assembly, and neither appears in a configuration schema search. Say "the implementation is not a configuration schema on this stand", not "not found".
- A process with a plain start event never runs by itself. "Orders are created from opportunities" needs the launcher you saw (a button, a runner call, a signal); without it, say "a process whose caption says it creates X exists; its launcher was not identified".
- A resource string that no element references (a button caption whose control is absent from the merged page) means the control was removed or never wired at the current layers. It is a finding about the surface.
