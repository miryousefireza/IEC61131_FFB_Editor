# Phase 138 — Extract the native editor surface into a reusable assembly

## Changes

- Compiled the native WinForms `CodeEditorView` into `DXS.PCE.NativeEditor` rather than the `PCE.Modern` executable.
- Made `CodeEditorView` public so the legacy PCE host can use the same control through a compatibility adapter.
- Moved the shared IEC 61131-3 lexical scanner compile link into `PCE.NativeEditor`.
- Compiled the shared theme class into `PCE.NativeEditor` and made it public so the modern host continues to use the same light/dark palette.
- Excluded the linked editor and theme files from the modern executable to avoid duplicate type definitions.

## Validation

- Project XML and relative project references were checked statically.
- The editor, theme, and scanner are included by the NativeEditor project; the modern host references that project.
- No .NET/MSBuild build was run in this environment.

## Scope and next step

This phase extracts the native editor surface into a reusable assembly. It does not yet replace the legacy Syncfusion `CodeEditor` or implement `ITextualEditor`. The next phase must add the compatibility adapter and map legacy model, debugger, breakpoint, diagnostic, undo, and save operations before switching `BodyST` and `BodyIL`.
