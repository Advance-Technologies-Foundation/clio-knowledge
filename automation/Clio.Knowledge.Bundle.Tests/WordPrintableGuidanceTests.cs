using System.Text.Json;
using System.Text.RegularExpressions;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Pins the MS Word printable guides: <c>word-printable</c> (rows, designer, display, shipping),
/// <c>word-printable-template</c> (fields, macros, converters) and <c>word-printable-troubleshooting</c>, and the
/// binding rules the shipping route relies on in <c>data-bindings</c> / <c>data-bindings-details</c>.
/// </summary>
/// <remarks>
/// TRIM ALARMS: each pinned clause is a fact measured on a 10.3.1152 stand or read in the 10.2.444 / 10.3.1152
/// configuration source. Shortening one into a weaker or stronger claim changes what an agent builds: a field
/// without a switch prints nothing, a converter outside <c>Terrasoft.Configuration</c> or returning null fails the
/// whole document, and an existing printable on a target takes only force-updated binding columns. The shipping
/// route (<c>bind-printable</c>, its refresh and removal) was measured on 10.3.1363 .NET Framework and 10.1.38 .NET 8
/// stands on 2026-12-09/10 with the clio change that ships in 8.1.0.168.
/// </remarks>
[TestFixture]
public sealed class WordPrintableGuidanceTests
{
    private const string EntryPath = "guidance/mcp/guides/backend/word-printable.md";

    private const string TemplatePath = "guidance/mcp/guides/backend/word-printable-template.md";

    private const string TroubleshootingPath = "guidance/mcp/guides/backend/word-printable-troubleshooting.md";

    private const string PatternsPath = "guidance/mcp/guides/backend/word-printable-patterns.md";

    private const string DataBindingsPath = "guidance/mcp/guides/pages/data-bindings.md";

    private const string DataBindingsDetailsPath = "guidance/mcp/guides/pages/data-bindings-details.md";

    private static readonly (string ItemId, string Path)[] Articles =
    [
        ("word-printable", EntryPath),
        ("word-printable-template", TemplatePath),
        ("word-printable-troubleshooting", TroubleshootingPath),
        ("word-printable-patterns", PatternsPath)
    ];

    [Test]
    [Description("The three guides are registered as banner-less guidance with no legacy route, required by the library, and reached from routing and from process-files-report.")]
    public void Resources_ShouldBeRegisteredAndRouted()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();
        using JsonDocument source = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(repositoryRoot, "bundle-source.json")));
        JsonElement requirements = source.RootElement.GetProperty("requirements");
        string[] requiredItems = [.. requirements.GetProperty("itemIds").EnumerateArray().Select(item => item.GetString()!)];
        string[] requiredUris = [.. requirements.GetProperty("resourceUris").EnumerateArray().Select(uri => uri.GetString()!)];

        // Act
        string filesReport = ReadCollapsed("guidance/mcp/guides/processes/files-report.md");

        // Assert
        foreach ((string itemId, string path) in Articles)
        {
            JsonElement resource = source.RootElement.GetProperty("resources")
                .EnumerateArray()
                .Single(item => item.GetProperty("itemId").GetString() == itemId);
            resource.GetProperty("sourcePath").GetString().Should().Be(path,
                because: "the manifest must point at the article this fixture pins");
            resource.GetProperty("bundlePath").GetString().Should().Be($"resources/{itemId}.md",
                because: "the flat resources folder names each article by its itemId");
            resource.GetProperty("topicId").GetString().Should().Be($"creatio.{itemId}",
                because: "the topic is the stable cross-library identity of the guide");
            resource.GetProperty("role").GetString().Should().Be("guidance",
                because: "get-guidance serves only guidance resources");
            resource.TryGetProperty("legacyUris", out _).Should().BeFalse(
                because: "the guides were born after the v0 migration and have no v0 route to preserve");
            requiredItems.Should().Contain(itemId,
                because: "the library requires every item it publishes");
            requiredUris.Should().Contain(resource.GetProperty("uri").GetString(),
                because: "the requirement lists the canonical route next to the item id");
        }

        ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), "guidance/mcp/guides/routing.md").Replace("\r\n", "\n")
            .Should().Contain("\n- Printables (SysModuleReport: MS Word; FastReport, DevExpress) -> name=word-printable\n",
                because: "a printable task that is not about a page button must still find the entry guide, so the row is a "
                    + "top-level domain row and not nested under Pages; a FastReport ask must reach the guide that refuses it");
        filesReport.Should().Contain(
            "Building or changing a printable (its columns, template, converter, package): `get-guidance name=word-printable`.",
            because: "the process element refuses a missing printable; the agent must learn where building one is owned");
    }

    [Test]
    [Description("Template rules measured on a stand: the switch, case-sensitive binding, the argument grammar, the literal pipe in examples, and the stated-token rule before a converter.")]
    public void Template_ShouldStateTheMeasuredFieldAndMacroRules()
    {
        // Arrange
        string guide = ReadCollapsed(TemplatePath);

        // Act
        string[] clauses =
        [
            "MUST write `MERGEFIELD` in upper case and follow the name with a switch",
            "Without a switch the field is replaced by an empty `w:fldSimple` and prints NOTHING",
            "No space before `[#`: `Name [#Upper#]` matches nothing and prints empty (measured).",
            "A mis-cased caption (`name` for `Name`) prints an empty field (measured).",
            "Tokens are case-sensitive: `[#upper#]` prints empty (measured).",
            "The spaced field is worse when a bare `Name` field comes EARLIER in the template: the whole document fails with HTTP 400",
            "Only the spaced form does that: a bare field with a macro variant written without the space (`Name` and `Name[#Upper#]`, `BirthDate` and `BirthDate[#Date#]`) generates fine (measured on 10.3.1285, 2026-12-02).",
            "The argument is the second non-empty `|`-separated segment",
            "With an argument: <Caption>[#Token|arg#]. A chain: <Caption>[#A#][#B|x#]. The pipe is written as is.",
            "a bare `BirthDate` printed `1/20/1986`, `BirthDate[#Date#]` printed `20.01.1986` and `BirthDate[#Date|yyyy-MM-dd#]` printed `1986-01-20` (measured on 10.3.1152).",
            "say what the bare field would print for them and which of these the template uses.",
            "MUST NOT add a converter before checking them: before writing one, tell the user which built-in token came closest and why it does not do the job."
        ];

        // Assert
        foreach (string clause in clauses)
        {
            guide.Should().Contain(clause,
                because: "each of these fails silently in a generated document when an agent gets it wrong");
        }

        guide.Should().NotContain("\\|",
            because: "the article is served as plain text, so a Markdown escape reaches the agent and breaks a copied token");
    }

    [Test]
    [Description("The converter contract measured on a stand: the namespace and the null return each fail the whole document.")]
    public void Template_ShouldStateTheConverterContract()
    {
        // Arrange
        string guide = ReadCollapsed(TemplatePath);

        // Act
        string[] clauses =
        [
            "Namespace: MUST be `Terrasoft.Configuration`, the class top-level.",
            "fails the WHOLE document with HTTP 400 and a `NullReferenceException` in `ExpressionConverterHelper.CreateExpressionConverter` (measured)",
            "Output: MUST NOT return `null`.",
            "`arguments` is `null` when there is no argument, never `\"\"` (measured).",
            "Write the class and show it, with the field that uses it, before you ask for the compile",
            "A finished compile does NOT prove the token is active: until it is, the field prints empty with no error.",
            "The proof is a generated report that shows the token's output"
        ];

        // Assert
        foreach (string clause in clauses)
        {
            guide.Should().Contain(clause,
                because: "the contract is checked only when the first report runs, never at compile time");
        }
    }

    [Test]
    [Description("Values, tokens and pictures measured on 10.3.1200: stored UTC DateTime, empty numbers, NumberDigit zeros, header pictures.")]
    public void Template_ShouldStateTheMeasuredValueAndPictureLimits()
    {
        // Arrange
        string guide = ReadCollapsed(TemplatePath);

        // Act
        string[] clauses =
        [
            "DateTime values print the stored UTC value, not the user's local time",
            "The host's zone is not applied either",
            "An EMPTY Money or Integer value prints `0` (measured on 10.3.1200)",
            "`NumberDigit` drops trailing zeros (`11950.00` -> `11,950`, `48250.50` -> `48,250.5`)",
            "the same name in a header and in the body fails the WHOLE document with HTTP 400 (measured on 10.3.1200)",
            "A table part clones rows only, never columns."
        ];

        // Assert
        foreach (string clause in clauses)
        {
            guide.Should().Contain(clause,
                because: "these print wrong or fail with no error, so an agent must know them before it promises a result");
        }
    }

    [Test]
    [Description("Patterns measured on 10.3.1200 and 10.3.1152: table part sort and filter, aggregate columns, and the generator's limits.")]
    public void Patterns_ShouldStateTheMeasuredShapesAndLimits()
    {
        // Arrange
        string guide = ReadCollapsed(PatternsPath);

        // Act
        string[] clauses =
        [
            "add `\"sort\":\"Ascending\"` or `\"sort\":\"Descending\"` to that column's entry in the table part's `MacrosSettings`",
            "The column must also be printed by the template",
            "\"metaPath\":\"[<detailSchemaUId>:<detailLinkColumnUId>].<detailColumnUId>\"",
            "One report is one record.",
            "No pivot: a table part clones ROWS only.",
            "`fileNameSuffixColumn` of the Process file element",
            "Try a pattern here before you propose a converter"
        ];

        // Assert
        foreach (string clause in clauses)
        {
            guide.Should().Contain(clause,
                because: "each shape replaces a converter or a promise the generator cannot keep");
        }
    }

    [Test]
    [Description("Shipping measured with push-pkg: an existing row takes only forced columns, the binding carries the template as of its last save, and an older clio's DB-first binding drops the template (stated in the troubleshooting guide).")]
    public void Entry_ShouldStateTheMeasuredShippingRules()
    {
        // Arrange
        string guide = ReadCollapsed(EntryPath);
        string troubleshooting = ReadCollapsed(TroubleshootingPath);

        // Act
        string[] clauses =
        [
            "`get-guidance name=word-printable-patterns`",
            "it is the visibility of the page's print button (`get-guidance name=business-rules`).",
            "a row that exists takes ONLY the force-update columns",
            "an archive whose binding has the same `ModifiedOnUtc` as the installed one applies nothing, forced or not;",
            "Refresh: the package export carries the binding's copy as of its last save, not the current `File` (measured).",
            "MUST NOT download it with `clio call-service`",
            "FastReport (`SysModuleReport.Type` `8def0f6d-…`) and DevExpress (`32f72c9c-…`) are different engines. Stop and say so; nothing here applies to them.",
            "run the login from a script that reads the registered clio environment settings at run time, never from the conversation or a command line that carries the password.",
            "Prefer a session from the clio MCP tool `get-browser-session` (forms login only)",
            "keeps the session cookies (`BPMSESSIONID`, `CRT_SESSIONID`) the first response sets: the file has none, and the `CreateReport` key lives in the session",
            "Without the CLI, do not skip it: the field list is the `caption` / `metaPathCaption` values of the `MacrosSettings` rows read in step 2.",
            "Without that tool (an older clio, no MCP) and with a login and password in the registration, log in through `ServiceModel/AuthService.svc/Login`",
            "OAuth-only (no password; `get-browser-session` answers `success=false`): no scripted session (a bearer token on these endpoints is not measured), so ask the user to download the template or print the report and share the file; MUST NOT look for a password.",
            "`POST /0/rest/ReportService/CreateReport` with `templateId` and `recordId` (other string members empty) returns a key; `GET /0/rest/ReportService/GetReportFile/<key>` returns the file once",
            "The Process file element generates MS Word printables only: for a process step, offer a Word printable and MUST NOT suggest building a FastReport or DevExpress report for it.",
            "Moving a printable to another environment IS shipping it: MUST NOT recreate the row on the target with `odata-create` and an upload",
            "`SysModule` when `SysEntitySchema` is empty (the product Invoice, Contract and Quotation rows, measured on 10.3.1152). Say which.",
            "filter field `SysModuleReport/Id`; `SysModuleReportId` is not a filterable name there, clio 8.1.0.160, measured",
            "The field list the template may use, run in every read:"
        ];

        // Assert
        foreach (string clause in clauses)
        {
            guide.Should().Contain(clause,
                because: "an agent that misses one of these delivers a printable without its type, or an old template");
        }
        troubleshooting.Should().Contain(
            "the binding has no `File`: clio 8.1.0.167 and earlier drop it from a `create-data-binding-db` save with no warning",
            because: "an agent on an older clio that bound a printable by hand learns why it arrived without its template");
    }

    [Test]
    [Description("Shipping goes through bind-printable from clio 8.1.0.168: what it binds, that a re-run only adds, what it refuses before any save, and that an older clio stops instead of building the binding by hand.")]
    public void Entry_ShouldShipThroughBindPrintable()
    {
        // Arrange
        string guide = ReadCollapsed(EntryPath);

        // Act
        string[] clauses =
        [
            "Bind it with `bind-printable` (clio 8.1.0.168 and later): `package-name`, and `printable-id` (array) or `entity-name`.",
            "Per entity it saves `SysModuleReport_<Entity>` and `SysModuleReportTable_<Entity>` (key `Id`, InstallType 0) with the row, its table parts and the template, every column but `Id` and the report's `Caption` force-updated.",
            "A re-run adds ids and never drops one.",
            "It re-saves the binding's other printables: relay `carried-printables` if present.",
            "Before any save it refuses a package that is not editable (`data-bindings`), a printable bound in another editable package or only in non-editable packages the target does not depend on, a schema or column defined only outside its dependencies, an unbound module row and an empty or non-.docx template; each refusal names the package.",
            "`entity-name` skips a printable bound only in non-editable packages; to ship a changed product printable, name it in `printable-id` from a package that depends on them.",
            "Relay its warnings and its package-dependency difference, failures included (a failed save can still add dependencies).",
            "No `bind-printable` (`clio-run` answers unknown tool): tell the user to update clio and stop.",
            "a row that exists takes ONLY the force-update columns: the new template, fields and table parts arrive, and a caption edited on the target is kept;",
            "a product printable bound this way kept the user's template after a product re-install (.NET Framework; parallel schema-data installation not measured)."
        ];

        // Assert
        foreach (string clause in clauses)
        {
            guide.Should().Contain(clause,
                because: "bind-printable is the only route that ships the template, the fields and the table parts together; a missed refusal or a hand-built binding ships a printable without its template");
        }

        guide.Should().NotContain("Configuration section",
            because: "the hand-built binding in the Configuration section was the route before bind-printable and must not come back as an alternative");
        guide.Should().NotContain("clio cannot generate this binding",
            because: "clio 8.1.0.168 generates the binding; the old claim would send the agent to stop or to a hand-built binding");
    }

    [Test]
    [Description("A bind-printable refusal is answered by the user, not by the agent: a dependency is added only after a yes, a non-editable target is never unlocked or converted, the refusal's package is trusted over binding names, any other new package dependency is asked for first, and the receipt's template hash is quoted.")]
    public void Entry_ShouldLeaveBindPrintableRefusalsToTheUser()
    {
        // Arrange
        string guide = ReadCollapsed(EntryPath);

        // Act
        string[] clauses =
        [
            "A refusal is the user's call. A package to depend on: ask first, naming it and the target, even when the request named the target; only after the yes run `add-package-dependency` and re-run `bind-printable`.",
            "A non-editable target cannot carry it: making it editable (`unlock-package`, reinstall, conversion) is never an option, for you or for the user to do. Offer a package of the user's own that depends on it.",
            "Trust the package a refusal names; MUST NOT infer it from binding names.",
            "Any new package dependency is the user's call: ask before a step that adds one (a print button saved on another package's page), and report each one gained.",
            "Quote each printable's `template-sha256` in full: it proves the stored template (checked against the live one). Receipt times are UTC."
        ];

        // Assert
        foreach (string clause in clauses)
        {
            guide.Should().Contain(clause,
                because: "in isolated runs one agent added a dependency without asking, another offered to unlock a product package and named the wrong owner from binding names, and none could prove the template was stored");
        }
    }

    [Test]
    [Description("The binding keeps the template as of its last save, so every template upload is followed by a refresh; removal deletes the bindings and re-binds, never deletes a live printable.")]
    public void Entry_ShouldStateTheRefreshAndRemovalRoutes()
    {
        // Arrange
        string guide = ReadCollapsed(EntryPath);

        // Act
        string[] clauses =
        [
            "After every template upload or column change, re-run `bind-printable` with the same ids (it also binds a new table part) or `create-data-binding-db` with `refresh` on each changed binding, or the next install puts the old template back.",
            "Removal: `delete-data-binding-db` on both bindings (never a live record), then `bind-printable` with the ids to keep; targets keep what they have (install never deletes rows).",
            "MUST NOT use `remove-data-binding-row-db`: it deletes the live printable and leaves its table parts bound."
        ];

        // Assert
        foreach (string clause in clauses)
        {
            guide.Should().Contain(clause,
                because: "an unrefreshed binding re-delivers the old template on the next install, and the wrong removal tool deletes the printable on the source");
        }
    }

    [Test]
    [Description("Download, upload and generation go through the clio printable tools from clio 8.1.0.168, and the raw HTTP routes stay for an older clio.")]
    public void Entry_ShouldPreferTheClioPrintableToolsOverRawHttp()
    {
        // Arrange
        string guide = ReadCollapsed(EntryPath);

        // Act
        string[] clauses =
        [
            "4. The template: `download-printable-template` (clio 8.1.0.168 and later). On an older clio, `GET /0/rest/WordReportingDesignService/DownloadReportTemplate/<templateId>`",
            "3. The template: `upload-printable-template` (clio 8.1.0.168 and later; forms login only). On an older clio, `POST /0/rest/WordReportingDesignService/UploadReportTemplate`",
            "By API: `generate-printable` (clio 8.1.0.168 and later). On an older clio, `POST /0/rest/ReportService/CreateReport`"
        ];

        // Assert
        foreach (string clause in clauses)
        {
            guide.Should().Contain(clause,
                because: "the clio tools check the file and never print its content, while the HTTP route is the only one an older clio has");
        }
    }

    [Test]
    [Description("data-bindings points to data-bindings-details, which owns the force-update marks, refresh, binary columns and unbinding rows while keeping the records.")]
    public void DataBindings_ShouldOwnTheMarksBinaryColumnsAndUnbindRules()
    {
        // Arrange
        string entry = ReadCollapsed(DataBindingsPath);
        string details = ReadCollapsed(DataBindingsDetailsPath);

        // Act
        string[] detailClauses =
        [
            "the COMPLETE set of columns an install overwrites on an environment that already has the row. It replaces the stored marks",
            "`\"\"` (MCP: an empty array) clears every mark, and a warning names the cleared columns. Omitted, a re-save keeps the stored marks.",
            "`create-data-binding-db` with `refresh` (CLI `--refresh`) re-saves an existing binding as it is stored",
            "keeps every column the binding already stores, with its stored type, a `File` or `Binary` column included.",
            "On the DB path a row names a binary column only with `null`",
            "In the package the value travels as base64 in `data.json`.",
            "File (`ba40cfc5-f554-4c26-8f57-1bb29cf43c4e`) when it says File, otherwise Binary",
            "To stop shipping rows and keep the records: `delete-data-binding-db`",
            "A new binding marks no column, so pass `force-update-columns` again where the old binding had marks."
        ];

        // Assert
        entry.Should().Contain("Setting marks (`force-update-columns`), `refresh`, binary columns and the package-owned record exception: `data-bindings-details`.",
            because: "the entry owns the IsForceUpdate default and must route to the article that owns how to change it");
        entry.Should().Contain("to unbind rows and keep the records: `data-bindings-details`.",
            because: "remove-data-binding-row-db deletes the live record, so the agent needs the route that keeps it");
        foreach (string clause in detailClauses)
        {
            details.Should().Contain(clause,
                because: "these rules decide whether a binary value ships, whether a target's edits survive an install, and whether a record survives an unbind");
        }
    }

    [Test]
    [Description("Troubleshooting: errors are in Error.log, the trace counts table part records, and rights are never widened without a yes.")]
    public void Troubleshooting_ShouldStateWhereErrorsAreAndTheRightsRule()
    {
        // Arrange
        string guide = ReadCollapsed(TroubleshootingPath);

        // Act
        string[] clauses =
        [
            "Generator errors do NOT go to `MSWordLog.log` (measured).",
            "for each table part `Count of records for table part with Entity <TableCaption> is <n>` (all measured)",
            "| `ArgumentException` \"An item with the same key has already been added\" in `WordReportGenerator.AddColumnToEntitySchemaQuery` |",
            "MUST reproduce with one record, AS the user who reported it",
            "the page has no button wired to `crt.PrintablesRequest` (the product Contact page has none, measured)",
            "MUST NOT ask for, reset or use another user's password.",
            "creating a user or giving one roles needs the owner's explicit yes.",
            "`entity-operation-access` for an object administered by operations, such as `SysModuleReport` itself.",
            "Create feature `EnableMSWordLog` (it is not shipped) and turn it on",
            "Turn the feature off again afterwards.",
            "an 8.2.3 boundary from another source was not verified: an empty or missing file there proves nothing",
            "MUST NOT widen object, column or record rights to make a printable fill",
            "A cause read only from the data (a record count, a flag, a column) is a hypothesis until a reproduction run in this task, and its log lines, confirm it; log lines of earlier runs do not confirm a cause.",
            "`Error.log` and the `MSWordLog` trace are files on the HOST.",
            "the group whose removal makes it generate holds the cause. Restore the kept template afterwards.",
            "| HTTP 400 with no reason, and the template has a picture in a header or footer | the same picture name in a header and in the body (measured on 10.3.1200) |",
            "Reproduce without that user's password:",
            "How to run it by API: generate as in Prove it of `word-printable` (session and cookies in its step 1.4), then unzip the file and read `word/document.xml`.",
            "On an OAuth-only environment there is no scripted session: ask the user to print the record and share the file; MUST NOT look for a password.",
            "A template, macro or table-part filter cause reproduces as any user; only a rights cause needs that user's roles.",
            "the proof is that run's `Count of records for table part with Entity <TableCaption> is 0` line",
            "MUST generate the report BEFORE answering, even when the data already shows the cause: generating only reads (it changes no record, setting or template), so it needs no yes.",
            "| a table is missing from the document | `IsEmptyTableHide` is on and the table part found no record the user can read |",
            "| the printable arrived on the target without its template | the binding has no `File`: clio 8.1.0.167 and earlier drop it from a `create-data-binding-db` save with no warning | bind it with `bind-printable` (Ship it in a package in `word-printable`) and install again |",
            "the binding was not refreshed after the upload, so it carries the old copy",
            "re-run `bind-printable` after the upload and install again",
            "the element has been modified locally`; or the archive's binding has the same `ModifiedOnUtc` as the installed one",
            "the reason is in the body's `errorInfo.errorCode`, not the status: 404 = row missing or not found as MS Word"
        ];

        // Assert
        foreach (string clause in clauses)
        {
            guide.Should().Contain(clause,
                because: "a wrong log or a silent rights change is the costliest mistake in this diagnosis");
        }
    }

    private static string ReadCollapsed(string relativePath) =>
        Collapse(ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), relativePath));

    private static string Collapse(string text) => Regex.Replace(text, @"\s+", " ");
}
