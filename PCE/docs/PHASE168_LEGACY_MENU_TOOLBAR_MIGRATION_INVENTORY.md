# Phase 1 — Legacy MainForm menu and toolbar migration inventory

## Scope and evidence

This inventory was produced from the current feacture/newGBT branch by inspecting:

- PCE/Main/Migrate/MainFormNew.Designer.cs
- PCE/Main/Migrate/MainFormNew.cs
- PCE/Main/Migrate/MainManager.cs

This is a source inventory, not a claim that the native replacement is implemented or runtime-tested.

## Measured legacy surface

- 72 fields in the Designer use Syncfusion XPMenus types.
- 5 distinct XPMenus types occur: MainFrameBarManager, Bar, ParentBarItem, BarItem and BarStyle.
- 47 Designer Click bindings target methods in MainFormNew.cs.
- 8 Syncfusion Bar objects are declared: bar1 (main menu), barZoom, barFile, barBuild, barEdit, barViewToolboxes, barHelp and tbSelect.
- The same command objects are shared by menus and toolbars. Replacing only the top-level menu would leave toolbar and command-state dependencies behind.

## Click handler map (47)

### File
- biNewProject → biNewProject_Click
- biOpenLocalProject → biOpenLocalProject_Click
- biCloseCurrentPage → biCloseCurrentPage_Click
- biCloseProject → biCloseProject_Click
- biCancelLoadProject → biCancelLoadProject_Click
- biSaveProject → biSaveProject_Click
- biSaveAs → biSaveAll_Click (the legacy handler name is not the control name)
- biPrint → biPrint_Click
- biFileExit → biFileExit_Click

### Edit and selection
- biUndo → biUndo_Click
- biRedo → biRedo_Click
- biCut → biCut_Click
- biCopy → biCopy_Click
- biPaste → biPaste_Click
- biDelete → biDelete_Click
- biFind → biFind_Click
- biFindNext → biFindNext_Click
- biReplace → biReplace_Click (currently hidden)
- biSelect → biSelect_Click
- biSelectArea → biSelectArea_Click
- biSelectPointer → biSelectPointer_Click
- biSelectAll → biSelectAll_Click

### View and tool windows
- biViewProjectExplorer → biViewProjectExplorer_Click
- biViewToolbox → biViewToolbox_Click
- biViewPropertyGrid → biViewPropertyGrid_Click
- biViewVariableBrowser → biViewVariableBrowser_Click
- biViewErrorlist → biViewErrorlist_Click
- biViewOutput → biViewOutput_Click
- biViewSearchResults → biViewSearchResults_Click
- biVewOverview → biVewOverview_Click
- biResetLayout → biResetLayout_Click
- biZoomin → biZoomin_Click
- biZoomout → biZoomout_Click

### Build and tools
- biCheckPage → biCheckPage_Click
- biBuildProject → biBuildProject_Click
- biRebuildProject → biRebuildProject_Click
- biExportToExcel → biExportToExcel_Click
- biImportFromExcel → biImportFromExcel_Click

### Window and help
- biTabbedMDI → biTabbedMDI_Click
- biWindowCascade → biWindowCascade_Click
- biWindowTileHorizental → biWindowTileHorizental_Click
- biWindowTileVertical → biWindowTileVertical_Click
- biCloseAllWindows → biCloseAllWindows_Click
- biHelp → biHelp_Click
- biHelpIndex → biHelpIndex_Click
- biHelpSearch → biHelpSearch_Click
- biAbout → biAbout_Click

## Command and state contracts

MainFormNew.SetMainManagerControls() installs delegates that update menu state from MainManager. The migration must preserve at least these connections:

- Export/Import Excel enabled state.
- I/O Pins submenu visibility.
- Save, Save As, Print, Build, Rebuild and Check Page enabled state.
- Copy and Paste enabled state.
- Close Project, Close Current Page, Open Local Project and New Project enabled state.
- Cancel Load visibility.
- The IMdiWindowLayoutHost and IDockPanelLayoutHost references.

The Window command path is an explicit contract:

| Designer command | Stable command ID passed to MainManager | MainManager behavior |
|---|---|---|
| Tabbed MDI | biTabbedMDI | Reattach the MDI tab host |
| Cascade | biWindowCascade | Detach tab host and cascade MDI children |
| Tile Horizontal | biWindowTileHorizental | Detach tab host and tile horizontally |
| Tile Vertical | biWindowTileVertical | Detach tab host and tile vertically |
| Close All Windows | biCloseAllWindow | Snapshot children, close them, and reattach host in finally |

Note the legacy identifier mismatches: biCloseAllWindows is the control field but its ID is singular biCloseAllWindow; biSaveAs is wired to biSaveAll_Click; biFind displays FindDialog; and biFindNext displays FindDialog Next. These are legacy details to preserve or deliberately reconcile with explicit behavior evidence, not silently normalize.

The active MDI child is reflected in the Window menu by IMdiWindowLayoutHost.SelectMdiChildMenuItem. The native replacement must preserve this checked-state synchronization and dynamic child list.

## Menu structure and toolbar surface

- Main menu: File, Edit, View, Build, Tools, Window, Help.
- File includes New Project, Open submenu, Close, Close Project, Cancel Load, Save, Save As, Print and Exit.
- Edit includes Undo/Redo, Cut/Copy/Paste/Delete, Find/Find Next/Replace, Select Tools submenu and Select All.
- View includes tool-window visibility, Overview, Reset Layout, Zoom In/Out.
- Build includes Check Page, Build Project and Rebuild Project.
- Tools includes Appearance (hidden), Export to Excel and Import from Excel.
- Window includes Tabbed MDI, Cascade, Tile Horizontal/Vertical and Close All; the active document check state is maintained separately.
- Help includes Contents, Index, Search and About.
- Toolbars are Zoom, File, Build, Edit, ViewToolBox, Help and Select. Preserve item order, image resources, separators, visibility, captions and the ability to configure/save toolbar placement where behavior currently exists.

## MDI and docking boundary (must not be treated as menu-only work)

MainFormNew.cs also uses TabbedMDIManager for:
- Attaching to the MDI container.
- Middle-click close behavior.
- Office2007 tab renderer.
- Tab dropdown popup and styling.
- Context menu popup and styling.
- Dropdown and close button visibility.
- MDI child enumeration used by cursor updates.
- Window menu child selection and group persistence.

The existing NativeDockPanelHost replaces tool-pane docking only; it does not replace the Syncfusion document-tab manager or document tab-group state. A standard TabControl alone is not an adequate replacement for the existing MDI/grouping contract.

## Guard added

Test-MainFormNew-DesignerEventBindings.ps1 now also checks that the stable Window command IDs still exist in MainManager.ApplyBarItemClick, that each Window click handler routes to the expected command constant, and that active MDI child selection still updates the checked Window menu item.

This guard is a source-level regression check. It does not prove WinForms runtime behavior or substitute for Windows CI and UI tests.

## Exit criteria before implementation can be marked complete

- Implement standard WinForms MenuStrip and ToolStrip controls in the actual legacy host, not only in the separate PCE.Modern prototype application.
- Preserve all 47 handler behaviors, state delegates, shortcuts, menu hierarchy, separators, icons and hidden/visible states.
- Preserve Window commands, dynamic active-child checks, MDI tab/group behavior, context menus and layout persistence.
- Remove old XPMenus designer instances, Syncfusion style assignments and menu dependencies only after the native controls are fully wired.
- Run both CI workflows and Windows UI/runtime scenarios.


## Verified handler behavior summary

The following operations were read from the current MainFormNew handler bodies. Keep these distinctions during conversion:

- New Project writes an info log and calls MainManager.DoNewProjectClicked.
- Open Local Project calls MainManager.OpenProjectDialog.
- Both Close Current Page and Close Project currently call MainManager.CloseProject. Do not silently reinterpret one as a page-only close.
- Cancel Load calls MainManager.DoCancelLoadProject.
- Save calls MainManager.SaveProject(true); Save As calls MainManager.SaveAsDialog.
- Print calls MainManager.PrintDialog; Exit calls this.Close().
- Undo/Redo call the dedicated MainManager undo/redo handlers.
- Cut/Copy/Paste/Delete call their corresponding MainManager command methods.
- Find opens MainManager.FindDialog; Find Next advances searchResultControl1.showNextItem; Replace currently has an empty handler and the menu item is hidden.
- Select, Select Area, Pointer and Select All call distinct selection-mode/current-page methods.
- Project Explorer, Variable Browser, Error List and Output call MainManager.ShowControl with their respective controls; Toolbox and Property Grid use their dedicated MainManager view handlers.
- Search Results and Overview use dedicated view handlers; Reset Layout calls MainManager.DoResetLayout.
- Zoom In/Out call MainManager.DoZoomIn/DoZoomOut.
- Check Page, Build Project and Rebuild Project call CheckCurrentPage(true), BuildProject and RebuildProject.
- Export/Import call the project-wide Excel methods.
- Window commands route through stable IDs into MainManager.ApplyBarItemClick.
- Help Contents, Index and Search call Help.ShowHelp with distinct HelpNavigator values; About creates and shows Aboutdlg.

These are observed current source behaviors, including legacy oddities. They are not endorsements that every label or method name is ideal.


The source guard also validates the full SetMainManagerControls command-state bridge: export/import, I/O Pins visibility, Save/Save As/Print, Build/Rebuild/Check Page, Copy/Paste, project/page close, Cancel Load visibility, New/Open Local Project, and both shell host references. These checks protect the current Legacy callback contract until each binding is deliberately redirected to a native WinForms item.


## ST/IL Syncfusion editor boundary re-check

- BodyTextual.GetPage currently creates NativeTextualEditorAdapter and assigns it to Page.Editor, then wires PropertyGrid and EditorBase. A source guard was added to Test-MainFormNew-DesignerEventBindings.ps1 to protect this factory path.
- The legacy CodeEditor.cs is still included by PCE_1.csproj and directly derives from Syncfusion EditControl; it imports Syncfusion.Windows.Forms.Edit namespaces. The project also declares CodeEditor.resx as a dependent resource.
- The CodeEditor.resx currently contains only the standard empty RESX schema/headers; however, this alone does not prove that the legacy class can be removed.
- Repository code-search results were incomplete/empty for constructor references. No deletion is justified until a complete repository-wide reference audit covers direct construction, reflection, serialization, designer/resource paths and any plugin/extension loading.
- Therefore CodeEditor.cs, CodeEditor.resx and the six project Syncfusion references remain untouched in this step. This is a known Phase 1 blocker, not a completed migration.


## Phase 1 — MDI consumer audit for NativeDocumentHost integration

Source inspected on commit `07f9cdb38672f47f0f64d82df21ed4705b62d772`:

- `DesktopManager.ShowEditor` is the production Page entry point. It sets `TopLevel=false`, assigns `MdiParent`, enumerates hosted children for duplicate-instance activation, and calls `Show/Activate` for a new Page.
- `DesktopManager.PageClosing` contains dependent-change prompts and cancellation; `PageClosed` performs post-close cleanup and clears the document Undo stack. These are separate phases and must not be collapsed into direct disposal.
- `MainManager.ActiveMdiChild` is already abstracted through `WindowLayoutHost.GetActiveMdiChild()`. Most legacy editor commands consume this property and can remain shell-neutral if the host returns the exact active Page Form.
- `MainManager.OnMdiChildActivate` performs three additional responsibilities: updates the document-group model, calls `DoMdiChildActivated` to synchronize document-dependent panes/toolbars, and updates the Window menu selection. When no documents remain it clears the variable browser. Undo ownership is explicitly focus-based and must not be reassigned from MDI activation.
- `MainManager.ApplyBarItemClick` dispatches Tile Vertical, Tile Horizontal and Cascade through `IMdiWindowLayoutHost.LayoutMdi`; Tabbed MDI dispatches `AttachToMdiContainer`. These commands need explicit native semantics before the old host is removed.
- `MainManager.closeWindows` snapshots the child Forms, detaches the tab manager, requests cancellable `Form.Close()` for each live child and reattaches the manager in `finally`. Native shutdown must preserve stable-snapshot and cancellation behavior without relying on MDI detach.
- `MainFormNew` still directly uses `TabbedMDIManager` for child enumeration, active child lookup, group creation, attach/detach, MDI layout, activation events, tab selection, and main-window shutdown. `DesktopManager.ShowEditor` still has a direct MDI fallback. The existing native host is therefore not yet the production document host.

### Required native bridge contract

1. Add/show and activate the exact `Page` instance; do not identify documents by caption.
2. Expose active document and document enumeration to legacy command dispatch.
3. Publish active-document changes so MainManager can update its panes, toolbars, Window menu and empty-document cleanup.
4. Keep Undo/Redo ownership driven by actual editor focus events.
5. Request close through `Form.Close()`; retain `PageClosing` cancellation and run `PageClosed` cleanup only after accepted close.
6. Close a stable snapshot during shutdown and report/retain documents whose close is canceled.
7. Define and test native equivalents for Tile Horizontal, Tile Vertical, Cascade, Tabbed MDI, group creation/move, and layout persistence.

The lifecycle and command Guard scripts now cover selected parts of this contract. This audit is source-only; it does not prove runtime behavior or justify removing TabbedMDIManager.
