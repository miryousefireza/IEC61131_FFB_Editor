# Phase 68 — Native ST/IL editor navigation

## Changes

- Added smart `Home`: the first press moves to the first non-whitespace character; pressing it again moves to column zero. `Shift+Home` extends the selection to the same target.
- Added `Shift+Tab` indentation removal for the current line. It removes up to four leading spaces, or one leading tab, and adjusts the active selection around the removed characters.
- Kept ordinary `Tab` insertion at four spaces and retained existing Enter indentation, completion, breakpoint, and zoom shortcuts.

## Scope and limitations

These are native-editor usability improvements. They do not replace the legacy `Syncfusion.EditControl`-based `CodeEditor`, and they do not remove any Syncfusion assembly from the main application. `Shift+Tab` is deliberately scoped to the current line; multi-line selection indentation is not implemented here.

## Validation

Source-level checks and project XML/ZIP integrity checks were run. A .NET Framework 4.8 build and interactive WinForms test were not available in this environment.
