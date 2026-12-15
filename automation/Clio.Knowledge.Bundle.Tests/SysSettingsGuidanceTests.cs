using System.Text.Json;
using System.Text.RegularExpressions;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Keeps the rules for changing a system setting's properties in their owners. `sys-settings` owns the
/// `update-sys-setting-definition` operation: it never writes the value, it refuses a code or value-type change
/// because rights and values stay behind, and the name is written in one culture only. `sys-settings-shipping`
/// owns what happens to a package after the change: re-bind the definition with every column and check the bound
/// Id and columns, never re-bind the value, delete a binding that adopted another setting only with its
/// preconditions, and targets keep the old properties. An edit that drops one of these would let an agent ship a
/// stale, truncated or foreign definition, ship a value nobody asked to ship, or delete a binding without the
/// user's agreement. `sys-settings-delete` owns deleting a setting: the preview, the user's explicit yes before the
/// confirm, the separate yes for keeping package bindings and the refusals nothing overrides; an edit that drops one
/// of them lets an agent delete a setting the user never agreed to lose.
/// </summary>
[TestFixture]
public sealed class SysSettingsGuidanceTests
{
    private const string EntryPath = "guidance/mcp/guides/backend/sys-settings.md";
    private const string ShippingPath = "guidance/mcp/guides/backend/sys-settings-shipping.md";
    private const string DeletePath = "guidance/mcp/guides/backend/sys-settings-delete.md";

    // The released version, or the draft placeholder until clio ships the tool.
    private const string Boundary = @"clio 8\.1\.0\.(?:<[A-Z][A-Z0-9-]*TBD>|\d+) or later";

    private static string Root()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "bundle-source.json")))
        {
            directory = directory.Parent;
        }
        return directory?.FullName ?? throw new DirectoryNotFoundException("Repository root not found.");
    }

    // Line breaks and indentation are layout, not content: a rule wrapped across lines is still the rule.
    private static string Normalized(string text) =>
        string.Join(" ", text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private static string Read(string relativePath) => File.ReadAllText(Path.Combine(Root(), relativePath));

    [TestCase("The tool changes ONLY `name`, `description`, `is-cacheable` and `is-personal` of an existing setting found by `code`, and never the value: set the value with `update-sys-setting`.",
        TestName = "SysSettings_ShouldStateThatTheDefinitionToolNeverWritesTheValue")]
    [TestCase("It refuses to change the code or the value type, because the access rights stay on the old code and the stored values stay in the old type's column.",
        TestName = "SysSettings_ShouldStateWhyCodeAndTypeChangesAreRefused")]
    [TestCase("To change the code or the type, create a new setting with `create-sys-setting`, move every reader to its code, then stop using the old setting and tell the user.",
        TestName = "SysSettings_ShouldStateTheRouteForACodeOrTypeChange")]
    [TestCase("Do not delete the old setting through OData, SQL or `call-service`; delete it as `sys-settings-delete` says. MUST: only after the user's explicit yes to its preview.",
        TestName = "SysSettings_ShouldForbidDeletingTheOldSettingByHand")]
    [TestCase("The name and the description are written in the connected user's profile culture only (the profile-culture rule in `core-rules`); other languages keep their text. Tell the user which culture was used.",
        TestName = "SysSettings_ShouldStateTheProfileCultureClause")]
    [TestCase("stop and tell the user to update clio. Do NOT change a definition through OData, data, `call-service` or SQL tools instead.",
        TestName = "SysSettings_ShouldStopOnAnOlderClio")]
    [TestCase("the tool refuses to turn caching on for `Binary`, `LongText`, `MaxSizeText`, `SecureText`, `Date`, `Time` and `DateTime`",
        TestName = "SysSettings_ShouldStateTheNonCacheableTypes")]
    [TestCase("passing `is-cacheable: true` to such a setting that is already cacheable answers `no-change` with the `cacheable-type` warning",
        TestName = "SysSettings_ShouldStateWhenTheCacheableTypeWarningIsGiven")]
    [TestCase("To change `is-personal`, call with `dry-run: true` first: its `user-or-role-value-count` is the number of user and role values the flag decides between (`get-sys-setting` does not return it). When it is above 0, tell the user before the real call.",
        TestName = "SysSettings_ShouldRequireTellingTheUserAboutPrecedence")]
    [TestCase("follow \"After a definition change\" in `get-guidance name=sys-settings-shipping`",
        TestName = "SysSettings_ShouldRouteAPackagedSettingToTheShippingArticle")]
    [Description("sys-settings keeps each rule of update-sys-setting-definition an agent must weigh before changing a setting's properties.")]
    public void SysSettings_ShouldStateTheDefinitionRule(string rule)
    {
        // Act
        string normalized = Normalized(Read(EntryPath));

        // Assert
        normalized.Should().Contain(rule, because: "the owning article must keep every rule of the definition-change contract");
    }

    [TestCase("run `create-data-binding-db` for `SysSettings_<Code>` again in that package, with a row of EVERY definition column listed above: `Id` (the tool's `id`), `Code`, the NEW `Name`, and `Description`, `ValueTypeName`, `IsCacheable`, `IsPersonal`, `IsSSPAvailable` from the tool's `after`",
        TestName = "SysSettingsShipping_ShouldReBindEveryDefinitionColumn")]
    [TestCase("a binding created anew, after `delete-data-binding-db` for example, ships only the columns the row names, and a target then gets the setting without the others.",
        TestName = "SysSettingsShipping_ShouldStateWhyTheRowNamesEveryColumn")]
    [TestCase("Then read it with `read-data-binding-db`: the binding MUST hold exactly one row, its `Id` MUST be the tool's `id` and its `Name` the new name, and its `columns` MUST include every definition column above (`ReferenceSchemaUId` for a Lookup).",
        TestName = "SysSettingsShipping_ShouldReBindTheDefinitionAndCheckTheBoundId")]
    [TestCase("When the tool warns `bindings-not-checked` (no `package-bindings` in the result), or a binding is `unverified: true`, check the package's `SysSettings_<Code>` binding with `read-data-binding-db` before deciding.",
        TestName = "SysSettingsShipping_ShouldReadTheBindingWhenTheScanIsIncomplete")]
    [TestCase("Package not editable here: tell the user that package keeps shipping the old properties.",
        TestName = "SysSettingsShipping_ShouldReportAPackageThatIsNotEditable")]
    [TestCase("Do NOT re-run `create-data-binding-db` for `SysSettingsValue_<Code>` for a definition change: it re-snapshots the current value, and the package would ship it.",
        TestName = "SysSettingsShipping_ShouldNotReBindTheValue")]
    [TestCase("When the tool warns `duplicate-name`, rename the setting to a unique name with `update-sys-setting-definition` before re-binding.",
        TestName = "SysSettingsShipping_ShouldRenameADuplicateNameBeforeReBinding")]
    [TestCase("Targets: an environment that already has the setting keeps the old name, description and flags after a package update (`IsForceUpdate: false`, `data-bindings` owns that rule). Run `update-sys-setting-definition` on each target that needs the change.",
        TestName = "SysSettingsShipping_ShouldStateThatTargetsKeepTheOldProperties")]
    [Description("sys-settings-shipping keeps each rule an agent must follow for a package after a definition change.")]
    public void SysSettingsShipping_ShouldStateTheAfterChangeRule(string rule)
    {
        // Act
        string normalized = Normalized(Read(ShippingPath));

        // Assert
        normalized.Should().Contain(rule, because: "the owning article must keep every rule for re-binding after a definition change");
    }

    [Test]
    [Description("The delete-data-binding-db instruction carries its preconditions (editable package, the user's agreement, read first) on the same line, so no split or edit can separate the destructive step from them.")]
    public void SysSettingsShipping_ShouldKeepTheBindingDeleteWithItsPreconditions()
    {
        // Arrange
        string[] lines = Read(ShippingPath).Split('\n');

        // Act
        string[] deleteLines = lines.Where(line => line.Contains("delete the binding with `delete-data-binding-db`")).ToArray();

        // Assert
        deleteLines.Should().ContainSingle(because: "the article must instruct the binding delete exactly once");
        string line = deleteLines[0];
        line.Should().Contain("MUST: only for a binding in a package editable on this environment, and only after the user agrees, read the binding with `read-data-binding-db` first; if its bound `Id` is another setting's, delete the binding with `delete-data-binding-db`",
            because: "the destructive step must follow its preconditions in the same instruction");
        line.Should().Contain("it deletes the binding, never a bound record",
            because: "the reader must know the records survive the delete");
        line.IndexOf("only after the user agrees", StringComparison.Ordinal).Should().BeLessThan(
            line.IndexOf("`delete-data-binding-db`", StringComparison.Ordinal),
            because: "the agreement precondition must be read before the delete");
    }

    [TestCase(EntryPath, @"Changing a setting's properties \(" + Boundary + @"\)",
        TestName = "SysSettings_ShouldGateTheDefinitionBlock")]
    [TestCase(ShippingPath, @"After a definition change \(" + Boundary + ";",
        TestName = "SysSettingsShipping_ShouldGateTheAfterChangeRules")]
    [TestCase(EntryPath, @"an unknown code answers `success: false` with `error-category` `NotFound` \(" + Boundary + @"; older: `success: true` with an empty value\); with no All employees value: `success: true`, empty value",
        TestName = "SysSettings_ShouldGateTheNotFoundAnswerOfGet")]
    [Description("The rules that need a newer clio than the bundle's minimum (update-sys-setting-definition, and the NotFound answer of get-sys-setting) carry their clio boundary inline, as a released version or the draft placeholder.")]
    public void SysSettings_ShouldGateTheNewRulesInline(string path, string pattern)
    {
        // Act
        string normalized = Normalized(Read(path));

        // Assert
        Regex.IsMatch(normalized, pattern).Should().BeTrue(
            because: "the bundle's compatibility.clio.min is older than the tool, so the boundary must stand next to the rules it gates");
    }

    [Test]
    [Description("The entry indexes sys-settings-shipping, and both are declared guidance, so the routing target exists.")]
    public void SysSettings_ShouldIndexTheShippingArticle()
    {
        // Arrange
        using JsonDocument source = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(Root(), "bundle-source.json")));
        string[] guidance = source.RootElement.GetProperty("resources").EnumerateArray()
            .Where(resource => resource.GetProperty("role").GetString() == "guidance")
            .Select(resource => resource.GetProperty("itemId").GetString()!)
            .ToArray();

        // Act
        string entry = Normalized(Read(EntryPath));

        // Assert
        guidance.Should().Contain(["sys-settings", "sys-settings-shipping"],
            because: "the entry and its split-out shipping article must both be published");
        entry.Should().Contain("is owned by `get-guidance name=sys-settings-shipping`",
            because: "the entry must name the article that owns shipping a setting");
    }

    [TestCase("MUST: show that preview to the user with every warning",
        TestName = "Delete_ShouldShowThePreviewToTheUser")]
    [TestCase("get an explicit yes in chat for THIS setting on THIS environment. The host's approval of the call is not the user's yes, and an auto-approve mode skips it. Only then send the same call with `\"confirm\": true` and the preview's `plan-checksum`.",
        TestName = "Delete_ShouldRequireTheUsersExplicitYesBeforeTheConfirm")]
    [TestCase("`plan-changed`: the setting, its value rows or its bindings changed since the preview. Show the new preview it carries and ask again.",
        TestName = "Delete_ShouldAskAgainOnAChangedPlan")]
    [TestCase("Always pass `--plan-checksum`: without it `--confirm` deletes whatever the setting holds at that moment.",
        TestName = "Delete_ShouldPassTheChecksumOnTheCli")]
    [TestCase("MUST: never set `keep-package-bindings` on your own; it is a separate yes, not part of the delete yes.",
        TestName = "Delete_ShouldNeverKeepPackageBindingsOnItsOwn")]
    [TestCase("`code-without-prefix`: no package ships the setting and its code lacks this environment's prefix, so it is treated as a product setting. Stop and tell the user.",
        TestName = "Delete_ShouldStopOnACodeWithoutThePrefix")]
    [TestCase("Stop and tell the user: the setting belongs to that package, and no option overrides it.",
        TestName = "Delete_ShouldStopOnAForeignPackage")]
    [TestCase("Never work around a refusal with `odata-delete`, `remove-data-binding-row-db`, SQL or permission changes.",
        TestName = "Delete_ShouldNeverWorkAroundARefusal")]
    [TestCase("`delete-unverified`: the outcome is unknown, whether the call completed or failed. Check with `get-sys-setting` before any retry; never repeat the confirmed call blind.",
        TestName = "Delete_ShouldCheckBeforeRetryingAnUnverifiedDelete")]
    [TestCase("`did-you-mean` names a code that differs only in case; use it only after the user confirms it is the setting they meant.",
        TestName = "Delete_ShouldUseDidYouMeanOnlyAfterTheUserConfirms")]
    [TestCase("A refusal is answered before the checksum is compared, so confirming a refused setting answers the refusal again.",
        TestName = "Delete_ShouldExplainARepeatedRefusal")]
    [TestCase("(`success: true` with an empty value means the setting still exists without an All employees value)",
        TestName = "Delete_ShouldTellAnEmptyValueFromADeletedSetting")]
    [Description("sys-settings-delete keeps each rule an agent must follow before, while and after it deletes a setting.")]
    public void Delete_ShouldStateTheDeleteRule(string rule)
    {
        // Act
        string normalized = Normalized(Read(DeletePath));

        // Assert
        normalized.Should().Contain(rule, because: "the owning article must keep every rule of the delete contract");
    }

    [Test]
    [Description("The delete article states its clio boundary right after its scope, with the stop signal, before any rule that calls the tool.")]
    public void Delete_ShouldStateTheBoundaryFirst()
    {
        // Arrange
        string normalized = Normalized(Read(DeletePath));

        // Act
        Match boundary = Regex.Match(normalized, @"Boundary: `delete-sys-setting` needs " + Boundary + @"\. If `get-tool-contract` has no `delete-sys-setting`, or `clio-run` answers `unknown tool` for it, stop and tell the user to update clio\.");
        int firstCall = normalized.IndexOf("Call `delete-sys-setting` through `clio-run`", StringComparison.Ordinal);

        // Assert
        boundary.Success.Should().BeTrue(
            because: "a library is updated apart from the clio that serves it, so an agent on an older clio must stop before it reads the procedure");
        firstCall.Should().BeGreaterThan(boundary.Index,
            because: "the boundary must be met before the first instruction that calls the tool");
    }

    [Test]
    [Description("The entry article points at the delete article with the explicit-yes MUST inline, and both articles are declared guidance, so the pointer never stands without the precondition and the routing target exists.")]
    public void Delete_ShouldBeIndexedByTheEntryWithItsPrecondition()
    {
        // Arrange
        using JsonDocument source = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(Root(), "bundle-source.json")));
        JsonElement[] guidance = source.RootElement.GetProperty("resources").EnumerateArray()
            .Where(resource => resource.GetProperty("role").GetString() == "guidance")
            .ToArray();
        JsonElement delete = guidance.Single(resource => resource.GetProperty("itemId").GetString() == "sys-settings-delete");

        // Act
        string entry = Normalized(Read(EntryPath));

        // Assert
        delete.GetProperty("sourcePath").GetString().Should().Be(DeletePath,
            because: "the declared article must be the file these tests read");
        Regex.IsMatch(delete.GetProperty("description").GetString()!, "^Needs " + Boundary + @"\.").Should().BeTrue(
            because: "the catalog must show the boundary before the article is opened");
        Regex.IsMatch(entry, @"Deleting a setting: read `get-guidance name=sys-settings-delete` \(" + Boundary + @"\) before any `delete-sys-setting`\. MUST: send `confirm: true` only after the user's explicit yes in chat to its preview\.").Should().BeTrue(
            because: "the entry names a destructive tool, so its pointer must carry the explicit-yes precondition where the tool is named");
    }

    [Test]
    [Description("The shipping article's instruction to delete a setting's bindings carries its preconditions (editable package, the user's yes, only the bindings the refusal names, read first, stop on any row of another setting) on the same line, before the delete.")]
    public void Delete_ShouldKeepTheShippingUnbindWithItsPreconditions()
    {
        // Arrange
        string[] lines = Read(ShippingPath).Split('\n');

        // Act
        string[] unbindLines = lines.Where(line => line.Contains("otherwise delete it with `delete-data-binding-db`")).ToArray();

        // Assert
        unbindLines.Should().ContainSingle(because: "the article must instruct removing a setting from a package exactly once");
        string line = unbindLines[0];
        Regex.IsMatch(line, @"Deleting a setting that a package ships \(" + Boundary + ";").Should().BeTrue(
            because: "the instruction needs a clio newer than the bundle's minimum, so the boundary stands next to it");
        line.Should().Contain("MUST: only for a package editable on this environment (`data-bindings` owns the rule) and only after the user's explicit yes in chat for that binding and package (the host's approval is not the user's yes), delete only the bindings that `bindings` names, whatever their names (usually `SysSettingsValue_<Code>` and `SysSettings_<Code>`): read each one with `read-data-binding-db` first; when it holds any row that is not this setting's, stop and tell the user",
            because: "the destructive step must follow its preconditions in the same instruction");
        line.Should().Contain("the `SysSettingsValue` bindings before the `SysSettings` ones",
            because: "a value binding needs its definition bound, so it is removed first");
        line.IndexOf("only after the user's explicit yes", StringComparison.Ordinal).Should().BeLessThan(
            line.IndexOf("`delete-data-binding-db`", StringComparison.Ordinal),
            because: "the agreement precondition must be read before the delete");
    }
}
