# Phase 171 — Isolated native WinForms document host

**Branch target:** `feacture/newGBT`
**Phase:** 1 — Syncfusion replacement
**Status:** implementation prototype added; not integrated into `MainFormNew` and not runtime-validated yet.

## Implementation

`PCE/Main/Docking/NativeDocumentHost.cs` introduces a standalone `UserControl` that hosts the original document `Form` instances in standard WinForms controls:

- A recursive `DocumentGroupLayoutNodeSnapshot` is rendered as nested `SplitContainer` controls.
- Each group is rendered as a `TabControl`; each tab's `Tag` holds the exact original `Form` reference. Captions are presentation only and are never used as identity.
- The original document Form is detached from its MDI parent, changed to `TopLevel = false`, and parented directly into its `TabPage`. No proxy document Form is created, and the existing editor child-control tree remains intact.
- Selecting a tab activates the exact Form in `DocumentGroupLayoutModel`. Focusing an empty group can activate that group without inventing an active document.
- `Form.Close()` remains the close request path. A canceled `FormClosing` leaves the document registered and hosted. Accepted `FormClosed` and direct `Disposed` paths remove model membership.
- Host disposal detaches live Forms and restores their prior parentage/window properties instead of disposing the document Forms as a side effect. When the original parent was an MDI container, the embedded Form is first restored to `TopLevel = true` and only then assigned its original `MdiParent`, matching the WinForms MDI parenting contract.
- Splitter movement updates the model ratio using the stable IDs of groups on either side. `DesktopManager` subscribes to the new `SplitRatioChanged` event so the existing project-scoped layout store can persist user adjustments.
- `CloseAllDocuments` closes a stable snapshot and exposes `IsShuttingDown` during synchronous close handlers. Canceled Forms remain hosted and make the method return `false`.

## Regression coverage added

Six WinForms harness cases cover original-Form hosting and child-control retention, canceled close, accepted close/direct disposal cleanup, nested split groups with duplicate captions and live caption changes, stable-snapshot shutdown with cancellation, and restoration of the original top-level MDI parent state when the isolated host is disposed. Two model cases cover activation of an empty group and updating split ratios by group identity, including reversed group ordering and invalid-ratio rejection.

The Modern test harness registration count is now **61**. The new host source is linked into `PCE.Modern.Tests` and included in `PCE_1.csproj`. `Test-NativeDocumentHostContract.ps1` checks the source boundary and is added to both Windows CI workflows.

## Explicit integration boundary / remaining work

This is an isolated implementation step, not a claim that the Legacy MDI migration is complete:

- `MainFormNew` still uses `TabbedMDIManager`; `NativeDocumentHost` is deliberately not wired into the live shell yet.
- The existing `PageClosing` behavior distinguishes `CloseReason.MdiFormClosing`. The native host's `IsShuttingDown` flag is a hook for a later coordinated migration, but `DesktopManager.PageClosing` has not yet been adapted to it. Do not integrate shutdown until that semantic replacement is implemented and tested.
- Middle-click close, close affordance, document dropdown, context menu, Window menu synchronization, theme, cursor propagation, keyboard routing, and focus-based Undo behavior still need integration work.
- The host's split-tree rendering and ratio update require Windows runtime validation at multiple sizes, including nested splits and minimum panel dimensions.
- No PowerShell guard, .NET Framework build, or WinForms test executable was run in this environment. The source guard and test cases are authored but their execution remains pending Windows CI.

## Gate

Phase 1 remains open. No Syncfusion reference, package, license, binding redirect, Designer control, or binary was removed. Phases 2–4 remain prohibited until the native host is integrated and all Phase 1 exit criteria are verified.


## Follow-up correction — restoring an MDI-hosted Form

The first isolated-host implementation restored `MdiParent` while the Form was still `TopLevel = false`, the state required while it is embedded in a `TabPage`. WinForms MDI parenting requires a top-level Form. The detach path now sets `TopLevel = true` before reassigning the saved `MdiParent`. The regression assertion checks both the original MDI parent reference and the restored top-level state, and the source guard enforces the assignment order.

This correction is source-reviewed only in the current environment; the Windows Forms runtime test remains pending.


## Follow-up — preserve the legacy parent-shutdown close boundary

`DesktopManager.PageClosing` historically skips per-document save validation when WinForms reports `CloseReason.MdiFormClosing`. A native document surface closes embedded Forms explicitly, so that close reason is not a reliable signal for the same parent-shutdown path. `IMdiWindowLayoutHost` now exposes `IsClosingDocumentsForMainWindowShutdown`; `MainFormNew` sets it only while its stable child snapshot is being closed and resets it in `finally`. `DesktopManager.PageClosing` preserves the original MDI reason check and also honors this scoped host signal. Ordinary single-document close requests and the Window-menu close-all command do not set the signal.

The native host remains isolated from `MainFormNew`; this is the lifecycle seam required before the later host integration. The source Guard checks the interface, scoped state, reset path, and PageClosing consumer. Windows runtime validation is still required.
