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
    [TestCase("guidance/mcp/guides/processes/page-swap.md")]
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
    public void PageReplacementArticle_ShouldStateWhenTheSearchIsCompleteAndTheButtonCodeForm()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();

        // Act
        string article = ProcessGuideSet.Read(repositoryRoot, "guidance/mcp/guides/processes/page-swap.md");

        // Assert
        article.Should().Contain("until `complete: true`",
            because: "one call can stop at its limit, and a partial list reads like a full one");
        article.Should().Contain("`unreadable-count`",
            because: "a process the search could not read may still open the page");
        article.Should().Contain("`<button name>_clicked`",
            because: "a condition that compares PressedButtonCode with the button name alone is never true");
        article.Should().Contain("FIND EVERYTHING THAT READS THE OLD PAGE",
            because: "a condition further on that reads a parameter only the old page filled goes wrong with no warning");
        article.Should().Contain("a parameter with the SAME name and type",
            because: "a value the user enters has no button to be read from, so only a parameter of the new page keeps its readers valid");
        article.Should().Contain("STAYS, empty and with NO warning",
            because: "a reader of a parameter added to the step itself lost the owner's reminder, and nothing reported it");
        article.Should().Contain("`step-totals`",
            because: "steps counted by hand over a reply of several pages came out wrong");
    }

    [Test]
    [Description("The article gives the operations that move a step and its branches. Without them agents sent `name` instead of `elementName`, the button caption without its code, and a condition instead of results, and each was refused in turn.")]
    public void PageReplacementArticle_ShouldShowTheOperationsThatMoveAStep()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();

        // Act
        string article = ProcessGuideSet.Read(repositoryRoot, "guidance/mcp/guides/processes/page-swap.md");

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

    [Test]
    [Description("A page swap keeps the type of the step. Without this an agent rebuilt an Open edit page step as a Pre-configured page, and the step lost its activity settings and the way it completes.")]
    public void PageReplacementArticle_ShouldKeepTheTypeOfAnOpenEditPageStep()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();

        // Act
        string article = ProcessGuideSet.Read(repositoryRoot, "guidance/mcp/guides/processes/page-swap.md");

        // Assert
        article.Should().Contain("KEEP THE TYPE OF THE STEP",
            because: "this section is where a page replacement starts, whatever the type of the step");
        article.Should().Contain("`\"openEditPage\":{\"page\":\"<new page>\"}`",
            because: "the agent needs the operation that keeps the step");
    }

    [Test]
    [Description("The page of an Open edit page step is not sent to the browser. Agents promised a new page, while the unchanged process already opened it, so the article says where the page is chosen.")]
    public void PageReplacementArticle_ShouldSayWhereThePageOfAnOpenEditPageStepIsChosen()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();

        // Act
        string article = ProcessGuideSet.Read(repositoryRoot, "guidance/mcp/guides/processes/page-swap.md");

        // Assert
        article.Should().Contain("OPEN EDIT PAGE: THE STEP DOES NOT CHOOSE THE PAGE",
            because: "a swapped step changes what the designer shows, not what the user gets");
        article.Should().Contain("`EntityEditPagesUITypes`",
            because: "this is where the page of one object is chosen for each shell");
        article.Should().Contain("`EditPagesUITypeForFreedomHost`",
            because: "an object without its own row takes the setting of the shell");
        article.Should().Contain("never do it on your own, let the user decide",
            because: "the row and the setting change every place that opens the object, not one process");
    }

    [Test]
    [Description("After a page swap the agent reports what the user loses and which steps stay on old pages. Agents reported that every step was moved while a question and a call still opened Classic UI pages.")]
    public void PageReplacementArticle_ShouldAskForAnHonestReport()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();

        // Act
        string article = ProcessGuideSet.Read(repositoryRoot, "guidance/mcp/guides/processes/page-swap.md");

        // Assert
        article.Should().Contain("does not show the `hint` of the step",
            because: "the hint stays in the process, so nothing else tells the agent that the user no longer sees it");
        article.Should().Contain("NAME THE STEPS WITHOUT A `page`",
            because: "a step without a page of its own is not found by a search for the page");
        article.Should().Contain("a task and an email have a Freedom UI page and a",
            because: "agents reported that a task stays on the old page, while the unchanged process opened the new one");
        article.Should().Contain("can be REPLACED by a Pre-configured page step",
            because: "a question or an auto-generated page has no page to switch, so the way to a new page is another step");
        article.Should().Contain("NOT a User dialog whose `DecisionMode` is `1`",
            because: "one button cannot carry several answers, so the other branches would silently stop running");
        article.Should().ContainAll(["`ActivityUserTask`", "`CallUserTask`", "`UserQuestionUserTask`", "`AutoGeneratedPageUserTask`"],
            because: "these steps are found by the type that describe reports");
    }

    [Test]
    [Description("A step replaced by another type keeps the sources of the old step's values. An agent mapped the record id from a process parameter that only one branch fills, and on the other branch the page opened empty.")]
    public void PageReplacementArticle_ShouldKeepTheSourcesOfAReplacedStep()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();

        // Act
        string article = ProcessGuideSet.Read(repositoryRoot, "guidance/mcp/guides/processes/page-swap.md");

        // Assert
        article.Should().Contain("A STEP THAT IS REPLACED TAKES ITS VALUES FROM THE SAME SOURCES",
            because: "nothing refuses or warns about a value taken from another source");
        article.Should().Contain("it can be filled on one branch only",
            because: "the agent has to know why a parameter with the same id is not the same value");
        article.Should().Contain("\"sourceElement\":\"AddOrder\",\"sourceElementParameter\":\"RecordId\"",
            because: "the other record id example maps a process parameter, so the agent needs the form for a step");
        article.Should().Contain("the `performer` block (`process-task-performer`): left out, it is the current user",
            because: "the performer of the old step is lost without a word when the new step does not name one");
    }

    [Test]
    [Description("The parameters of the new page exist before the step gets the page. The change of the page removes a parameter the new page does not have, so an agent that follows the list from the top would lose what other steps read.")]
    public void PageReplacementArticle_ShouldCreateThePageParametersBeforeTheSwap()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();

        // Act
        string article = ProcessGuideSet.Read(repositoryRoot, "guidance/mcp/guides/processes/page-swap.md");

        // Assert
        article.Should().MatchRegex(@"(?s)FIRST find what reads the old page.{0,120}create the page parameters.{0,60}Then CHANGE THE PAGE",
            because: "the operations come before the rule about the readers, so the order has to be said where the swap is");
        article.Should().Contain("BEFORE the `setElement` that changes the page",
            because: "a parameter created after the change does not bring the removed one back");
    }

    [Test]
    [Description("The modeling article names an existing compiled process as a reason to compile. It said that only C# the agent wrote needs a compile, which contradicts the warning such a process gets on every edit.")]
    public void ProcessModeling_ShouldNameACompiledProcessAsAReasonToCompile()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();

        // Act
        string article = ProcessGuideSet.Read(repositoryRoot, "guidance/mcp/guides/processes/process-modeling.md");

        // Assert
        article.Should().Contain("an existing process the runtime does not interpret",
            because: "a page swap edits processes the agent did not build, and some of them are compiled");
        article.Should().Contain("until then it runs as BEFORE the edit, with no error",
            because: "nothing else tells the agent that the saved edit has no effect yet");
        article.Should().NotContain("exactly two",
            because: "an agent that counts two reasons takes the warning of the save for a mistake");
    }

    [Test]
    [Description("The article that sends the agent to build a page for the step says how the page must look, for a new step and for a swap. Agents built pages with no heading and no margins, or with an empty white block above the fields.")]
    public void PreconfiguredPageArticle_ShouldSayHowAPageBuiltForTheStepMustLook()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();

        // Act
        string article = ProcessGuideSet.Read(repositoryRoot, "guidance/mcp/guides/processes/preconfigured-page.md");

        // Assert
        article.Should().Contain("A PAGE BUILT FOR THE STEP must look like a page",
            because: "the rule holds for every page built for the step, not only for a swapped one");
        article.Should().Contain("`TopAreaProfileContainer`",
            because: "a content area left empty shows as a large white block");
    }

    [Test]
    [Description("The article tells the agent to leave the close request off a completing button. On a page with a changed field such a button asked about unsaved changes instead of completing the step.")]
    public void PreconfiguredPageArticle_ShouldKeepTheCloseRequestOffACompletingButton()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();

        // Act
        string article = ProcessGuideSet.Read(repositoryRoot, "guidance/mcp/guides/processes/preconfigured-page.md");

        // Assert
        article.Should().Contain("NO `crt.ClosePageRequest` ON A COMPLETING BUTTON",
            because: "closing the page asks about unsaved changes before the step can complete");
        article.Should().NotContain("`crt.SaveRecordRequest`, `crt.ClosePageRequest`",
            because: "a list of allowed requests that names it contradicts the rule");
        article.Should().Contain("when it has to drop the user's changes to an EXISTING record on a full page",
            because: "the rule must allow every request the list above it allows");
        article.Should().Contain("`crt.CancelRecordChangesRequest` (only on a full page of an existing record",
            because: "a reader who stops at the list of allowed requests would send it from a mini page");
        article.Should().Contain("On a mini page that request becomes",
            because: "there the cancel request turns into the close request the rule forbids");
        article.Should().Contain("on a page that adds a record it closes the page",
            because: "there the cancel request brings back the question the rule is about");
    }

    [Test]
    [Description("The article on the Pre-configured page step makes two buttons of one that completes one step and only closes the page in another, and says what to do with the completing one where no step stores it.")]
    public void PreconfiguredPageArticle_ShouldSplitAButtonThatOnlyClosesThePageInAnotherStep()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();

        // Act
        string article = ProcessGuideSet.Read(repositoryRoot, "guidance/mcp/guides/processes/preconfigured-page.md");

        // Assert
        article.Should().Contain("ONE BUTTON THAT MUST COMPLETE ONE STEP AND ONLY CLOSE THE PAGE IN ANOTHER is two buttons",
            because: "a button that closes the page in another step needs the close request there");
        article.Should().Contain("hide the completing one there",
            because: "a button the step does not store does nothing for it, and the user would press it in vain");
        article.Should().Contain("Do not use the template's `SaveButton` as the completing one",
            because: "the runtime shows that button in every step, so it cannot be hidden");
    }

    [Test]
    [Description("The article that saves a version into another package says that this package must depend on the source's. A version saved without the dependency compiled and then failed in a data step.")]
    public void VersionWritesArticle_ShouldRequireTheDependencyOnTheSourcePackage()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();

        // Act
        string article = ProcessGuideSet.Read(repositoryRoot, "guidance/mcp/guides/processes/version-writes.md");

        // Assert
        article.Should().Contain("THE VERSION'S PACKAGE MUST DEPEND ON THE PACKAGES OF THE SOURCE AND OF THE FAMILY ROOT",
            because: "neither the save of an older package nor the compilation reports the missing dependency");
        article.Should().Contain("`add-package-dependency`",
            because: "the agent needs the tool that removes the cause");
        article.Should().Contain("closes a loop and is refused",
            because: "the platform refuses the dependency when the source's package depends on the named one");
        article.Should().Contain("on the same source, not on the saved version",
            because: "the saved version as the source would make its own package a required one");
    }

    [TestCase("guidance/mcp/guides/processes/page-swap.md")]
    [TestCase("guidance/mcp/guides/processes/open-edit-page.md")]
    [Description("Both articles that swap a page send the agent to the texts shown to the user. A swapped step kept telling the user to open a tab that the new page does not have.")]
    public void Article_ShouldSendTheAgentToTheTextsOfTheStep(string path)
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();

        // Act
        string article = ProcessGuideSet.Read(repositoryRoot, path);

        // Assert
        article.Should().MatchRegex("(?is)check[^.]{0,60}`recommendation`[^.]{0,40}`hint`",
            because: "nothing refuses or warns about a text that names a missing tab, so only the agent can notice it");
    }
}
