using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

[TestFixture]
public class PageModificationStepByStepGuidanceTests
{
    [Test]
    public void Guide_ShouldPreserveThePlacementAlternativesAndNavigation()
    {
        var root = ProcessGuideSet.FindRepositoryRoot();
        var path = Path.Combine(root, "guidance/mcp/guides/pages/modification/step-by-step.md");
        var guide = File.ReadAllText(path);
        guide.Should().Contain("full-width standard island directly below the page header")
            .And.Contain("second full-width standard island")
            .And.Contain("direction: \"column\"")
            .And.Contain("size the indicator row to its content")
            .And.Contain("orientation: \"vertical\"")
            .And.Contain("same container, indicator first")
            .And.Contain("stepper's `footer`")
            .And.Contain("page header zone or elsewhere")
            .And.Contain("alignItems: \"baseline\"")
            .And.Contain("No way back to an earlier step without losing input");
    }
}
