# Phase 166 — Syncfusion removal boundary audit

## Scope

This phase records the current, re-fetched dependency boundary before changing the legacy WinForms shell. It intentionally makes no runtime or engineering-logic changes.

## Verified source state on `feacture/newGBT`

The branch was re-fetched at commit `ef61d13ae58c593e3b38c7c2b46571e18b7e77ea`.

### 1. Main window remains a live Syncfusion boundary

`PCE/Main/Migrate/MainFormNew.cs` still:

- Imports `Syncfusion.Runtime.Serialization` and `Syncfusion.Windows.Forms.Tools`.
- Implements the legacy MDI/docking host using Syncfusion docking and tabbed-MDI controls.
- Saves and restores docking state through `AppStateSerializer`.
- Maps legacy visual-style and Office 2007 theme settings to Syncfusion types.
- Binds the legacy manager's commands to Syncfusion menu items.

`PCE/Main/Migrate/MainFormNew.Designer.cs` constructs the Syncfusion menu, toolbar, docking, and tabbed-MDI controls. Its designer/resource surface is therefore not safe to delete or regenerate as a standalone cleanup.

### 2. MainManager is only partially shell-neutral

`PCE/Main/Migrate/MainManager.cs` already defines `IMdiWindowLayoutHost` and routes MDI/docking operations through `WindowLayoutHost`. This is a useful seam for replacing the legacy shell.

However, `MainManager.cs` still imports `Syncfusion.Windows.Forms.Tools.XPMenus` and exposes legacy `BarItem` / `ParentBarItem` properties. The current source still has a direct Syncfusion menu-command type boundary. These properties need a repository-wide consumer audit before their types or names are changed.

### 3. Text editor migration has two implementations

- `PCE/FFB/ST_IL/Editor/CodeEditor.cs` derives from Syncfusion `EditControl` and imports the Syncfusion Edit namespaces.
- `PCE/FFB/ST_IL/Editor/NativeTextualEditorAdapter.cs` is a vendor-neutral `UserControl` implementing the legacy textual-editor contracts and hosts `PCE.Modern.Controls.CodeEditorView`.
- `PCE/PCE.Modern/Controls/CodeEditorView.cs` uses native WinForms controls, including `RichTextBox`.

The project file includes both editor source files. The existence of the native adapter proves that a replacement path has been implemented, but does not by itself prove that every editor creation path uses it. Do not remove `CodeEditor.cs`, its designer/resources, or Syncfusion Edit references until all factories, deserialization paths, and runtime creation paths are traced.

### 4. Project-level Syncfusion references remain

`PCE/PCE_1.csproj` still contains six Syncfusion assembly references:

- `syncfusion.core`
- `syncfusion.edit.windows`
- `syncfusion.shared.base`
- `syncfusion.shared.windows`
- `syncfusion.tools.base`
- `syncfusion.tools.windows`

`PCE/app.config` still contains four Syncfusion binding redirects. The project also still embeds `licenses.licx`. These entries are expected while the legacy shell and legacy editor remain compiled; removing them now would make the project inconsistent.

## Safe migration order

1. Trace all construction and selection paths for `CodeEditor` and `NativeTextualEditorAdapter`; record the active path and any fallback/deserialization path.
2. Finish removing Syncfusion menu-item types from the manager behind a neutral command contract. Before changing public properties, search all project consumers and adapt them in the same change.
3. Replace the Syncfusion implementation of `IMdiWindowLayoutHost` with a native host while preserving MDI activation, tab grouping, docking visibility, floating state, and layout persistence behavior.
4. Replace the legacy menu/toolbar and docking designer surface only after the new host and command routing cover the existing actions.
5. Remove the six assembly references, binding redirects, licensing inputs, and any remaining Syncfusion files only after source, designer, resource, build, and runtime checks show no remaining dependency.

## Explicit non-goals for this phase

- No changes to compiler, parser, FBD/ST/IL document models, debugging, project loading, or engineering workflows.
- No deletion of legacy editor files or Syncfusion binaries.
- No startup switch to the incomplete modern shell.
- No claim that the project builds or that runtime behavior has been validated.

## Validation

- Re-fetched the branch ref and confirmed its starting commit.
- Re-fetched the project file, app config, MainManager, MainFormNew, its designer, and both textual-editor implementations.
- Confirmed the six project references and four app.config binding redirects remain.
- No build or runtime test was run in this documentation-only phase.
