# Phase 124 — Native editor debugger markers

## Scope

This phase extends the vendor-neutral `IEditorSurface` contract and the native WinForms
editor with debugger execution-state markers. It is an incremental UI capability, not a
claim that the legacy debugger has been wired to the new host.

## Changes

- Added `SetDebugState(int? currentExecutionLine, IEnumerable<int> inactiveLines)` to
  `IEditorSurface`. Line numbers are one-based, matching `ITextualEditor`.
- Implemented the API in `CodeEditorView` and forwarded it through `EditorDocumentView`.
- The gutter now renders a blue execution arrow and muted inactive-line marker alongside
  the existing breakpoint, diagnostic, and line-number indicators.
- Debug markers are cleared when source text is edited, because their old line identity
  is no longer reliable. Existing breakpoint remapping remains unchanged.
- Increased the gutter width to keep the additional markers separate from line numbers.

## Compatibility and limitations

Only the two `IEditorSurface` implementations in `PCE.Modern` were found in this source
tree and both were updated. The legacy `CodeEditor : Syncfusion EditControl` remains in
place, and no adapter currently forwards legacy debugger events to this new API. The
legacy shell still starts through `PCE_1.csproj`; this phase does not change that startup
path and does not remove any Syncfusion dependency.

## Validation

Static source checks were performed for interface implementation coverage, balanced
C# delimiters, and project XML well-formedness. A C# compiler and Windows Forms runtime
are not available in this environment, so compilation and interactive debugger rendering
remain unverified.
