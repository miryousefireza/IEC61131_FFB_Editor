# Phase 67 — Native ST/IL indentation refinement

## Scope

This phase improves the native WinForms editor's Enter-key indentation for common IEC 61131-3 constructs. It does not change the legacy Syncfusion editor or claim that Syncfusion has been removed.

## Change

`PCE.Modern/Controls/CodeEditorView.cs` now increases indentation after lines ending in `THEN`, `DO`, `OF`, `ELSE`, `ELSIF`, or `REPEAT`, and after declaration headers beginning with `VAR` (including supported VAR sections), `PROGRAM`, `FUNCTION`, or `FUNCTION_BLOCK`.

When Enter is pressed on a line whose text before the caret begins with an `END_*` token, `ELSE`, `ELSIF`, or `UNTIL`, the next line backs out one indentation level. Existing four-space indentation and current-line prefix preservation remain unchanged.

## Manual regression cases

- `IF ready THEN` → next line is indented once.
- `CASE mode OF` → next line is indented once.
- `REPEAT` → next line is indented once; `UNTIL done` → following line backs out one level.
- `FUNCTION_BLOCK Motor` → next line is indented once.
- `VAR_INPUT` → next line is indented once.
- `END_IF` / `END_FUNCTION_BLOCK` → following line backs out one level.
- Existing indentation is preserved for ordinary lines.

## Validation and limits

Static source checks and project XML parsing were run when packaging this phase. This environment does not provide the Visual Studio 2019/.NET Framework 4.8 Windows build-and-run environment, so interactive editor behavior still requires verification on Windows. The native editor remains a separate host; it is not yet wired to the legacy compiler, complete project session, FBD/LD/SFC models, or debugger.
