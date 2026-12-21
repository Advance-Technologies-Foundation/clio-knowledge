clio MCP classic-ui-page-layers guide — how the layers of a Classic page stack and what a diff changes

A details article of `classic-ui`, which owns finding the surface and states the clio boundary of both Classic tools. This article is the authoritative owner of the layer model of one Classic page: base and extension layers, apply order, which package a layer belongs to, how layers are named at runtime, what each diff operation changes, empty layers, and the order in which a name is resolved. `classic-ui-patterns` owns what recurring idioms inside a layer mean.

Base and extension layers
- A Classic page is a stack of same-named schemas, one per package, each changing the one below it. Listing the customizations means reading what the extension layers change.
- The base layer (`ExtendParent = false`) defines the page. It is not a customization, but read it: an extension's meaning is what it does to the base.
- Every extension layer (`ExtendParent = true`) is a customization. Whether it is in a customer package or a product package does not change how it is read; a scope that leaves one kind out is a decision to state.

Apply order
- `get-classic-page-sources` lists the layers in apply order, index 0 applied first. Do not re-sort them: the order decides which layer wins when two touch the same element, and a later `remove` can delete what an earlier layer inserted.

Which package a layer belongs to
- Read it from the registry (`SysSchema` joined to `SysPackage`: `Name`, `Maintainer`) or from the `pkg` that `get-classic-page-sources` attaches to each layer.
- Never from a page payload's `packageName`: it reads the same for every layer of the page, product layers included, so it looks like provenance and is not. The compiled runtime metadata (`…Structure`) also stamps one package name on every layer of the chain, the base included (observed).

Runtime names of layers (observed)
- The compiled page (`/0/conf/content/<SchemaName>.js`) holds the whole chain as separate AMD modules named `<SchemaName><Package>`, each extending the previous one: a layer of `SomePageV2` in package `PkgA` compiles to the module `SomePageV2PkgA`. The topmost layer takes the bare schema name, because that is the module the platform requests.
- So a module name in a stack trace or a module list maps to one layer, and the bare name means the last layer of the chain, not a page without customizations.

What a diff operation changes
- Each `diff` entry is one operation:
  - `insert` adds an element. `parentName` says where; the container's name often tells which module hosts it (`classic-ui-patterns`, "Container names tell the host"). `values` carries the bindings: `caption`, `click`, `visible`, `enabled`, `tag`, `itemType`.
  - `merge` changes properties of an existing element. Read it against the element's definition lower in the chain to know what actually changed. A `merge` whose element the host's own chain never inserts changes nothing, and nothing reports it (observed).
  - `remove` deletes an element. An absence is a customization: no method or attribute shows it, only a comparison with the base does.
  - `move` re-parents or re-orders an element.
- A layer with only `remove` or `move` operations still changes behavior. Reading a page by its method names cannot see it.
- `insert` values are bindings, not implementations: `click: {bindTo: "X"}` means "find `X`", in the order below.

Empty layers
- A layer whose body is a bare shell (`details {}`, `diff []`, `methods {}`, nothing else) changes nothing. Record it as a counted zero ("package P extends schema S and changes nothing"): that answer tells "checked, nothing there" apart from "never looked".

Resolving a name
- Resolve a name a layer uses (a `bindTo` target, a method, an attribute, a message) in this fixed order: the layer itself, the lower layers of the same chain, the parent-template chain, then the platform base schemas. Fetch the mixins and module dependencies the chain declares, and look there too.
- A name none of these declares is unresolved. Say so; never invent what it does.
- Line numbers of a fetched body match the schema designer only after the line endings are normalized; normalize once when saving the body.
