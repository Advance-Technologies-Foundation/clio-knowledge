using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

[TestFixture]
public sealed class PageTemplateChoiceGuidanceTests
{
    [Test]
    public void PageCreation_ShouldExplainTemplateChoiceAndRecreation()
    {
        string guide = ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(),
            "guidance/mcp/guides/pages/creation.md");
        int start = guide.IndexOf("Choosing the page template before creation", StringComparison.Ordinal);
        int end = guide.IndexOf("Supported templates", StringComparison.Ordinal);
        start.Should().BeGreaterThanOrEqualTo(0);
        end.Should().BeGreaterThan(start);
        string choice = guide[start..end];

        choice.Should().Contain("Choose it for the intended composition before `create-page`, from the target environment's `list-page-templates` result.");
        choice.Should().Contain("On a recent build it is `PageWithTabsAndProgressBarTemplate`");
        choice.Should().Contain("If no progress-bar template is available, choose an appropriate template from the actual list and tell the user the native progress-bar template was unavailable.");
        choice.Should().Contain("Set up the object's DCM case and its status stages in the same run; read get-guidance name `process-dynamic-case`");
        choice.Should().Contain("keep the selected progress-bar template and its bar component");
        choice.Should().NotContain("do not keep the selected progress-bar template", "the template must be retained when case setup is deferred");
        choice.Should().Contain("`create-app-section` and `create-app` also scaffold list and form pages on a fixed default template");
        choice.Should().Contain("the new page does not inherit the old page's authored body or its add and edit registrations");
        choice.Should().Contain("re-author the body, and update both registrations to point to it");
    }
}
