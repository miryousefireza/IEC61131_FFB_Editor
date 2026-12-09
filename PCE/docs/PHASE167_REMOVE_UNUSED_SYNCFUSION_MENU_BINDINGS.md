# Phase 167 — Remove unused Syncfusion menu bindings from MainManager

## Changes

- Removed the Syncfusion XPMenus namespace import from `MainManager.cs`.
- Removed the manager properties whose only purpose was retaining Syncfusion `BarItem` and `ParentBarItem` references.
- Removed the corresponding assignments from `MainFormNew.SetMainManagerControls()`.

## Why this is safe within the current source path

Before editing, the current branch versions of both files were fetched. In `MainManager.cs`, the affected property identifiers occurred only at their declarations; there were no reads or writes elsewhere in that file. In `MainFormNew.cs`, their occurrences were the one-time assignments in `SetMainManagerControls()`. The assignments did not invoke callbacks or change command state.

The manager's actual command behavior remains in its existing methods (for example, `DoCutBarItemClicked`, `DoUnDoBarItemClicked`, `DoRedoBarItemClicked`, `DoDeleteBarItemClicked`, and `DoOnBarClick`). The legacy form still owns the Syncfusion menu items and forwards their click events to those methods.

This is a source-repository audit, not a guarantee about unknown external assemblies that might have compiled against the public properties.

## Remaining Syncfusion boundary

- `MainFormNew.cs` still uses Syncfusion for visual styles, menu item event routing, docking, tabbed MDI, and serialization.
- `MainFormNew.Designer.cs` still constructs Syncfusion controls.
- `PCE_1.csproj` still contains six Syncfusion references.
- The Syncfusion-based `CodeEditor.cs` remains in the project pending a complete construction/fallback/serialization-path audit.

No project references, binding redirects, licensing files, designer files, or engineering behavior were removed in this phase.

## Validation

- Re-fetched `MainManager.cs` and `MainFormNew.cs` after both edits.
- Confirmed `MainManager.cs` no longer contains Syncfusion XPMenus imports or `BarItem` / `ParentBarItem` property types.
- Confirmed the corresponding menu-property assignments are absent from `MainFormNew.cs`.
- Confirmed the six Syncfusion project references remain; no claim of complete Syncfusion removal is made.
- No build or runtime smoke test was run as part of this source-only phase.
