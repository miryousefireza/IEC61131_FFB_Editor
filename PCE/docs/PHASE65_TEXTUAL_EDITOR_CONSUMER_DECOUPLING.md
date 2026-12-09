# Phase 65 - Decouple textual editor consumers from the Syncfusion control

## Changes

The legacy `ITextualEditor` contract now exposes three operations that were previously called through concrete `CodeEditor` casts:

- `RefreshEditorText()` refreshes the visible text from its associated body model.
- `CutSelection()` performs the editor's cut operation.
- `RefreshDiagnostics()` reapplies the current diagnostics decorations.

The Syncfusion-backed `CodeEditor` implements these operations as adapters over its existing methods. The underlying editor behavior is unchanged.

The following consumers now depend on `ITextualEditor` rather than the concrete `CodeEditor` type for these operations:

- `POUBase` when a POU name change requires refreshing its textual body.
- `Standard1131PouFarinehType` when a rename refreshes the open textual editor.
- `MainManager` for the Cut command and textual-editor property-grid selection behavior.
- `DesktopManager` when refreshing diagnostics after an editor page is opened or the error list changes.

## Compatibility and scope

- Existing `CodeEditor` public methods remain available.
- `ITextualEditor` continues to extend the existing `IEditor` contract.
- No parser, compiler, serialization, undo/redo, breakpoint, or document-text behavior was changed.
- The native `PCE.Modern` editor is not yet an `IEditor` implementation and is not connected to the legacy body/session model. This phase only removes selected concrete-control dependencies from legacy consumers; it does not complete the host migration.
- The page-setup caller now uses the existing `IPrintable` contract instead of casting to `CodeEditor`.
- Diagnostic underline application still has a Janus-specific entry point. That remains an explicit seam for a later phase.

## Validation

Static source checks confirm that the new interface members are declared and implemented by `CodeEditor`, and that the targeted consumers call the interface methods. The solution was not compiled or executed because a Visual Studio/.NET Framework 4.8 build environment is unavailable in this session.
