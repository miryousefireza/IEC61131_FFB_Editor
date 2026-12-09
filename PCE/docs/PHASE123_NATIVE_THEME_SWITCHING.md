# Phase 123 — Native WinForms theme switching

## Implemented

- Replaced the fixed dark-only palette in `PCE.Modern/Theme.cs` with a centralized runtime palette supporting dark and light themes.
- Added a View-menu `Dark theme` toggle.
- Applied palette changes to the main shell, project explorer, menus/toolbars, output pane, document tabs, and native ST/IL editor.
- Added `DarkTheme` to `WindowLayoutState`; the selected theme is restored at startup and saved with the existing window-layout settings.
- Added `CodeEditorView.ApplyTheme()` so an already-open editor refreshes its colors and syntax highlighting when the theme changes.

## Scope and boundaries

- This modernizes the separate `PCE.Modern` native WinForms host. It does not yet replace the legacy `PCE_1` startup path or connect the modern host to the legacy `PouBase`, `VariableManager`, compiler, debugger, or FBD/Ladder/SFC models.
- No Syncfusion consumer has been removed by this phase. The four legacy source consumers and six `PCE_1.csproj` assembly references remain until their native replacements are integrated.
- Existing layout files remain compatible: older files without the `DarkTheme` property use the default dark theme.

## Validation

- Static checks: modified C# files have balanced braces; `PCE.Modern.csproj` and `PCE_1.csproj` parse as XML; theme symbol references were inspected.
- No .NET Framework build or GUI interaction test was run because this environment does not provide MSBuild, Visual Studio, or a .NET compiler.
