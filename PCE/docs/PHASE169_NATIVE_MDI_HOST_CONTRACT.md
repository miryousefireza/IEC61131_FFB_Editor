# Phase 169 — Native WinForms MDI host contract

## Status

Phase 1 only. This is a source-backed implementation contract, not a claim that the MDI replacement is implemented or runtime-tested. Syncfusion remains in use in `MainFormNew`; no dependency is removed by this document.

## Why a simple TabControl replacement is unsafe

The current Legacy editor host has two distinct state owners:

- `DesktopManager.Pages` is the application-owned document registry. It tracks editor pages and maps undo managers back to their owning pages.
- `TabbedMDIManager.MdiChildren` is the current UI host's view of the forms it manages, including its tab/group state.

These collections are not interchangeable. The native host must keep the UI document collection synchronized with the application registry without treating captions as identities.

## Verified document-opening contract

Observed in `PCE/Main/Docking/DesktopManager.cs`:

1. `ShowEditor(Page, Form)` sets `editorPage.TopLevel = false`.
2. It assigns `editorPage.MdiParent = mainPage`.
3. If the page is already visible, it enumerates `IMdiWindowLayoutHost.GetMdiChildren()`, activates the exact form instance, brings it forward, then calls `SelectMdiChildTab(form)`.
4. Otherwise it calls `Show()` and `Activate()`.
5. It preserves the editor's read-only policy after hosting.

The native implementation must therefore host the existing `Page` form instances; creating proxy document forms or resolving tabs by caption is not equivalent.

## Verified close and disposal contract

Observed in `DesktopManager.PageClosing`, `PageClosed`, and `RemovePage`:

- `PageClosing` receives the actual WinForms `FormClosing` path and checks dependent changes, unsaved undo state, and dependent undo actions.
- The user can choose to save the project. Declining can set `e.Cancel = true`; in one dependent-tree-action path it also performs targeted undo before returning.
- `PageClosed` performs post-close save/discard handling, removes the page from the application registry through `RemovePage`, and clears its undo stack.
- `RemovePage` detaches page/undo listeners, clears the BodyBase.Page back-reference, removes the page from `DesktopManager.Pages`, asks `IMdiWindowLayoutHost.CloseMdiChild(page)` to close the hosted form, and disposes it.
- `MainFormNew.IMdiWindowLayoutHost.CloseMdiChild` currently checks membership in `tabbedMDIManager.MdiChildren` and calls `Form.Close()`. It deliberately does not call `Dispose()` directly because the normal close path may be cancelled.

**Required invariant:** a native host must not remove a document tab, detach the page, or dispose the form before the normal `Form.Close()` / `FormClosing` decision has completed. A cancelled close must leave the same live page available and selected/activatable.

## Verified shutdown contract

Observed in `MainFormNew.DoMainPageClosing`:

- It snapshots `tabbedMDIManager.MdiChildren` before detaching the manager because detaching can change the manager's internal child collection.
- It detaches the MDI manager, then closes each non-disposed child from the stable snapshot.
- The form's normal closing path also calls `MainManager.DoSaveEventLogger()`.

The replacement must preserve snapshot-before-detach semantics and must not enumerate a collection that is being mutated by detach/close operations.

## Current MDI host surface to replace

The current `IMdiWindowLayoutHost` implementation in `MainFormNew` exposes these responsibilities:

- horizontal/vertical tab-group capability checks and creation;
- detach/attach to the MDI container;
- MDI layout, child enumeration, active-child lookup and child activation;
- active Window-menu check state;
- close a specific child with normal cancellable WinForms semantics;
- cursor propagation to all hosted documents;
- main-window activation, enabled state, title, icon, bounds/state and layout suspension;
- UI-thread invoke/begin-invoke routing;
- MDI child activation subscription;
- preservation of the host's window-state and group-state restore hooks.

The current implementation delegates group creation, child enumeration, tab selection, detach/attach and group persistence to Syncfusion `TabbedMDIManager`. The current `NativeDockPanelHost` only replaces tool-pane docking and is not an MDI document host.

## Native replacement design constraints

A production replacement should be implemented as a dedicated native document host (for example, `NativeMdiDocumentHost`) and integrated into `MainFormNew` through the existing `IMdiWindowLayoutHost` boundary. It must:

1. Host the actual `Page` forms and preserve the `TopLevel`/parenting and activation contract.
2. Maintain identity-based mappings between each `Page` form and its tab/document entry.
3. Preserve cancellable close behavior; do not remove a tab until the close succeeds.
4. Keep `DesktopManager.Pages`, the host's live documents, and the active document consistent through open, close, cancel, save, and shutdown.
5. Preserve active-document Window-menu checked state without relying on captions as keys.
6. Implement horizontal and vertical document groups, not merely a single flat TabControl.
7. Persist and restore group membership and selected documents after the documents have been recreated. Startup restore must account for the fact that project loading and editor-page creation occur at different times.
8. Preserve focus ownership and global Undo/Redo routing; selecting a tab must not steal undo ownership from the actually focused editor/control.
9. Preserve keyboard routing, middle-click close, context actions, dropdown document list, and theme behavior where currently provided.
10. Be covered by Windows runtime tests for open/activate, close accepted, close cancelled, dependent-change prompt, multi-group layout, shutdown, reopen/restore, and Undo/Redo focus.

## Explicit non-goals for this increment

- No changes to `MainFormNew.Designer.cs` or removal of `TabbedMDIManager`.
- No deletion of Syncfusion assemblies, packages, license entries, binding redirects, or vendor files.
- No changes to project naming or namespaces.
- No claim of successful Build, PowerShell guard execution, or runtime validation.

## Evidence files re-read on branch `feacture/newGBT`

- `PCE/Main/Migrate/MainFormNew.cs`
- `PCE/Main/Migrate/MainFormNew.Designer.cs`
- `PCE/Main/Docking/DesktopManager.cs`
- `PCE/Main/Migrate/NativeDockPanelHost.cs`
- `PCE/BuildTools/Test-MainFormNew-DesignerEventBindings.ps1`
- `Rull.md`

The contract above records observed source behavior and the required replacement invariants. It does not mark Phase 1 complete.


## Source regression guard added

A PowerShell source-contract guard now exists at `PCE/BuildTools/Test-NativeMdiLifecycleContract.ps1`. It checks:

- hosting the actual Page form and selecting that exact instance;
- cancellable `FormClosing` behavior and preservation of dependent-change save/undo handling;
- separation of `PageClosing` from post-close `PageClosed` cleanup;
- normal `Form.Close()` use in `CloseMdiChild`, with no direct child `Dispose()` there;
- teardown order in `RemovePage`;
- snapshot-before-detach ordering during main-form shutdown.

The guard is now invoked by both `.github/workflows/legacy-pce-net48-build.yml` and `.github/workflows/modern-net48-build.yml`.

**Validation boundary:** the guard source and both workflow references were fetched back from the target branch and verified. The PowerShell script itself has not yet been executed in this environment; its first execution is delegated to the Windows GitHub Actions runners. A passing source guard does not replace the required runtime tests for cancelled close, MDI groups, focus, and restore.


## Additional verified teardown path: internal compatibility-save pages

A second teardown path exists and must not be conflated with a user closing a document:

- `MainManager` uses `DesktopManager.ClosePage` while iterating `ShouldForceSaveForCompatibilityPous`. It opens a page, calls `SaveEditorData()`, and then closes the previously processed page; after the loop it closes the final temporary page.
- The editor-count limit in `DesktopManager.OpenEditor` also calls `ClosePage` for eligible saved pages.
- `ClosePage` intentionally detaches the `PageClosing` / `PageClosed` handlers, removes the page from `DesktopManager.Pages`, and calls `page.Dispose()` directly. It does not call `IMdiWindowLayoutHost.CloseMdiChild`.
- This differs from a user-initiated close, which must continue through `Form.Close()` so that `PageClosing` can cancel it.

**Native-host requirement:** the document host must also release its tab/group bookkeeping when a hosted Page is disposed through this internal path. It must not turn this internal post-save/eviction teardown into a user close prompt, and it must not retain a stale tab for a disposed Page. Runtime coverage is required for compatibility-save iteration and editor-count eviction, in addition to the user close/cancel tests.

**Validation boundary:** this distinction is source-verified in `DesktopManager.ClosePage`, `DesktopManager.OpenEditor`, and the `MainManager` compatibility-save loop. It has not been runtime-tested; no behavior change is made in this increment.


## Source guard extension: internal disposal and page eviction

The lifecycle guard now also reads `MainManager.cs` and verifies the second, non-interactive teardown path:

- `DesktopManager.ClosePage` detaches `PageClosing` and `PageClosed`, removes the Page from the application registry, and directly disposes it. The guard explicitly rejects routing this path through `Form.Close()` / `CloseMdiChild`, because that would incorrectly turn internal cleanup into a cancellable user close.
- `DesktopManager.OpenEditor` retains its editor-count limit and only selects saved pages for eviction before calling `ClosePage`.
- `MainManager.LoadPouUsingThread` retains the compatibility-save sequence: open temporary Page, save editor data, close the previous temporary Page, and close the final Page after iteration.

This extends the source-level contract only. It does not prove that Syncfusion or a future native host removes all tab/group bookkeeping after direct Page disposal. That behavior still requires Windows runtime tests. The guard itself has been updated and fetched back from the branch; execution remains pending on CI.


### Additional ordering assertions

The guard also asserts that internal `ClosePage` removes the Page from the application registry before direct disposal and detaches the editor Undo listener. For the compatibility-save loop it checks that the current Page is saved before the previous temporary Page is closed, and that the final temporary Page is closed after the iteration. These checks protect the existing ordering; they do not simulate WinForms disposal or prove native tab cleanup.
