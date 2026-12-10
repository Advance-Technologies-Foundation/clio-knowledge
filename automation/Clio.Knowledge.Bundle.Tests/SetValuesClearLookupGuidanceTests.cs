using System.Text.RegularExpressions;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Keeps the set-values clearing rules in the business-rules guide. Clearing a Lookup was rejected by
/// clio until the empty-value form shipped, and the rejection pointed the agent at odata-read, so an
/// agent delivered only the SET half of the "set when ticked, clear when unticked" pattern and spent its
/// budget hunting for a record Id that does not exist. The guide must therefore show the empty form, say
/// that it resolves no record, bound it to Lookup targets, and keep that bound away from the condition
/// side, where an operand is still compared against a real record Id.
/// </summary>
[TestFixture]
public sealed class SetValuesClearLookupGuidanceTests
{
    private const string GuidePath = "guidance/mcp/guides/business-rules/business-rules.md";
    private const string DetailsPath = "guidance/mcp/guides/business-rules/business-rules-details.md";
    private const string RoutingPath = "guidance/mcp/guides/routing.md";

    private static string Normalized(string text) =>
        string.Join(" ", text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private static string Guide() =>
        Normalized(ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), GuidePath));

    private static string Details() =>
        Normalized(ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), DetailsPath));

    [Test]
    [Description("The guide names all three spellings of the empty value and marks them one input.")]
    public void Guide_Names_The_Empty_Value_Form()
    {
        string guide = Guide();

        guide.Should().Contain("Clearing a Lookup with set-values",
            because: "the empty-value form needs one owning section the rest of the guide can cite");
        guide.Should().Contain("`\"value\": { \"type\": \"Const\", \"value\": null }`",
            because: "the explicit null is the form an agent should write");
        guide.Should().Contain("An omitted inner `value` (`\"value\": { \"type\": \"Const\" }`) is the SAME input, not a second form",
            because: "the property is nullable, so both spellings arrive as one null and cannot be told apart");
        guide.Should().Contain("the all-zeros GUID `\"00000000-0000-0000-0000-000000000000\"` is accepted as the same thing",
            because: "the all-zeros GUID is the third accepted spelling against a Lookup target");
    }

    [Test]
    [Description("The empty form carries its clio version boundary inline, as a four-part version or the placeholder the publish gate refuses.")]
    public void Guide_States_The_Clio_Version_Boundary_Inline()
    {
        string guide = Guide();

        Match boundary = Regex.Match(
            guide,
            @"Write the explicit `null`[.] Requires clio (<[A-Z][A-Z0-9-]*TBD>|[0-9]+[.][0-9]+[.][0-9]+[.][0-9]+) or later");
        boundary.Success.Should().BeTrue(
            because: "the empty form is refused by every clio below the release that carries it, and an agent told only to "
                + "update clio has no version to target; compatibility.clio.min does not express it");
        guide.Should().Contain("refuses with the first sentence alone, without the empty-value wording: that is the version boundary",
            because: "the refusal an older clio returns is how an agent recognises the boundary it hit");
    }

    [Test]
    [Description("The guide tells the agent that clearing resolves no record, which is the trap the ticket was opened for.")]
    public void Guide_Forbids_Hunting_For_A_Record_Id_To_Clear()
    {
        string guide = Guide();

        guide.Should().Contain("Clearing resolves NO record.",
            because: "an agent sent to odata-read for an empty value searches for a record that cannot exist");
        guide.Should().Contain("do NOT read a \"record was not found\" message as an instruction to go find one",
            because: "that message is exactly what burned an agent's budget before the empty form shipped");
        guide.Should().Contain("Do NOT hunt for a record Id in order to CLEAR a lookup",
            because: "the mistakes list is where an agent checks its plan last");
    }

    [Test]
    [Description("The guide shows both halves of the set-then-clear pattern as one call.")]
    public void Guide_Shows_The_Set_Then_Clear_Pair()
    {
        string guide = Guide();

        guide.Should().Contain("Set and clear are ONE call",
            because: "the pattern the ticket describes is two rules in one create-entity-business-rules batch");
        guide.Should().Contain("rule 2 (clear): the same rule with `\"value\": false` in the condition and the item's value replaced by `{ \"type\": \"Const\", \"value\": null }`",
            because: "the clearing half is the one an agent failed to produce, so the example must spell it out");
    }

    [Test]
    [Description("The readback shape is stated as the tool actually answers it: a Const with the value member omitted.")]
    public void Guide_States_The_Readback_Shape_As_Measured()
    {
        Guide().Should().Contain(
            "returns a cleared item as a `Const` with no value — measured on a stand, the `value` member is OMITTED rather than null",
            because: "the serializer that drops a null on the way in drops it on the way out, so promising a literal null describes a reply nobody receives");
        Details().Should().Contain("a `Const` whose `value` member is OMITTED, not null",
            because: "the details article explains the readback, and a second spelling of it there would contradict the entry");
    }

    [Test]
    [Description("Workflow step 5 cites the clearing section instead of sending every lookup value to odata-read.")]
    public void Workflow_Step_Five_Excludes_The_Clearing_Item()
    {
        Guide().Should().Contain(
            "with `odata-read` or `execute-esq` (a clearing item resolves none — \"Clearing a Lookup with set-values\")",
            because: "an agent walking the Workflow reaches step 5 without the section, and step 5 otherwise sends it after an Id that cannot exist");
    }

    [Test]
    [Description("Clearing is bounded to Lookup targets, and the bound is not promised away.")]
    public void Guide_Bounds_Clearing_To_Lookup_Targets()
    {
        string guide = Guide();

        guide.Should().Contain("Lookup targets ONLY.",
            because: "every other target type is refused by validation today");
        guide.Should().Contain("do NOT promise the user a cleared Text, Date, Number or Boolean column",
            because: "no other target type is accepted, and a stand check did not open them");
        Details().Should().Contain("what was refused is not yet known",
            because: "the stand check failed without explaining itself, and a boundary justified by an unexplained refusal must say so rather than read as a verdict on clearing");
        guide.Should().Contain("Against a text target the all-zeros GUID is an ordinary string constant, not a clear.",
            because: "the all-zeros spelling means empty only against a Lookup target");
    }

    [Test]
    [Description("The condition side keeps comparing against a real record Id; clearing is an action rule only.")]
    public void Guide_Keeps_Clearing_Out_Of_The_Condition_Side()
    {
        string guide = Guide();

        guide.Should().Contain("The CONDITION side is unchanged by all of this; it is a rule of the set-values ACTION only.",
            because: "folding clearing into shared condition-operand text is the original defect in another form");
        guide.Should().Contain("emptiness in a condition is `is-filled-in` / `is-not-filled-in`, never an empty `Const`",
            because: "the condition side already expresses emptiness and must not borrow the action form");
    }

    [Test]
    [Description("The persisted shape and its evidence live in the details article, which the entry article cites by name.")]
    public void Details_Article_Carries_The_Persisted_Shape_And_Its_Evidence()
    {
        string details = Details();

        details.Should().Contain("`Terrasoft.Core.BusinessRules.Models.Expressions.BusinessRuleEmptyValueExpression`",
            because: "the empty marker is the expression class, which is what a readback shows");
        details.Should().Contain("Emptiness rides on the expression CLASS, not on an empty value",
            because: "clio's serializer drops a null, so the value itself cannot carry emptiness");
        details.Should().Contain("Measured at runtime: on Creatio 10.3.1408 (2026-12-10)",
            because: "a runtime claim carries where and when it was observed, since no unit test reaches a path the page evaluates");
        details.Should().Contain("It owns NO instruction of its own",
            because: "a split may not leave a rule with two owners, and this article is evidence, not instruction");

        string guide = Guide();
        guide.Should().Contain("are in `business-rules-details`",
            because: "a citation that names no article reads as a complete instruction while withholding what it points at");
        guide.Should().Contain("MUST verify on the environment after creating the pair (Workflow step 8).",
            because: "the split may not move the check away from the instruction that needs it");
        guide.Should().Contain("that run proves the mechanism, not your condition, your target column or your package",
            because: "a measured mechanism is not a measured rule, and the check stays required for the reader's own rule");
    }

    [Test]
    [Description("Routing sends a clear-a-field requirement to the business-rules guide.")]
    public void Routing_Routes_Clearing_A_Field_To_The_Business_Rules_Guide()
    {
        Normalized(ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), RoutingPath)).Should().Contain(
            "auto-fill or CLEAR a field value when another field changes / lookup filtering / dependent fields -> name=business-rules",
            because: "a requirement phrased as clearing a field must reach the guide that owns set-values");
    }
}
