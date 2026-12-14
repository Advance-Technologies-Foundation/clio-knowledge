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
/// user's agreement.
/// </summary>
[TestFixture]
public sealed class SysSettingsGuidanceTests
{
    private const string EntryPath = "guidance/mcp/guides/backend/sys-settings.md";
    private const string ShippingPath = "guidance/mcp/guides/backend/sys-settings-shipping.md";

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
    [TestCase("Do not delete the old setting through OData, SQL or `call-service`: deleting a setting needs its own confirmed operation.",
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
    [Description("The rules that need update-sys-setting-definition carry its clio boundary inline, as a released version or the draft placeholder.")]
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
}
