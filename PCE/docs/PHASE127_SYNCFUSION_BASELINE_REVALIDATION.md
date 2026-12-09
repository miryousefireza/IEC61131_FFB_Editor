# Phase 127 — Revalidated Syncfusion migration baseline

## Purpose

Revalidate the supplied phase-126 archive against the stated project goal: remove Syncfusion from the actual engineering application and modernize its WinForms UI without changing engineering behavior.

## Findings from the supplied source archive

- The archive passed ZIP integrity validation.
- `PCE/PCE_1.csproj` still declares six direct Syncfusion references: `syncfusion.core`, `syncfusion.edit.windows`, `syncfusion.shared.base`, `syncfusion.shared.windows`, `syncfusion.tools.base`, and `syncfusion.tools.windows`.
- The active legacy startup object is `DXS.PCE.Main.Migrate.MigrateFormLoader`. `PCE.Modern` is a separate executable with its own `Program.Main`; it is not the startup object of `PCE_1`.
- Four active C# files still contain Syncfusion API references:
  - `PCE/FFB/ST_IL/Editor/CodeEditor.cs`
  - `PCE/Main/Migrate/MainFormNew.cs`
  - `PCE/Main/Migrate/MainFormNew.Designer.cs`
  - `PCE/Main/Migrate/MainManager.cs`
- `PCE/ControlLibrary/PCETreeListView/APIs/APIsWatch.csproj` was checked directly and contains no Syncfusion reference. The previous blocker document's statement that it declares `Syncfusion.Core` was incorrect and has been corrected.
- `PCE/PCE.Modern/PCE.Modern.csproj` contains no Syncfusion project reference.
- `PCE_DLL` contains one Syncfusion-named runtime DLL (`syncfusion.tools.windows.dll`) and numerous Syncfusion XML documentation files. These files are retained; filename matches alone do not establish whether a binary is loaded by the application.
- `PCE/licenses.licx`, `PCE/app.config`, and `PCE/PkgsDef.xml` still contain licensing, binding-redirect, or package-registration metadata.

## Engineering decision

Do not remove the six legacy project references, the remaining Syncfusion binary, or licensing/configuration metadata yet. The legacy editor and shell are still compiled against those APIs. Removing references first would break the actual application rather than complete the migration.

The replacement must be coordinated in two substantial workstreams:

1. Replace `CodeEditor : Syncfusion...EditControl` with a native WinForms editor implementation that satisfies `ITextualEditor` and the inherited `IEditor`, `ICompilable`, and `IUndoable` contracts. Preserve completion, syntax services, diagnostics, breakpoints, debugger state, navigation, undo/redo, clipboard, and printing behavior.
2. Replace `MainFormNew` and `MainManager` Syncfusion docking/MDI/menu/toolbars with native WinForms equivalents, preserving document lifecycle, window layout, command state, and project workflows.

Only after these replacements compile and pass regression checks should the six references, binding redirects, license entries, package registration, and unused runtime files be removed.

## Validation limits

Static inspection and archive integrity checks were performed. No MSBuild/.NET Framework build or WinForms runtime test was possible in this environment. GitHub branch metadata could not be fetched because the GitHub connector returned an internal error; no commit or push was made.

## Boundary-check improvement

The tracked Syncfusion boundary script now scans `.licx` and `.xml` metadata in addition to C#, project, and config files. The three known legacy metadata files are explicitly allowlisted so future unexpected metadata references are detected rather than silently missed.
