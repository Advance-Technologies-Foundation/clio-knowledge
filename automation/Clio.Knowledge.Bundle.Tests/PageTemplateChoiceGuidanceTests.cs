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

        choice.Should().Contain("`list-page-templates`");
        choice.Should().Contain("`PageWithTabsAndProgressBarTemplate`");
        choice.Should().Contain("`process-dynamic-case`");
        choice.Should().Contain("same run");
        choice.Should().Contain("keep the selected progress-bar template");
        choice.Should().Contain("no progress-bar template is available");
        choice.Should().Contain("`create-app-section`");
        choice.Should().Contain("body re-authored");
        choice.Should().Contain("add and edit page registrations updated");
    }
}
