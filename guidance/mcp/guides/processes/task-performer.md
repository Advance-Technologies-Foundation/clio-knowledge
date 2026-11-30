clio MCP process-task-performer guide — who performs a Perform task

Part of the process guide set. A build starts at `process-digest`; open `process-modeling` only when
the card or this article sends you there.
This article is the authoritative owner of "Who performs the task?" for a Perform task element: the two
layers it can be answered on, the element-level `performer` block that is the ONLY way to assign work to
a TEAM, the OwnerId parameter for one named person, which sources each layer accepts and which it
refuses, and what happens when neither layer is set. `process-perform-task` owns the element itself, its
parameter table and what the runtime writes back.
Split out of `process-perform-task` because that article had no response-budget headroom left, and
because "who does this" is a decision of its own -- it is asked in the request ("assign it to the sales
department") rather than discovered while filling in a parameter table.

== "Who performs the task?" has TWO layers ==
Picking the right layer is the whole game.
LAYER 1 — the element-level `performer` block (ships from CrtProcessBuilder 1.3.1.1, the same version
story as the ActivityCategory row in `process-perform-task`). Set it on the performTask element in
create/addElement, or in place via setElement's
`elementUpdate.performer`: { "type": "user"|"manager"|"role", "contact"?, "role"?, "showPage"? }.
* type "role" is THE way to assign to a TEAM: pass a role name or record id in `role`. The created
  Activity carries the role in its own OwnerRole column and its Owner stays EMPTY — the claim model:
  every user of the role sees the task, whoever takes and completes it is recorded. Do not read the
  empty Owner back as "unassigned". The role is CHECKED TO EXIST on either route, against the same role
  set the designer's picker offers — so a typo'd name, an invented Guid and a USER's own SysAdminUnit id
  are refused instead of stored (a user is not a role; for one person use type "user"), and so is a name
  that matches MORE THAN ONE role - a name cannot say which group performs the task, so pass the id. Look
  the role up on the environment rather than guessing an id.
* type "manager" resolves the contact's MANAGER at RUN time (default contact = the process starter); when
  the contact's employee record has no manager the process raises an error at run time — say so when the
  org data may be incomplete.
* type "user" with `contact` is the single-person form: pass a bare Contact record Guid (checked to exist,
  and stored as the encoding the designer produces) or a formula like [#SysVariable.CurrentUserContact#];
  an omitted contact defaults to the process starter.
* `contact` for user or manager (this article owns these forms; the same rules serve Send email manual mode's
  `email.performer`, Pre-configured page and Open edit page) takes a contact id, [#SysVariable.CurrentUserContact#],
  the [#Lookup.<object>.<record>#] describe returns (kept as written), or (CrtProcessBuilder 1.6.6.140+)
  [#ParameterName#] / [#Element.Output#] (.Column too), expanded by name like a flow condition; on create an
  element it names must be declared earlier in `elements[]`. Each must yield a Contact id. Any other text is left
  to the platform's check, whose refusal (1.6.6.140+) lists the accepted forms.
* `showPage` omitted defaults to false for manager/role (designer parity — a role activity has no single
  performer to open the page for) and stays untouched for user.
* describe `element=<name>` reads the block back top-level on the element (`performer`: type + the stored formula +
  roleDisplay) and it is re-appliable verbatim. This ELEMENT-LEVEL block is REFUSED on any element other
  than performTask — the retired CallUserTask by name (its runtime IGNORES the assignment). A sendEmail
  element has its own `email.performer`, which is a different field and is not refused.
LAYER 2 — the OwnerId parameter (Lookup -> Contact), for a SPECIFIC PERSON only. Five working ways:
* a bare Contact record Guid in `value` — the Guid must be an EXISTING Contact record: an id of another
  entity (a ROLE id is the classic mistake) is REFUSED naming the reference object, because before this
  guard it persisted as a well-formed ConstValue referencing nothing at run time;
* a process parameter: create it with `typeFromElement` + `typeFromElementParameter: "OwnerId"` so the types
  are guaranteed compatible, then map it in;
* another element's Contact/Guid output parameter;
* a Contact column of a record another element READ — "the contact's owner" — with `sourceColumn`:
  `sourceElement: "ReadContact"`, `sourceElementParameter: "ResultEntity"`, `sourceColumn: "Owner"`
  (`process-data-elements` owns the source, its refusals and when a clio offers it);
* `expression: "[#SysVariable.CurrentUserContact#]"` for "whoever started the process".
A Lookup -> SysAdminUnit PARAMETER source is likewise REJECTED (incompatible reference object).
A team is NEVER routed through OwnerId -- LAYER 1's `performer` block with type "role" is the only
route to one. Each Layer-2 source above states its own refusal, and `process-parameters` owns the
reference-object rule they turn on. Those refusals read the MAPPING, so an id that is only a role AT
RUN TIME -- in the `typeFromElement` parameter recommended above, or in an `expression` result -- meets
none of them, and whether anything downstream checks it is unverified here (searched, not proven
absent). Check the id against Contact yourself before mapping it.
Leaving both layers unset is NOT an unassigned task — at run time the task silently falls to the current
user's contact (whoever started the process). There is no "nobody" state; omitting the performer is a choice.
