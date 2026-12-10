# Phase 1 — Increment 91: Native MDI bridge audit

## Objective
Reconcile the current IMdiWindowLayoutHost contract with NativeDocumentHost before connecting the native host to the production shell.

## Change made

A source review found that MainManager.ApplyBarItemClick("Close") still called ActiveMdiChild.Close() directly even though IMdiWindowLayoutHost.CloseMdiChild(Form) already existed and the migration log recorded host-routed close behavior.

The command now captures the active Form once and calls WindowLayoutHost.CloseMdiChild(activeDocument). This keeps the normal cancellable Form.Close() path behind the shell host contract. The existing MainFormNew implementation checks exact Form identity and does not call Dispose().

The Test-NativeMdiLifecycleContract.ps1 source guard now requires this dispatch path and rejects a direct ActiveMdiChild.Close() call in the Close command.

## Contract parity map

| Existing shell operation | Native capability | Assessment |
|---|---|---|
| GetMdiChildren | INativeDocumentPageHost.GetDocuments | Equivalent data source exists; shell bridge not connected |
| GetActiveMdiChild | ActiveDocument | Equivalent state exists; activation/event bridge still required |
| CloseMdiChild | RequestDocumentClose | Cancellable close exists; Close command now routes through host abstraction |
| CloseAllMdiChildren | CloseAllDocuments | Stable-snapshot shutdown exists; main-window shutdown ordering still needs Windows validation |
| SelectMdiChildTab | SelectDocument | Exact Form selection exists; Window menu synchronization remains external |
| Horizontal/vertical group creation | DocumentGroupLayoutModel.CreateSplitGroup | Split primitive exists; old manager's CanCreate/placement semantics are not yet proven equivalent |
| AttachToMdiContainer / DetachFromMdiContainer | No direct native equivalent | Legacy MDI mode switching must be retired or explicitly mapped |
| LayoutMdi(Tile/Cascade) | No direct native equivalent | Must not be silently mapped to a different split layout |
| RestoreTabGroupStates | DesktopManager document-layout restore model/store | Persistence model exists; shell-to-host restore sequence still needs a bridge |
| LockHostedFormForMdiChanges | No verified native equivalent | Keep legacy behavior until purpose and required coordination are understood |
| SetDockingVisualStyle | Native host has no verified equivalent contract | Theme parity remains open |
| SelectMdiChildMenuItem | Native Window menu exists | Selection synchronization must be wired and tested |

## Important boundary

NativeDocumentHost must remain disconnected from MainFormNew until the bridge covers the unresolved operations and Windows lifecycle tests pass. In particular, do not claim that a split model alone replaces MDI Tile/Cascade or attach/detach behavior.

## Validation

- Git source was re-read after each change.
- Static source checks confirmed the Close command dispatches through WindowLayoutHost.CloseMdiChild(activeDocument).
- The Modern runner is registered for 86 tests; the native-host guard expects 86 and includes the three recovered lifecycle regressions plus the language-configuration regression.
- PowerShell Guards, .NET Framework 4.8 build, Modern test execution and Windows Forms runtime tests were not run in this environment.

## Gate

Phase 1 remains open. No Syncfusion reference, DLL, license, binding redirect or installer metadata was removed. The next safe step is to define and test the native bridge for group operations, restore, Window-menu synchronization and shutdown coordination before any production connection.
