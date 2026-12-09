# Real application integration: verified blockers and completion plan

## Current verified state

- The legacy engineering application (`PCE_1`) and the separate native host (`PCE.Modern`) target .NET Framework 4.8.
- `PCE_1.csproj` still starts `DXS.PCE.Main.Migrate.MigrateFormLoader`; `PCE.Modern` is a separate executable whose `Program.Main` starts `Forms.MainForm`. The native host is not yet the startup application of the legacy project.
- `PCE.Modern` provides native ST/IL editing, document tabs, project-folder browsing, read-only legacy metadata inspection, and a read-only FBD placeholder.
- Its Build command is intentionally not connected to the legacy IEC parser/compiler/code generator.
- The legacy project/session model, compiler/code-generation source, and FBD/Ladder/SFC implementation remain in `PCE_1`; they are not yet wired into `PCE.Modern`.
- The supplied archive includes `PCE_DLL` and many legacy binary dependencies. Do not report that directory as absent.

## Verified Syncfusion dependency state

- `PCE_1.csproj` contains six direct Syncfusion references: `syncfusion.core`, `syncfusion.edit.windows`, `syncfusion.shared.base`, `syncfusion.shared.windows`, `syncfusion.tools.base`, and `syncfusion.tools.windows`.
- A normalized scan of the project `HintPath` values found exactly six unresolved paths in this archive, and all six point to those Syncfusion DLLs. Other HintPath targets in this project resolve in the supplied tree.
- Four C# source files still consume Syncfusion APIs: `FFB/ST_IL/Editor/CodeEditor.cs`, `Main/Migrate/MainFormNew.cs`, `Main/Migrate/MainFormNew.Designer.cs`, and `Main/Migrate/MainManager.cs`.
- Revalidation of `ControlLibrary/PCETreeListView/APIs/APIsWatch.csproj` found no Syncfusion reference in the supplied phase-126 source archive; it is not currently an identified Syncfusion project-reference blocker.
- Licensing/configuration metadata remains in `licenses.licx`, `app.config`, and `PkgsDef.xml`.
- The archive's `PCE_DLL` folder contains one Syncfusion-named runtime DLL (`syncfusion.tools.windows.dll`) plus numerous Syncfusion XML documentation files. These are not proof that each documented assembly is deployed or loaded; retain them until runtime dependency tracing confirms they are unused.

## Remaining engineering work

1. **Native ST/IL editor:** replace the Syncfusion `EditControl` base in `CodeEditor` while preserving the editor contract and all parser, completion, undo/redo, breakpoint, and debugger behavior. A plain `RichTextBox` is not a drop-in replacement.
2. **Native shell:** replace `MainFormNew` docking, MDI, menus, toolbars, and layout serialization with native WinForms equivalents. Migrate `MainManager` in the same change set so command state and window lifecycle remain consistent.
3. **Other project:** determine whether `APIsWatch` is maintained/deployed; migrate or retire its Syncfusion reference deliberately.
4. **Metadata cleanup:** after all consumers are removed, delete the six assembly references, licensing entry, binding redirects, and package registration.
5. **Engineering integration:** connect real project open/save, object deserialization, parser/compiler/build, diagnostics, FBD/Ladder/SFC editors, and serialization to the native host. Compare outputs and round-trip results against the legacy application.
6. **Regression:** build and test on Windows with Visual Studio 2019 and .NET Framework 4.8.

## Environment and repository access

This environment has no `MSBuild`, `dotnet`, `csc`, `mcs`, or Mono, so no successful Windows/.NET Framework build or interactive test is claimed. GitHub repository metadata access returned an internal connector error, and direct network access to github.com failed DNS resolution. No commit or push has been performed. A commit must not be created until the branch head is fetched and the change is based on that verified head.

## Required next input

The immediate missing build inputs are the authorized Syncfusion 6.1.0.34 assemblies (or a Windows build environment where that installed version is available), not the entire `PCE_DLL` folder. Do not send license keys or credentials.
