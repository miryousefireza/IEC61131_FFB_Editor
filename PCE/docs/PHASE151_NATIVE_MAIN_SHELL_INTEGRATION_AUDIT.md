# Phase 151 — Native main-shell integration boundary audit

## Verified startup path

- `PCE_1.csproj` still declares `DXS.PCE.Main.Migrate.MigrateFormLoader` as its startup object.
- `MigrateFormLoader.Main` starts `MainFormNew.Instance` and passes it to `Application.Run`.
- `PCE.Modern/Program.cs` starts a different executable path: `DXS.PCE.Modern.Forms.MainForm`. It is not the startup form for `PCE_1`.

## Why the existing Modern form cannot replace the main shell yet

The current `PCE.Modern.Forms.MainForm` is a native WinForms shell, but its own menu and workspace make the integration boundary explicit:
- Build is labelled as pending compiler migration and calls an explanation path, not the legacy compiler.
- The FBD workspace is a read-only placeholder.
- Legacy project/POU inspection uses the modern project's source-document and descriptor model; it does not instantiate the complete legacy POU/session graph.
- It does not host the legacy project explorer, property grid, variable browser, toolbox, error list, debugger windows, or the real FBD/Ladder/SFC editor lifecycle.

It must not be made the startup form of `PCE_1` by changing only `StartupObject` or `Application.Run`.

## Actual Syncfusion shell boundary

### `MainFormNew.Designer.cs`

The designer declares and configures:
- `DockingManager` and `TabbedMDIManager`;
- XPMenus `MainFrameBarManager`, `Bar`, `ParentBarItem`, and `BarItem`;
- the engineering panels: `ProjectExplorer`, `PCEToolbox`, `PCEPropertyGrid`, `VariableBrowser`, `ErrorlistView`, `OutputView`, search results, overview, and FBD debugging window;
- docking layout and menu/toolbar state.

### `MainFormNew.cs`

The constructor calls `InitializeComponent`, attaches the MDI manager, opens the grammar, creates the error manager, initializes undo/redo menu state, and then registers the actual controls into static/instance properties on `MainManager`. The form also saves docking state through `AppStateSerializer`.

### `MainManager.cs`

This is not just a menu click handler. It directly stores and uses Syncfusion types, including `DockingManager`, `TabbedMDIManager`, `BarItem`, and `ParentBarItem`, and contains docking lifecycle, command-state, menu construction, undo/redo menu, window, and project workflows. Replacing only the designer controls would leave these consumers uncompilable or behaviorally disconnected.

## Safe migration order

1. Keep `MigrateFormLoader` and the existing startup unchanged while the native host is not functionally complete.
2. Introduce native WinForms shell contracts for command state, document tabs, dockable tool windows, and persisted layout. Keep these contracts independent of Syncfusion types.
3. Port the shell's control registration and command dispatch away from concrete XPMenus and docking objects. Preserve each existing `MainManager` command and project/session workflow; do not replace them with no-op handlers.
4. Replace docking/MDI behavior with a native panel/tab implementation and migrate layout persistence from Syncfusion serialization.
5. Host the existing engineering panels and editors in the native shell. Validate project open/close, POU activation, property editing, variable browsing, diagnostics, undo/redo, debug, and close/save lifecycle.
6. Only after the native shell is a functional host, change the startup path and remove Syncfusion references, licensing entries, redirects, and runtime artifacts.

## Additional audit correction

`PCE/ControlLibrary/PCETreeListView/APIs/APIsWatch.csproj` currently contains only framework references (System, System.Data, System.Drawing, System.Windows.Forms, System.Xml); it has no Syncfusion reference. It is not a current Syncfusion project-reference blocker.

The active shell consumers remain `MainFormNew.cs`, `MainFormNew.Designer.cs`, and `MainManager.cs`. The legacy `CodeEditor.cs` is also still a source-level Syncfusion consumer and must be checked for any remaining direct instantiation before its compile item/reference can be removed.

## Validation limits

This is a source-level integration audit, not a completed shell migration. No startup switch was made. No claim is made that Syncfusion has been removed. The Legacy PCE workflow for `c10d49c` was still running at the time of this audit.
