using System.Text.RegularExpressions;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// <c>process-digest</c> is the ROUTING CARD of the process domain (ENG-102798): the build recipe in a few
/// lines, the D1/D2/D4 check and N1-N10 in short form, the buildable types, and a table naming the ONE article
/// per element. It replaces four owner articles for an ordinary build, and it owns no rule.
/// </summary>
/// <remarks>
/// <para>
/// Why a card and not a digest: the previous version (ENG-100155) restated the four owners block by block at
/// about 14 K, and CAADT runs read it ON TOP of the topic articles - guidance reads per test did not go down.
/// About 61% of a run's cost is the cache-read of its context, so every kilobyte read early is paid again on
/// every later request. The card earns its place only while it is small and sends the agent to the element
/// articles it needs, and nowhere else.
/// </para>
/// <para>
/// What this fixture proves: the card stays inside its budget; every article it routes to is one
/// <c>get-guidance</c> can serve; the few clauses it still restates are carried verbatim by their owner; its
/// buildable list and stop-word list agree with the owners; and every rule the 14 K digest used to restate is
/// still stated by its owner (<see cref="RulesHandedBackToTheirOwners"/>), so shrinking the card lost nothing.
/// Like every clause table in this suite these are TRIM ALARMS: they fail when a clause is reworded or dropped,
/// not when a contradiction is written around an intact one.
/// </para>
/// </remarks>
[TestFixture]
public sealed class ProcessDigestTests
{
    private const string DigestItemId = "process-digest";

    /// <summary>
    /// The card budget: 3 KiB of article text as clio writes it (JSON-escaped, UTF-8, relaxed encoder -
    /// <see cref="GuidanceInlineReplyBudgetTests.ArticleBytes"/>), so about 4.3 KB with the reply envelope. The
    /// 14 K digest this replaced was read on top of the articles it summarised; at this size it costs less than
    /// a fifth of one element article. Shrink by routing, never by dropping a condition that changes what the
    /// agent does: the rule stays with its owner, and <see cref="RulesHandedBackToTheirOwners"/> proves it does.
    /// </summary>
    private const int MaxCardBytes = 3_072;

    /// <summary>
    /// The articles the routing table must name: one per element or need an ordinary build meets, plus the
    /// entry for an edit. Written down, so a row dropped from the card fails instead of shrinking the table.
    /// </summary>
    private static readonly string[] RequiredRoutes =
    [
        "process-data-elements", "process-read-data", "process-add-data", "process-delete-data",
        "process-data-source-filters", "process-parameters", "process-formulas", "process-branch-conditions",
        "process-activity-result-branches", "process-perform-task", "process-task-performer",
        "process-send-email", "process-approval", "process-open-edit-page", "process-access-rights",
        "process-sub-process", "process-activity-connections", "process-script-task", "process-versions",
        "process-modeling", "process-preconfigured-page", "process-send-chat-message"
    ];

    /// <summary>
    /// Clauses the card still restates, carried VERBATIM (whitespace-collapsed) by both the card and the owner.
    /// </summary>
    private static readonly (string Owner, string Clause)[] RestatedClauses =
    [
        ("process-sub-process-when", "A request produces ONE process"),
        ("process-sub-process-when", "is built as asked"),
        ("process-sub-process-when", "Never restructure an existing process without being asked"),
        ("process-modeling", "ONE START PER TRIGGER"),
        ("process-modeling", "descriptor as the JSON object itself"),
        ("process-modeling", "key on the schema NAME"),
        ("process-naming", "`<prefix><Object>_<Action>`"),
        ("process-naming", "PascalCase plus a `Parameter` suffix"),
        ("process-naming", "LABEL EVERY CONDITIONAL AND DEFAULT ARM"),
        ("process-naming", "leave an ordinary continuation bare"),
        ("process-naming", "`get-schema-name-prefix`"),
        ("process-naming", "<= 60"),
        ("process-modeling", "`process-multi-start`"),
        ("process-element-catalog", "1.6.3.16"),
        ("process-element-catalog", "1.6.3.26"),
        ("process-element-catalog", "1.6.6.30"),
        ("process-modeling", "`CallUserTask`, `EmailUserTask`, `SendEmailUserTask`"),
        ("process-modeling", "`success: false`"),
        ("process-modeling", "STOP and ask the user before `install-process-builder`")
    ];

    /// <summary>
    /// Every rule the 14 K digest restated, as its OWNER words it in full. When the card was cut, each of these
    /// was checked against the owner and found there (one, the `changeAccessRights` alias, was only on the card
    /// and was added to <c>process-element-catalog</c>). Most are no longer on the card; some the card still
    /// states in SHORT form, and <see cref="RestatedClauses"/> pins that short form - these rows pin the full
    /// owner wording, which the short form does not. A row failing means an owner reworded or dropped a rule -
    /// update the row if the rule moved, never delete it to go green: the table's size is pinned exactly
    /// (<see cref="HandedBackRuleCount"/>), so a deleted row fails too.
    /// </summary>
    private const int HandedBackRuleCount = 108;

    private static readonly (string Owner, string Clause)[] RulesHandedBackToTheirOwners =
    [
        ("process-element-catalog", "`changeAccessRights`->ChangeAdminRightsUserTask"),
        ("process-sub-process-when", "D1 — the same work for EACH item of a set: multi-instance, do not ask"),
        ("process-sub-process-when", "D2 — the same fragment twice in the plan: one helper, do not ask"),
        ("process-sub-process-when", "D4 — two or more long phases: propose a split, and ask"),
        ("process-sub-process-when", "so an email to each contact of a set is D1 even when every contact gets the same text"),
        ("process-sub-process-when", "NOT D1 — work a set-based element does in one run, with no loop and no second process"),
        ("process-sub-process-when", "so a value computed from each record's own data is D1 again"),
        ("process-sub-process-when", "an Add data of Activity records is no substitute"),
        ("process-sub-process-when", "the same fragment of AT LEAST 3 elements at AT LEAST 2 places"),
        ("process-sub-process-when", "FIRST TRY A JOIN"),
        ("process-sub-process-when", "AND HOIST WHAT DOES NOT DEPEND ON THE BRANCH"),
        ("process-sub-process-when", "a lone task in an otherwise automatic flow is a step, not a phase"),
        ("process-sub-process-when", "SIZE WITHOUT PHASES: past about 30 elements"),
        ("process-sub-process-when", "is built as asked"),
        ("process-sub-process-when", "EXECUTION MODE — choose it, do not inherit it."),
        ("process-sub-process-when", "ORDER: create the helper FIRST, then the caller"),
        ("process-sub-process-when", "Never restructure an existing process without being asked"),
        ("process-sub-process-when", "D1 is the one exception, stated above: a requested change that is itself per-item."),
        ("process-sub-process-when", "An EXISTING process that repeats a fragment is left as it is"),
        ("process-sub-process-when", "EXISTING process: never propose restructuring one on your own, whatever its size."),
        // The Timer start element made `timerStart` buildable: the Events clause gained it, with its owner and the
        // contract gate and the confirmation it needs. The card itself does not list it (it stays off the card, as
        // `webService` does).
        ("process-element-catalog", "Events: `startEvent` (Simple start), `signalStart` (record signal: add/modify/delete), `timerStart` (schedule, only when the create contract names it; `process-timer-start` owns its `timer` block and the confirmation it needs), `endEvent`."),
        ("process-element-catalog", "(aliases `readData`->ReadDataUserTask, `changeData`->ChangeDataUserTask,"),
        ("process-access-rights", "(`changeAccessRights` / `ChangeAdminRightsUserTask`)"),
        ("process-element-catalog", "Send email: `sendEmail` (the Send email element / EmailTemplateUserTask) is BUILDABLE"),
        ("process-element-catalog", "Approval: `approval` (the Approval element / ApprovalUserTask) is BUILDABLE"),
        ("process-element-catalog", "Open edit page: `openEditPage` (the Open edit page element / OpenEditPageUserTask) is BUILDABLE"),
        ("process-element-catalog", "`preconfiguredPage` — Pre-configured page"),
        ("process-element-catalog", "`exclusiveGateway` (XOR) and `parallelGateway` (AND) ELEMENTS"),
        ("process-element-catalog", "`formulaTask` (Formula), from CrtProcessBuilder **1.6.3.16**. Below that version the type is refused outright, naming the ones it does build."),
        ("process-element-catalog", "`subProcess` (Sub-process), from CrtProcessBuilder **1.6.3.26**. Below that version the type is refused outright, naming the ones it does build."),
        ("process-element-catalog", "`scriptTask` (Script task), from CrtProcessBuilder **1.6.6.30**"),
        ("process-element-catalog", "SEVEN user tasks have their own dedicated build type and must NOT be built as a generic `userTask`"),
        ("process-element-catalog", "`flows[]` takes `kind` (`sequence` | `conditional` | `default`) and, on a conditional flow, its `condition`."),
        ("process-element-catalog", "`flows[].label` on the build path"),
        ("process-activity-result-branches", "A conditional flow carries its predicate in ONE OF TWO disjoint slots, and the flow's SOURCE decides which"),
        ("process-activity-result-branches", "Among the elements clio can BUILD, five do: Perform task, Open edit page, Pre-configured page, Approval and Call Creatio.ai"),
        ("process-element-catalog", "Routing between the three page elements (Open edit page, Pre-configured page, Auto-generated page) is owned by `process-open-edit-page` — read its ROUTING section before choosing"),
        ("process-element-catalog-details", "`{body, and exactly ONE of resultProcessParameter | elementName + elementParameter}`"),
        ("process-element-catalog-details", "BOTH the body and a target are required when the element is created"),
        ("process-element-catalog-details", "`body` is the SAME dialect as a flow condition (`process-formulas` owns the vocabulary)"),
        ("process-element-catalog-details", "parameter may be referenced by NAME — `[#Amount#]`"),
        ("process-element-catalog", "DESTRUCTIVE — count the matching records, name the object and what the filter selects, and get an explicit yes BEFORE you build it"),
        ("process-access-rights", "and every grantee with its operations and level, and get an explicit yes before building"),
        ("process-element-catalog", "UNSUPPORTED through `create-business-process`"),
        // The timer start left this list when it became buildable, and the intermediate events did when the five
        // kinds of process-intermediate-events became buildable; the message start left it last,
        // and the custom-signal start and the event sub-process stay on it.
        ("process-element-catalog", "the INCLUSIVE and EVENT-BASED gateway elements, User dialog and Auto-generated page (REFUSED), custom-signal start, event sub-processes, boundary and non-interrupting events, and reading one COLUMN"),
        ("process-element-catalog", "reading one COLUMN out of a read COLLECTION's items"),
        ("process-element-catalog", "NOT in a build descriptor: the \"Connected to\" links of an Activity a task creates."),
        ("process-element-catalog", "`useBackgroundMode` on any element that OFFERS it"),
        ("process-element-catalog", "Custom user-task compile rule"),
        ("process-naming", "Process `caption`: SENTENCE CASE"),
        ("process-naming", "so never hard-code `Usr`"),
        ("process-naming", "Add the package name only to break a real collision"),
        ("process-naming", "NO autonumber, NO random suffix, NO GUID fragment"),
        ("process-naming", "A process meant to be CALLED as a sub-process ends its code with `SubProcess`"),
        ("process-naming", "`elements[].caption`: ALWAYS set one explicitly on EVERY element"),
        ("process-naming", "Sentence case, <= 60 characters"),
        ("process-naming", "VERB FIRST"),
        ("process-naming", "the TRIGGER or the OUTCOME, a noun phrase"),
        ("process-naming", "Keep a gateway caption to TWO lines (~44 characters)"),
        ("process-naming", "DERIVE the code from the element's own `caption`"),
        ("process-naming", "`a`, `an`, `the`, `is`, `are`, `was`, `were`, `be`, `been`, `has`, `have`, `had`"),
        ("process-naming", "treat every punctuation mark as a WORD BOUNDARY"),
        ("process-naming", "Do not pad a code with the element's type name either"),
        ("process-naming", "a `signalStart` is `<Trigger>Signal` (`AccountAddedSignal`), a `startEvent` is `<Reason>Start` (`OnboardingRequestedStart`), an end event is `End<Reason>`"),
        ("process-naming", "\"Account is added\" -> `AccountAddedSignal`"),
        ("process-naming", "An element code MUST NOT contradict the element's RUNTIME type"),
        ("process-naming", "The `UserTask` postfix belongs to a user-task SCHEMA you author, NEVER to an element code"),
        ("process-naming", "never rename them"),
        ("process-naming", "Codes are STABLE"),
        ("process-naming", "Never derive a code from the clock, a GUID, a counter"),
        ("process-naming", "LABEL EVERY CONDITIONAL AND DEFAULT ARM, and leave an ordinary continuation bare"),
        ("process-naming", "Name the OUTCOME in the reader's language, never the condition"),
        ("process-naming", "A label of roughly 20 characters"),
        ("process-naming", "an EMPTY `label` CLEARS a designer's caption"),
        ("process-modeling", "ONE START PER TRIGGER the process must react to"),
        ("process-modeling", "the SIMPLE (manual) start only once"),
        ("process-modeling", "CrtProcessBuilder 1.6.2.24 or later on the environment AND clio 8.1.0.131 or later"),
        ("process-modeling-details", "needs CrtProcessBuilder 1.6.2.24 or later on the environment AND clio 8.1.0.131 or later; below either floor the second start is still refused"),
        ("process-modeling", "(recommended) `validate-process-graph(graph)` -> fix every error-severity finding."),
        ("process-modeling", "RETIRED schemas (`CallUserTask`, `EmailUserTask`, `SendEmailUserTask`) as equal peers with no marker"),
        ("process-modeling", "always key on the schema NAME, never on a caption"),
        ("process-modeling", "resolved with ONE `get-target-package` call"),
        ("process-modeling", "Never guess one from `list-packages`"),
        ("process-modeling", "On `success: false` relay its error and ask; never substitute a package."),
        ("process-modeling", "Pass the descriptor as the JSON object itself"),
        ("process-modeling", "an output you can map FROM has `isOutput:true`"),
        ("process-modeling", "An OPTIONAL field the request did not mention stays OUT of the descriptor"),
        ("process-modeling", "BUSINESS decision the request did not make - who approves, who performs, whom to notify - ASK"),
        ("process-modeling", "Do NOT run `compile-creatio` to"),
        ("process-modeling", "unless its save WARNED it cannot run until compiled (a `scriptTask`; then pass `process-name`)"),
        ("process-modeling", "read status back with `describe-business-process mode=full`"),
        ("process-modeling", "On a file-design-mode (FSD) stand a built process is NOT runtime-active until it is loaded FS->DB and published"),
        ("process-modeling", "\"name\": \"UsrAccount_Onboard\", \"caption\": \"Account onboarding\""),
        ("process-modeling", "it is `name`, not `id`"),
        ("process-modeling", "Read it BEFORE editing or launching ANY existing process."),
        ("process-modeling", "ALWAYS `describe-business-process mode=full` first. Confirm the edit from the write's own digest"),
        ("process-modeling", "You MUST read `isActiveVersion` from the describe output before ANY modify"),
        ("process-modeling", "offer `modify-business-process-as-new-version`"),
        ("process-modeling", "re-describe by `activeVersionSchemaUId`"),
        ("process-modeling", "The modify path runs NO structural validation"),
        ("process-modeling", "`removeElement` also CASCADES"),
        ("process-modeling", "Add the bridging `addFlow` in the same operations array"),
        ("process-modeling", "`removeFlow` takes `source` and `target` ONLY — MUST strip `kind` and `condition` first"),
        ("process-modeling", "the refusal ABORTS THE WHOLE atomic BATCH"),
        ("process-modeling", "`setFlow` re-draw the WHOLE diagram"),
        ("process-modeling", "prefer additive edits, do not remove or rewire"),
        ("process-modeling", "a target retarget clears the record filter"),
        ("process-modeling", "a supplied `add`/`remove` REPLACES that whole collection")
    ];

    [Test]
    [Description("The card stays a card: its text, as clio serves it, is under 3 KB.")]
    public void TheCard_ShouldStayWithinItsBudget()
    {
        // Arrange
        string text = ReadCard(ProcessGuideSet.FindRepositoryRoot());

        // Act
        int card = GuidanceInlineReplyBudgetTests.ArticleBytes(text);
        int reply = GuidanceInlineReplyBudgetTests.ReplyBytes(text);
        TestContext.WriteLine($"{DigestItemId}: {card:N0} bytes of card, about {reply:N0} bytes of reply");

        // Assert
        card.Should().BeLessThanOrEqualTo(MaxCardBytes,
            because: $"every build reads the card first and pays for it on every later request; at {card:N0} "
                + "bytes it is turning back into a digest. Route to the owner instead of restating it");
    }

    [Test]
    [Description("Every article the card names is one get-guidance can serve, and the routing table names every required route.")]
    public void EveryArticleTheCardRoutesTo_ShouldBeADeclaredGuide()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();
        string text = ReadCard(repositoryRoot);
        HashSet<string> declared = ProcessGuideSet.DeclaredItemIds(repositoryRoot);

        // Act
        string table = Regex.Match(text, @"^== Articles ==\s*$(?<rows>.+)\z",
            RegexOptions.Multiline | RegexOptions.Singleline).Groups["rows"].Value;
        string[] missing = [.. RequiredRoutes.Where(id => !table.Contains($"`{id}`", StringComparison.Ordinal))];
        string[] undeclared = [.. Regex.Matches(text, @"`(?<id>process-[a-z-]+)`")
            .Select(match => match.Groups["id"].Value)
            .Distinct()
            .Where(id => !declared.Contains(id))];

        // Assert
        missing.Should().BeEmpty(
            because: "the routing table is what the card is for: an element it does not route sends the agent "
                + "back to the owners the card replaces. Missing: " + string.Join(", ", missing));
        undeclared.Should().BeEmpty(
            because: "the card sends the agent to these names with get-guidance, and an undeclared one answers "
                + "with availableGuides instead of the rule - another request paid for nothing. Found: "
                + string.Join(", ", undeclared));
    }

    [Test]
    [Description("Every clause the card restates is still carried verbatim by both the card and its owner.")]
    public void EveryRestatedClause_ShouldStillBeCarriedByTheCardAndItsOwner()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();
        string card = Collapsed(repositoryRoot, DigestItemId);

        // Act
        string[] drifted = [.. RestatedClauses
            .Where(row => !card.Contains(Collapse(row.Clause), StringComparison.Ordinal)
                || !Collapsed(repositoryRoot, row.Owner).Contains(Collapse(row.Clause), StringComparison.Ordinal))
            .Select(row => $"{row.Owner}: \"{row.Clause}\"")];

        // Assert
        drifted.Should().BeEmpty(
            because: "the card restates these for an agent that will NOT open the owner; a clause reworded on "
                + "one side is a rule the card now states differently. Change BOTH in the same pull request "
                + "(CONTRIBUTING, 'The process digest'). Drifted: " + string.Join("; ", drifted));
    }

    [Test]
    [Description("Every rule the card stopped restating is still stated by the article that owns it.")]
    public void EveryRuleTheCardHandedBack_ShouldStillBeStatedByItsOwner()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();

        // Act
        string[] lost = [.. RulesHandedBackToTheirOwners
            .Where(row => !Collapsed(repositoryRoot, row.Owner).Contains(Collapse(row.Clause), StringComparison.Ordinal))
            .Select(row => $"{row.Owner}: \"{row.Clause}\"")];

        // Assert
        RulesHandedBackToTheirOwners.Should().HaveCount(HandedBackRuleCount,
            because: "the table is the inventory of what the 14 K digest restated: a row deleted to go green "
                + "unpins a rule silently. Update a row whose rule moved; change the count only with a row added");
        lost.Should().BeEmpty(
            because: "the card now sends the agent to the owner for these rules, so an owner that drops or "
                + "rewords one loses it from the whole guide set. Lost: " + string.Join("; ", lost));
    }

    [Test]
    [Description("Every type the card lists as buildable is on the buildable list of process-element-catalog and not on its UNSUPPORTED list.")]
    public void EveryTypeTheCardListsAsBuildable_ShouldBeBuildableInTheCatalog()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();
        string card = Collapsed(repositoryRoot, DigestItemId);
        string catalog = Collapsed(repositoryRoot, "process-element-catalog");
        string buildableSection = Regex.Match(catalog,
            @"== What you can build today \(create-business-process\) ==(?<list>.+?)NOT yet buildable").Groups["list"].Value;
        // A type counts as buildable only where the section DEFINES it - `type` (Caption), `alias`->Schema,
        // `type` — Caption, `userTask` referencing, or the last of an enumeration - never where the prose
        // merely mentions it (NOTE `autoGeneratedPage`'s `Buttons`, a REFUSED type).
        HashSet<string> buildable = [.. Regex.Matches(buildableSection,
                @"`(?<type>[a-z][A-Za-z]+)`(?= \(| —|->| referencing|\.)")
            .Select(match => match.Groups["type"].Value)];
        string unsupported = Regex.Match(catalog, @"NOT yet buildable(?<list>.+?)== Building from a data-id")
            .Groups["list"].Value;
        string typeList = Regex.Match(card, @"Types \(else `process-element-catalog`\):(?<list>.+?)== Names").Groups["list"].Value;

        // Act
        string[] types = [.. Regex.Matches(typeList.Replace("(never as a userTask)", string.Empty), @"[a-z][A-Za-z]+")
            .Select(match => match.Value)
            .Where(type => !TypeListProse.Contains(type))
            .Distinct()];
        string[] notBuildable = [.. types.Where(type => !buildable.Contains(type))];
        string[] unsupportedToo = [.. types.Where(type => unsupported.Contains($"`{type}`", StringComparison.Ordinal))];

        // Assert
        buildable.Should().Contain(["startEvent", "endEvent", "userTask", "readData", "preconfiguredPage"],
            because: "anti-vacuity: the catalog defines what builds today");
        buildable.Should().NotContain("autoGeneratedPage",
            because: "the section mentions the REFUSED Auto-generated page by its type name; a mention is not a definition");
        types.Should().HaveCountGreaterThanOrEqualTo(15, because: "anti-vacuity: the card lists what builds today");
        unsupported.Should().NotBeEmpty(because: "anti-vacuity: the catalog lists what does not build");
        notBuildable.Should().BeEmpty(
            because: "the card stands in for the catalog's buildable list, so a type only the card lists is one "
                + "nobody owns. Not on the catalog's list: " + string.Join(", ", notBuildable));
        unsupportedToo.Should().BeEmpty(
            because: "an agent reading the card alone would build a type its owner refuses. Found: "
                + string.Join(", ", unsupportedToo));
    }

    [Test]
    [Description("The N5 drop-word list on the card is exactly the list process-naming owns.")]
    public void TheCardsDropWordList_ShouldEqualTheOwners()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();
        string card = Collapsed(repositoryRoot, DigestItemId);
        string naming = Collapsed(repositoryRoot, "process-naming");

        // Act
        string[] onCard = Regex.Match(card, @"minus only (?<list>[a-z/]+);").Groups["list"].Value
            .Split('/', StringSplitOptions.RemoveEmptyEntries);
        string[] owned = [.. Regex.Matches(
                Regex.Match(naming, @"drop ONLY these words: (?<list>.+?)\. That list").Groups["list"].Value,
                @"`(?<word>[a-z]+)`")
            .Select(match => match.Groups["word"].Value)];

        // Assert
        owned.Should().NotBeEmpty(because: "anti-vacuity: process-naming N5 owns an exhaustive drop-word list");
        onCard.Should().Equal(owned,
            because: "N5 derives every element code from its caption, and the list is EXHAUSTIVE: a word the card "
                + "adds or omits changes the code an agent derives without opening process-naming");
    }

    [Test]
    [Description("The types the card says never to build as a userTask are exactly the FIVE the catalog gives a dedicated build type.")]
    public void TheCardsDedicatedTypes_ShouldEqualTheCatalogsFive()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();
        string card = Collapsed(repositoryRoot, DigestItemId);
        string catalog = Collapsed(repositoryRoot, "process-element-catalog");

        // Act
        string[] onCard = [.. Regex.Match(card, @";(?<list>[^;]+)\(never as a userTask\)").Groups["list"].Value
            .Split(' ', StringSplitOptions.RemoveEmptyEntries).Order(StringComparer.Ordinal)];
        string[] owned = [.. Regex.Matches(
                Regex.Match(catalog, @"SEVEN user tasks have their own dedicated build type(?<rest>.+?)\)\s*-")
                    .Groups["rest"].Value,
                "`type:\"(?<type>[A-Za-z]+)\"`")
            .Select(match => match.Groups["type"].Value)
            .Order(StringComparer.Ordinal)];

        // Assert
        owned.Should().HaveCount(5, because: "anti-vacuity: the catalog names FIVE dedicated build types for its SEVEN user tasks (the three Process file tasks share one)");
        onCard.Should().Equal(owned,
            because: "a dedicated type built as a generic userTask is refused or builds an element that fails at "
                + "run time, and the card is the only place an ordinary build reads the list");
    }

    [Test]
    [Description("The element articles' naming banner sends a build to the card's Names block, and to process-naming only to relabel.")]
    public void TheNamingBanners_ShouldNotInviteReadingTheOwnerDuringABuild()
    {
        // Arrange
        string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();
        (string ItemId, string Text)[] articles = [.. Declared(repositoryRoot)
            .Select(article => (article.ItemId, Text: Collapsed(repositoryRoot, article.ItemId)))];

        // Act
        string[] banners = [.. articles.Where(article => article.Text.Contains("Naming anything here?", StringComparison.Ordinal))
            .Select(article => article.ItemId)];
        string[] withoutTheLimit = [.. articles
            .Where(article => banners.Contains(article.ItemId))
            .Where(article => !article.Text.Contains(
                "for a build, name from the Names block of `process-digest`, its summary. Open `process-naming` only to relabel something that already exists or to settle a name collision.",
                StringComparison.Ordinal))
            .Select(article => article.ItemId)];
        string[] inviting = [.. articles
            .Where(article => article.Text.Contains("any rule the card does not spell out", StringComparison.OrdinalIgnoreCase)
                || (article.ItemId != "process-naming"
                    && InvitationToName.IsMatch(article.Text)))
            .Select(article => article.ItemId)];

        // Assert
        banners.Should().HaveCountGreaterThanOrEqualTo(5, because: "anti-vacuity: five element articles carry the banner");
        withoutTheLimit.Should().BeEmpty(
            because: "the card's N1-N10 summary is what a build names from; a banner that sends a build on to the "
                + "owner costs every run another ~17 KB. Found: " + string.Join(", ", withoutTheLimit));
        inviting.Should().BeEmpty(
            because: "'any rule the card does not spell out' is an open invitation to read process-naming during "
                + "a build. Found: " + string.Join(", ", inviting));
    }

    /// <summary>The words of the card's Types line that are prose, not type names.</summary>
    private static readonly HashSet<string> TypeListProse = ["userTaskName", "or", "alias", "type"];

    /// <summary>
    /// "Read it BEFORE you name anything", with anything between - a parenthetical such as "(or its summary
    /// in `process-digest`)" must not hide the invitation.
    /// </summary>
    private static readonly Regex InvitationToName = new(@"\bread it\b[^.]{0,120}?\bbefore you name anything",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

    private static readonly Dictionary<string, ProcessGuideSet.Article[]> DeclaredByRoot = [];

    private static readonly Dictionary<(string Root, string ItemId), string> CollapsedByItem = [];

    private static string ReadCard(string repositoryRoot) => Owner(repositoryRoot, DigestItemId);

    /// <summary>The manifest's process articles, parsed once per repository root.</summary>
    private static ProcessGuideSet.Article[] Declared(string repositoryRoot)
    {
        lock (DeclaredByRoot)
        {
            if (!DeclaredByRoot.TryGetValue(repositoryRoot, out ProcessGuideSet.Article[]? declared))
            {
                declared = ProcessGuideSet.Declared(repositoryRoot);
                DeclaredByRoot[repositoryRoot] = declared;
            }
            return declared;
        }
    }

    private static string Owner(string repositoryRoot, string itemId) =>
        ProcessGuideSet.Read(repositoryRoot, Declared(repositoryRoot)
            .Single(article => article.ItemId == itemId).SourcePath);

    /// <summary>An article's whitespace-collapsed text, read and collapsed once per item.</summary>
    private static string Collapsed(string repositoryRoot, string itemId)
    {
        lock (CollapsedByItem)
        {
            if (!CollapsedByItem.TryGetValue((repositoryRoot, itemId), out string? text))
            {
                text = Collapse(Owner(repositoryRoot, itemId));
                CollapsedByItem[(repositoryRoot, itemId)] = text;
            }
            return text;
        }
    }

    private static string Collapse(string text) => Regex.Replace(text, @"\s+", " ").Trim();
}
