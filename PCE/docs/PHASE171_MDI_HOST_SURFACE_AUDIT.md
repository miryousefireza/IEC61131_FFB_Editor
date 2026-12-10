# Phase 171 — IMdiWindowLayoutHost surface and call-site audit

**Branch:** `feacture/newGBT`  
**Inspected source:** current branch files fetched immediately before this audit.  
**Phase 1 status:** open. This is a source audit; no runtime host or behavior was changed.

## Complete interface surface

The internal `IMdiWindowLayoutHost` contract is declared in `PCE/Main/Migrate/MainManager.cs` and currently exposes 37 operations. They fall into these responsibility groups:

| Responsibility | Members |
|---|---|
| Document groups | `CanCreateHorizontalTabGroup`, `CreateHorizontalTabGroup`, `CanCreateVerticalTabGroup`, `CreateVerticalTabGroup` |
| MDI attach/layout/enumeration | `DetachFromMdiContainer`, `AttachToMdiContainer`, `LayoutMdi`, `GetMdiChildren`, `GetActiveMdiChild`, `SelectMdiChildTab`, `SelectMdiChildMenuItem` |
| Main-window identity/state | `GetMainWindowForm`, `PulseMainWindowTopMost`, `ActivateMainWindow`, `ActivateMainWindowNormally`, `SetMainWindowEnabled`, `SetMainWindowText`, `RefreshMainWindow`, `SetMainWindowState`, `SetMainWindowIcon`, `CloseMainWindow` |
| Cursor propagation | `GetCursor`, `SetCursor`, `PastCursor`, `WaitCursor`, `DefaultCursor`, `GetLastCursor` |
| UI thread and layout | `IsMainWindowInvokeRequired`, `BeginInvokeOnMainWindow`, `InvokeOnMainWindow`, `SuspendMainWindowLayout`, `ResumeMainWindowLayout` |
| Activation and close lifecycle | `SubscribeMdiChildActivate`, `CloseMdiChild` |
| MDI transition and restore | `LockHostedFormForMdiChanges`, `RestoreTabGroupStates` |
| Legacy visual integration | `SetDockingVisualStyle` |

## Direct Syncfusion dependencies still present at the adapter boundary

The current explicit implementation in `MainFormNew.cs` delegates the following methods directly to `TabbedMDIManager`:

- Horizontal and vertical group capability/creation.
- Detach and attach.
- MDI child enumeration.
- Group-state restore.
- Middle-button close, tab renderer, close button, dropdown and context menu setup in the constructor.
- Tab renderer changes in theme switching.

Other methods are implemented with WinForms Form APIs, but that does not make the overall host native: the same forms are still assigned to `MdiParent`, and the active child comes from `Form.ActiveMdiChild`.

## Call-site and semantic findings

1. **Group operations are stateful, not cosmetic.** MainManager exposes group commands and checks capability before invoking creation. A replacement must report capability consistently with its actual group model and must preserve active group/document semantics.
2. **Attach/detach are used as transitions.** MainManager invokes these around window-layout changes and close-all operations. The replacement cannot implement them as no-ops; it must define what happens to document parenting, group membership, active selection and restore state during each transition.
3. **Enumeration has compatibility significance.** `DesktopManager.ShowEditor` and close paths use `GetMdiChildren()`; the previous audit established that Syncfusion's collection must not be assumed equivalent to `Form.MdiChildren`. The new host must return the actual live hosted Page instances in a stable snapshot.
4. **Activation is consumed centrally.** MainManager subscribes to `SubscribeMdiChildActivate` and its handler updates editor panes, toolbars, Window-menu check state and Variable Browser state. A native host must raise this event for tab and group activation, not only for WinForms MDI activation.
5. **Close must remain transactional.** `CloseMdiChild` is used by DesktopManager's normal removal path. It must call `Form.Close()`, keep host membership until FormClosing has accepted the close, and retain the same Page if closing is cancelled.
6. **Internal disposal is a separate path.** `DesktopManager.ClosePage` and other internal cleanup paths dispose pages without user-close prompts. The host needs a disposal notification/bookkeeping path that does not re-enter the user close transaction.
7. **Cursor and UI-thread methods cover all hosted documents.** The current MainFormNew implementation loops through the Syncfusion child collection for cursor changes. A replacement must use its own live-document snapshot, including documents in inactive groups.
8. **Restore timing is independent of the interface method name.** `RestoreTabGroupStates` currently calls `LoadTabGroupStates()` immediately. The native implementation needs pending restore data so group membership can be applied when project pages are created later.
9. **Visual-style method is not fully isolated.** The current method updates NativeDockPanelHost and still changes Syncfusion MainFrameBarManager and TabbedMDIManager renderer styles. Removing the tab manager therefore also requires revisiting this theme path and the menu/toolbar replacement.

## Required native-host design before wiring

The first production increment should be a standalone, deterministic document/group model with no Form parenting side effects. It should define:

- Identity-keyed document entries for the real Page instance.
- Stable group IDs and horizontal/vertical split topology.
- Active group and active document per group.
- Add/select/move/remove operations with explicit invariants.
- Snapshot enumeration and pending restore state.
- Event contracts for document activation and disposal.

A separate Windows Forms harness must then validate actual Form hosting and cancellable close behavior before the model is connected to `MainFormNew` or `DesktopManager.ShowEditor`. The existing legacy MDI route must remain intact until the integrated replacement is ready.

## Validation boundary

- **Verified:** `IMdiWindowLayoutHost` declaration, its explicit `MainFormNew` implementation, and relevant MainManager/DesktopManager call sites were read from the target branch.
- **Not verified:** no build, PowerShell guard, automated test or Windows runtime test was executed for this audit.
- **Not changed:** no production code, Designer, package, assembly, license, binding redirect or project setting.
- **Gate:** Phase 1 remains open. Phases 2–4 remain prohibited.
