# Phase 87 — Safe editing of plain-XML ST/IL POU bodies

## Goal

Move the native POU editor beyond read-only inspection without pretending that the legacy `PouBase`, `BodyST`/`BodyIL`, variable manager, parser, compiler, or debugger have been loaded.

## Changes

- Plain XML `.pou` files containing exactly one ST or IL body now open in the native editable document tab.
- ST editing is constrained to the existing body text. The synthesized declaration and matching `END_` wrapper must remain intact; the POU name and type cannot be changed from the text editor. IL editing writes the complete IL body.
- Saving updates only the existing ST/IL XML element. Interface variables, actions, transitions, UID, display name, and other XML structure are retained in the parsed document.
- Save uses an optimistic SHA-256 check to refuse overwriting an externally modified file, writes a same-directory temporary file, and replaces the original only after serialization succeeds.
- The original XML encoding/BOM is detected and used for serialization; XML whitespace is loaded with `PreserveWhitespace` and output without indentation.
- Save As is deliberately disabled for legacy POUs because changing the file identity and project references belongs to the engineering project model.
- Compressed POUs remain read-only. The source archive does not contain `ZetaCompressionLibrary.dll` or a verified compressor API, so writing compressed payloads is not attempted. If the matching decompressor is deployed externally, compressed documents may still be previewed.

## Explicit limitations

This is a persisted-XML body editor, not a live legacy engineering-model adapter. It does not hydrate `PouBase`, `VariableManager`, `BodyST`/`BodyIL`, undo/version state, block depository, parser/compiler state, diagnostics, or debugger state. It does not synchronize interface changes or rename POUs. Only plain XML ST/IL body nodes are writable. Graphical/SFC payloads, ambiguous multiple body nodes, encrypted payloads, and compressed write-back remain unsupported.

## Validation

- Source paths and serialization behavior were reviewed against the legacy `BodyST.StoreTo`, `BodyIL.StoreTo`, and `BodyTextual.Text` implementations in this archive.
- The archive is a source snapshot and this execution environment has no `dotnet`, MSBuild, or C# compiler installed. A .NET Framework 4.8 build and Windows runtime save/reopen test remain required when the Windows build environment or GitHub Actions is available.
- The GitHub connector is currently failing internally, so this phase is recorded as a local patch and has not been committed to the remote branch.
