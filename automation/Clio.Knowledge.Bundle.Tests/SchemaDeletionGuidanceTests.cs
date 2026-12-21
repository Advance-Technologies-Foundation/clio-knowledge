using System.Text.Json;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Keeps the rules of `schema-deletion` in place. `delete-schema` cannot be undone, and in remote mode without guard
/// arguments it deletes the first layer with the name, whatever package holds it. An edit that drops the user's yes,
/// the first-layer warning, the guard boundary or the note that an entity's table and data stay would let an agent
/// delete another package's layer, or report a delete as complete while the table is still there.
/// </summary>
[TestFixture]
public sealed class SchemaDeletionGuidanceTests
{
    private const string ArticlePath = "guidance/mcp/guides/operations/schema-deletion.md";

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

    [TestCase("get an explicit yes in chat for THIS schema on THIS environment. The host's approval of the call is not the user's yes",
        TestName = "SchemaDeletion_ShouldRequireTheUsersYesBeforeTheCall")]
    [TestCase("Without guard arguments it deletes the FIRST layer with that name that the platform lists, whatever package holds it",
        TestName = "SchemaDeletion_ShouldWarnThatAnUnguardedRemoteDeleteTakesTheFirstLayer")]
    [TestCase("Guard arguments (clio 8.1.0.163 or later)",
        TestName = "SchemaDeletion_ShouldStateTheGuardBoundary")]
    [TestCase("MUST: before relying on a guard, confirm that `get-tool-contract` lists `package-name` for `delete-schema`. An older clio does not know the guards and ignores them without a word",
        TestName = "SchemaDeletion_ShouldCheckTheContractBeforeRelyingOnAGuard")]
    [TestCase("In remote mode, pass `package-name` with the package the user agreed to",
        TestName = "SchemaDeletion_ShouldPassThePackageInRemoteMode")]
    [TestCase("Deleting an entity schema removes its metadata only: the database table, its columns and its data stay",
        TestName = "SchemaDeletion_ShouldStateThatAnEntitysTableAndDataStay")]
    [TestCase("`workspace-path`, the absolute path of the local workspace, is required",
        TestName = "SchemaDeletion_ShouldRequireTheWorkspacePathInWorkspaceMode")]
    [TestCase("Never retry with the checksum the error reports without the user's confirmation.",
        TestName = "SchemaDeletion_ShouldForbidRetryingWithTheReportedChecksum")]
    [TestCase("otherwise the next `pkg-to-db` registers the item again",
        TestName = "SchemaDeletion_ShouldStateWhyLeftoverFoldersMustGo")]
    [Description("schema-deletion keeps each rule an agent must follow before and while deleting a schema.")]
    public void SchemaDeletion_ShouldStateTheRule(string rule)
    {
        // Act
        string normalized = Normalized(Read(ArticlePath));

        // Assert
        normalized.Should().Contain(rule, because: "the owning article must keep every precondition of an irreversible delete");
    }

    [Test]
    [Description("The user's yes comes before the two modes, so an agent that reads the article top-down meets it before any call shape.")]
    public void SchemaDeletion_ShouldStateTheYesBeforeTheModes()
    {
        // Arrange
        string text = Read(ArticlePath);

        // Act
        int yes = text.IndexOf("MUST before the call", StringComparison.Ordinal);
        int modes = text.IndexOf("Two modes", StringComparison.Ordinal);

        // Assert
        yes.Should().BeGreaterThan(0, because: "the article must state the user's yes");
        modes.Should().BeGreaterThan(yes, because: "the precondition must come before the modes it gates");
    }

    [Test]
    [Description("The routing map sends a schema delete to schema-deletion.")]
    public void Routing_ShouldRouteASchemaDeleteToTheArticle()
    {
        // Act
        string routing = Read("guidance/mcp/guides/routing.md");

        // Assert
        routing.Should().Contain("delete a schema (any type) from an environment -> name=schema-deletion",
            because: "an agent asked to delete a schema must find the article that carries the preconditions");
    }

    [Test]
    [Description("The catalog entry exists and names the guard boundary.")]
    public void BundleSource_ShouldDeclareTheArticle()
    {
        // Arrange
        using JsonDocument source = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(Root(), "bundle-source.json")));

        // Act
        JsonElement entry = source.RootElement.GetProperty("resources").EnumerateArray()
            .Single(resource => resource.GetProperty("itemId").GetString() == "schema-deletion");

        // Assert
        entry.GetProperty("sourcePath").GetString().Should().Be(ArticlePath);
        entry.GetProperty("role").GetString().Should().Be("guidance");
        entry.GetProperty("description").GetString().Should().Contain("clio 8.1.0.163 or later");
    }
}
