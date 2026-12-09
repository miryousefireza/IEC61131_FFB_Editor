# Phase 76 — Native ST/IL POU preview surface

The read-only legacy POU preview now uses the same `CodeEditorView` control as native ST/IL documents instead of a plain `RichTextBox`.

## Changes

- Added an explicit `IsReadOnly` property to `CodeEditorView`, backed by the underlying WinForms editor's `ReadOnly` property.
- Added `SetDocumentLanguage` so the status bar identifies Structured Text (ST) or Instruction List (IL) for the active POU preview.
- Updated the legacy POU preview route to load extracted source into `CodeEditorView` and keep it read-only.
- Native syntax coloring, line-number gutter, caret status, zoom and navigation are now available in POU previews without enabling source mutation or saving.

## Boundary

This improves the native source viewing experience; it does not instantiate `PouBase`, `BodyST`/`BodyIL`, `VariableManager`, version/undo state, `BlockDepository`, parser/compiler or debugger. POU editing and serialization remain disabled until a complete legacy session adapter is implemented and validated.

## Validation

Static source assertions verify that the POU preview uses `CodeEditorView`, sets the language, and enables read-only mode; the control exposes the read-only and language APIs. XML project files and archive integrity were checked. A Windows/MSBuild build and GUI execution were not available in the authoring environment.
