# Phase 31 — Native workspace panel visibility and layout reset

## Changes

- Added native `View` menu commands to show/hide the Project Explorer and Output / Diagnostics panels.
- Added `Reset Window Layout` to restore the default split position and panel visibility.
- Kept the workspace implemented with standard WinForms `SplitContainer`, `TableLayoutPanel`, `MenuStrip`, and `ToolStripMenuItem`; no Syncfusion control or assembly was introduced.
- Corrected a physical newline inside the migration-status message in `PCE.Modern/Forms/MainForm.cs` so the C# string is valid and the message remains readable.
- Removed the stale Syncfusion demo-process text from the legacy native `OutputWindowView` startup text; the output view now starts empty rather than displaying a fabricated VSDemo log line.

## Validation

- Static source inspection confirms the panel commands are connected to the native workspace controls.
- The migration-status string no longer spans a physical source line inside an ordinary C# string literal.
- Project/solution XML validation and archive integrity checks are run for this phase.
- A .NET Framework 4.8 build and WinForms runtime test were not available in this environment; do not treat this phase as build-verified.

## Remaining migration boundary

This phase improves the independent native shell but does not replace the legacy Syncfusion docking manager, XPMenus, or ST/IL EditControl. The native shell is still not wired to the complete legacy engineering object model, FBD/Ladder/SFC editors, or compiler pipeline.
