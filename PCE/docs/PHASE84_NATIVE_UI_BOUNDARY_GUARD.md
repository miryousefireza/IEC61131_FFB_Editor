# Phase 84 — Native UI boundary guard and migration baseline

## Goal

Continue the removal of Syncfusion without breaking the existing .NET Framework 4.8 legacy application. This phase establishes an enforceable boundary: new native editor and shared-contract code must not acquire Syncfusion compile-time dependencies.

## Verified baseline on `feacture/newGBT`

- Repository head before this phase: `063c80930d523f0f63bbe9de690e843e636fb082`.
- `PCE.Modern.sln` builds independently and its project has no Syncfusion assembly or package reference.
- The current native UI host is a separate WinForms application; it is not yet a replacement for the complete legacy application.
- The legacy `PCE_1.csproj` still has six direct Syncfusion references: `syncfusion.core`, `syncfusion.edit.windows`, `syncfusion.shared.base`, `syncfusion.shared.windows`, `syncfusion.tools.base`, and `syncfusion.tools.windows`.
- Active legacy source consumers remain:
  1. `PCE/FFB/ST_IL/Editor/CodeEditor.cs` — Syncfusion EditControl inheritance and editor-specific APIs.
  2. `PCE/Main/Migrate/MainFormNew.Designer.cs` — docking, tabbed-MDI, and XPMenus construction.
  3. `PCE/Main/Migrate/MainFormNew.cs` — docking, MDI, and layout serialization.
  4. `PCE/Main/Migrate/MainManager.cs` — docking/menu/status and serialization APIs.
- Remaining non-source integration points include application binding redirects, licensing entries, and legacy package metadata. Vendor binaries are retained until the complete runtime reference graph is verified.

## Changes in this phase

- Added `PCE/BuildTools/Test-NoSyncfusionInModern.ps1`.
- The guard scans `PCE.Modern`, `PCE.Completion.Contracts`, and `PCE/Shared` C# and MSBuild source for Syncfusion compile-time tokens, ignoring C# comments.
- The GitHub Actions build runs this guard before restoring/building the native solution. This prevents new coupling while legacy migration proceeds.
- No legacy references, licensing entries, or vendor binaries are removed in this phase because their consumers still exist.

## Next migration sequence

1. Complete a vendor-neutral ST/IL editor adapter contract covering text/body synchronization, dirty state, undo/redo, navigation, diagnostics, breakpoints, read-only regions, and printing.
2. Implement the native editor against the real legacy document/body model and prove round-trip save/load before replacing `CodeEditor`.
3. Replace completion popup integration while retaining the grammar-driven completion engine.
4. Replace docking/tabbed-MDI and menu/status integration in the main shell.
5. Migrate remaining Syncfusion consumers and only then remove project references, redirects, licensing metadata, package registrations, and unused assemblies.
6. Build the legacy and modern solutions on Windows/.NET Framework 4.8 and run workflow regression tests before declaring full removal.

## Acceptance

- The new dependency-boundary guard passes in CI.
- `PCE.Modern.sln` Release build succeeds.
- Legacy Syncfusion dependencies remain explicitly documented; this phase does not claim complete removal.
