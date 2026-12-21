using System.Text.RegularExpressions;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// APD-21218: <c>install-gate</c> installs cliogate INTO the environment and restarts the site for every connected
/// user. <c>core-rules</c> owns the rule that the agent offers the install when a tool needs cliogate, warns about
/// the restart and asks the user before EVERY call, including when restore-workspace only warns that a library
/// download requires cliogate.
/// </summary>
[TestFixture]
public sealed class ClioGateInstallConsentGuidanceTests
{
    private const string CoreRulesPath = "guidance/mcp/guides/core-rules.md";

    private static readonly TimeSpan RegexTimeout = TimeSpan.FromSeconds(1);

    [Test]
    [Description("core-rules owns the consent rule for install-gate: warn that the site restarts, ask before EVERY call, and treat the library-download warning like a refusal.")]
    public void CoreRules_ShouldRequireApprovalBeforeEveryInstallGateCall()
    {
        // Arrange
        string text = Regex.Replace(
            ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), CoreRulesPath), @"\s+", " ", RegexOptions.None, RegexTimeout);

        // Act
        string rule = Regex.Match(text, @"- install-gate installs the cliogate package INTO the environment.+?themselves\.",
            RegexOptions.None, RegexTimeout).Value;

        // Assert
        rule.Should().NotBeEmpty(
            because: "core-rules is read before every operation, so it is the one place the consent rule cannot be missed");
        rule.Should().Contain("restarts the site",
            because: "the user has to hear the cost before agreeing to it");
        rule.Should().Contain("Before EVERY install-gate call",
            because: "an earlier answer is not standing consent - the same rule install-process-builder follows");
        rule.Should().Contain("requires cliogate",
            because: "restore-workspace only warns when it skips the library download, and the agent must still offer the install");
        rule.Should().Contain("not work around the missing cliogate",
            because: "the decision of 21 Dec 2026 is that the agent offers the install instead of working around it");
        rule.Should().Contain("clio install-gate -e <ENV>",
            because: "a user who postpones needs the command to run it themselves later");
    }
}
