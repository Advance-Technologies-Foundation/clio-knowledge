using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Pins how related-page-binding describes the choice of the page by user role: the order of the entries, the fallback
/// entries, and what the agent does when the role is refused.
/// </summary>
[TestFixture]
public sealed class RelatedPageBindingGuidanceTests
{
    private const string GuidePath = "guidance/mcp/guides/related-data/page-binding.md";
    private const string ClioVersion = @"(<[A-Z][A-Z0-9-]*TBD>|\d+(\.\d+){3})";

    private static string ReadGuide()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "bundle-source.json")))
        {
            directory = directory.Parent;
        }
        string root = directory?.FullName ?? throw new DirectoryNotFoundException("Repository root not found.");
        // Line breaks and indentation are layout, not content: a rule wrapped across lines is still the rule.
        return string.Join(" ", File.ReadAllText(Path.Combine(root, GuidePath))
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
    }

    [TestCase("Creatio takes the first entry, in the order of `pages`, whose role the user has",
        TestName = "RelatedPageBinding_ShouldStateThatTheFirstEntryWins")]
    [TestCase("Entries for \"All employees\", for \"All external users\" and without a role are the FALLBACK wherever they stand",
        TestName = "RelatedPageBinding_ShouldStateTheFallbackEntries")]
    [TestCase("a user with none of them gets the page of \"All employees\" (or of \"All external users\" for an external user)",
        TestName = "RelatedPageBinding_ShouldStateWhoGetsTheFallback")]
    [TestCase("ASK THE USER for the order when two roles can belong to one person",
        TestName = "RelatedPageBinding_ShouldAskForTheOrder")]
    [TestCase("keep the order of a get result unless the change is about priority",
        TestName = "RelatedPageBinding_ShouldKeepTheOrderOnUpdate")]
    [TestCase("takes any organizational or functional role, of employees or of external users; never a single user",
        TestName = "RelatedPageBinding_ShouldStateWhichRolesAreAccepted")]
    [TestCase("for a repeated name the error lists the UIds: ASK THE USER which one is meant",
        TestName = "RelatedPageBinding_ShouldAskWhichRoleOfARepeatedName")]
    [TestCase("do NOT bind the page to \"All employees\" instead, and do not turn the feature on without their yes",
        TestName = "RelatedPageBinding_ShouldNotWorkAroundARefusedRole")]
    [Description("The guide states how Creatio chooses the page by role and what the agent asks before it writes.")]
    public void RelatedPageBinding_ShouldDescribeTheChoiceByRole(string rule)
    {
        // Arrange
        // The rule comes from the test case.

        // Act
        string guide = ReadGuide();

        // Assert
        guide.Should().Contain(rule, because: "without the rule an agent gives users the wrong page");
    }

    [Test]
    [Description("The part about other roles starts with the clio version it needs.")]
    public void RelatedPageBinding_ShouldGateOtherRolesByClioVersion()
    {
        // Arrange
        string expected = $"Any other role — clio {ClioVersion} or later";

        // Act
        string guide = ReadGuide();

        // Assert
        guide.Should().MatchRegex(expected, because: "an older clio refuses every role except the two standard ones");
    }

    [Test]
    [Description("The guide says from which clio version a get result is sent back as it is, and what an older clio does with it.")]
    public void RelatedPageBinding_ShouldWarnThatOlderClioDropsCamelCaseKeys()
    {
        // Arrange
        string expected = $"clio {ClioVersion} or later also takes the returned `pages` array as it is, with its camelCase keys "
            + @"\(an older clio drops those keys silently: rename them to the kebab-case names below\)";

        // Act
        string guide = ReadGuide();

        // Assert
        guide.Should().MatchRegex(expected,
            because: "an older clio writes the pages without the dropped values and reports no error");
    }
}
