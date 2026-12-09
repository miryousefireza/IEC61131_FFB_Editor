# Phase 119 — Extend the Syncfusion boundary audit to licensing metadata

## Purpose

The legacy Syncfusion migration guard previously scanned C# source, project files, and runtime configuration, but omitted license and package-registration metadata. That omission could allow the source-code boundary check to pass while the project still carried Syncfusion licensing or package-registration entries.

## Change

`BuildTools/Test-LegacySyncfusionBoundary.ps1` now also scans `.licx` and `.xml` files under `PCE`. The known-consumer allowlist explicitly records the three remaining metadata locations:

- `PCE/licenses.licx`
- `PCE/PkgsDef.xml`
- `PCE/ControlLibrary/PCETreeListView/TreeListView/licenses.licx`

The existing four source consumers and `PCE_1.csproj` / `app.config` remain tracked. Any new Syncfusion mention outside this explicit boundary causes the guard to fail.

## Verified project facts

- The legacy executable still starts through `DXS.PCE.Main.Migrate.MigrateFormLoader` in `PCE_1.csproj`.
- `PCE.Modern` is a separate .NET Framework 4.8 WinForms executable whose `Program.Main` starts `Forms.MainForm`; it is not currently the startup application of `PCE_1`.
- The active legacy Syncfusion code consumers remain `FFB/ST_IL/Editor/CodeEditor.cs`, `Main/Migrate/MainFormNew.cs`, `Main/Migrate/MainFormNew.Designer.cs`, and `Main/Migrate/MainManager.cs`.
- Six Syncfusion assembly references remain in `PCE_1.csproj`. They must not be removed until those active consumers are migrated.
- The package-registration and licensing metadata are intentionally tracked as outstanding migration items, not silently deleted.

## Validation

- The allowlist was checked against every Syncfusion occurrence in C# / project / config / license / package-registration files under `PCE`.
- This phase changes only the migration guard and its documentation. It does not claim that Syncfusion has been removed.
- PowerShell and Windows/.NET Framework execution are unavailable in this environment; the updated guard has not been executed here.
