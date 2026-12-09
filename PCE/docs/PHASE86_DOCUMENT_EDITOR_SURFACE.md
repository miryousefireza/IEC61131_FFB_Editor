# Phase 86 — Document-level editor surface

## Goal

Remove the modern shell's dependency on the concrete `CodeEditorView` type for
ordinary editor commands. This creates a second, document-level seam between
the WinForms shell and the editor implementation.

## Changes

- `EditorDocumentView` now implements
  `DXS.PCE.Completion.Contracts.IEditorSurface`.
- Text, selection, read-only state, caret position, breakpoints, editor events,
  navigation, clipboard, undo/redo, find/replace, and zoom operations are
  forwarded to the contained native editor.
- `MainForm.CurrentEditor()` now returns `IEditorSurface`, not
  `CodeEditorView`. Main menu, toolbar, and find/replace commands therefore
  consume the contract instead of the concrete control.
- The concrete `EditorDocumentView.Editor` property remains available for
  operations that are genuinely view-specific, such as selecting the language
  lexer for a newly opened legacy POU preview.

## Scope and limitations

This phase does not connect the modern host to the legacy `BodyTextual` /
`BodyST` object graph, compiler session, variable manager, parser diagnostics,
or debugger. The legacy `CodeEditor` still derives from Syncfusion
`EditControl`; replacing it requires a separate adapter and lifecycle
migration. No Syncfusion package or binary is removed in this phase.

The native .NET Framework 4.8 solution build and the existing Syncfusion
boundary guard are the validation targets. A successful build does not imply
that the full legacy `PCE_1` project or runtime has been migrated.
