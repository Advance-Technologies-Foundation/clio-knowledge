using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

[TestFixture]
public sealed class ProcessPageUsageSearchGuidanceTests
{
    private const string PageSearch = "find-process-page-usages";

    [TestCase("guidance/mcp/guides/routing.md")]
    [TestCase("guidance/mcp/guides/routing-processes.md")]
    [TestCase("guidance/mcp/guides/processes/preconfigured-page.md")]
    [Description("Every article on the way to a page replacement names the search. Without it an agent read only the processes whose names looked related and presented that as the full answer.")]
    public void Article_ShouldNameThePageSearch(string path)
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();

        // Act
        string article = ProcessGuideSet.Read(repositoryRoot, path);

        // Assert
        article.Should().Contain(PageSearch,
            because: "an agent that is not told about the search guesses the processes from their names");
    }

    [Test]
    [Description("The owning article states when the search is finished, what to say when it is not complete, and the run-time form of a button code.")]
    public void PreconfiguredPageArticle_ShouldStateWhenTheSearchIsCompleteAndTheButtonCodeForm()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();

        // Act
        string article = ProcessGuideSet.Read(repositoryRoot, "guidance/mcp/guides/processes/preconfigured-page.md");

        // Assert
        article.Should().Contain("until `complete: true`",
            because: "one call can stop at its limit, and a partial list reads like a full one");
        article.Should().Contain("`unreadable-count`",
            because: "a process the search could not read may still open the page");
        article.Should().Contain("`<button name>_clicked`",
            because: "a condition that compares PressedButtonCode with the button name alone is never true");
        article.Should().Contain("`step-totals`",
            because: "steps counted by hand over a reply of several pages came out wrong");
    }

    [Test]
    [Description("The article gives the operations that move a step and its branches. Without them agents sent `name` instead of `elementName`, the button caption without its code, and a condition instead of results, and each was refused in turn.")]
    public void PreconfiguredPageArticle_ShouldShowTheOperationsThatMoveAStep()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();

        // Act
        string article = ProcessGuideSet.Read(repositoryRoot, "guidance/mcp/guides/processes/preconfigured-page.md");

        // Assert
        article.Should().Contain("{\"op\":\"setElement\",\"elementName\":\"ReviewRequest\"",
            because: "the element is named by elementName, not by name");
        article.Should().Contain("\"target\":\"EndRejected\",\"results\":[\"Reject | RejectButton\"]",
            because: "the result of a button is its whole caption");
        article.Should().Contain("`\"dataSources\":[]` is only for a page that declares none",
            because: "the empty list of the example, copied for a page with data sources, leaves the step without a record");
        article.Should().Contain("`addFlow` with `\"kind\":\"conditional\",\"results\":[\"Reject | RejectButton\"]`",
            because: "a new flow out of the step is chosen by results too");
        article.Should().Contain("{\"op\":\"addMapping\",\"mapping\":{\"elementName\"",
            because: "the fields of a mapping go inside 'mapping', and a flat operation is refused");
    }
}
