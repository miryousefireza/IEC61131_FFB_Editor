# Phase 85 — Vendor-neutral textual editor surface

## Goal

Create a stable editor-surface boundary that can be implemented by the native WinForms editor and later adapted by the legacy ST/IL editor without leaking Syncfusion or WinForms types into shared contracts.

## Changes

- Added `DXS.PCE.Completion.Contracts.IEditorSurface`.
- The contract covers source text, selection, read-only state, caret coordinates, breakpoint lines, text-change notifications, navigation, common editing commands, find/replace, and zoom.
- `PCE.Modern.Controls.CodeEditorView` now implements this contract. Its existing behavior is reused; this phase does not replace the legacy `CodeEditor` yet.
- The interface is kept in the existing .NET Framework 4.8 contract assembly and uses only BCL types.
- The existing CI dependency guard checks the new contract and native editor for Syncfusion references.

## Migration boundary and limitations

The legacy `CodeEditor` still derives from Syncfusion `EditControl` and implements the larger project-facing `ITextualEditor` contract, which includes compiler/debugger/model operations and print integration. The new surface contract intentionally does not pretend to cover those services. The next steps are to implement a legacy adapter and move model synchronization, diagnostics, breakpoints, and completion behavior behind explicit services before replacing the old control.

## Validation

- GitHub Actions runs the Syncfusion-free boundary guard.
- GitHub Actions restores and builds `PCE/PCE.Modern.sln` in Release for .NET Framework 4.8.
- No legacy Syncfusion references are removed in this phase.
