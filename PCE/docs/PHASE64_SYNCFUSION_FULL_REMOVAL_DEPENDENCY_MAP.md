# Phase 64 — Syncfusion full-removal dependency map

This phase records the remaining compile-time, designer, runtime, and packaging dependencies before replacing the legacy UI. It intentionally removes no active references: deleting assemblies before their consumers are migrated would leave the main .NET Framework project uncompilable.

## Remaining direct project references

`PCE_1.csproj` still references six Syncfusion assemblies (all version 6.102.0.34):

- `syncfusion.core`
- `syncfusion.edit.windows`
- `syncfusion.shared.base`
- `syncfusion.shared.windows`
- `syncfusion.tools.base`
- `syncfusion.tools.windows`

## Active source consumers

### Text editor — highest-risk dependency

`FFB/ST_IL/Editor/CodeEditor.cs` (1,557 lines) derives from `Syncfusion.Windows.Forms.Edit.EditControl`. Its imports and inherited API usage cover edit-control configuration, read-only text regions, line/column and coordinate conversion, markers/indicators, printing, undo/redo integration, and Syncfusion context-choice APIs. Replacing only the base class or removing the assembly references is not safe. The class is also the implementation of `ITextualEditor` and `ITextualCompletionContext`, so its existing consumers must be preserved or adapted.

The completion popup integration is still coupled to Syncfusion controller/event types, even though some automatic popup calls are currently commented out. The semantic completion model (`AutoComplete` and `ContextChoiceItem`) is already substantially separated and should be retained while its UI surface is replaced.

### Main shell and docking

- `Main/Migrate/MainFormNew.Designer.cs` creates `DockingManager`, `TabbedMDIManager`, `XPMenus` bars/items, and caption-button collections.
- `Main/Migrate/MainFormNew.cs` wires docking, tabbed-MDI, context-menu, and dock-state persistence events.
- `Main/Migrate/MainManager.cs` directly uses Syncfusion docking, menu, tabbed-MDI, status/progress and serialization APIs across many workflows.

These are not just visual controls: `MainManager` persists dock state and routes project, editor, toolbox, property-grid and debugging workflows through them. The replacement needs an explicit panel/layout adapter and command routing before designer types can be removed.

## Non-source Syncfusion footprint

- `PCE_1.csproj`: six assembly references listed above.
- `licenses.licx`: Syncfusion Core licensing entry.
- `app.config`: assembly binding redirects for Syncfusion assemblies.
- `PkgsDef.xml`: legacy SyncFusion package/install registration metadata.
- `ControlLibrary/PCETreeListView/TreeListView/licenses.licx`: another Syncfusion Core licensing entry; verify the owning project before removal.

## Safe migration order

1. Replace the legacy ST/IL editor surface while preserving `ITextualEditor`, body synchronization, parser/compiler hooks, breakpoint mapping, printing, undo/redo and read-only header/footer behavior.
2. Move legacy completion UI to standard WinForms controls while preserving the grammar-driven `AutoComplete` engine and document-scoped context.
3. Replace `DockingManager` and tabbed-MDI with a native docking/panel host and explicit layout persistence.
4. Replace XPMenus and status/progress controls with standard WinForms `MenuStrip`, `ToolStrip`, `StatusStrip` and equivalent command services.
5. Rebuild designer files and migrate `MainManager` docking/menu call sites.
6. Only after source migration, remove references, licensing entries, binding redirects, installer metadata and unused DLLs.
7. Build the full solution in Visual Studio 2019/.NET Framework 4.8 and run project open/save, ST/IL editing, FBD/LD/SFC workflows, compile, debug, dock-state restore and print regression tests.

## Phase 64 result

The dependency map is now explicit. No active Syncfusion dependency was removed in this phase. The main blockers are the legacy editor inheritance and the shell/docking integration; removing references now would break the project.
