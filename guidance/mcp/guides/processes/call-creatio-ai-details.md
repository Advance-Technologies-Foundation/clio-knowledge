clio MCP process-call-creatio-ai-details guide - the Call Creatio.ai element's Sub-agent recipes, rare run-time cases and evidence

Scope
Split out of `process-call-creatio-ai`, which owns the `creatioAi` block and every rule of the element; read it first.
This article owns the `execute-esq` recipes that list Sub-agents, their parameters and the shipped process that calls
one, the rarer build and run-time cases, and the evidence of the element's rules.

== Listing Sub-agents ==
A build naming an unknown Sub-agent already lists the ones a process may call for the calling user; use the recipes
below to browse with status and mode, or to read a Sub-agent's parameters before building.
- To browse, read every row and filter YOURSELF on Mode value
  `5f2dc095-4543-4972-b6bc-6599bf6bc3fd` (Workflows) and Status; captions are localized: a filter on `Code` or `Mode`
  is silently IGNORED and returns all rows; only Skills are listed (with the ShowSystemIntent feature on, all types:
  add a `Type` column and keep Skills); it ignores the In development right: the refusal list decides:
  clio-run { command: "execute-esq", args: { environment-name: "<env>", query: { rootSchemaName: "CopilotIntent", columns: { items: { Id: { expression: { expressionType: 0, columnPath: "Id" } }, Code: { expression: { expressionType: 0, columnPath: "Code" } }, Name: { expression: { expressionType: 0, columnPath: "Name" } }, Mode: { expression: { expressionType: 0, columnPath: "Mode" } }, Status: { expression: { expressionType: 0, columnPath: "Status" } } } } } } }
- A Sub-agent's parameters before building (else add the element and read `creatioAi.inputs` and `outputs` back)
  (the filter is a `filterType: 6` group with `items`; a filter on `Intent` returns no rows):
  clio-run { command: "execute-esq", args: { environment-name: "<env>", query: { rootSchemaName: "CopilotIntentParameter", columns: { items: { Code: { expression: { expressionType: 0, columnPath: "Code" } }, SourceCollection: { expression: { expressionType: 0, columnPath: "SourceCollection" } }, DataValueTypeUId: { expression: { expressionType: 0, columnPath: "DataValueTypeUId" } } } }, filters: { filterType: 6, logicalOperation: 0, items: { byIntent: { filterType: 1, comparisonType: 3, leftExpression: { expressionType: 0, columnPath: "[CopilotIntent:Id:Intent].Id" }, rightExpression: { expressionType: 2, parameter: { dataValueType: 0, value: "<Sub-agent Id>" } } } } } } } }

== The shipped process calling a Sub-agent ==
A shipped Sub-agent is usually called by a process of its own package, which shows what feeds each input (often a
sub-process that reads the data). Read the Sub-agent's package (first recipe; of several rows, the one that is not
Custom): not Custom and not the app's package means shipped. List that package's processes (second recipe) and
describe them one by one (never edit); STOP at the first whose `creatioAi.agent` is the Sub-agent: it is the model.
None: bind what the request names and tell the user which inputs stay unbound.
  clio-run { command: "execute-esq", args: { environment-name: "<env>", query: { rootSchemaName: "SysSchema", columns: { items: { Package: { expression: { expressionType: 0, columnPath: "SysPackage.Name" } } } }, filters: { filterType: 6, logicalOperation: 0, items: { byName: { filterType: 1, comparisonType: 3, leftExpression: { expressionType: 0, columnPath: "Name" }, rightExpression: { expressionType: 2, parameter: { dataValueType: 1, value: "<Sub-agent code>" } } }, subAgents: { filterType: 1, comparisonType: 3, leftExpression: { expressionType: 0, columnPath: "ManagerName" }, rightExpression: { expressionType: 2, parameter: { dataValueType: 1, value: "CopilotIntentSchemaManager" } } } } } } } }
  clio-run { command: "execute-esq", args: { environment-name: "<env>", query: { rootSchemaName: "SysSchema", columns: { items: { Name: { expression: { expressionType: 0, columnPath: "Name" } }, Caption: { expression: { expressionType: 0, columnPath: "Caption" } } } }, filters: { filterType: 6, logicalOperation: 0, items: { byPackage: { filterType: 1, comparisonType: 3, leftExpression: { expressionType: 0, columnPath: "SysPackage.Name" }, rightExpression: { expressionType: 2, parameter: { dataValueType: 1, value: "<package>" } } }, processes: { filterType: 1, comparisonType: 3, leftExpression: { expressionType: 0, columnPath: "ManagerName" }, rightExpression: { expressionType: 2, parameter: { dataValueType: 1, value: "ProcessSchemaManager" } } } } } } } }

== Build: rare cases ==
- A status branch whose generated flow name has a twin stays unlabelled.
- Unlike Send email, no notice flags duplicate `files` entries, sub-process files or an `expression` entry.

== Run time: rare cases ==
- A service that takes the call and never answers keeps the element running at 12 min (measured).
- A late answer completes the element only on success; a late failure leaves it waiting, no status written; a
  cancel from the Creatio.ai chat that started the process cancels the PROCESS (from the source).

== Evidence ==
CrtProcessBuilder 1.6.6.269; measured Dec 2026 on 10.3.1422.0 (.NET Framework) and 10.3.1416.0 (.NET); source only: late and cancelled
calls, unsent restamped inputs, the rights and feature gates (CrtCopilot 7.8.0, platform). The empty-output guard:
measured Dec 2026 on 10.3.1446.0 (.NET Framework) with CrtProcessBuilder 1.6.6.269, a call with no input records answering `ExecutedSuccessfully` with
an empty output, routed past the write by the gateway. A collection handed to the Sub-agent through a Collection
process parameter, and through a sub-process input whose item properties the caller binds: measured the same day and
stand, also after a designer save. The 1.6.6.270 refusals and the switch notice: from the package source and its tests. The shipped-process recipe:
measured Dec 2026 on 10.3.1446.0 (.NET Framework) with CrtProcessBuilder 1.6.6.271 and a shipped case Sub-agent of six inputs: its package held four
processes, one of them the caller, which binds all six. The 1.6.6.272 notices (a shared caption's selection, the inputs a
switch adds): from the package source and its tests.
