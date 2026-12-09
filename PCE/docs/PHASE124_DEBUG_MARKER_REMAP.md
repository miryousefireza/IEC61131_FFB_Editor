# Phase 124 — Debugger marker remapping in the native ST/IL editor

## Change

The native `CodeEditorView` now remaps all source-line debugger markers when the user edits source text:

- Breakpoints remain attached to unchanged lines before or after an edited block.
- The current execution-line marker follows unchanged suffix lines when lines are inserted or removed above it.
- Inactive-line markers follow the same mapping.
- Markers inside a changed block whose line count changed are discarded because their new source identity cannot be determined safely.
- A full document replacement through `SourceText` clears breakpoints and debugger markers rather than carrying stale state into a different document.

The mapping uses the longest identical prefix and suffix of old/new lines. For an edited middle block with the same number of lines, line positions are retained; for a resized middle block, markers inside that block are removed.

## Scope

This change is limited to `PCE.Modern`'s native editor. It does not yet replace the legacy Syncfusion-based `CodeEditor` used by the active `PCE_1` application, and it does not remove any Syncfusion references.

## Validation

- Source-level checks: inspect the text-change handler and marker mapping paths.
- Build and interactive WinForms tests were not run in this environment because .NET Framework/MSBuild tooling is unavailable.
