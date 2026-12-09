# Phase 29 — Syncfusion removal: dependency and completion audit

Date: 2026-12-08
Target: .NET Framework 4.8 / Visual Studio 2019 / WinForms

## Result

This phase deliberately does **not** delete the remaining Syncfusion assemblies. The current source still has six explicit Syncfusion assembly references in `PCE_1.csproj`, and the active application uses APIs from all six. Removing the references without replacing those APIs would leave the legacy application uncompilable.

## Remaining active dependency groups

| Area | Source files | Active API surface | Native replacement required |
|---|---|---|---|
| ST/IL editor | `FFB/ST_IL/Editor/CodeEditor.cs`, `FFB/ST_IL/AutoComplete.cs`, `FFB/ST_IL/Editor/ContextChoiceItem.cs` | Syncfusion `EditControl`, editor buffer/configuration, context-choice and named-image interfaces | A real editor control with equivalent selection, undo/redo, language configuration, completion, bookmarks/breakpoints, and event semantics. A plain `RichTextBox` is not a drop-in replacement. |
| Child document frame | `Main/Migrate/CodeEditorBaseSyncSamp.cs` | Syncfusion `EditControl`, `ChildFrameBarManager`, XPMenus `Bar`, `BarItem`, and `ParentBarItem` | Native editor integration plus `MenuStrip`/`ToolStrip` commands and shortcut routing. |
| Main window shell | `Main/Migrate/MainFormNew.Designer.cs`, `Main/Migrate/MainFormNew.cs` | DockingManager, TabbedMDIManager, XPMenus, popup menus, AppStateSerializer | Native docking/tabbed workspace, menu/toolbar model, and persistence adapter. |
| Command coordinator | `Main/Migrate/MainManager.cs` | Menu item state, docking lifecycle, layout persistence, editor/child-window coordination | A command registry and native control adapter that preserve existing command handlers and enabled/checked state. |

## Assembly references still present

- `syncfusion.core`
- `syncfusion.edit.windows`
- `syncfusion.shared.base`
- `syncfusion.shared.windows`
- `syncfusion.tools.base`
- `syncfusion.tools.windows`

These references are not merely stale project metadata: source code uses types from the corresponding namespaces in the active application path.

## Why the remaining work is not a safe one-line cleanup

1. The editor implementation is tightly coupled to Syncfusion's editor model and has a large surface area. Replacing its base class without porting its behavior would silently remove engineering features.
2. Main-window docking and menus are coordinated across the designer, `MainFormNew`, and `MainManager`; replacing only the designer controls would break command state and window lifecycle behavior.
3. The repository snapshot references vendor assemblies through legacy machine-specific paths. The working environment does not contain Visual Studio 2019, MSBuild, or the full Windows vendor runtime, so a real .NET Framework build and interactive regression test cannot be run here.
4. The earlier dependency audit found a substantial set of referenced third-party binaries missing from the supplied source package. Even after Syncfusion removal, those dependencies must be restored or deliberately migrated before the full solution can build.

## Required completion sequence

1. Implement and test a native ST/IL editor adapter against the existing editor contract; port completion and breakpoint behavior before removing `syncfusion.edit.windows`.
2. Replace `CodeEditorBaseSyncSamp` menus and child-frame toolbar with native WinForms controls while retaining the existing command handlers.
3. Introduce a native docking/tabbed workspace and a layout persistence adapter; migrate `MainFormNew` and `MainManager` together.
4. Remove the six Syncfusion references only after source and resource scans show no remaining type use.
5. Restore the complete dependency set, build the .NET Framework 4.8 solution in VS2019, then test opening/saving projects and ST/IL, FBD, Ladder, SFC, compile/code generation, undo/redo, docking, and project reopen/layout restore.

## Verification performed for this phase

- Confirmed the project targets .NET Framework 4.8.
- Parsed the project and manifest XML successfully in the preceding phase chain; this phase adds documentation only.
- Re-scanned `PCE_1.csproj`: six explicit Syncfusion references remain.
- Re-scanned active source files: four `.cs` files still contain Syncfusion references.
- No build is claimed. The current environment has no `dotnet`, `msbuild`, or `xbuild` executable.
- No GitHub commit is claimed; the GitHub connector returned an internal failure when reading the repository branch, so no verified branch head was available for a safe commit.

## Completion status

**Not complete.** The native controls already migrated in earlier phases remain in place, but complete Syncfusion removal and full legacy-app modernization require the the coordinated editor and shell migrations described in the refreshed audit and Windows/VS2019 regression testing. The separate `PCE.Modern` shell is not yet a full replacement for the legacy engineering application or its compiler/object model.
