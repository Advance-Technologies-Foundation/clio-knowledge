using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using FluentAssertions;
using NUnit.Framework;

namespace Clio.Knowledge.Bundle.Tests;

/// <summary>
/// Pins the ENG-95979 send-email guidance: the auto-mode mandatory-field checklist, the missing-body
/// runtime trap, the build-time sender resolution contract kept apart from the run-time missing-sender
/// failure, and the ranked recipient sources with the advise-against-literals rule.
/// </summary>
[TestFixture]
public sealed class SendEmailGuidanceTests
{
    private const string Article = "guidance/mcp/guides/processes/send-email.md";
    private const string TemplateArticle = "guidance/mcp/guides/processes/send-email-template.md";

    /// <summary>ENG-100156 moved the evidence behind the Send email rules into this article.</summary>
    private const string DetailsArticle = "guidance/mcp/guides/processes/send-email-details.md";

    /// <summary>The custom-body macros, split out of the entry article under the inline reply budget.</summary>
    private const string BodyArticle = "guidance/mcp/guides/processes/send-email-body.md";

    /// <summary>The owner of the performer contact forms the Send email manual mode shares.</summary>
    private const string PerformerArticle = "guidance/mcp/guides/processes/task-performer.md";

    /// <summary>The owner of the 2048-character bound and of where it applies again after names expand.</summary>
    private const string FormulasArticle = "guidance/mcp/guides/processes/formulas.md";

    [Test]
    [Description("Auto mode teaches all four mandatory fields and the missing-body trap that build and describe both miss.")]
    public void Guide_ShouldKeepAutoModeChecklistAndMissingBodyTrap()
    {
        string guide = ReadGuide();

        guide.Should().Contain("treat `sender`, `to`, `subject` and `body` as MANDATORY",
            because: "an agent that omits any of the four ships an element that builds green and dies at run "
                + "time, so the authoring rule must name all four explicitly (ENG-95979 AC)");
        guide.Should().Contain("Localizable template not found for record",
            because: "the missing-body run failure is only recognizable by its error text — build and describe "
                + "both report success, so the string is the agent's one anchor (reported on ENG-95979)");
        guide.Should().Contain("`hasBody:false` is the ONLY trace",
            because: "describe does not fail on a missing body; reading hasBody back is the only pre-run check "
                + "an agent can make");
        guide.Should().Contain("only an OMITTED one slips through",
            because: "an explicitly empty body IS rejected at build (SendEmailApplier), and stating the "
                + "asymmetry stops an agent from concluding the build validates body presence");
    }

    [Test]
    [Description("Sender's build-time resolution failure stays separate from the evidenced missing-sender run-time failure.")]
    public void Guide_ShouldKeepMalformedSenderApartFromMissingSender()
    {
        string guide = ReadGuide();

        guide.Should().Contain("no MailboxSyncSettings record has sender email",
            because: "a [#SysSettings.<Code>#] sender falls into address resolution and fails the build with "
                + "this text (SendEmailApplier.ApplySender, CrtProcessBuilder sources, read 2026-09-01) — the "
                + "guide must quote what the agent will actually see");
        guide.Should().Contain("a MISSING sender saves and fails the RUN",
            because: "the section also carries the RND-T26743/T26744-evidenced claim that a missing sender is "
                + "not a save-time error; without the missing-vs-malformed split the two claims read as a "
                + "contradiction");
        guide.Should().Contain("missing one as a save-time error",
            because: "the pre-existing evidenced rule (do NOT report a missing sender as a save-time error) "
                + "must survive the ENG-95979 edit rather than be overwritten by the build-time claim");
        guide.Should().Contain("NOT usable for `sender`",
            because: "the recipient ranking prefers a system setting, and without the explicit sender "
                + "exemption an agent would apply rung one to the one field whose build rejects it");
    }

    [Test]
    [Description("Recipient sources are ranked, and a user-supplied literal address gets a push-back with the ranked alternatives.")]
    public void Guide_ShouldRankRecipientSourcesAndAdviseAgainstLiterals()
    {
        string guide = ReadGuide();

        guide.Should().Contain("RANK RECIPIENT SOURCES for `to`/`cc`/`bcc`",
            because: "the ENG-95979 AC asks for an explicit ranking, not the previous prose-only preference");
        guide.Should().Contain("a CONSTANT address LAST",
            because: "the constant is the one source that silently keeps mailing an old destination, so the "
                + "ranking must place it last by name");
        guide.Should().Contain("ADVISE AGAINST storing it and offer the ranked alternatives",
            because: "when the user supplies a literal like hr@company.com the agent must push back with the "
                + "alternatives rather than silently storing the literal (ENG-95979 AC)");
    }

    [Test]
    [Description("Sender gets the same ranked-source discipline as recipients: discover configured mailboxes, reuse before creating, state the reason.")]
    public void Guide_ShouldApplyRankingDisciplineToSender()
    {
        string guide = ReadGuide();

        guide.Should().Contain("SENDER DISCIPLINE",
            because: "the ENG-95979 AC ranks sources for sender as well as to/cc/bcc; without a sender-specific "
                + "rule an agent lands on a mailbox record as a build side-effect and never reasons about WHICH");
        guide.Should().Contain("is NOT an instruction to create one",
            because: "the manual test on ENG-95979 (2026-09-04) saw an agent create a second mailbox for a literal "
                + "sender without checking the one it had configured minutes earlier — discovery and reuse must "
                + "come before creation");
        guide.Should().Contain("ONLY as the LAST rung",
            because: "creating a MailboxSyncSettings record is the sender-side twin of a hard-coded recipient and "
                + "must be the ranked last resort, taken only after the user confirms a distinct identity");
        guide.Should().Contain("the build checks only `SenderEmailAddress`",
            because: "a bare record satisfies the build without guaranteeing delivery, so an agent that creates "
                + "one must say what the tool did and did not set up (SendEmailApplier.ApplySender)");
    }

    private static string ReadGuide() =>
        ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), Article);

    private static string ReadTemplateGuide() =>
        ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), TemplateArticle);

    /// <summary>
    /// Whitespace-normalised, case-insensitive claim matching (the ChangeAccessRightsGuidanceTests technique): a
    /// hard wrap or a copy-edit must not turn a negative guard green, and the match is reported when it fails.
    /// </summary>
    private static void ShouldNotClaim(string text, string pattern, string subject, string because)
    {
        Match match = Regex.Match(Regex.Replace(text, @"\s+", " "), pattern, RegexOptions.IgnoreCase);
        match.Success.Should().BeFalse(
            because: $"{subject}: {because}" + (match.Success ? $" - found: '{match.Value}'" : string.Empty));
    }

	[Test]
	[Description("Template mode (ENG-95986) has its own owner article: the contract anchor with its CrtProcessBuilder floor, the messageSource switch and the templateEntity shape, the refusals, the object requirement, the subject override and the choose-or-ask rule are pinned there; the entry article routes to it by name.")]
	public void TemplateGuide_ShouldOwnTemplateMode_AndTheEntryShouldRouteToIt()
	{
		string template = ReadTemplateGuide();
		string entry = ReadGuide();

		template.Should().Contain("Part of the process guide set.",
			because: "set membership is declared by this literal token, and the entry-index guard binds only to declared articles carrying it");
		template.Should().Contain("== Template message (messageSource \"template\") ==",
			because: "the mode has its own owner SECTION heading, not a run-in paragraph — the split seam the size budget asked for");
		Match floor = Regex.Match(template, @"TEMPLATE MODE \(CrtProcessBuilder ([0-9]+[.][0-9]+[.][0-9]+[.][0-9]+) or newer\)");
		floor.Success.Should().BeTrue(because: "the template contract declares the four-part CrtProcessBuilder version it is gated on (AGENTS.md compatibility rule)");
		new System.Version(floor.Groups[1].Value).Should().BeGreaterThanOrEqualTo(new System.Version("1.6.2.1"),
			because: "1.6.2.1 is the first archive that carries the mode; an older number would tell an agent on it that the tool serves templates");
		template.Should().Contain("`template` and `body`/`bodyFormat` in one block\n  are REFUSED",
			because: "one element carries one message; an agent that sends both gets a build refusal it must be able to predict");
		template.Should().Contain("more than one email template is named",
			because: "an ambiguous template name is refused rather than resolved by precedence, and the agent must recognise the text");
		template.Should().Contain("`templateEntity` is REQUIRED",
			because: "an object-bound template without a macro source renders every macro empty; the refusal is the agent's cue to bind a record");
		template.Should().Contain("33 of the 38 templates have NO object",
			because: "on a stock environment most templates cannot be personalized, and an agent must check before promising it");
		template.Should().Contain("ASK the user which template to use",
			because: "the stored value is an id, so a guessed template is undetectable afterwards - asking is the rule (ENG-96034 AC 4 mirrored)");
		template.Should().Contain("SUBJECT is an OVERRIDE in template mode",
			because: "omitting the subject sends the template's own; an agent that always sends one silently overrides every template");
		template.Should().Contain("CHANGING the template on an element that already\n  carries one",
			because: "the server clears an override on a template SWAP too, as the designer's card does - an agent told only about mode switches would expect the old subject to survive and never see that it was sent for the new template");
		template.Should().Contain("send `subject: \"\"`",
			because: "the way BACK to a template's own subject has to be stated, or a stored override reads as permanent");
		template.Should().Contain("A `subject`\n  sent ALONE never changes the mode",
			because: "the pre-fix server flipped a template element to custom on a subject-only update; the guide must state the fixed behaviour");
		template.Should().Contain("`templateObject` (OMITTED when none",
			because: "clio's describe serializer drops null fields, so the read-back must be described in the shape the agent actually sees");
		entry.Should().Contain("\"messageSource\"?: \"custom\"|\"template\"",
			because: "the entry article keeps the whole email-block contract, including the mode switch (AC-1)");
		entry.Should().Contain("TEMPLATE MODE is owned by `process-send-email-template`",
			because: "the entry routes to the owner by NAME (CONTRIBUTING: cite sibling articles by name across a split)");
		entry.Should().Contain("`useBackgroundMode` is an element-level field outside the `email`",
			because: "AC-7 asks for the mode-independence of the other fields to be stated, and useBackgroundMode is not part of the email contract at all");
	}

	[Test]
	[Description("The superseded 'templates are not supported' claim is gone from EVERY declared process article and every manifest description, in any of the three wordings that shipped — matched whitespace-insensitively so a reflow cannot hide a regression (AC-8 / refinement R-5).")]
	public void NoProcessArticleOrManifestDescription_ShouldClaimTemplatesAreUnsupported()
	{
		string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();
		const string pattern = @"(email\s+)?templates\s+are\s+not\s+supported|no\s+email\s+templates|custom[- ]message\s+(mode\s+)?only";

		foreach (ProcessGuideSet.Article article in ProcessGuideSet.Declared(repositoryRoot))
		{
			ShouldNotClaim(ProcessGuideSet.Read(repositoryRoot, article.SourcePath), pattern, article.ItemId,
				because: "ENG-95986 ships the template message mode; the old claim in any article would make an agent refuse a request the tool now serves");
		}
		using JsonDocument manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(repositoryRoot, "bundle-source.json")));
		foreach (JsonElement resource in manifest.RootElement.GetProperty("resources").EnumerateArray())
		{
			string description = resource.TryGetProperty("description", out JsonElement value) ? value.GetString() ?? string.Empty : string.Empty;
			ShouldNotClaim(description, pattern, resource.GetProperty("itemId").GetString() ?? "?",
				because: "a manifest description is what an MCP client shows an agent choosing which guide to read");
		}
	}

	[Test]
	[Description("The missing-message trap keeps its error text, is explained from the platform's mode dispatch, and describes the read-back in the WIRE shape clio emits: the mode and template keys are omitted, not null.")]
	public void Guide_ShouldExplainTheMissingMessageTrapFromTheModeDispatch()
	{
		string guide = ReadGuide();
		// The mechanism moved to the details article with ENG-100156; the checklist that names the trap stayed.
		string details = ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), DetailsArticle);

		details.Should().Contain("RUNS in TEMPLATE mode with no template",
			because: "an unset BodyTemplateType reads as 0, which is the template provider - the mechanism behind the run-time text (CrtProcessDesigner 7.8.0 sources, 2026-09-09)");
		guide.Should().Contain("`messageSource` and `template` are OMITTED from\n  the read-back (clio's describe has always dropped null fields",
			because: "clio's describe serializer uses WhenWritingNull, so an agent never sees messageSource:null; the check must name the absence");
		ShouldNotClaim(guide, @"messageSource\s*:\s*null", "process-send-email",
			because: "describing a null key the agent will never see sends it looking for the wrong signal");
		foreach (string text in new[] { guide, details }) {
			ShouldNotClaim(text, @"subject-only element points at a body template that does not exist", "process-send-email",
				because: "that explanation attributed the template provider's text to a custom-message element and was wrong");
			ShouldNotClaim(text, @"which cannot produce it", "process-send-email",
				because: "only the no-mode run was observed; the custom-provider corollary is stated as unsupported by the sources, not as a verified fact");
		}
	}

	[Test]
	[Description("Manual mode keeps the sender optional, says what an omitted one produces (an empty From the performer fills before sending), cites its evidence inline, and still tells the agent to set a sender when the email must leave from a fixed mailbox.")]
	public void Guide_ShouldKeepTheManualModeSenderOptional_WithItsEvidence()
	{
		// Arrange
		string guide = Regex.Replace(ReadGuide(), @"\s+", " ");

		// Act
		const string rule = "In `mode:\"manual\"` `sender` is optional, as in the designer: without one the prepared email activity has an empty From and the performer picks a mailbox before Send";
		const string evidence = "(CrtProcessDesigner 7.8.0 source: manual mode copies the element's sender to the activity as is; observed on a test stand, 2026-10-30)";
		const string fixedMailbox = "Set `sender` in manual mode too when the email must leave from a fixed mailbox.";

		// Assert
		guide.Should().Contain(rule,
			because: "the designer validates Sender only in auto mode, so an agent must not refuse or invent a sender for a manual email the user left without one");
		guide.Should().Contain(evidence,
			because: "a behavioral claim names its evidence: the designer source that copies the sender as is, and the stand run that saw the empty From");
		guide.Should().Contain(fixedMailbox,
			because: "optional is not irrelevant: a manual email that must leave from one mailbox still needs the sender set");
	}

	[Test]
	[Description("The guide says what ignoreErrors does and does not prevent (a run with no usable sender fails; a 'to' that resolves to no address skips the whole send; a send failure through a configured mailbox is covered), names the addMapping route that replaces a recipient in place, says a plain mapping keeps the type while a record macro or id types the recipient Lookup, and gives the fixed-contact forms that repair a designer-retyped recipient.")]
	public void Guide_ShouldStateIgnoreErrorsLimits_AndRecipientReplacement()
	{
		// Arrange
		string guide = Regex.Replace(ReadGuide(), @"\s+", " ");
		string details = Regex.Replace(
			ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), DetailsArticle), @"\s+", " ");

		// Act
		const string ignoreErrors = "`ignoreErrors:true` does NOT prevent that failure: with no usable sender (none set, or one naming no mailbox) the run still fails (measured 2026-11-04).";
		const string legacyBranch = "Only the legacy SMTP branch (feature `OldEmailIntegration` or `OldEmailSend` on) honours it with no sender set (CrtProcessDesigner 7.8.0 source).";
		const string noAddress = "It does skip the send when `to` resolves to no address at run time - nothing is sent then, cc/bcc included (measured with no recipient at all)";
		const string mailboxFailure = "a send failure through a configured mailbox.";
		const string replace = "To REPLACE a wrong recipient, `addMapping` onto its parameter (`Recipient<N>` / `CopyRecipient<N>` / `BlindCopyRecipient<N>`, named by describe) with the new source: it changes in place.";
		const string runReads = "The run reads a Lookup recipient as its contact's (or account's) email and any other type as literal address text (CrtProcessDesigner 7.8.0 source).";
		const string keepsType = "A plain mapping keeps the parameter's type, so map a source of the same kind (describe's `type`, `referenceSchema`).";
		const string fixedContact = "A contact id kept as a constant is retyped to text by the next designer save, and the run then takes the id as an address (measured 2026-11-04). So for a fixed contact map `expression: \"[#Lookup.<Contact UId>.<id>#]\"` or, onto a recipient that references Contact, the bare id: from 1.6.6.140 either repairs a designer-retyped recipient.";
		const string recordTypesLookup = "From 1.6.6.140, on to, cc and bcc alike, exactly one `[#Lookup.<object>.<record>#]` macro (mapped with `addMapping`, or sent as an `email.to`/`cc`/`bcc` `expression`, no `referenceSchema` needed) or a bare record id mapped onto a recipient that references an object ends as a Lookup recipient of that object, the record checked to exist; one the line already holds that way is left as it is.";
		const string refusals = "REFUSED, naming the route to use: a record id as an `email.to`/`cc`/`bcc` `value` (unless the line holds it) or mapped onto a recipient with no reference object. Refused too: a macro of another object than the recipient's reference or `referenceSchema`.";
		const string warning = "A recipient holding a constant id, or a record formula while not Lookup, gets an end-of-request warning naming the repair (only for elements the request touched).";
		const string noRemoval = "There is NO removal path THROUGH THIS TOOL.";

		// Assert
		guide.Should().Contain("It does not cover building the message: an empty single-File attachment fails the run with it on (measured 2026-11-04).",
			because: "two isolated agents guessed that ignoreErrors hides an empty single-File attachment, and a stand run failed with it on");
		guide.Should().Contain(ignoreErrors,
			because: "agents told users that ignoreErrors keeps the process alive, and a stand run with no usable sender failed with it on");
		guide.Should().Contain(legacyBranch,
			because: "the measured failure is the current email integration's; the designer source's legacy SMTP branch swallows the no-sender failure when ignoreErrors is on");
		guide.Should().Contain(noAddress,
			because: "the run returns before sending when the To line resolves to no address, so cc and bcc are not sent either; only the no-recipient case was measured");
		guide.Should().Contain(mailboxFailure,
			because: "the designer source swallows a send failure through a configured mailbox when ignoreErrors is on, the one send-time case it does cover");
		guide.Should().NotContain("It does skip an empty recipient list",
			because: "the skip turns on the To line resolving to no address at run time, not on an empty recipient list");
		guide.Should().NotContain("a wrong recipient cannot be replaced or removed through `modify`",
			because: "addMapping onto an existing recipient replaces it in place, measured on a stand");
		guide.Should().Contain(replace,
			because: "the email block only appends recipients, so the replacement route must be named where the append rule is stated");
		guide.Should().Contain(runReads,
			because: "the run resolves only a Lookup recipient to a record's email; a stand run mailed a text recipient's contact id as a literal address");
		guide.Should().Contain(keepsType,
			because: "a plain mapping onto a recipient keeps its type, so a source of another kind is read the wrong way at run time");
		guide.Should().NotContain("The parameter keeps its type",
			because: "from 1.6.6.140 a record macro or a bare id mapped onto a recipient types it Lookup, so a blanket keeps-its-type rule is wrong");
		details.Should().Contain(fixedContact,
			because: "a stand run after a designer save sent the bare contact id as a literal address, while the Lookup expression survived the save and resolved; from 1.6.6.140 either form retypes the recipient Lookup");
		details.Should().Contain(recordTypesLookup,
			because: "the package types a recipient Lookup to the record's object on both routes and checks the record, and leaves a recipient it already holds that way untouched");
		details.Should().Contain(refusals,
			because: "a record id stored as text is mailed as the id itself, and a macro of another object is looked up in the wrong one, so the package refuses both");
		details.Should().Contain(warning,
			because: "the end-of-request check reports a recipient that will mail a record id as literal text, and only for elements the request reached");
		guide.Should().Contain("For a FIXED contact map `expression: \"[#Lookup.<Contact UId>.<id>#]\"`: a contact id kept as a constant is retyped to text by the next designer save and mailed as an address. How a record macro or a bare id types a recipient Lookup (from 1.6.6.140), what is refused, and the end-of-request repair warning: `process-send-email-details`.",
			because: "the entry keeps the fixed-contact form and points at the article that owns the 1.6.6.140 typing rules, their refusals and the repair warning");
		guide.Should().Contain(noRemoval,
			because: "only the designer removes a recipient; an agent must route a removal request there instead of inventing a tool path");
	}

	[Test]
	[Description("The performer contact forms have ONE owner, process-task-performer: it states the forms, the by-name expansion, the declaration-order rule, the Contact-id requirement and the platform's refusal; the Send email article points there instead of restating them, and the formula article bounds an expanded contact again.")]
	public void PerformerContactForms_ShouldBeOwnedByTaskPerformer()
	{
		// Arrange
		string repositoryRoot = ProcessGuideSet.FindRepositoryRoot();
		string owner = Regex.Replace(ProcessGuideSet.Read(repositoryRoot, PerformerArticle), @"\s+", " ");
		string guide = Regex.Replace(ReadGuide(), @"\s+", " ");
		string formulas = Regex.Replace(ProcessGuideSet.Read(repositoryRoot, FormulasArticle), @"\s+", " ");

		// Act
		const string forms = "`contact` for user or manager (this article owns these forms; the same rules serve Send email manual mode's `email.performer`, Pre-configured page and Open edit page) takes a contact id, [#SysVariable.CurrentUserContact#], the [#Lookup.<object>.<record>#] describe returns (kept as written), or (CrtProcessBuilder 1.6.6.140+) [#ParameterName#] / [#Element.Output#] (.Column too), expanded by name like a flow condition;";
		const string declaredEarlier = "on create an element it names must be declared earlier in `elements[]`. Each must yield a Contact id.";
		const string platformCheck = "Any other text is left to the platform's check, whose refusal (1.6.6.140+) lists the accepted forms.";
		const string pointer = "`performer.contact` takes the forms `process-task-performer` owns for a Perform task's `contact`";

		// Assert
		owner.Should().Contain(forms,
			because: "a process-parameter performer written by name was refused by the platform before the package expanded it, and the Lookup form describe returns is re-sent as written");
		owner.Should().Contain(declaredEarlier,
			because: "on create the package refuses a performer contact that reads an element declared later, which would otherwise run with an empty performer");
		owner.Should().Contain(platformCheck,
			because: "the package leaves any other text to the platform's pre-save gate, which appends the accepted forms to its refusal");
		guide.Should().Contain(pointer,
			because: "the Send email article routes the shared contact forms to their owner rather than restating them");
		guide.Should().NotContain("expanded by name like a flow condition",
			because: "one rule has one owner (AGENTS.md); a second copy in the Send email article drifts from process-task-performer");
		formulas.Should().Contain("in a condition, a Formula body or (1.6.6.140+) a performer contact, again after names expand.",
			because: "the package bounds an expanded performer contact again, as it bounds a condition and a Formula body, so a short by-name contact can still be refused for length");
	}

	[Test]
	[Description("A custom-body macro's value goes into the HTML as is, for every type including Rich text: the entry article states it with its evidence and the advice to encode user text, and the details article keeps the send-time path behind it.")]
	public void Guide_ShouldSayABodyMacroValueIsInsertedUnescaped()
	{
		// Arrange
		string entry = Regex.Replace(ReadGuide(), @"\s+", " ");
		string guide = Regex.Replace(
			ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), BodyArticle), @"\s+", " ");
		string details = Regex.Replace(
			ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), DetailsArticle), @"\s+", " ");

		// Act
		const string rule = "A macro's value goes into the HTML AS IS, NOT HTML-escaped, whatever its type (Rich text escapes nothing either)";
		const string evidence = "(CrtProcessDesigner 7.8.0 and Terrasoft.Core source, read 2026-11-25)";
		const string encode = "So encode text that must show literally before it reaches the parameter, e.g. with `System.Net.WebUtility.HtmlEncode`";
		const string replacement = "`ProcessEmailUserTaskMacrosHelper.ReplaceMacros` swaps the whole `<img data-value=…>` token for that string with `string.Replace`";
		const string noTextTypeEncodes = "only the Date and Time types override it, so no text type encodes its value, Rich text included";

		// Assert
		entry.Should().Contain("read `process-send-email-body` FIRST: a lookup column mails a record Id, a value goes in NOT HTML-escaped",
			because: "the entry article sends a body author to the article that owns the macros, naming the rules it holds");
		guide.Should().Contain(rule,
			because: "the article said only that the body is HTML and a parameter is inserted whole, so agents guessed whether <br> in a Text value renders and switched to a Rich text parameter to be safe");
		guide.Should().Contain(evidence,
			because: "a behavioral claim names its evidence and when it was read (AGENTS.md)");
		guide.Should().Contain(encode,
			because: "markup or a stray < or & in user-supplied text reaches the sent email as HTML unless the process encodes it first");
		details.Should().Contain(replacement,
			because: "the send-time replacement splices the value into the body without encoding, which is the mechanism behind the rule (CrtProcessDesigner 7.8.0)");
		details.Should().Contain(noTextTypeEncodes,
			because: "Terrasoft.Core DataValueType.GetDisplayValue is value.ToString() for every text type, so changing the parameter type cannot change the outcome");
	}

	[Test]
	[Description("An empty custom-body macro value is not substituted, and the send mode decides what replaces it: auto mails a blank, manual shows the macro's caption on yellow. The entry article states it with its evidence and the advice for a value that can be empty; the details article keeps the source path and the stand run behind it.")]
	public void Guide_ShouldSayWhatAnEmptyBodyMacroValueBecomesInEachSendMode()
	{
		// Arrange
		string entry = Regex.Replace(ReadGuide(), @"\s+", " ");
		string guide = Regex.Replace(
			ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), BodyArticle), @"\s+", " ");
		string details = Regex.Replace(
			ProcessGuideSet.Read(ProcessGuideSet.FindRepositoryRoot(), DetailsArticle), @"\s+", " ");

		// Act
		const string rule = "AUTO drops it and mails a blank, with no error or warning; MANUAL puts the macro's caption on a yellow background (`[#Links#]` for a parameter captioned Links) into the email the performer opens";
		const string evidence = "(CrtProcessDesigner 7.8.0 source and a stand run, 2026-11-25)";
		const string advice = "So give a parameter that can be empty a fallback text in the step that sets it, or route around the email with a gateway.";
		const string mechanism = "`ProcessEmailUserTaskMacrosWorker.Proceed` starts each macro from `GetDefaultMacrosValue`";
		const string standRun = "auto stored `Links=;` and `Notes=;`";

		// Assert
		entry.Should().Contain("an empty value mails a blank (auto) or the macro's caption (manual)",
			because: "the entry article names the empty-value rule where it points at its owner");
		guide.Should().Contain(rule,
			because: "the article was silent on empty values, so an agent assumed a blank in every mode and read a manual email's leftover [#Links#] as a hand-typed macro");
		guide.Should().Contain(evidence,
			because: "a behavioral claim names its evidence and when it was read (AGENTS.md)");
		guide.Should().Contain(advice,
			because: "nothing at build or run time reports an empty value, so the process has to supply the fallback itself");
		details.Should().Contain(mechanism,
			because: "the worker's per-mode default is the mechanism behind the rule (CrtProcessDesigner 7.8.0)");
		details.Should().Contain(standRun,
			because: "the auto-mode blank is a measured result, not only a reading of the source");
		ShouldNotClaim(guide, @"as in template mode[^.]{0,120}literal", "process-send-email-body",
			"the template-mode literal comes from another code path, and an auto email with a custom body mails a blank instead");
		ShouldNotClaim(entry, @"as in template mode[^.]{0,120}literal", "process-send-email",
			"the template-mode literal comes from another code path, and an auto email with a custom body mails a blank instead");
	}

}
