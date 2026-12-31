using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Pins the guidance for validators on a collection attribute: the validators guide owns the rule, its minimum
/// version and its limits, the examples guide shows it, and the list guide only points there.
/// </summary>
[TestFixture]
public sealed class CollectionValidatorsGuidanceTests
{
    private const string Section = "Validators on a list";
    private const string Guides = "guidance/mcp/guides/";

    [Test]
    [Description("The validators guide states where a list validator goes, the minimum version, the switch and the limits.")]
    public void ValidatorsGuide_ShouldOwnTheListRules()
    {
        string guide = Read("page-schema/validators.md");
        int start = guide.IndexOf(Section + " (collection attribute)", StringComparison.Ordinal);
        start.Should().BeGreaterThan(0, because: "the section is the entry point related-list sends the agent to");
        string section = guide[start..guide.IndexOf("Name mapping", start, StringComparison.Ordinal)];

        string[] facts =
        [
            "10.3.1522", "without an error", "\"isCollection\": true", "crt.Required", "#ResourceString(<Panel>_title)#",
            "enableAttributeValidator", "disableAttributeValidator", "setAttributePropertyValue",
            "business rule designer does not offer lists", "Multiselect lookup",
            "blocks adding its first row", "enable it from a handler on a saved record",
            "saved once with the list empty", "only loaded rows count", "failing its own validation is not counted",
            "deleting from the row menu", "no required mark", "only \"Finish\" blocks"
        ];
        foreach (string fact in facts)
        {
            section.Should().Contain(fact, because: "without it the agent makes a wrong edit or hides a limit from the user");
        }
        guide.Should().Contain("on a list: at least one row").And.Contain("on a list: maximum number of rows")
            .And.Contain("binds the attribute through `items`");
    }

    [Test]
    [Description("The examples guide shows both validators on a list and switches the validator by its key.")]
    public void ExamplesGuide_ShouldShowTheListValidators()
    {
        Read("page-schema/validators-examples.md").Should().Contain(Section)
            .And.Contain("\"required\": { \"type\": \"crt.Required\", \"disabled\": true }")
            .And.Contain("request.attributeName === \"PrimaryModelMode\"")
            .And.Contain("mode === \"update\" && type?.value")
            .And.Contain("Do not use `CardState` for this")
            .And.Contain("enableAttributeValidator(\"UsrContactGrid\", \"required\")")
            .And.Contain("UsrContactGridLimit_Message");
    }

    [Test]
    [Description("related-list points to the owner of the rule and does not repeat it.")]
    public void RelatedListGuide_ShouldPointToTheOwner()
    {
        Read("related-data/list.md").Should().Contain($"`page-schema-validators`\n  (\"{Section}\")")
            .And.NotContain("crt.Required", because: "page-schema-validators owns the rule");
    }

    [TestCase("page-schema/handlers.md", "a LIST required by a condition")]
    [TestCase("business-rules/business-rules.md", "a LIST that must have a row is not a business rule")]
    [TestCase("pages/modification/index.md", "at least one row or at most N rows (also by a condition)")]
    [Description("Guides that send conditional required state to business rules make the exception for a list.")]
    public void RoutingGuides_ShouldExceptListsFromBusinessRules(string guide, string exception)
    {
        Read(guide).Split('\n').Should().Contain(
            line => line.Contains(exception, StringComparison.Ordinal)
                && line.Contains("page-schema-validators", StringComparison.Ordinal),
            because: "a business rule cannot make a list required");
    }

    private static string Read(string guide) =>
        ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), Guides + guide).ReplaceLineEndings("\n");
}
