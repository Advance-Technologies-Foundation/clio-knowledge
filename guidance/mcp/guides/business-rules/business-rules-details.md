clio MCP business rules — stored shapes and evidence

Scope
- This article carries what a business rule looks like once the platform has stored it, and how far each claim in `business-rules` has been verified. It owns NO instruction of its own: every rule an agent acts on stays in `business-rules`, which cites this article by name. Read it when a readback does not look like what you sent, or when you need to know whether a behavior was measured or read from source.
- It is also where evidence and stored-metadata passages belong when `business-rules` is split further, so the entry article keeps only the rules.

Clearing a Lookup with set-values — stored shape
- `business-rules` ("Clearing a Lookup with set-values") owns the rule: the empty `Const`, that no record is resolved, that clearing is for Lookup targets only, and that the condition side is unchanged. This section explains only what the platform keeps.
- The item's value is persisted as the platform expression `Terrasoft.Core.BusinessRules.Models.Expressions.BusinessRuleEmptyValueExpression`, with `type` `Const`, `dataValueTypeName` `Lookup` and `value` the all-zeros GUID.
- Emptiness rides on the expression CLASS, not on an empty value. clio's serializer drops a null before it reaches the wire, so an empty `value` field could not carry the meaning, and the Freedom UI expression vocabulary has no `Empty` member, so `type` stays `Const`.
- That is why `read-entity-business-rules` can return the item as `{ "type": "Const", "value": null }` whichever of the three accepted spellings created it: the stored expression is the same one in every case.

Clearing a Lookup with set-values — evidence
- Accepted, converted and never probed: clio source and its unit and MCP e2e coverage. An empty item passes validation against a Lookup target, becomes the expression above, and raises no lookup-existence query.
- Stored and read back: the same expression class is the one clio has always written for the `apply-filter` auto-generated clear child rule, and the e2e add-on readback asserts it against a live environment.
- NOT measured: an open record page emptying the field from a USER-AUTHORED clearing rule. The auto-generated child rule proves the storage shape, not this runtime path, so `business-rules` requires a check on the environment after creating the pair.
- Target types other than Lookup are refused rather than left to the runtime, because no stand result records whether they empty. That boundary moves only together with such a result.
