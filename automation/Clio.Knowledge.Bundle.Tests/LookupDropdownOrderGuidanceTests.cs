using System.Text.RegularExpressions;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Keeps the dropdown order recipe in page-modification-lookup-order. The shape an agent improvises instead, its own
/// collection attribute over a data source it declares, saves without an error and leaves the page empty, so losing
/// the MUST NOT or the Designer shape sends the next agent back to a page nobody can open.
/// </summary>
[TestFixture]
public sealed class LookupDropdownOrderGuidanceTests
{
    private const string Section = "Lookup: order of the dropdown values";

    private const string GuidePath = "guidance/mcp/guides/pages/modification/lookup-order.md";

    private const string FieldContractPath = "guidance/mcp/guides/pages/modification/field-contract.md";

    private const string RoutingPath = "guidance/mcp/guides/routing.md";

    private static string Flat(string path) =>
        Regex.Replace(ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), path), @"\s+", " ");

    private static string Recipe()
    {
        string guide = Flat(GuidePath);
        int start = guide.IndexOf(Section, StringComparison.Ordinal);
        start.Should().BeGreaterThan(0, because: "the recipe is the section of page-modification-lookup-order");
        return guide[start..];
    }

    [TestCase("declare `<control attribute>_List` in `viewModelConfigDiff`",
        TestName = "DropdownOrder_ShouldNameTheListAttribute")]
    [TestCase("{\"operation\":\"merge\",\"path\":[\"attributes\"],\"values\":{\"EmployeesNumber_List\":{\"isCollection\":true,\"modelConfig\":{\"sortingConfig\":{\"default\":[{\"columnName\":\"Position\",\"direction\":\"asc\"}]}}}}}",
        TestName = "DropdownOrder_ShouldShowTheDesignerShape")]
    [TestCase("The combobox gets no `items`",
        TestName = "DropdownOrder_ShouldKeepTheComboboxWithoutItems")]
    [TestCase("You MUST NOT build the list yourself",
        TestName = "DropdownOrder_ShouldForbidAnOwnCollection")]
    [TestCase("(reading 'embeddedModel')",
        TestName = "DropdownOrder_ShouldNameTheSymptom")]
    [TestCase("Check the order in a browser session that has not opened the page before",
        TestName = "DropdownOrder_ShouldCheckInAFreshSession")]
    [TestCase("When the order did not change, stop and tell the user that this site does not take the setting; do not fall back to a list of your own",
        TestName = "DropdownOrder_ShouldStopWhenTheOrderDidNotChange")]
    [TestCase("Earlier Creatio versions were not checked",
        TestName = "DropdownOrder_ShouldNotClaimOlderVersions")]
    [TestCase("Evidence: Creatio build 10.3.1119",
        TestName = "DropdownOrder_ShouldStateItsEvidence")]
    [Description("The recipe keeps the Designer shape, the forbidden shape with its symptom, the check and the evidence.")]
    public void DropdownOrder_ShouldStateTheRule(string rule)
    {
        // Act
        string recipe = Recipe();

        // Assert
        recipe.Should().Contain(rule, because: "the recipe owns how a page orders a lookup's dropdown values");
    }

    [Test]
    [Description("The routing map sends the order of a lookup's dropdown values to the recipe, under the page rows.")]
    public void DropdownOrder_ShouldBeRouted()
    {
        // Act
        string routing = Flat(RoutingPath);

        // Assert
        routing.Should().Contain("dropdown values (ranges, stages) -> name=page-modification-lookup-order",
            because: "a planner asked for a business order must find the recipe, not a limit");
    }

    [Test]
    [Description("page-modification-field-contract keeps a one-line pointer to the recipe it no longer holds.")]
    public void DropdownOrder_ShouldBePointedToFromTheFieldContract()
    {
        // Act
        string contract = Flat(FieldContractPath);

        // Assert
        contract.Should().Contain("not by name: `page-modification-lookup-order`",
            because: "a reader of the field contract looking for the order must reach its owner");
        contract.Should().NotContain(Section, because: "the recipe has one owner");
    }
}
