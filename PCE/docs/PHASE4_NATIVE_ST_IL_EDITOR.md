# Phase 4 — Native ST/IL editor improvements

## Implemented

The native `PCE.Modern` ST/IL editor has been extended without changing the legacy parser/compiler sources:

- Automatic indentation on Enter, including an extra indentation level after common IEC block-opening tokens (`THEN`, `DO`, `OF`, `ELSE`, `ELSIF`, and variable-section declarations).
- `Ctrl+/` toggles `//` comments for the selected lines (or the current line when there is no selection).
- `F9` toggles a breakpoint on the current line; clicking the gutter remains supported.
- `Ctrl+Space` retains the native completion popup.
- Find now supports case-sensitive searching, replacing the current match, and replacing all occurrences in the active document.

## Scope and limitations

These are native editor-surface features. They do not yet connect to the legacy GoldParser/IEC semantic services, compiler diagnostics, runtime debugger, or the original Syncfusion editor's complete context-choice/tooltip model. Breakpoints are visual editor markers only; they are not yet connected to execution/debugging. `PCE.Modern` remains a migration host and is not a replacement for the complete engineering application.

## Verification

- Source-level checks should confirm the new methods and menu handlers are present.
- The project targets .NET Framework 4.8 and uses native Windows Forms controls.
- A Windows build and interactive test in Visual Studio 2019 are still required. This environment does not have `dotnet` or MSBuild, so no successful compile/run is claimed.
