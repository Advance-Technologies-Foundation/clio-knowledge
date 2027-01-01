clio MCP object-rights guide

Owns: the row priority rule of object operation permissions; the set-object-rights rules for a grant, a
revoke, a move or a removal of a role's row, and turning operation permissions on or off; the package
binding set-object-rights writes so the rows ship with the app (the package argument); the check of the row
order after a package install; and the list → ask → grant flow for an object and its lookups.

Manage OBJECT operation permissions — who may read/create/edit/delete ANY record of an entity (the
SysEntitySchemaOperationRight / "Object permissions" layer) — for ANY role, with two tools, NOT with
hand-written ESQ into the rights tables:
- get-object-rights — read the rows of an object's operation permissions. Read-only.
- set-object-rights — grant or revoke operations for ONE role on ONE object, move or remove that role's
  row, or turn the object's operation permissions on or off. DESTRUCTIVE: it writes in one call, with no
  publish step. On Creatio 8.3.4 and later the change applies at once, also to a user who is already logged
  in (probed on 8.3.4 and 10.2.471, Evidence below). If that user still sees the old
  access, logging in to the site again is the reliable way to apply it, and before you report a narrowing
  as effective, check it in a session opened after the write.

Version boundary: get-object-rights and set-object-rights require a clio release newer than 8.1.0.137;
clio 8.1.0.137 and earlier have neither tool. On such a clio, change object permissions in the Object
permissions designer instead. Moving or removing a row (position, above, remove-row) requires clio
8.1.0.147 or later. A clio without them refuses those arguments as unknown: then move or remove
the row in the Object permissions designer. Binding the rows to a package (the package argument and
every rule under Package binding) requires clio 8.1.0.148 or later. An older clio refuses package as
unknown and binds nothing: the rights stay on this site only, so tell the developer they do not ship
with the app. The site-change, package-binding and unbound-roles fields and the preview's check of roles in no
package require clio 8.1.0.175 or later; resolve-only of create-data-binding-db requires 8.1.0.174 or
later. On an older clio
the error text alone says that the rights are saved and not bound; read the role with execute-esq on
SysAdminUnit and check that no user or other role has its name before you bind it.

Access to ONE specific record (or dashboard) is a different layer — `get-guidance name=record-rights`. The
"Use record permissions" switch and the object's DEFAULT record rules (which rights a new record gets) are
`get-guidance name=default-record-rights`; from the clio version named there, get-object-rights reports them
too, after the operation rows.

grantee is a SysAdminUnit id (a role or user id). Names are NOT unique — resolve a name to its id
yourself (e.g. execute-esq on SysAdminUnit by Name); the tools take the id. When several rows match,
you MUST NOT pick one: show each candidate's id, name and type, ask the developer which one is meant, and
name the chosen id and type in the preview you show. Fixed platform roles:
`All employees` = `a29a3ba5-4b0d-de11-9a51-005056c00008` (every internal user is in it) and
`All external users` = `720b771c-e7a7-4f31-9cfb-52cd21c3739f` (the external / portal audience).

entity-schema-name is the object's SCHEMA name (its code). The word a developer uses for an object can be
its title or its schema name, and the two can differ: the object titled "Feature" can be schema
Specification, while schema Feature is titled "Creatio functionality". Both tools show each object by its
title next to its code — 'Creatio functionality' (Feature) — and the code always wins: get-object-rights
reads an object by its title only when no object has that code (several objects with the title are
refused, listed by title and code), and set-object-rights refuses a title, naming the code it belongs to.
find-entity-schema matches schema names only; get-entity-schema-properties shows an object's title. You
MUST name the object by schema name AND title in what you show the developer — 'Creatio functionality'
(Feature) — and when the developer's word is not exactly that object's title, you MUST NOT decide which
object is meant: ask before reading or writing, because the same word can be another object's title.

## How the platform decides — read this before any write
- The rows are a PRIORITY LIST, not a union of flags. Position 0 is the highest. A user who is in several
  roles gets the operations of the HIGHEST MATCHING ROW, and that row decides per row, not per operation:
  a row with read only DENIES create/edit/delete to its members even when a lower row grants them. So:
  - a row with no operations is an explicit DENY for its members, not "nothing";
  - a row below a broader role can be shadowed: with `[0] All employees: read` and
    `[1] Sales managers: read/create/edit`, a sales manager can still only read;
  - removing a row lets the next matching row decide, which can WIDEN access.
- The "Use operation permissions" switch. While an object is NOT administered by operation permissions,
  company employees have full access (the rows are ignored), EXTERNAL users have NO access, and technical
  users follow the rows. External / portal users are therefore deny-by-default: they reach an object only
  through an explicit grant.
- Turning the switch ON makes the rows decide for every role, and rows stored earlier (kept while the
  switch was off) come back and decide again. For INTERNAL users that narrows access: they keep only what
  the rows give them. For EXTERNAL users it can WIDEN access: every stored row that grants an external
  role (All external users, another portal role, a portal user) starts to apply. Before an enable you
  MUST name each such row to the developer.
- Internal roles holding the "…any data" system operations reach records whatever the object rows say.

Evidence: the priority rule is Creatio Academy's (a user in several roles gets the permissions of the
highest role in the list). It was reproduced per row as a non-admin internal user on a Creatio 8.3.4 stand
(2026-09-29), with the switch rules as the designer states them, a denied read returning zero rows, and the
change reaching that user's DataService session at once. On Creatio 10.2.471 (.NET Framework, MSSQL,
2026-10-30) a Freedom UI list page already open as a non-admin user followed a row move in both directions
without a reload: create and delete became available after a widening and were blocked again after a
narrowing. Logging in again is the fallback when a user still sees the old access, not a step every
change needs.

## get-object-rights
Args: entity-schema-name (required), grantee (optional), include-connected (optional).
- Lists the rows in priority order, each with its [position], and states the priority rule. Per object
  it reports one of: administered, with the rows; administered with NO rows (only holders of the "…any
  data" system operations reach it); or NOT administered — then it lists EVERY row that would start to
  decide if operation permissions were turned on, and says when an enable would add an All employees row.
- For an object with no stored rows the read itself shows `[0] All employees: read/create/edit/delete`.
  That row is synthesized by the service, not stored; an enable stores it.
- With grantee it shows that role's row and the rows ABOVE it: for a user who is also in one of those
  roles, those rows decide first. When the role has NO row it lists every row: a new row goes below all
  of them.
- include-connected also reads the object's OWN lookup objects. It does NOT list lookups the object
  inherits (CreatedBy/ModifiedBy → Contact and the like), detail (child) objects, or their lookups — read
  those by name. Security and system objects — SysAdmin*, SysUser*, SysSchema*, SysPackage*, SysSettings*,
  SysLic*, SysProcess*, Vw* and *Right/*Rights — are never listed as connected objects; they are named in
  a warning. A read that times out stops the listing and names the objects not read yet; so does, on MCP,
  a listing past 90 s (each read there is one attempt of at most 30 s) — read those objects one by one.
- It reports facts and draws no verdict about who can actually reach the object. It FAILS
  (success=false) when the object is not found or cannot be read; a connected object that cannot be read,
  or a connected set that cannot be enumerated, is reported with a warning — that object is NOT verified.

## set-object-rights
Args: entity-schema-name (always); grantee + operations for a grant or a revoke; revoke; grantee + exactly
one of position, above, remove-row for a move or a removal (see Move and remove);
enable-operation-permissions; disable-operation-permissions; package (clio 8.1.0.148 or later); exclusive (clio 8.1.0.172 or later); preview.
- ONE object per call. It never touches the object's lookups: each lookup is its own call.
- operations=read,create,edit,delete names exactly what is granted or revoked. It is REQUIRED on every
  grant and revoke — nothing is granted by default, and a grant or revoke without it (or with a value
  that names no operation) is refused before any read or write. Pass only what the scenario needs.
- The switch and the rows change separately: a revoke never turns operation permissions off, and turning
  them on or off alone changes no row (see "The switch alone").
- You MUST ask the developer in chat before every write, even a single grant or revoke. On MCP the host
  approves the clio-run call that carries set-object-rights, and an auto-approve mode skips that
  approval, so it is not the developer's yes. The arguments name the object, the role, the operations
  and the switch; what comes with the change — the rows that start to decide, an added All employees
  row, the rows above the grantee's — is in the preview. So you MUST first call it with preview=true: it
  writes nothing and shows the planned change, or why the call would be refused (a refused preview
  answers success=false). Show those facts, get the yes, then make the same call without preview.
- On the CLI the same rules hold: run it with --preview first, ask in chat, and only then re-run it with
  --confirm, which applies the change without a prompt.
- An unknown or misspelled argument name is refused before any read or write. The grantee must exist in
  SysAdminUnit.

Grant:
- A role with no row gets a new row at the LOWEST priority, as in the designer. The result names the rows
  ABOVE it: for a user who is also in one of those roles, that higher row decides, so the grant does
  nothing for that user.
- Every INTERNAL user is in All employees. So when an "All employees" row sits above the grantee's row,
  the grant changes nothing for internal users — the highest matching row at or above All employees
  decides for them. A grant never reorders rows: a grant that must take effect for internal users needs
  the grantee's row moved ABOVE the All employees row — a separate call with above=<the All employees id>;
  see "Move and remove". You MUST tell the developer so before the write.
- External users are not in All employees, so a grant to All external users (or another external role)
  is not shadowed by the All employees row.
- A role that has a row gets the named operations added to it; the row keeps its position.
- A grant on an object that is NOT administered is REFUSED (nothing is written) unless
  enable-operation-permissions is passed. The refusal names the rows that would start to decide. With the
  flag the switch turns ON, and the same save sets the All employees row by the state it meets:

  | The object before the enable | The All employees row after it |
  |---|---|
  | no stored rows (the read shows a synthesized `[0] All employees: read/create/edit/delete`) | stored as the read shows it: read/create/edit/delete at position 0 |
  | stored rows that include an All employees row | kept AS STORED: if it grants less than read/create/edit/delete, internal users get only that |
  | stored rows but none for All employees | added below them with read/create/edit/delete |

  When the grantee is All employees itself, the grant changes that row like any grantee's: the named
  operations are added to it, and where the object has stored rows but no All employees row, its new row
  gets exactly the named operations — no second row is added.
  Stored rows ABOVE the All employees row restrict their members — the preview and the result name each
  of them. After an enable, a new grantee row always sits BELOW the All employees row.
- For an INTERNAL grantee, do not turn operation permissions on just to grant: while the object is not
  administered its members already reach it, and after the enable the new row sits below All employees.
  Enable for an external grantee, or when the developer wants that object restricted.
- EXCLUSIVE access (only the grantee's members): pass exclusive=true with the grant (clio 8.1.0.172 or
  later). The grantee's row moves to position 0 with the named operations; every other row, All employees
  included, has those operations cleared and is kept as a DENY row, not deleted; the rows are renumbered.
  At position 0 the grantee's row then decides EVERY operation for its members, not only the named ones:
  the preview states the operations that row will hold, and lists the grantee among the roles whose access
  changes. Show both to the developer. With enable-operation-permissions the All employees row is kept
  or added as the table above says, minus the named operations. exclusive goes only with a grant: it is
  refused with revoke, a move, a removal or disable-operation-permissions. The recipe is "Make an object
  usable only by one role" below.
- On a clio older than 8.1.0.172 (no exclusive): narrowing the All employees row while it sits above the
  grantee's row denies the grantee's internal members too. It needs the grantee's row above All employees
  first (a move with above, Move and remove), then a revoke on the All employees row.
- From clio 8.1.0.172 a grant whose row sits below an All employees row that already grants every named
  operation warns that it restricts nothing for internal users, naming exclusive and above.
- enable-operation-permissions goes with a grant or alone; disable-operation-permissions always goes alone;
  neither goes with a revoke.

Revoke:
- A revoke clears the named operations on the grantee's row and KEEPS the row. For a user whose highest
  matching row it is, the cleared operations are then DENIED — even if a lower row grants them. A revoke
  never removes the row; removing it is its own call, remove-row (Move and remove), and it can WIDEN access.
- A revoke on an object that is NOT administered is REFUSED: company employees reach it whatever its rows
  say. To limit access, first turn operation permissions on with a grant to All employees
  (grantee=<the All employees id>, operations=read,create,edit,delete,
  enable-operation-permissions — name all four: where the object has stored rows but no All employees
  row, the new row gets only the operations named, see Grant), then revoke from that row what employees must not have. A role that must
  keep MORE than employees needs its row above the All employees row — move it with above (Move and remove).
- A revoke that would leave the object with no row that grants any operation is REFUSED. A revoke never
  turns operation permissions off; to turn them off instead, make the disable call (The switch alone).
- A revoke from a role that has no row, or of operations the row does not hold, changes nothing.

Move and remove (grantee plus exactly ONE of position, above, remove-row — a call of its own):
- The same ask-first rule as any write: call it with preview=true, show the developer the rows before and
  after and every role whose access changes, get the yes, then make the same call without preview.
- above=<role id> puts the grantee's row directly above that role's row, which must be that role's ONLY
  row; the tool computes the position from the rows it reads in the same call. Prefer it whenever the goal
  is "decide before role Y" — do not compute a position for that. position=<n> moves the row to position
  n (0 is the highest): use it for the top, the bottom or an exact place. There is no below: to move a
  row down, use position or above the row it should end up over. The other rows keep their relative
  order and are renumbered 0..n-1, as the designer does. A position past the last row is refused,
  naming the valid range.
- remove-row=true deletes the grantee's row. Its members are then decided by the next matching row — for
  an internal role usually All employees — which can WIDEN their access. "Clear every operation" (revoke,
  the row stays as a DENY) and "remove the row" are different operations: you MUST NOT remove a row when
  the developer asked to take operations away. The preview and the result name that next matching row
  and the operations it gives; show them to the developer before the write.
- The preview and the result list every role whose operations change, for a member who is in no other
  role with a row: an internal role is decided by the higher of its own row and All employees, an external
  role by the higher of its own row and All external users. A member of several listed roles, or of a
  parent role, can be decided by another row. External roles are named as such; any operation they lose is
  a revoke of EXTERNAL access. Removing the All external users row takes the object away from every portal
  user for whom that row was the deciding row and no other row grants it, and removing the All employees
  row cuts off every internal user with no other row, except for the operations a "…any data" system
  operation still gives them. You MUST name each of these to the developer before the write.
- Refused, writing nothing: a grantee with no row, or with several rows; above naming a role with no row
  or several; a removal that would leave an administered object with no row that grants any operation;
  any of these arguments together with operations, revoke or a switch flag.
- While operation permissions are OFF a move or a removal changes the stored rows only (a removed row stays
  removed): nobody's access changes until they are turned on.
- After the save the object is read back; ANY row that differs from the plan fails the call, because the
  save replaced the whole row list.

The switch alone (no grantee, no operations, no revoke):
- disable-operation-permissions alone turns operation permissions OFF and keeps every row exactly as it
  is, operations included, as the designer's switch does; the rows apply again when it is turned back on.
  The object becomes available to ALL internal users — an access WIDENING — and EXTERNAL users lose the
  access its rows gave them (they have none while it is off); technical users keep following the rows.
  Before a disable you MUST name to the developer each row of an external role that stops applying, and
  you MUST NOT disable unless that widening is the developer's intent.
- enable-operation-permissions alone turns operation permissions ON with the stored rows as they are,
  under the same All employees rule as an enabling grant (the table under Grant). Every stored row starts
  to decide again — name the rows of external roles, as for any enable. It is refused when no row would
  grant any operation: grant the operations in the same call instead — for internal users to All
  employees, whose row decides before a new row of any other role.
- A switch call on a switch already in place reports no change.
- From clio 8.1.0.172 turning operation permissions on or off also saves the object's schema in the package
  the rows are bound to and publishes the configuration, which can take minutes; no compile or restart is
  needed beyond that. The platform's own save sets the switch in memory only, so a clio older than
  8.1.0.172 can report the switch OFF right after enabling it. The call is refused before any write when
  that package holds no layer of the object's schema (a product object in a locked package): name a
  package that does with package. If such a call fails after the rows were saved, the running application
  may already hold the new value until its next reload; tell the developer exactly what the error says was
  and was not stored, and stop. On clio 8.1.0.172 or later the same call, re-run only when the developer
  asks for it, stores and publishes what is missing and reads the switch back.

Refused as well: a grantee with more than one row on the object (which one decides depends on the other
rows) — remove the duplicates in the designer, then re-run.

Results:
- The object is read back and compared with the plan, row by row. A row this call writes that is missing
  from the read-back, or a switch that is not as planned, FAILS the call. A read-back that itself fails
  after the save reports "saved, but NOT verified" (the call fails) — read the object with
  get-object-rights before retrying.
- A save that reports an error may still have been committed: the object is read back, and the call
  succeeds with a warning only when the read-back shows the planned change.
- Re-running a call that already landed is safe: it reports no change.
- The save is sent once, with no automatic retry. A save that did not answer in time may still land after
  the read-back: its failure says so — re-read the object with get-object-rights before retrying or
  reporting a failure.
- Concurrent writes. On clio 8.1.0.155 and earlier, read-modify-write is last-writer-wins: a change another
  client saves between the read and the save is overwritten. From clio 8.1.0.156 a write holds a lease on the
  object (shared with set-default-record-rights and set-column-rights) and re-reads the object after the
  confirmation: a second write of the object while the lease is held, or a switch or operation row another
  client changed since the plan, is refused, writing nothing — re-run the call to plan on the object as it is
  now. Calls for one object MUST NOT run in parallel.
- It does NOT change column permissions (`get-guidance name=column-rights`) or record permissions.

Package binding (the rows ship with the app; clio 8.1.0.148 or later, see Version boundary):
- After every successful call that writes (not preview=true) — a re-run that changes no row included —
  the object's stored rows are bound to a package: the binding SysEntitySchemaOperationRight_<object
  code> holds exactly the rows stored for the object, in priority order; an object with no stored rows
  left has that binding removed. Without it the rights stay on this site only, and the app
  installs elsewhere with the objects' default permissions.
- package=<name> names that package. Without it the package of the object's schema is used. When that
  package is locked (a product object such as Contact or Account, an object of a locked app), the
  CurrentPackageId package is used instead; no other package is tried, and the call is refused only
  when the CurrentPackageId package is locked too. That package usually does not hold the object's
  schema, so the switch ships separately (see below). Pass package when the developer keeps rights in a
  package of their own. A named package is never replaced: a missing or locked package is refused before
  any write, and the refusal names a package to use. The preview names the package and the binding it
  would write.
- An object the app does not own (a product object, a shared lookup, an object of another app): its
  binding carries EVERY row stored for that object on this site — other apps' rows, roles created here,
  this site's All employees row and positions — and install adds them next to the target site's own
  rows. You MUST say this to the developer before the write, name the package the preview shows, and let
  the developer choose the package (or keep the default). A preview does NOT fail on a refused package: it answers
  success and states the refusal in its binding line — read that line before you ask for the yes.
- The object's own binding SysEntitySchemaOperationRight_<object code> may already be in another
  editable package (an earlier call bound it there). Without package that package is the target: the
  binding is updated where it is, and the result names the package. With package naming a different
  package the call is refused before any write, naming the package that holds the binding: pass that
  package, or remove that binding first.
- Rows already bound by hand under another name are reported, and no second binding is written: keep
  that binding in step yourself, or remove it and re-run the call to bind the rows in the named package.
- The "Use operation permissions" switch is part of the object's schema, not of the binding. The result
  says whether the schema is in the binding's package; when it is not, the package holding the schema
  must be installed too, or the rows arrive under whatever switch the target has. While the switch is OFF
  the bound rows decide nothing.
- A row names its role by SysAdminUnit id, so on another site it applies only where that role exists with
  the same id. All employees, All external users and System administrators do. The result names every
  other role.
- Creatio refuses the binding while a role the rows name is in no package of the site ("Data is not bound
  for connected object"). A role that any package carries is accepted. Never bind a built-in role, or a role
  another package carries, again. preview=true names the roles in no package, so run it first. What to do
  depends on the role's SysAdminUnitTypeValue:
  - 6, a functional role: ask the developer whether the app may ship it. Then bind it BEFORE the rights call
    with create-data-binding-db, schema-name=SysAdminUnit, naming Id, Name, SysAdminUnitTypeValue,
    ParentRole, ConnectionType and Active: only named columns ship, so a role bound by its name alone
    arrives without its type and parent. The tool matches a row by Name before Id, and users are in the same
    table: run it with resolve-only=true first and go on only when the row answers bind-existing with the
    role's own id. A functional parent that is in no package goes first.
  - 0 to 3, an organizational role: do not rely on a package. Install adds a role before it sets its parent,
    and the target's database can refuse an organizational role without one. Offer a functional role that
    gets the rights instead, or rights set by hand on each site.
  - 4, 5 or 7, a user: never bind it. Give the rights to a functional role.
- Install matches the role by Id only. When the target already has ANOTHER role with the same name under the
  same parent, the shipped role is not added: the install can fail and roll back its data, or leave these
  rights without a role. Access never goes to the role that was there. Ask about such a role before the
  install, and rename one of the two.
- Uninstalling the package removes a role that it installed. Say so when the app ships one.
- remove-row deletes the row here and takes it out of the binding, so a clean install does not get it.
  Package install adds and updates rows but never deletes them: a site that already installed the
  package keeps the removed row. Say so when the developer removes a row from an app that is already
  installed elsewhere. To withdraw access on those sites too, revoke the role's operations instead of
  removing its row: install updates the bound row, and a cleared row denies.
- If the rights are saved but the binding fails, the call fails and says so: the rights work on this site
  and do not travel with the app. Report both, never "nothing was changed". The fields tell them apart:
  site-change=applied with package-binding=failed. When unbound-roles names roles, deal with them first; then,
  or when the list is empty or absent, run the same call again: it changes no row and binds them. An empty
  list means that no role is missing, an absent one that clio could not check it. package-binding=unknown
  means that the site gave no verdict, or that the call still runs: the rows may or may not be in the
  package, so do what the error says and do not report a failure.
  After a failed remove-row the same call is refused (the role has no
  row any more): run the switch call that matches the object's current state instead
  (enable-operation-permissions when it is ON, disable-operation-permissions when it is OFF) — it changes
  nothing and binds the rows.
- In file system development mode the binding reaches the database only, and the package folder needs
  pkg-to-file-system before it is committed. MUST: that export rewrites the package folders from the
  database and deletes on-disk items the database lacks, so commit or otherwise preserve on-disk work and
  confirm with the user first, and run it right after the write; the full rule is get-guidance
  name=data-bindings.

After an install on another site (every install, an update included):
- Install can store the rows in another ORDER than the package carries and still report success. The highest
  matching row decides, so a wrong order can deny a role the access the app gives it, or open records to
  people who must not see them.
- You MUST compare the whole ordered list, not only whether the role can open the section. For every object
  whose rights the package carries, run get-object-rights on the source site and on the target (it only
  reads) and compare the switch and, position by position, the role id and its operations. On a clean site
  the two lists of an object the app owns must be the same. Where the target has rows of its own (a product
  object, a shared lookup, an app updated there), the shipped rows must keep their order among themselves;
  name each other row that sits above one of them, because its place can differ from install to install.
- When the order differs, tell the developer or the target's administrator which rows moved and which role
  gains or loses access, and change nothing before they decide. An administrator moves the row on the Object
  permissions page. set-object-rights with above or position moves it too, but that is a write on the
  target: you MUST have the administrator's yes to its preview. It also binds the rows to a package of that
  site, even without the package argument: the app's package, installed from an archive, is locked there, so
  they go to the CurrentPackageId package, and the call is refused when that one is locked too. After
  either, compare again.
- Somebody else often installs the package, later. So when the app ships object rights, your final report
  MUST name this check and give the expected list per object, read on the source site after the last rights
  call: the switch and each row's position, role name and id, and operations. Say that get-object-rights or
  the Object permissions page shows the target's list, and that a different order goes to the administrator.

Evidence: the install rules above (rows are upserted by id with every column force-updated, a role
travels by SysAdminUnit id and must be in a package, a role of the same name blocks it, uninstall removes
it, a row missing from the binding is never deleted, the switch travels with the
schema) were read from the Creatio core package-install source: treat them as the expected outcome. Installs
show that the order is not certain:
- One install on a clean site (Creatio 10.2.1221, .NET Framework, PostgreSQL, 2026-12-31). The package held
  System administrators, the app's own role, All employees with no operations. The site got All employees
  above the app's role, and a user with that role read zero records. The cause is not established.
- Another package, installed on Creatio 10.2.1199 (.NET, PostgreSQL, 2026-12-24), gave the same access as on
  its source site.
- Repeated installs of a rights binding alone, with test roles (December 2026). A binding that adds a role and
  reorders the rows already there left the old order in 5 of 25 on Creatio 10.3.1405 (.NET 10, PostgreSQL)
  and in 3 of 30 on 10.1.852 (.NET Framework, MSSQL). One that adds two roles next to a row it does not
  carry kept its own order, and that row landed between them or below them (19 and 6 of 25 on 10.3.1405).
  One that only adds a role or only reorders rows gave the same order in 25 of 25.
Where a repair binds the rows on the target was read from the clio 8.1.0.182 source, not run on such a site.

## Give a role access to an object and its lookups
1. Read: get-object-rights entity-schema-name=<Object> include-connected=true (and grantee=<role id> to
   see that role's row and the rows above it). Add any object the listing does not include — a lookup the
   object inherits, a detail object — by reading it by name.
2. Decide per object: the operations, and whether it needs enable-operation-permissions (see Grant — for
   an internal grantee an object that is not administered usually needs no grant at all).
3. Preview each planned call (preview=true) and show the developer, per object: the operations, whether
   operation permissions turn ON and which rows then start to decide — naming each row of an external
   role among them, since it opens the object to that audience — and which rows above the grantee's
   would shadow the grant. Two facts to say out loud:
   - read on a SHARED lookup (Contact, Account, price lists and the like) is read on the WHOLE table for
     that role, not only on the rows this app uses;
   - turning operation permissions on for a shared lookup makes its rows decide for every role,
     system-wide, wherever that lookup is used.
   - for a lookup the app does not own, the binding ships every row this site stores for it (see
     Package binding): say which package receives it.
   Grant only the objects the developer approves. You MUST NOT propose a security or system object (the
   names listed under get-object-rights). Grant one only when the developer named that object first, and
   before asking say what it opens — for example, read on SysAdminUnit lets the grantee read every user
   and role.
4. Make one set-object-rights call per approved object, each with its own operations — typically the
   scenario's operations on the object itself and read on its lookups.
5. Verify with the same get-object-rights read.
6. When the rows are bound to an app's package, put the order check and the expected rows in your final
   report ("After an install on another site" under Package binding).

## Make an object usable only by one role
Needs clio 8.1.0.172 or later (exclusive); on an older clio use the manual path under Grant.
1. Resolve the role's SysAdminUnit id (several matches: ask, never pick). All employees is
   a29a3ba5-4b0d-de11-9a51-005056c00008.
2. Read: get-object-rights entity-schema-name=<Code> grantee=<roleId>. Note the switch and the rows above
   the role, and name every row of an external role among them.
3. Preview: set-object-rights entity-schema-name=<Code> grantee=<roleId>
   operations=read,create,edit,delete enable-operation-permissions=true exclusive=true preview=true
   (name only the operations the scenario needs). Show the developer the rows after: [0] must be the role
   with the operations, and All employees must hold none of them.
4. With the developer's yes, make the same call without preview. If the call fails because operation
   permissions read back OFF, stop and report it to the developer: the role's row may be saved while the
   object is not yet restricted. Do not re-run the grant or retry the switch alone.
5. Verify: get-object-rights again. The object must read as administered by operation permissions (switch
   ON), with [0] the role holding the operations and no row above it granting them. If the switch reads
   OFF while get-entity-schema-properties shows administrated-by-operations true, stop and report it to
   the developer; do not re-run the grant. get-object-rights is authoritative (Where the rights live), and
   the disagreement is the platform's, not something another call fixes.
6. A plain enabling grant restricts nothing: without exclusive it keeps All employees with every operation
   above the role (an object with no stored rows gets that row at position 0), so every internal user
   still passes. Never stop after one.
7. Holders of the "…any data" system operations still pass. External users follow only their own rows.
8. Repeat per lookup object that must be restricted too, one call each, and test as a non-admin member and
   non-member (Verify the effect).
9. When the rows are bound to an app's package, put the order check and the expected rows in your final
   report ("After an install on another site" under Package binding): here a changed order can lock the role out.

## Verify the effect
- Re-read with get-object-rights. It shows the stored rows, not what a given user can do.
- To prove what a user can do, test AS that user (a non-admin, not a holder of the "…any data" system
  operations). An open session normally shows the new access at once; if it still shows the old access,
  log in again before you conclude anything. A narrowing is proven only in a session opened after the
  write. A DataService read that is denied returns success with ZERO rows, not an error — "the query
  succeeded" does not prove read access. A denied create fails with a security error.

Use cases (all one general capability):
- Grant or revoke any role's object access — the general audit-and-fix use.
- Make a Freedom PORTAL section's object available to external users (the `All external users` role):
  they are deny-by-default, so the object and each lookup they must see need an explicit grant. Read on
  a shared lookup (Contact, Account and the like) opens its WHOLE table to every external user; limiting
  them to their own records is record-level access (`get-guidance name=record-permissions`), not this
  tool. Contact and Account are product objects: where their rows are bound (the package named by
  package, the package that already holds their binding, or else the CurrentPackageId package) and
  that the binding carries every row this site stores for them are set out in Package binding.
- Enable operation permissions on an object from scratch: the first grant with
  enable-operation-permissions.
- Turn an object's operation permissions off and back on, keeping its rows: the switch alone.

Where the rights live: SysEntitySchemaOperationRight (one row per role, per object), served by the native
RightManagementService. get-object-rights reads it for you; you MUST NOT query the table directly. For the
"is this object administered, and which rows decide" question, get-object-rights /
RightManagementService is authoritative; get-entity-schema-properties reports DESIGN-TIME schema metadata
that can disagree with it, so use that tool to inspect the schema, not to settle that question.

Scope boundary: object operation permissions for a role on one object. NOT column permissions
(`get-guidance name=column-rights`), NOT record-level rights or default record rules (`default-record-rights`),
NOT role/user provisioning.
