using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Keeps four platform facts in their owners. `package-dependencies` owns the descriptor's `DependsOn` list and the
/// clio CLI forms of `lock-package` and `unlock-package`, including what the forms without package names change for
/// the whole environment. `data-bindings-details` owns the `ModifiedOnUtc` format. `app-modeling-details` owns what
/// clio does with an omitted or a sent `icon-background`. An edit that drops the MUST on naming the packages would
/// let an agent rewrite the `Maintainer` and `SchemaNamePrefix` system settings of an environment without the user
/// knowing.
/// </summary>
[TestFixture]
public sealed class PackageDescriptorGuidanceTests
{
    private const string PackageDependenciesPath = "guidance/mcp/guides/backend/package-dependencies.md";
    private const string DataBindingsDetailsPath = "guidance/mcp/guides/pages/data-bindings-details.md";
    private const string AppModelingDetailsPath = "guidance/mcp/guides/applications/app-modeling-details.md";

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

    [TestCase(PackageDependenciesPath, "declares its package dependencies in `descriptor.json`, field `Descriptor.DependsOn`: an array of `{ \"UId\", \"PackageVersion\", \"Name\" }` objects",
        TestName = "PackageDependencies_ShouldStateWhereTheDescriptorListsDependencies")]
    [TestCase(PackageDependenciesPath, "A schema's own `Schemas/<name>/descriptor.json` also has a `DependsOn` array. It is not the package's dependency list.",
        TestName = "PackageDependencies_ShouldTellTheSchemaDependsOnApart")]
    [TestCase(PackageDependenciesPath, "never by editing `DependsOn` and pushing the package",
        TestName = "PackageDependencies_ShouldKeepTheNoHandEditRuleNextToTheDescriptor")]
    [TestCase(PackageDependenciesPath, "Neither command is an MCP tool: `get-tool-contract` does not list them and `clio-run` answers `unknown tool`.",
        TestName = "PackageDependencies_ShouldStateThatLockAndUnlockAreCliOnly")]
    [TestCase(PackageDependenciesPath, "`clio unlock-package <Name>[,<Name2>...] -e <env>`",
        TestName = "PackageDependencies_ShouldGiveTheUnlockForm")]
    [TestCase(PackageDependenciesPath, "`clio lock-package <Name>[,<Name2>...] -e <env>`",
        TestName = "PackageDependencies_ShouldGiveTheLockForm")]
    [TestCase(PackageDependenciesPath, "MUST: always name the packages.",
        TestName = "PackageDependencies_ShouldRequireNamingThePackages")]
    [TestCase(PackageDependenciesPath, "with `-m` it first sets the `Maintainer` system setting to that value and clears `SchemaNamePrefix` (both environment-wide, for every user and every later write)",
        TestName = "PackageDependencies_ShouldStateWhatUnlockingAllChanges")]
    [TestCase(PackageDependenciesPath, "except `Custom`. It only sets `InstallType` to 1: it restores no maintainer kept in `Description`, so a package unlocked by name keeps the environment's maintainer. To reverse a named unlock, lock the same names.",
        TestName = "PackageDependencies_ShouldStateThatLockingAllRestoresNoMaintainer")]
    [TestCase(PackageDependenciesPath, "`data-bindings` owns WHEN a package may be unlocked",
        TestName = "PackageDependencies_ShouldLeaveTheUnlockPolicyToDataBindings")]
    [TestCase(DataBindingsDetailsPath, "is `/Date(<milliseconds since the Unix epoch, UTC>)/`",
        TestName = "DataBindingsDetails_ShouldStateTheModifiedOnUtcFormat")]
    [TestCase(DataBindingsDetailsPath, "When any article says to advance it (the transfer rules here, `assembly-package`, `custom-mcp-tools`), write the current UTC time in this form.",
        TestName = "DataBindingsDetails_ShouldSayHowToAdvanceTheValue")]
    [TestCase(AppModelingDetailsPath, "When the argument is omitted, clio picks one of them at random",
        TestName = "AppModelingDetails_ShouldStateTheIconBackgroundDefault")]
    [TestCase(AppModelingDetailsPath, "`icon-background` of `create-app` and of `create-app-section` takes the same 16 Freedom UI palette colors",
        TestName = "AppModelingDetails_ShouldStateThatSectionsShareThePalette")]
    [Description("Each owner keeps the platform fact an agent needs.")]
    public void Owner_ShouldStateTheFact(string path, string fact)
    {
        // Act
        string normalized = Normalized(Read(path));

        // Assert
        normalized.Should().Contain(fact, because: "the owning article must keep the fact it owns");
    }

    [Test]
    [Description("The 16 palette colors stay in app-modeling only; app-modeling-details points there instead of repeating them.")]
    public void AppModelingDetails_ShouldNotRepeatThePalette()
    {
        // Act
        string details = Read(AppModelingDetailsPath);

        // Assert
        details.Should().NotContain("#A6DE00", because: "app-modeling owns the palette list; a second copy can drift");
    }
}
