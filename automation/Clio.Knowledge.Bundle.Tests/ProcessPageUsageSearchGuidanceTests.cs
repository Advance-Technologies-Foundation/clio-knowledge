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
    }
}
