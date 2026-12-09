# Phase 72 — Syncfusion dependency audit and safe removal sequence

## Result

This phase is an inventory and migration-planning step. It deliberately does **not** remove vendor references: the current legacy application still compiles against Syncfusion APIs, and deleting the assemblies now would break the Windows project.

The audit was performed against the Phase 71 source archive (2,327 ZIP entries; 2,075 files; 151,303,337 uncompressed bytes).

## Confirmed dependency surface

### Project references

`PCE_1.csproj` contains six direct Syncfusion assembly references:

- `syncfusion.core`
- `syncfusion.edit.windows`
- `syncfusion.shared.base`
- `syncfusion.shared.windows`
- `syncfusion.tools.base`
- `syncfusion.tools.windows`

Their HintPath values point to a developer-machine installation under `C:\Program Files\Syncfusion\Essential Studio\6.1.0.34\...`; this is itself a reproducibility risk independent of the migration.

### Runtime/configuration/licensing

- `PCE/app.config` contains four Syncfusion binding redirects: Shared.Base, Shared.Windows, Core, and Edit.Windows.
- `PCE/licenses.licx` contains a Syncfusion.Core licensed-component entry.
- `PCE/ControlLibrary/PCETreeListView/TreeListView/licenses.licx` contains another Syncfusion.Core licensed-component entry.
- The `PCE_DLL` directory includes Syncfusion vendor assemblies/XML documentation. These must not be deleted until the replacement build and runtime have been verified and redistribution/licensing has been reviewed.

### Source consumers

The substantive direct source consumers are:

1. `FFB/ST_IL/Editor/CodeEditor.cs` — derives from `Syncfusion.Windows.Forms.Edit.EditControl` and uses the vendor editor's configuration, text buffer, marker, event, and syntax APIs. This is the highest-risk migration and must be replaced as a complete adapter/control implementation, not by changing the base class alone.
2. `Main/Migrate/MainFormNew.Designer.cs` — generated form setup constructs the Syncfusion DockingManager, TabbedMDIManager, XPMenus bars/items, caption buttons, and theme-specific UI.
3. `Main/Migrate/MainFormNew.cs` — uses Syncfusion runtime serialization and docking/tabbed-MDI APIs.
4. `Main/Migrate/MainManager.cs` — uses Syncfusion runtime serialization, docking/tool APIs, XPMenus, and vendor-specific visual-style/brush types.

Other matches in `Interfaces/IEditor.cs`, `PCE.Completion.Contracts/EditorCompletionContracts.cs`, and `FFB/ST_IL/AutoComplete.cs` are explanatory comments or vendor-neutral contracts, not executable Syncfusion API usage. `ContextChoiceItem.cs` no longer implements a Syncfusion image interface. Do not treat every textual occurrence of the word Syncfusion as a compile dependency.

## Safe migration order

1. **Keep the legacy executable buildable.** Do not remove references, redirects, licensing entries, or vendor binaries while the legacy controls are still compiled.
2. **Finish the editor adapter boundary.** Move every editor operation needed by parser, compiler, debugger, diagnostics, printing, undo/redo, and completion behind vendor-neutral contracts. The existing `ITextualEditor` and `ITextualCompletionContext` are partial seams, not proof that the implementation is independent.
3. **Implement and test the native ST/IL editor against the real legacy model.** It must preserve Body load/save, dirty state, undo/redo, breakpoints, diagnostics, navigation, print behavior, and parser/compiler callbacks before the old `CodeEditor` can be removed.
4. **Replace the shell controls.** Rebuild docking panes, tabbed documents, menu/toolbar commands, context menus, layout persistence, and window lifecycle in native WinForms. Keep command handlers and project model logic unchanged where possible.
5. **Remove Syncfusion from project metadata only after source migration.** Then remove the six references, binding redirects, and licensing entries that are no longer required.
6. **Verify vendor binaries by assembly reference graph.** Remove only Syncfusion binaries proven unused by all remaining projects and runtime/plugin loading paths. Do not remove Janus, Northwoods.Go, or unrelated vendors as part of this task.
7. **Build and regression test on Windows/.NET Framework 4.8.** Clean/rebuild all solutions; test project open/save, ST/IL editing, completion, diagnostics, breakpoints/debugging, FBD/Ladder/SFC workflows, docking/layout restore, import/export, and printing. Only then mark Syncfusion removal complete.

## Completion status

- Syncfusion removed: **No**.
- Legacy model/compiler integrated into `PCE.Modern`: **Not yet demonstrated**.
- Full .NET Framework 4.8 build: **Not run in this environment**.
- Windows UI/runtime regression suite: **Not run**.
- This phase establishes a verified dependency inventory and a safe order of operations; it is not a completion claim.
