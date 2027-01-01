using System.Text.Json;
using System.Text.RegularExpressions;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Keeps the set-object-rights rules in ONE place and keeps them there. The rules are safety-relevant: the
/// object's rows are a priority list, so a revoke keeps the row as a deny, a grant below the All employees row
/// changes nothing for internal users, and turning operation permissions on or off is always an explicit flag.
/// An article that restated the old contract (a default grant, a fan-out to lookups, a two-step confirmation
/// code, a security-object opt-in) would lead an agent to call arguments the tool refuses, or to expect effects
/// it no longer has.
/// </summary>
[TestFixture]
public sealed class ObjectRightsGuidanceTests
{
    private const string ObjectRightsPath = "guidance/mcp/guides/operations/object-rights.md";

    // How far from a retired name a set-object-rights mention still makes the text read as that tool's argument.
    private const int SetObjectRightsContext = 300;

    // The boundary line. It names the first released clio that has both tools ("or later"), or, when the
    // article is published before that release, the last released clio that has neither ("newer than");
    // while drafting it may carry the placeholder that the publish gate in validate-pull-request.yml refuses.
    private static readonly Regex VersionBoundary = new(
        @"Version boundary: get-object-rights and set-object-rights require (?:clio (?:<[A-Z][A-Z0-9-]*TBD>|\d+(?:\.\d+){2,3}) or later\.|a clio release newer than \d+(?:\.\d+){2,3}[;.])",
        RegexOptions.Compiled);

    // A set-object-rights call written out with include-connected among its arguments, in MCP form (name=value)
    // or CLI form (--name, optionally with a value). Prose that merely names both is not a call.
    private static readonly Regex SetCallWithIncludeConnected = new(
        @"set-object-rights(?:\s+(?:[a-z-]+=\S+|--[a-z-]+(?:\s+[^\s-]\S*)?))*\s+(?:--)?include-connected\b",
        RegexOptions.Compiled | RegexOptions.IgnoreCase);

    // A guide named the way articles cite one another; the last character excludes trailing punctuation.
    private static readonly Regex CitedGuide = new(@"get-guidance name=([a-z0-9][a-z0-9.-]*[a-z0-9])",
        RegexOptions.Compiled);

    private static string Root()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "bundle-source.json")))
        {
            directory = directory.Parent;
        }
        return directory?.FullName ?? throw new DirectoryNotFoundException("Repository root not found.");
    }

    // Line breaks and indentation are layout, not content: a rule wrapped across lines is still the rule.
    private static string Normalized(string text) =>
        string.Join(" ", text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    private static bool IsObjectRightsArticle(string path) =>
        string.Equals(Path.GetFullPath(path), Path.GetFullPath(Path.Combine(Root(), ObjectRightsPath)),
            StringComparison.OrdinalIgnoreCase);

    // In the owning article any mention counts; elsewhere only one within reach of a set-object-rights mention,
    // so the same word in another tool's text is not taken for this tool's argument.
    private static bool NamesInSetObjectRightsContext(string text, string retired, bool ownerArticle) =>
        Regex.Matches(text, Regex.Escape(retired), RegexOptions.IgnoreCase).Any(match =>
        {
            if (ownerArticle)
            {
                return true;
            }
            int start = Math.Max(0, match.Index - SetObjectRightsContext);
            int end = Math.Min(text.Length, match.Index + match.Length + SetObjectRightsContext);
            return text[start..end].Contains("set-object-rights", StringComparison.OrdinalIgnoreCase);
        });

    [Test]
    [Description("object-rights states the refusal of a revoke that would leave no granting row, that a revoke never turns operation permissions off, and that the disable alone turns them off while keeping every row.")]
    public void ObjectRights_ShouldOwnTheNoGrantingRowRefusal()
    {
        // Arrange
        string guide = File.ReadAllText(Path.Combine(Root(), ObjectRightsPath));

        // Act
        string normalized = Normalized(guide);

        // Assert
        normalized.Should().Contain("no row that grants any operation is REFUSED",
            because: "the owning article must keep the refusal an agent relies on");
        normalized.Should().Contain("A revoke never turns operation permissions off",
            because: "the switch is never a side effect of a revoke");
        normalized.Should().Contain(
            "disable-operation-permissions alone turns operation permissions OFF and keeps every row exactly as it is",
            because: "the disable is its own call, and it keeps the rows' operations like the designer's switch");
    }

    [TestCase("Owns: the row priority rule of object operation permissions",
        TestName = "ObjectRights_ShouldStateWhichRulesItOwns")]
    [TestCase("HIGHEST MATCHING ROW", TestName = "ObjectRights_ShouldStateThePriorityRule")]
    [TestCase("a row with no operations is an explicit DENY",
        TestName = "ObjectRights_ShouldStateThatAClearedRowDenies")]
    [TestCase("External / portal users are therefore deny-by-default",
        TestName = "ObjectRights_ShouldStateThatExternalUsersAreDenyByDefault")]
    [TestCase("For EXTERNAL users it can WIDEN access",
        TestName = "ObjectRights_ShouldStateThatAnEnableCanWidenExternalAccess")]
    [TestCase("Before an enable you MUST name each such row to the developer",
        TestName = "ObjectRights_ShouldRequireNamingTheExternalRowsAnEnableRevives")]
    [TestCase("Internal roles holding the \"…any data\" system operations reach records whatever the object rows say.",
        TestName = "ObjectRights_ShouldStateThatTheAnyDataOperationsOverrideTheRows")]
    [TestCase("When several rows match, you MUST NOT pick one",
        TestName = "ObjectRights_ShouldForbidPickingAmongSeveralGranteeMatches")]
    [TestCase("clears the named operations on the grantee's row and KEEPS the row",
        TestName = "ObjectRights_ShouldStateThatARevokeKeepsTheRow")]
    [TestCase("the grant changes nothing for internal users",
        TestName = "ObjectRights_ShouldStateThatTheAllEmployeesRowShadowsAnInternalGrant")]
    [TestCase("A grant never reorders rows", TestName = "ObjectRights_ShouldStateThatAGrantNeverReordersRows")]
    [TestCase("grantee plus exactly ONE of position, above, remove-row — a call of its own",
        TestName = "ObjectRights_ShouldStateThatAMoveOrRemovalIsACallOfItsOwn")]
    [TestCase("you MUST NOT remove a row when the developer asked to take operations away",
        TestName = "ObjectRights_ShouldForbidRemovingARowForARevoke")]
    [TestCase("any operation they lose is a revoke of EXTERNAL access",
        TestName = "ObjectRights_ShouldStateThatAnExternalNarrowingIsARevokeOfExternalAccess")]
    [TestCase("grantee + exactly one of position, above, remove-row for a move or a removal",
        TestName = "ObjectRights_ShouldListTheLayoutArgumentsInTheArgsLine")]
    [TestCase("enable-operation-permissions; disable-operation-permissions; package (clio ",
        TestName = "ObjectRights_ShouldListThePackageArgumentInTheArgsLine")]
    [TestCase("A clio without them refuses those arguments as unknown: then move or remove the row in the Object permissions designer",
        TestName = "ObjectRights_ShouldFallBackToTheDesignerOnAClioWithoutTheLayoutArguments")]
    [TestCase("which can WIDEN their access", TestName = "ObjectRights_ShouldStateThatARemovalCanWidenAccess")]
    [TestCase("The preview and the result name that next matching row and the operations it gives",
        TestName = "ObjectRights_ShouldStateThatARemovalNamesTheDecidingRow")]
    [TestCase("removing the All employees row cuts off every internal user with no other row, except for the operations a \"…any data\" system operation still gives them",
        TestName = "ObjectRights_ShouldStateThatRemovingAllEmployeesCutsOffInternalUsers")]
    [TestCase("Removing the All external users row takes the object away from every portal user for whom that row was the deciding row and no other row grants it",
        TestName = "ObjectRights_ShouldQualifyWhichPortalUsersLoseAccessOnRemoval")]
    [TestCase("External roles are named as such", TestName = "ObjectRights_ShouldStateThatExternalRolesAreNamed")]
    [TestCase("a move or a removal changes the stored rows only (a removed row stays removed)",
        TestName = "ObjectRights_ShouldStateThatARemovalWhileOffIsStillSaved")]
    [TestCase("Refused, writing nothing: a grantee with no row, or with several rows; above naming a role with no row or several; a removal that would leave an administered object with no row that grants any operation; any of these arguments together with operations, revoke or a switch flag",
        TestName = "ObjectRights_ShouldListTheMoveAndRemoveRefusals")]
    [TestCase("renumbered 0..n-1", TestName = "ObjectRights_ShouldStateThatRowsAreRenumbered")]
    [TestCase("The other rows keep their relative order",
        TestName = "ObjectRights_ShouldStateThatOtherRowsKeepTheirRelativeOrder")]
    [TestCase("The preview and the result list every role whose operations change",
        TestName = "ObjectRights_ShouldStateThatEveryRoleWhoseAccessChangesIsListed")]
    [TestCase("ANY row that differs from the plan fails the call",
        TestName = "ObjectRights_ShouldStateThatAWholeListSaveFailsOnAnyDifference")]
    [TestCase("On Creatio 8.3.4 and later the change applies at once, also to a user who is already logged in (probed on 8.3.4 and 10.2.471, Evidence below)",
        TestName = "ObjectRights_ShouldBoundTheImmediateEffectToTheProbes")]
    [TestCase("before you report a narrowing as effective, check it in a session opened after the write",
        TestName = "ObjectRights_ShouldCheckANarrowingInAFreshSession")]
    [TestCase("A narrowing is proven only in a session opened after the write",
        TestName = "ObjectRights_ShouldVerifyANarrowingInAFreshSession")]
    [TestCase("If that user still sees the old access, logging in to the site again is the reliable way to apply it",
        TestName = "ObjectRights_ShouldOfferReLoginAsTheReliableFallback")]
    [TestCase("a Freedom UI list page already open as a non-admin user followed a row move in both directions without a reload",
        TestName = "ObjectRights_ShouldCiteTheOpenPageProbe")]
    [TestCase("if it still shows the old access, log in again before you conclude anything",
        TestName = "ObjectRights_ShouldVerifyAgainAfterAReLoginWhenTheOldAccessShows")]
    [TestCase("Prefer it whenever the goal is \"decide before role Y\" — do not compute a position for that",
        TestName = "ObjectRights_ShouldPreferAboveOverAComputedPosition")]
    [TestCase("There is no below", TestName = "ObjectRights_ShouldStateThatThereIsNoBelow")]
    [TestCase("ONE object per call", TestName = "ObjectRights_ShouldStateOneObjectPerCall")]
    [TestCase("nothing is granted by default", TestName = "ObjectRights_ShouldStateThatOperationsAreRequired")]
    [TestCase("a grant or revoke without it (or with a value that names no operation) is refused before any read or write",
        TestName = "ObjectRights_ShouldStateThatACallWithoutOperationsIsRefusedFirst")]
    [TestCase("REFUSED (nothing is written) unless enable-operation-permissions is passed",
        TestName = "ObjectRights_ShouldStateThatEnablingIsExplicit")]
    [TestCase("enable-operation-permissions goes with a grant or alone; disable-operation-permissions always goes alone",
        TestName = "ObjectRights_ShouldStateWhichCallEachTransitionFlagBelongsTo")]
    [TestCase("enable-operation-permissions alone turns operation permissions ON with the stored rows as they are",
        TestName = "ObjectRights_ShouldStateWhatAnEnableAloneDoes")]
    [TestCase("A switch call on a switch already in place reports no change",
        TestName = "ObjectRights_ShouldStateThatARepeatedSwitchCallChangesNothing")]
    [TestCase("You MUST name the object by schema name AND title",
        TestName = "ObjectRights_ShouldRequireNamingTheObjectBySchemaNameAndTitle")]
    [TestCase("you MUST NOT decide which object is meant: ask before reading or writing",
        TestName = "ObjectRights_ShouldForbidPickingAnObjectByAWordThatIsNotItsTitle")]
    [TestCase("Both tools show each object by its title next to its code",
        TestName = "ObjectRights_ShouldStateThatTheToolsShowTheTitleNextToTheCode")]
    [TestCase("set-object-rights refuses a title, naming the code it belongs to",
        TestName = "ObjectRights_ShouldStateThatAWriteRefusesATitle")]
    [TestCase("You MUST ask the developer in chat before every write",
        TestName = "ObjectRights_ShouldRequireAskingInChatBeforeEveryWrite")]
    [TestCase("an auto-approve mode skips that approval",
        TestName = "ObjectRights_ShouldStateThatTheHostApprovalIsNotTheDevelopersYes")]
    [TestCase("you MUST first call it with preview=true", TestName = "ObjectRights_ShouldPreviewBeforeAsking")]
    [TestCase("On the CLI the same rules hold: run it with --preview first, ask in chat",
        TestName = "ObjectRights_ShouldHoldTheCliToThePreviewAndAskRule")]
    [TestCase("When the role has NO row it lists every row",
        TestName = "ObjectRights_ShouldStateWhatTheReadShowsForARoleWithoutARow")]
    [TestCase("kept AS STORED", TestName = "ObjectRights_ShouldStateThatAStoredAllEmployeesRowIsKeptAsStored")]
    [TestCase("| stored rows but none for All employees | added below them with read/create/edit/delete",
        TestName = "ObjectRights_ShouldStateWhenAnEnableAddsAnAllEmployeesRow")]
    [TestCase("its new row gets exactly the named operations — no second row is added",
        TestName = "ObjectRights_ShouldStateWhatAGrantToAllEmployeesItselfDoes")]
    [TestCase("For an INTERNAL grantee, do not turn operation permissions on just to grant",
        TestName = "ObjectRights_ShouldNotEnableForAnInternalGranteeByDefault")]
    [TestCase("A revoke on an object that is NOT administered is REFUSED",
        TestName = "ObjectRights_ShouldStateThatARevokeOnANonAdministeredObjectIsRefused")]
    [TestCase("an access WIDENING", TestName = "ObjectRights_ShouldStateThatADisableWidensAccess")]
    [TestCase("Before a disable you MUST name to the developer each row of an external role that stops applying",
        TestName = "ObjectRights_ShouldRequireNamingTheExternalRowsADisableCloses")]
    [TestCase("Refused as well: a grantee with more than one row on the object",
        TestName = "ObjectRights_ShouldStateThatDuplicateRowsAreRefused")]
    [TestCase("saved, but NOT verified", TestName = "ObjectRights_ShouldStateThatAnUnverifiedSaveFails")]
    [TestCase("The save is sent once, with no automatic retry",
        TestName = "ObjectRights_ShouldStateThatTheSaveIsNotRetried")]
    [TestCase("It does NOT list lookups the object inherits",
        TestName = "ObjectRights_ShouldStateWhatTheConnectedListingLeavesOut")]
    [TestCase("You MUST NOT propose a security or system object",
        TestName = "ObjectRights_ShouldForbidProposingASecurityObject")]
    [TestCase("opens its WHOLE table to every external user",
        TestName = "ObjectRights_ShouldWarnThatAPortalLookupGrantOpensTheWholeTable")]
    [TestCase("`All employees` = `a29a3ba5-4b0d-de11-9a51-005056c00008`",
        TestName = "ObjectRights_ShouldOwnTheAllEmployeesId")]
    [TestCase("returns success with ZERO rows", TestName = "ObjectRights_ShouldStateThatADeniedReadIsNotAnError")]
    [TestCase("holds exactly the rows stored for the object, in priority order",
        TestName = "ObjectRights_ShouldStateWhatTheBindingHolds")]
    [TestCase("Without it the package of the object's schema is used",
        TestName = "ObjectRights_ShouldStateTheDefaultBindingPackage")]
    [TestCase("When that package is locked (a product object such as Contact or Account, an object of a locked app), the CurrentPackageId package is used instead; no other package is tried, and the call is refused only when the CurrentPackageId package is locked too",
        TestName = "ObjectRights_ShouldStateTheCurrentPackageFallbackForALockedObject")]
    [TestCase("A named package is never replaced",
        TestName = "ObjectRights_ShouldStateThatANamedPackageIsNeverReplaced")]
    [TestCase("its binding carries EVERY row stored for that object on this site",
        TestName = "ObjectRights_ShouldStateThatAProductObjectBindingCarriesEveryRow")]
    [TestCase("You MUST say this to the developer before the write, name the package the preview shows, and let the developer choose the package",
        TestName = "ObjectRights_ShouldRequireTellingTheDeveloperAboutAProductObjectBinding")]
    [TestCase("a missing or locked package is refused before any write, and the refusal names a package to use",
        TestName = "ObjectRights_ShouldStateThatALockedPackageIsRefusedFirst")]
    [TestCase("A preview does NOT fail on a refused package",
        TestName = "ObjectRights_ShouldStateThatAPreviewShowsARefusedPackage")]
    [TestCase("no second binding is written", TestName = "ObjectRights_ShouldStateThatNoSecondBindingIsWritten")]
    [TestCase("With package naming a different package the call is refused before any write, naming the package that holds the binding",
        TestName = "ObjectRights_ShouldStateThatAnOwnBindingElsewhereRefusesAnotherPackage")]
    [TestCase("Without package that package is the target: the binding is updated where it is",
        TestName = "ObjectRights_ShouldStateThatAnOwnBindingElsewhereIsTheDefaultTarget")]
    [TestCase("While the switch is OFF the bound rows decide nothing",
        TestName = "ObjectRights_ShouldStateThatBoundRowsNeedTheSwitch")]
    [TestCase("Package install adds and updates rows but never deletes them",
        TestName = "ObjectRights_ShouldStateThatInstallNeverDeletesRows")]
    [TestCase("revoke the role's operations instead of removing its row",
        TestName = "ObjectRights_ShouldPreferARevokeToWithdrawInstalledAccess")]
    [TestCase("When unbound-roles names roles, deal with them first; then, or when the list is empty or absent, run the same call again",
        TestName = "ObjectRights_ShouldStateHowToRepairAFailedBinding")]
    [TestCase("Never bind a built-in role, or a role another package carries, again",
        TestName = "ObjectRights_ShouldForbidBindingARoleThatAPackageCarries")]
    [TestCase("naming Id, Name, SysAdminUnitTypeValue, ParentRole, ConnectionType and Active",
        TestName = "ObjectRights_ShouldNameEveryColumnARoleBindingNeeds")]
    [TestCase("0 to 3, an organizational role: do not rely on a package",
        TestName = "ObjectRights_ShouldNotSendAnOrganizationalRoleToAPackage")]
    [TestCase("Uninstalling the package removes a role that it installed",
        TestName = "ObjectRights_ShouldStateThatUninstallRemovesTheRole")]
    [TestCase("After a failed remove-row the same call is refused",
        TestName = "ObjectRights_ShouldStateHowToRepairTheBindingAfterARemoval")]
    [TestCase("MUST: that export rewrites the package folders from the database and deletes on-disk items the database lacks",
        TestName = "ObjectRights_ShouldCarryTheDestructiveExportPrecondition")]
    [TestCase("were read from the Creatio core package-install source: treat them as the expected outcome. Installs show that the order is not certain",
        TestName = "ObjectRights_ShouldStateTheEvidenceOfTheInstallRules")]
    [Description("object-rights keeps each rule of the one-object, explicit-flag contract that an agent must weigh before a write; losing one of them in an edit turns the article back into the old contract.")]
    public void ObjectRights_ShouldStateTheContractRule(string rule)
    {
        // Arrange
        string guide = File.ReadAllText(Path.Combine(Root(), ObjectRightsPath));

        // Act
        string normalized = Normalized(guide);

        // Assert
        normalized.Should().Contain(rule, because: "the owning article must keep every rule of the tool contract");
    }

    [Test]
    [Description("object-rights declares its clio version boundary as a plain-text line that names both tools and carries either the placeholder the publish gate refuses or a released version, and the article holds no HTML comment: it is served as text/plain, so a comment reaches the agent verbatim and a boundary inside one is easy to miss.")]
    public void ObjectRights_ShouldDeclareItsClioVersionBoundary()
    {
        // Arrange
        string guide = File.ReadAllText(Path.Combine(Root(), ObjectRightsPath));

        // Act
        bool declared = VersionBoundary.IsMatch(Normalized(guide));

        // Assert
        declared.Should().BeTrue(
            because: "AGENTS.md requires guidance that names a clio tool to declare the clio version it needs, and an agent on an older clio must learn that neither tool exists");
        guide.Should().NotContain("<!--",
            because: "a text/plain article delivers an HTML comment verbatim, maintainer notes included");
    }

    [Test]
    [Description("Every get-guidance name the object-rights article cites is a guide the bundle declares, so the article never sends an agent to a topic that is not published: an unknown name returns only availableGuides.")]
    public void ObjectRights_ShouldCiteOnlyDeclaredGuides()
    {
        // Arrange
        string guide = File.ReadAllText(Path.Combine(Root(), ObjectRightsPath));
        using JsonDocument manifest = JsonDocument.Parse(File.ReadAllText(Path.Combine(Root(), "bundle-source.json")));
        HashSet<string> declared = manifest.RootElement.GetProperty("resources").EnumerateArray()
            .Select(resource => resource.GetProperty("itemId").GetString()!)
            .ToHashSet(StringComparer.Ordinal);

        // Act
        string[] cited = CitedGuide.Matches(guide).Select(match => match.Groups[1].Value).Distinct().ToArray();
        string[] undeclared = cited.Where(name => !declared.Contains(name)).ToArray();

        // Assert
        cited.Should().NotBeEmpty(because: "the article cites its sibling guides by name");
        undeclared.Should().BeEmpty(because: "a guide the bundle does not declare is not published");
    }

    // Every published body plus the bundle manifest, whose item descriptions agents read as well.
    private static IEnumerable<string> PublishedTexts() =>
        Directory.EnumerateFiles(Path.Combine(Root(), "guidance"), "*.md", SearchOption.AllDirectories)
            .Append(Path.Combine(Root(), "bundle-source.json"));

    [TestCase("confirmation-code")]
    [TestCase("connected-operations")]
    [TestCase("allow-security-object")]
    [Description("No guidance article and no bundle description names a retired set-object-rights argument where it reads as one: anywhere in object-rights, or elsewhere within reach of a set-object-rights mention. The tool refuses an unknown argument before any read or write, so an agent that follows such text fails every call; the same word in another tool's text is not this tool's argument.")]
    public void Guidance_ShouldNotNameARetiredSetObjectRightsArgument(string retired)
    {
        // Arrange
        IEnumerable<string> texts = PublishedTexts();

        // Act
        string[] naming = texts
            .Where(path => NamesInSetObjectRightsContext(Normalized(File.ReadAllText(path)), retired,
                ownerArticle: IsObjectRightsArticle(path)))
            .Select(path => Path.GetRelativePath(Root(), path))
            .ToArray();

        // Assert
        naming.Should().BeEmpty(because: $"'{retired}' is no longer a set-object-rights argument");
    }

    [TestCase("reaches users who are already logged in immediately")]
    [TestCase("reliably only after they log in again")]
    [TestCase("logged in again after the write")]
    [Description("object-rights keeps the probed rule for a logged-in user: a change applied at once in the probes, logging in again is the fallback for a user who still sees the old access, and only a narrowing is checked in a fresh session. It neither promises the effect unconditionally nor makes a re-login a required step after every change.")]
    public void ObjectRights_ShouldNotMisstateWhenAChangeReachesALoggedInUser(string retired)
    {
        // Arrange
        string guide = File.ReadAllText(Path.Combine(Root(), ObjectRightsPath));

        // Act
        string normalized = Normalized(guide);

        // Assert
        normalized.Should().NotContain(retired,
            because: "an unconditional promise hides a session that still has the old access, and a mandatory re-login after every change contradicts the probes");
    }

    [Test]
    [Description("The package binding boundary names the first clio release that binds the rows and takes the package argument — a gated placeholder until that release is tagged — and says what an older clio does.")]
    public void ObjectRights_ShouldStateTheVersionBoundaryOfPackageBinding()
    {
        // Arrange
        string guide = File.ReadAllText(Path.Combine(Root(), ObjectRightsPath));

        // Act
        string normalized = Normalized(guide);

        // Assert
        normalized.Should().MatchRegex(
            @"Binding the rows to a package \(the package argument and every rule under Package binding\) requires clio (<[A-Z][A-Z0-9-]*TBD>|\d+(\.\d+){3}) or later",
            because: "a released clio without the binding refuses package and binds nothing, so an agent must know the release that has it");
        normalized.Should().Contain("An older clio refuses package as unknown and binds nothing",
            because: "the agent must tell the developer the rights do not ship on an older clio");
    }

    [Test]
    [Description("The move/remove boundary names the first clio release with position, above and remove-row — a gated placeholder until that release is tagged — so replacing the placeholder with the released version touches only the article.")]
    public void ObjectRights_ShouldStateTheVersionBoundaryOfMoveAndRemove()
    {
        // Arrange
        string guide = File.ReadAllText(Path.Combine(Root(), ObjectRightsPath));

        // Act
        string normalized = Normalized(guide);

        // Assert
        normalized.Should().MatchRegex(
            @"Moving or removing a row \(position, above, remove-row\) requires clio (<[A-Z][A-Z0-9-]*TBD>|\d+(\.\d+){3}) or later",
            because: "an older clio refuses these arguments as unknown, so an agent must know the release that has them");
    }

    [TestCase("removing a role's row is done in the designer")]
    [TestCase("the designer sets the order")]
    [TestCase("moved ABOVE the All employees row in the Object permissions designer")]
    [TestCase("first (the designer)")]
    [Description("The designer-only wording for moving and removing a row stays retired: the layout call does both, and the designer remains only the fallback for a clio without the arguments.")]
    public void ObjectRights_ShouldNotSendMovesAndRemovalsToTheDesigner(string retired)
    {
        // Arrange
        string guide = File.ReadAllText(Path.Combine(Root(), ObjectRightsPath));

        // Act
        string normalized = Normalized(guide);

        // Assert
        normalized.Should().NotContain(retired,
            because: "set-object-rights now moves and removes a row; sending the agent to the designer would bring back the manual step");
    }

    [Test]
    [Description("No guidance text writes a set-object-rights call with include-connected among its arguments, even when the call wraps across lines: set changes one object per call and refuses the argument; include-connected belongs to get-object-rights only. Prose that names both, such as a negation, is not a call.")]
    public void Guidance_ShouldNotPassIncludeConnectedToSetObjectRights()
    {
        // Arrange
        IEnumerable<string> texts = PublishedTexts();

        // Act
        string[] offending = texts
            .SelectMany(path => SetCallWithIncludeConnected.Matches(Normalized(File.ReadAllText(path)))
                .Select(match => $"{Path.GetRelativePath(Root(), path)}: {match.Value}"))
            .ToArray();

        // Assert
        offending.Should().BeEmpty(because: "include-connected is an argument of get-object-rights, never of set-object-rights");
    }

    // What an agent does about the row order once a package is installed elsewhere. The platform can store the rows
    // in another order than the package carries and report success, and the highest matching row decides.
    [TestCase("Install can store the rows in another ORDER than the package carries and still report success",
        TestName = "ObjectRights_ShouldStateThatAnInstallCanChangeTheOrder")]
    [TestCase("After an install on another site (every install, an update included)",
        TestName = "ObjectRights_ShouldCheckTheOrderAfterEveryInstall")]
    [TestCase("You MUST compare the whole ordered list, not only whether the role can open the section",
        TestName = "ObjectRights_ShouldCompareTheWholeListAfterAnInstall")]
    [TestCase("run get-object-rights on the source site and on the target (it only reads)",
        TestName = "ObjectRights_ShouldReadBothSitesAfterAnInstall")]
    [TestCase("tell the developer or the target's administrator which rows moved and which role gains or loses access, and change nothing before they decide",
        TestName = "ObjectRights_ShouldReportAChangedOrderInsteadOfRepairingIt")]
    [TestCase("you MUST have the administrator's yes to its preview",
        TestName = "ObjectRights_ShouldNotRepairTheTargetWithoutTheAdministrator")]
    [TestCase("It also binds the rows to a package of that site, even without the package argument",
        TestName = "ObjectRights_ShouldStateThatARepairBindsTheRowsOnTheTarget")]
    [TestCase("when the app ships object rights, your final report MUST name this check and give the expected list per object",
        TestName = "ObjectRights_ShouldHandOverTheOrderCheck")]
    [TestCase("6. When the rows are bound to an app's package, put the order check and the expected rows in your final report",
        TestName = "ObjectRights_ShouldEndTheGrantFlowWithTheHandOver")]
    [TestCase("9. When the rows are bound to an app's package, put the order check and the expected rows in your final report",
        TestName = "ObjectRights_ShouldEndTheOneRoleRecipeWithTheHandOver")]
    [TestCase("The site got All employees above the app's role, and a user with that role read zero records. The cause is not established.",
        TestName = "ObjectRights_ShouldStateTheReproducedOrderChange")]
    [Description("object-rights tells the agent to compare the row order after every install of a package that carries object rights, to report a difference instead of repairing it, and to hand the check over with the expected rows, because somebody else usually installs the package.")]
    public void ObjectRights_ShouldStateTheOrderCheckAfterAnInstall(string rule)
    {
        // Arrange
        string guide = File.ReadAllText(Path.Combine(Root(), ObjectRightsPath));

        // Act
        string normalized = Normalized(guide);

        // Assert
        normalized.Should().Contain(rule,
            because: "an install can change the priority order silently, and the order decides who sees the records");
    }

    [Test]
    [Description("data-bindings, which an agent reads when it installs a package's data, points to object-rights for the order check instead of restating it.")]
    public void DataBindings_ShouldPointToTheOrderCheckAfterAnInstall()
    {
        // Arrange
        string guide = File.ReadAllText(Path.Combine(Root(), "guidance/mcp/guides/pages/data-bindings.md"));

        // Act
        string normalized = Normalized(guide);

        // Assert
        normalized.Should().Contain(
            "`get-guidance name=object-rights`, which also owns the MUST check of the rows' order after every package install that carries them",
            because: "an agent that installs a package may never open object-rights on its own");
    }

    // The recipe for "only role X may use the object", as an agent follows it step by step. Each line keeps one
    // decision the QA-045 run got wrong: a plain enabling grant left All employees with every operation above
    // the role, so the "HR advisers only" rule restricted nothing.
    [TestCase("## Make an object usable only by one role",
        TestName = "ObjectRights_ShouldOwnTheExclusiveRecipe")]
    [TestCase("exclusive (clio 8.1.0.172 or later)",
        TestName = "ObjectRights_ShouldListExclusiveWithItsVersionBoundary")]
    [TestCase("operations=read,create,edit,delete enable-operation-permissions=true exclusive=true preview=true",
        TestName = "ObjectRights_ShouldPreviewTheExclusiveGrant")]
    [TestCase("All employees is a29a3ba5-4b0d-de11-9a51-005056c00008",
        TestName = "ObjectRights_ShouldStateTheAllEmployeesIdInTheRecipe")]
    [TestCase("If the switch reads OFF while get-entity-schema-properties shows administrated-by-operations true, stop and report it to the developer; do not re-run the grant",
        TestName = "ObjectRights_ShouldStopAndReportASwitchMismatch")]
    [TestCase("A plain enabling grant restricts nothing",
        TestName = "ObjectRights_ShouldStateThatAPlainEnablingGrantRestrictsNothing")]
    [TestCase("is kept as a DENY row, not deleted",
        TestName = "ObjectRights_ShouldStateThatExclusiveKeepsOtherRowsAsDeny")]
    [TestCase("If the call fails because operation permissions read back OFF, stop and report it to the developer: the role's row may be saved while the object is not yet restricted. Do not re-run the grant or retry the switch alone.",
        TestName = "ObjectRights_ShouldStopAndReportASwitchThatReadsBackOff")]
    [TestCase("then decides EVERY operation for its members",
        TestName = "ObjectRights_ShouldStateThatTheExclusiveRowDecidesEveryOperation")]
    [TestCase("From clio 8.1.0.172 turning operation permissions on or off also saves the object's schema in the package the rows are bound to and publishes the configuration",
        TestName = "ObjectRights_ShouldStateThatTheSwitchIsStoredInTheSchema")]
    [TestCase("the running application may already hold the new value until its next reload; tell the developer exactly what the error says was and was not stored",
        TestName = "ObjectRights_ShouldStateThatAPartialSwitchStoreMayAlreadyApply")]
    [TestCase("On a clio older than 8.1.0.172",
        TestName = "ObjectRights_ShouldKeepTheManualExclusivePathForAnOlderClio")]
    [Description("object-rights carries the one-role recipe: exclusive with its version boundary, the preview call, the All employees id as text, the stop-and-report rule when the switch and the schema flag disagree, the warning that a plain enabling grant restricts nothing, and the manual path for an older clio.")]
    public void ObjectRights_ShouldStateTheExclusiveRecipeRule(string rule)
    {
        // Arrange
        string guide = File.ReadAllText(Path.Combine(Root(), ObjectRightsPath));

        // Act
        string normalized = Normalized(guide);

        // Assert
        normalized.Should().Contain(rule, because: "an agent restricting an object to one role follows this recipe");
    }
}
