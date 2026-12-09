# Phase 94 — Track the remaining legacy Syncfusion boundary

## Active consumers in the uploaded source snapshot

| File | Active references | Responsibility |
|---|---:|---|
| `PCE/FFB/ST_IL/Editor/CodeEditor.cs` | 5 | Legacy ST/IL editor derives from `EditControl` and uses Syncfusion editor APIs. |
| `PCE/Main/Migrate/MainFormNew.Designer.cs` | 208 | DockingManager, TabbedMDIManager, XPMenus, and docking caption-button construction. |
| `PCE/Main/Migrate/MainFormNew.cs` | 2 | Runtime docking and layout serialization integration. |
| `PCE/Main/Migrate/MainManager.cs` | 4 | Docking/menu/style/serialization integrations in the legacy manager. |
| `PCE/PCE_1.csproj` | 18 | Six direct Syncfusion assembly references and their project metadata. |
| `PCE/app.config` | 4 | Four Syncfusion binding redirects. |

Comment-only mentions in `IEditor.cs`, `AutoComplete.cs`, and the vendor-neutral contracts are not active code dependencies and are excluded from the boundary scan.

## Changes

- Added `PCE/BuildTools/Test-LegacySyncfusionBoundary.ps1` with an explicit allowlist for the six active consumer/configuration files above.
- The guard scans C# source, project files, and application config, strips comments, and fails if a new active Syncfusion reference appears outside the allowlist.
- Added the guard to the Modern Windows CI workflow beside the existing Modern-layer no-Syncfusion guard.

## Remaining packages

The legacy project still directly references `syncfusion.core`, `syncfusion.edit.windows`, `syncfusion.shared.base`, `syncfusion.shared.windows`, `syncfusion.tools.base`, and `syncfusion.tools.windows`. No vendor binaries or references are removed in this phase because the six active consumers remain.

## Validation

- A source scan against the uploaded archive matched exactly the six allowlisted files; no additional active references were found.
- `git diff --check` passed.
- PowerShell execution and the Windows build are pending because PowerShell/.NET tooling is unavailable in this environment. CI will run the new guard after the patch is applied remotely.
