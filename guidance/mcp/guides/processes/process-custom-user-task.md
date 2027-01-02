# Custom user task with your own C# code

Use this when a business process needs a step that no standard element does and that more than one process will use: a check, a calculation, a conversion. The step becomes a **custom user task**: a reusable schema with input and output parameters and C# code inside. This guide owns when to choose it, how to find and read a task that somebody else wrote, the task's code, its parameters, the compile and how to change it. The C# inside a script task stays with `process-script-task`; a toolbox entry, an edit page of your own and icons stay with `process-custom-elements`.

Gate: creating a task needs a clio whose `create-user-task` contract (`get-tool-contract`) has the argument `body`. On an older clio say so and offer a `clio` update; do not work around it.

## What a custom user task does NOT need
- No workspace, no file system development mode. `workspace-path` is optional: it only stores the directions In and Out.
- No toolbox registration, edit page or icon. A process uses the task by its name in `userTaskName`, registered or not. `list-user-tasks` without `search` shows only registered tasks, so a new one is absent there: that is not an error.
- No separate source-code schema and no script task around it. The code goes INTO the task. Add a source-code schema (`create-schema`) only when code outside processes (a web service, a listener) needs the same logic, or the user wants unit tests for it; the task then calls that class.

## Choose the step
| The request | Use |
|---|---|
| read, add, change or delete records, send an email, ask a person, wait | the standard element (`process-digest` names its article) |
| one computed value: a sum, a percentage, text joined, a date moved | a formula (`process-formulas`); no compile |
| call an external web service | `process-web-service` |
| several existing steps repeated together | a sub-process (`process-sub-process-when` decides) |
| a few lines of code that only this process needs | a script task (`process-script-task`) |
| code with inputs and outputs that several processes, or several steps, will use | a custom user task: this guide |

A script task in a sub-process also shares code, but every caller starts one more process. When the user says that other processes need the step, build the custom user task. Ask "will another process need this step?" only when the request does not say.

## Use a task that somebody else wrote
The user names "our step" or "a colleague's step", or the step may exist already: look before you build one. Gate: the contract of `list-user-tasks` has `search`; without it use `execute-esq` as in "Change a task that is in use".
1. `list-user-tasks` with `search`: every word must occur in the code or the caption, so send ONE word, then a synonym, in the default language of the site when the user writes in another one. It covers all tasks, on the palette or not. Several fit: compare their signatures and name them to the user when the request does not decide. None fits: say so and offer to write it; do not take a near one or build a copy silently. An empty answer is about these words only: for the tasks of one package search its name prefix (`Usr`) and read the package in each line.
2. `get-user-task-signature` with `user-task-name` = the code of the task (without that tool, its code from `get-schema`): map by the `name` of each parameter, never by a guess.
   - `useInstead`: build that element type, not a `userTask`. `cannotBuildReason`: the task cannot be built here; the text says what to use.
   - Direction `Variable` = not declared. Take it from the captions and descriptions; still unclear: read the code with `get-schema`.
   - `isRequired` is not checked at run time: an input that the process does not set takes the task's own default, or is empty when there is none; the run does not stop, and only the save warns, about a required one. Neither this answer nor describe shows a default. Fill every input that the request gives or implies; name the others to the user instead of inventing a value.
   - A lookup input takes a record of its `referenceSchema`. With another object at hand, read the column that leads to it first (a contact's account for an `Account` input).
   - A list: map it AND each of its `itemProperties`.
3. `classLoaded: false`, or a save warning that the CLASS of the task is not loaded: the process is saved but fails at that step. Was the package compiled after the task last changed (ask when you do not know)? Then do not compile again: .NET Framework, wait a few minutes; a .NET host, only its restart helps. Otherwise ask, then `compile-creatio` with `package-name` = the package the answer names and `changed-only` = true ("Compile" below). `classLoaded` absent: it cannot be told, go on.
4. A save warning that the package of the process does not depend on the package of the task owes NO compile: the process runs here, but not where only its package is installed. Offer `add-package-dependency` and run it after a yes.

"What does this step do, what does it need?" is a question: answer from the signature and the code, change nothing.

## Ask before you save the code
First, when the task reads a column that people fill in, or its answer goes to a record: check that the page shows these columns (`process-data-elements`, "Can the user see the column?"). Another column can change the parameters and cost a second compile.

It is server code. Before the save, say in plain words what the code will do and that a compile follows, which takes a few minutes and reloads the application for every user; ask whether to add it. That yes is for the code, not for the compile: ask again right before EVERY `compile-creatio`, the one after a repair included, as `core-rules` requires. A saved task whose code does not compile blocks every later compile of the environment, for everyone, so do not leave it broken: correct the code at once and ask for the next compile.

## Create the task
Writing or reviewing C# here: first read `csharp-platform-checks` (Creatio-specific pitfalls); for an EntitySchemaQuery also `esq-filters-backend`.

One call through `clio-run`. `package-name` is the package of the process (`get-target-package`). The name has the prefix (`get-schema-name-prefix`) and the postfix `UserTask`; the class in `body` has the same name:

```json
{ "command": "create-user-task", "args": {
  "environment-name": "<env>", "package-name": "UsrBilling", "code": "UsrCheckIbanUserTask", "title": "Check IBAN",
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

	public partial class UsrCheckIbanUserTask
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
- Parameters are properties of the class with the code of the parameter: `Iban`, `IsValid`. Do not declare them. `Get<T>()` and `Set()` compile here too, but they address the process, not the task, and fail at run time: do not use them.
- `UserConnection` is available. Use C# 7.3: no file-scoped namespace, no records.
- Set every output on every path; the same task can run twice in one process.
- Always end with `return true;`. `return false;` leaves the process waiting for ever.
- An answer the process must react to is an OUTPUT (`IsValid`, `Reason`), and the task still returns true; the process branches on it with a condition (`process-branch-conditions`). Something that must stop the process (a missing setting, a failed query) is an exception: the element fails and the text is in the process log.
- Override only `InternalExecute`. A task that finishes at once needs no `Cancel`, `CompleteExecuting` or other override; a guessed one breaks the build.
- Helper methods and private classes go into the same file.

## Parameters
| Type | C# property |
|---|---|
| `Text`, `Unlimited text` | `string` |
| `Integer` | `int` |
| `Float`, `Money` | `decimal` |
| `Boolean` | `bool` |
| `Date`, `DateTime`, `Time` | `DateTime` |
| `Guid`; `Lookup` with `lookup` = the object name | `Guid`; an empty one is `Guid.Empty` |
| `Serializable list of composite values` with `items` | `ICompositeObjectList<ICompositeObject>` |

- **Rows are a list parameter with `items`, not JSON in a text.** Add `using Terrasoft.Common;`. Read a row with `line.TryGetValue("Amount", out decimal? amount)`: the C# type must be exactly the type of the value (an `int` read as `decimal` throws), and `?` survives an empty value. Build a result as `new CompositeObjectList<CompositeObject>()` with `new CompositeObject { ["Amount"] = amount }`; a value must be `string`, `int`, `decimal`, `bool`, `Guid`, `DateTime`, an `IFileLocator` (for a `File` item) or null, because `double` and `long` compile but throw at run time. Give an item the type of the column or item that will be mapped to it.
- `File` is allowed only as an item of a list, also for one file. Its C# type is `IFileLocator`: `line.TryGetValue("File", out IFileLocator file)` with `using Terrasoft.File.Abstractions;`.
- `direction` In and Out are stored only with `workspace-path` and file system development mode; otherwise the parameter is saved as Variable with a warning. Variable works: values are read and written the same way. Send `direction` anyway, and do not set up a workspace only for this.
- Leave `resulting` out. It does not mean "output": it marks THE ONE result of an element. With two, a process that has a condition or a gateway after the task cannot be saved ("contains more than one resulting parameter"). An output is mapped and used in a condition without it. Set it on one output only when a `[[element:...]]` macro in an email body has to show that output.

## Compile
The answer of `create-user-task` names the `compile-creatio` call: `package-name` with `changed-only` = true (NOT `process-name`: that is for script tasks). Without `changed-only` the site rebuilds all its client content first, and the new code can come 15 minutes later or more. Run it after the user's yes, then poll `compile-status` every 30 seconds in the same turn until it is not `running`. Do not end your turn to wait: `running` stays for a minute or more after the last project is built. The build error, with file and line, comes from there, never from the save. After a success a .NET Framework site reloads by itself, with no message, usually within a few minutes. No restart there, this is an exception to the restart rule of `core-rules`. On a .NET host the task runs only after `restart-by-environment-name`: ask the user first. A core older than 10.2.261 does not compile a user task by package: there a full `compile-creatio` is needed (no `package-name`, no `changed-only`), about 20 minutes.

A build error: correct the code with `update-schema` (`schema-name` = the task, the WHOLE file in `body`), then ask and compile again.

Save the process before you start the compile or after `compile-status` reports its end, not in between. On .NET Framework, before the reload, a NEW task fails with `TypeLoadException` or `ArgumentException` ("Could not load type"), and a CHANGED task completes but still runs its previous code. In both cases wait a few minutes and run again, do not repair the code; tell the user that the site is still loading it. A restart affects every user, so it needs its own yes, and only when the error or the old result is still there 30 minutes after the build. On a .NET host do not wait: only the restart loads the code.

## Use it in a process
Read `process-digest` for the process itself. The task is a `userTask` element; a process that only uses it needs no compile of its own:

```json
"elements": [ { "name": "CheckIBAN", "type": "userTask", "userTaskName": "UsrCheckIbanUserTask", "caption": "Check IBAN" } ],
"mappings": [
  { "elementName": "CheckIBAN", "elementParameter": "Iban", "processParameter": "IbanParameter" },
  { "targetProcessParameter": "IsValidParameter", "sourceElement": "CheckIBAN", "sourceElementParameter": "IsValid" } ]
```

- **Map a list AND each of its items.** The list alone gives the right number of rows with DEFAULT values (0, `false`, an empty text), and the code sees no null: map `Lines`, then `Lines.Amount` from `ResultCompositeObjectList.<Column>` of the Read data element, or from `<List>.<Item>` of another task.
- The start is not special: a record signal (`process-data-elements`), a page button (`run-process-button`), a timer.

## Verify
1. `describe-business-process` with `element` = the task element: its mapped inputs. CrtProcessBuilder 1.6.6.300 and later lists every parameter of such a task: one without `source` is not set in this process, the usual reason why a step "always answers the same". An older one does not show an unmapped input. An output saved as Variable (the default here) has no `isOutput`, even when it is mapped: look for it as the source of the parameter that reads it.
2. `run-process` with `parameters` (the inputs) and `result-parameters`: one good value, one wrong value and one empty value. Compare the answers, not only `completed`.

## Change a task that is in use
- Find it first: `list-user-tasks` with `search`. On an older clio check a known name with `get-schema`, or read `SysSchema` (`Name`, `Caption`) with `ManagerName` = `ProcessUserTaskSchemaManager` through `execute-esq`; or call `describe-business-process` with `mode=full` on a process that uses it and take `userTaskName`. Read the code with `get-schema` right before EACH `update-schema`, also when you read it earlier in the conversation, and change what is there: the call replaces the whole file, so an old copy silently deletes what somebody else has added. Do not build a second task for a small change of the first. When the code has no `InternalExecute`, check with `get-schema` whether a C# source-code schema `<task name>Partial` exists: then the method is there, change it there and do not add it to the task.
- **Only the code:** tell the user that every process with this task gets the new behavior, and ask as above. Then `update-schema` with the whole file, ask and compile. Processes need no change.
- **A new output or input:** `modify-user-task-parameters` with `add-parameters` (the code is kept), then `update-schema` so that the code uses it, then ONE compile. Existing processes keep their mappings; add a mapping where the new value is needed with `modify-business-process` (`process-versions` first).
- **A new item in a list parameter** does not reach elements that already use the task: the element has to be removed and added again, and its flows and mappings are lost. Read `process-modeling` (modify safety) and `process-versions`, and ask first.
- Removing or renaming a parameter breaks the mappings to it. No clio tool lists the processes that use a task: say so, ask the user which ones do, look at them, and ask before the change.

## Not supported
Waiting for a person or an event inside the task; a single file parameter outside a list; case (DCM) steps; a palette entry in the same call (`process-custom-elements`).

## Evidence
Measured in December 2026 on Creatio 10.3 (.NET Framework 4.8, MS SQL) with an ordinary package: create, compile, run, a build error and its repair, a code change, new parameters, simple types, Lookup, lists, and the refusal of two resulting parameters. In an assembly package only a first build was run. A .NET host and the 10.2.261 boundary were read in the platform source, not run.
