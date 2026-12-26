# Custom user task with your own C# code

Use this when a business process needs a step that no standard element does and that more than one process will use: a check, a calculation, a conversion. The step becomes a **custom user task**: a reusable schema with input and output parameters and C# code inside. This guide owns when to choose it, the task's code, its parameters, the compile and how to change it. The C# inside a script task stays with `process-script-task`; a toolbox entry, an edit page of your own and icons stay with `process-custom-elements`.

Gate: these steps need a clio whose `create-user-task` contract (`get-tool-contract`) has the argument `body`. On an older clio say so and offer a `clio` update; do not work around it.

## What a custom user task does NOT need
- No workspace, no file system development mode. `workspace-path` is optional: it only stores the directions In and Out.
- No toolbox registration, edit page or icon. A process uses the task by its name in `userTaskName`, registered or not. `list-user-tasks` shows only registered tasks, so a new one is absent there: that is not an error.
- No separate source-code schema and no script task around it. The code goes INTO the task. Add a source-code schema (`create-schema`) only when code outside processes (a web service, a listener) needs the same logic; the task then calls that class.

## Choose the step
| The request | Use |
|---|---|
| read, add, change or delete records, send an email, ask a person, wait | the standard element (`process-digest` names its article) |
| one computed value: a sum, a percentage, text joined, a date moved | a formula (`process-formulas`); no compile |
| call an external web service | `process-web-service` |
| several existing steps repeated together | a sub-process (`process-sub-process`) |
| a few lines of code that only this process needs | a script task (`process-script-task`) |
| code with inputs and outputs that several processes, or several steps, will use | a custom user task: this guide |

A script task in a sub-process also shares code, but every caller starts one more process. When the user says that other processes need the step, build the custom user task. Ask "will another process need this step?" only when the request does not say.

## Ask before you save the code
It is server code. Before the save, say in plain words what the code will do and that a compile follows, which takes a few minutes and reloads the application for every user; ask whether to add it. That yes is for the code. Ask again right before `compile-creatio`, unless the user has already agreed to the compile. A saved task whose code does not compile blocks every later compile of the environment, for everyone, so repair it at once.

## Create the task
Writing or reviewing C# here: first read `csharp-platform-checks` (Creatio-specific pitfalls).

One call through `clio-run`; the class name in `body` is the final task name, prefix included (`get-schema-name-prefix`):

```json
{ "command": "create-user-task", "args": {
  "environment-name": "<env>", "package-name": "UsrBilling", "code": "UsrCheckIban", "title": "Check IBAN",
  "parameters": [
    { "code": "Iban", "title": "Account number", "type": "Text", "direction": "In" },
    { "code": "IsValid", "title": "Is correct", "type": "Boolean", "direction": "Out" },
    { "code": "Reason", "title": "Reason", "type": "Text", "direction": "Out" } ],
  "body": "<the C# file below>" } }
```

```csharp
namespace Terrasoft.Core.Process.Configuration
{
	using System;
	using System.Linq;
	using Terrasoft.Core.Process;

	public partial class UsrCheckIban
	{
		protected override bool InternalExecute(ProcessExecutingContext context) {
			IsValid = false;
			string value = new string((Iban ?? string.Empty).Where(c => !char.IsWhiteSpace(c)).ToArray()).ToUpperInvariant();
			if (value.Length < 15 || value.Length > 34) {
				Reason = "An IBAN has 15 to 34 characters.";
				return true;
			}
			// ... the rest of the check sets IsValid and Reason
			return true;
		}
	}
}
```

Rules of the class:
- It is a whole C# file, not a list of statements. The namespace, `partial class <task name>` and `override bool InternalExecute` are fixed; another shape is refused before anything is saved.
- Parameters are properties of the class with the code of the parameter: `Iban`, `IsValid`. Do not declare them. `Get<T>()` and `Set()` belong to a script task and do not work here.
- `UserConnection` is available. Use C# 7.3: no file-scoped namespace, no records.
- Set every output on every path; the same task can run twice in one process.
- Always end with `return true;`. `return false;` leaves the process waiting for ever.
- An answer the process must react to is an OUTPUT (`IsValid`, `Reason`), and the task still returns true. Something that must stop the process (a missing setting, a failed query) is an exception: the element fails and the text is in the process log.
- Override only `InternalExecute`. A task that finishes at once needs no `Cancel`, `CompleteExecuting` or other override; a guessed one breaks the build.
- Helper methods and private classes go into the same file.

## Parameters
| Type | C# property |
|---|---|
| `Text`, `Unlimited text` | `string` |
| `Integer` / `Float`, `Money` | `int` / `decimal` |
| `Boolean` | `bool` |
| `Date`, `DateTime`, `Time` | `DateTime` |
| `Guid`; `Lookup` with `lookup` = the object name | `Guid`; an empty one is `Guid.Empty` |
| `Serializable list of composite values` with `items` | `ICompositeObjectList<ICompositeObject>` |

- **Rows are a list parameter with `items`, not JSON in a text.** Add `using Terrasoft.Common;`. Read a row with `line.TryGetValue("Amount", out decimal? amount)`: the C# type must be exactly the type of the value (an `int` read as `decimal` throws), and `?` survives an empty value. Build a result as `new CompositeObjectList<CompositeObject>()` with `new CompositeObject { ["Amount"] = amount }`. Give an item the type of the column or item that will be mapped to it.
- `File` is allowed only as an item of a list, also for one file.
- `direction` In and Out are stored only with `workspace-path` and file system development mode; otherwise the parameter is saved as Variable with a warning. Variable works: values are read and written the same way. Do not set up a workspace only for this.
- Leave `resulting` out: outputs are then offered as results in the process.

## Compile
The answer of `create-user-task` names the `compile-creatio` call with `package-name` (NOT `process-name`: that is for script tasks). Run it after the user's yes, then follow `compile-status`; the build error, with file and line, comes from there, never from the save. After a success .NET Framework reloads by itself in about two to five minutes; on a .NET host restart as `core-rules` says. A core older than 10.2.261 does not compile a user task by package: there a full `compile-creatio` is needed, about 20 minutes.

A build error: correct the code with `update-schema` (`schema-name` = the task, the WHOLE file in `body`), then compile again.

You can save the process before the compile ends; do not run it earlier: the run fails with `TypeLoadException` or `ArgumentException` ("Could not load type").

## Use it in a process
Read `process-digest` for the process itself. The task is a `userTask` element; a process that only uses it needs no compile of its own:

```json
"elements": [ { "name": "CheckIBAN", "type": "userTask", "userTaskName": "UsrCheckIban", "caption": "Check IBAN" } ],
"mappings": [
  { "elementName": "CheckIBAN", "elementParameter": "Iban", "processParameter": "IbanParameter" },
  { "targetProcessParameter": "IsValidParameter", "sourceElement": "CheckIBAN", "sourceElementParameter": "IsValid" } ]
```

- **Map a list AND each of its items.** The list alone gives the right number of rows with EMPTY values: map `Lines`, then `Lines.Amount` from `ResultCompositeObjectList.<Column>` of the Read data element, or from `<List>.<Item>` of another task.
- The start is not special: a record signal (`process-data-elements`), a page button (`run-process-button`), a timer.

## Verify
1. `describe-business-process`: the task and its mapped outputs. An unmapped input is not shown.
2. `run-process` with `result-parameters`: one good value, one wrong value and one empty value. Compare the answers, not only `completed`.

## Change a task that is in use
- Find it first: `find-entity-schema` does not list user tasks; take the name from `userTaskName` in `describe-business-process` of a process that uses it, or from the user. Read the code with `get-schema` and change what is there. Do not build a second task for a small change of the first.
- **Only the code:** `update-schema` with the whole file, then compile. Processes need no change. Tell the user that every process with this task gets the new behavior.
- **A new output or input:** `modify-user-task-parameters` with `add-parameters` (the code is kept), then `update-schema` so that the code uses it, then ONE compile. Existing processes keep their mappings; add a mapping where the new value is needed with `modify-business-process`.
- **A new item in a list parameter** does not reach elements that already use the task: remove the element and add it again.
- Removing or renaming a parameter breaks the mappings to it. Look at the processes that use it and ask first.

## Not supported
Waiting for a person or an event inside the task; a single file parameter outside a list; case (DCM) steps; a palette entry in the same call (`process-custom-elements`).

## Evidence
Measured in December 2026 on Creatio 10.3 (.NET Framework 4.8, MS SQL) with an ordinary package: create, compile, run, a build error and its repair, a code change, new parameters, simple types, Lookup and lists. In an assembly package only a first build was run. A .NET host and the 10.2.261 boundary were read in the platform source, not run.
