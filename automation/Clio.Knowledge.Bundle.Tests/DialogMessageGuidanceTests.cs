using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

[TestFixture]
public sealed class DialogMessageGuidanceTests
{
    [Test]
    public void DispatchGuide_ShouldDescribeDialogMessageFormsAndLimitations()
    {
        DirectoryInfo? root = new(TestContext.CurrentContext.TestDirectory);
        while (root is not null && !File.Exists(Path.Combine(root.FullName, "bundle-source.json")))
        {
            root = root.Parent;
        }
        root.Should().NotBeNull();
        string guide = File.ReadAllText(Path.Combine(root!.FullName, "guidance", "mcp", "guides", "page-schema", "handlers-dispatch.md"));
        guide.Should().ContainAll("10.3.1338", "\\n", "•", "type: \"plain-text\"", "type: \"divider\"", "type: \"block\"", "HTML is not rendered", "modal page with labelled fields");
    }
}
