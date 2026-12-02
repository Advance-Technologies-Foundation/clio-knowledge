using System.Text.Json;
using System.Text.RegularExpressions;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Pins the MS Word printable guides: <c>word-printable</c> (rows, designer, display, shipping),
/// <c>word-printable-template</c> (fields, macros, converters) and <c>word-printable-troubleshooting</c>.
/// </summary>
/// <remarks>
/// TRIM ALARMS: each pinned clause is a fact measured on a 10.3.1152 stand or read in the 10.2.444 / 10.3.1152
/// configuration source. Shortening one into a weaker or stronger claim changes what an agent builds: a field
/// without a switch prints nothing, a converter outside <c>Terrasoft.Configuration</c> or returning null fails the
/// whole document, and an existing printable on a target takes only force-updated binding columns.
/// </remarks>
[TestFixture]
public sealed class WordPrintableGuidanceTests
{
    private const string EntryPath = "guidance/mcp/guides/backend/word-printable.md";

    private const string TemplatePath = "guidance/mcp/guides/backend/word-printable-template.md";

    private const string TroubleshootingPath = "guidance/mcp/guides/backend/word-printable-troubleshooting.md";

    private const string PatternsPath = "guidance/mcp/guides/backend/word-printable-patterns.md";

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
    [Description("Shipping measured with push-pkg: clio's DB-first binding is incomplete, an existing row takes only forced columns, and the binding carries the template as of its last save.")]
    public void Entry_ShouldStateTheMeasuredShippingRules()
    {
        // Arrange
        string guide = ReadCollapsed(EntryPath);

        // Act
        string[] clauses =
        [
            "On clio 8.1.0.160 `create-data-binding-db` binds `Type`, `SysEntitySchema`, `Caption` and the flags from the live row, but drops `File`",
            "Such a package installs a printable with NO template.",
            "`get-guidance name=word-printable-patterns`",
            "it is the visibility of the page's print button (`get-guidance name=business-rules`).",
            "a row that exists takes ONLY the force-update columns",
            "an archive whose binding has the same `ModifiedOnUtc` as the installed one applies nothing, forced or not;",
            "The package export carries the binding's copy as of its last save, not the current `File` (measured).",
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
            "| the printable arrived on the target without its template | the binding has no `File` | bind `File` in the Configuration section (Ship it in a package in `word-printable`) |"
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
