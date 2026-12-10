# Phase 170 — Native document-host integration map

**Branch:** `feacture/newGBT`  
**Base commit inspected:** `ee9c652d0fc63f7013da93a3a3de3a22382fe950`  
**Phase 1 status:** open. This document is an implementation map, not a claim that the MDI replacement is complete.

## Scope of this pass

The current `IMdiWindowLayoutHost` implementation and its call sites were re-read in:

- `PCE/Main/Migrate/MainFormNew.cs`
- `PCE/Main/Migrate/MainFormNew.Designer.cs`
- `PCE/Main/Migrate/MainManager.cs`
- `PCE/Main/Docking/DesktopManager.cs`
- `PCE/Main/Docking/NativeDockPanelHost.cs`

No runtime behavior or Syncfusion reference was changed in this pass.

## Verified Syncfusion MDI responsibilities in MainFormNew

The current shell still delegates these operations to `TabbedMDIManager`:

| Responsibility | Current implementation |
|---|---|
| Initial attach | Constructor calls `AttachToMdiContainer(this)` |
| Tab UX | Middle-button close, close button, dropdown document list, context menu |
| Grouping | `CanCreateNewHorizontalGroup`, `CreateNewHorizontalGroup`, vertical equivalents |
| MDI detach/attach | `DetachFromMdiContainer` / `AttachToMdiContainer` |
| Child enumeration | `tabbedMDIManager.MdiChildren` |
| Group restore | `LoadTabGroupStates()` |
| Active document selection | WinForms MDI activation plus exact-child activation |
| Theme | Tab renderer and popup style changes |
| Shutdown | Snapshot children, detach manager, close snapshot |

The manager's child collection is not interchangeable with `Form.MdiChildren` without proving identical membership and ordering. Existing code intentionally reads the Syncfusion collection in several paths.

## Cross-component contract dependencies

### MainManager

- `ActiveMdiChild` is exposed through `WindowLayoutHost.GetActiveMdiChild()`; it is consumed throughout editor commands, property panes, selection, cursor handling and project actions.
- `OnMdiChildActivate` calls `DoMdiChildActivated`, updates the Window menu's checked item, and clears variable-browser state when the final document closes.
- `SubscribeMdiChildActivate` currently subscribes to the main Form's `MdiChildActivate` event. A tab-host replacement must publish an equivalent activation event when the active document changes, including tab selection and group focus changes.
- Window commands close the active child, create horizontal/vertical groups, detach for cascade/tile, and reattach for tabbed mode.
- `closeWindows()` snapshots the child list, detaches, closes each live child and reattaches in `finally`.

### DesktopManager and Page

- `ShowEditor` currently sets `Page.TopLevel = false`, assigns `Page.MdiParent`, then shows/activates that same Page instance.
- Many existing consumers require `ActiveMdiChild` to be a `Page`, not a proxy form.
- `PageClosing` has a special-case for `CloseReason.MdiFormClosing`; it bypasses normal per-document prompts during MDI parent shutdown.
- User close must remain cancellable through `FormClosing`.
- Internal compatibility-save and editor-count eviction use direct `Page.Dispose()` after detaching Page callbacks; they must remove any native host tab/group bookkeeping without triggering a user close prompt.

## Critical design consequence: native tabs are not native MDI

A WinForms `TabControl`/split-container host cannot simply be placed behind the existing interface while retaining the current `MdiParent` assignment. The native host must take ownership of document parenting and activation, and `DesktopManager.ShowEditor` must be adapted as part of the same integration step. Otherwise a Page cannot safely be both an MDI child and a child hosted in a native tab page.

A second semantic mismatch is shutdown: a non-MDI tab host will not naturally produce `CloseReason.MdiFormClosing`. The replacement needs an explicit, testable host-shutdown state or equivalent close policy so that main-window shutdown preserves the current distinction between parent shutdown and user-initiated document close. Do not silently remove the existing `PageClosing` special-case.

## Required native-host contract before implementation

1. **Document identity:** map the actual `Page` instance to one document entry and one group; never key by caption.
2. **Parenting:** define a single supported parentage path for Page forms; remove the MDI-parent assignment only when the native host integration is ready to host the same instance.
3. **Activation:** expose the active Page and raise a host activation event for tab selection, group changes and focus changes. Preserve focus-based Undo ownership separately.
4. **Close transaction:** request `Page.Close()`; keep the tab until FormClosing completes and the close is not cancelled; remove tab/group membership only after successful close/disposal.
5. **Internal disposal:** detect/receive Page disposal and remove native bookkeeping without re-entering PageClosing or converting disposal into user close.
6. **Shutdown:** snapshot documents, enter explicit host-shutdown mode, close the snapshot, retain cancelled/live documents, and always restore host state consistently.
7. **Groups:** support horizontal and vertical groups, active group, active document per group, group split ratios, and stable document membership.
8. **Restore:** store pending group state independently of live Page objects; apply it as documents are opened after project load. Current `LoadTabGroupStates()` timing alone does not demonstrate this.
9. **Compatibility UX:** middle-click close, close affordance, document dropdown, context commands, Window menu checked state, theme, cursor propagation and keyboard routing.
10. **Regression tests:** close accepted/cancelled, shutdown, direct disposal, compatibility-save temporary pages, editor-count eviction, duplicate captions, switching groups, reopen/restore after project load, and Undo/Redo focus.

## Integration sequence

1. Implement and unit-test the native host's document/group model without wiring it to MainFormNew.
2. Add a Windows Forms integration harness that hosts actual test Form instances and validates close cancellation, disposal and activation events.
3. Integrate parenting, activation and close transaction together through `IMdiWindowLayoutHost` and `DesktopManager.ShowEditor`; do not introduce a half-MDI/half-tabbed state.
4. Move group persistence and delayed restore into the native host and validate after real project/editor creation.
5. Port middle-click, context menu, dropdown and theme behavior.
6. Only after these pass, remove `TabbedMDIManager` from the Designer and continue the complete Syncfusion reference audit.

## Validation boundary

- Source observations above were verified by reading the named files at the base commit.
- No PowerShell guard, build, automated test or Windows runtime test was executed as part of this pass.
- No Syncfusion assembly, package, license entry, binding redirect, Designer control or project name/namespace was changed.
- Phase 1 remains open; Phases 2–4 remain prohibited by `Rull.md`.


## Close-completion and internal-disposal call graph (rechecked)

The `DesktopManager` implementation has three distinct removal paths that a replacement host must not collapse into one user-close operation:

1. **User-initiated close:** `PageClosing` runs from the Form closing event and may cancel the operation. After an accepted close, `PageClosed` performs the save/discard decision and calls `RemovePage`.
2. **Post-close cleanup:** `RemovePage` detaches the `Page.Closing`/`Page.Closed` handlers, removes Undo bookkeeping and the page from `DesktopManager.Pages`, then calls `WindowLayoutHost.CloseMdiChild(page)` and finally `page.Dispose()`. The host call therefore occurs from a cleanup path as well as being named like a close request. A native implementation must make this operation idempotent and must not start a second cancellable close transaction after the original close has completed.
3. **Internal disposal/eviction:** `ClosePage` detaches Page callbacks, removes the page from the registry and directly disposes it. `CloseAll` similarly detaches callbacks, cleans editor state and directly disposes a stable snapshot. Neither path invokes `CloseMdiChild`; a native host must observe disposal or receive an explicit removal notification so tabs/groups cannot outlive these Pages.

`CloseMdiChild` currently has only one call site outside its interface declaration: `DesktopManager.RemovePage`. This is important because its current implementation calls `Form.Close()` for children still present in `TabbedMDIManager.MdiChildren`; that behavior is not a general-purpose request API used by Window commands. When the native host is integrated, separate **request close** from **remove already-closed/disposed document entry** rather than inheriting the ambiguous method name/semantics.

### Required host lifecycle invariants added by this recheck

- A canceled `FormClosing` leaves the exact Page instance, group membership and tab intact.
- An accepted `FormClosed` path removes membership once; post-close cleanup must not raise another `FormClosing` prompt.
- `ClosePage` and `CloseAll` direct-disposal paths remove membership without synthesizing `FormClosing`/`FormClosed` or invoking save prompts.
- Repeated remove/dispose notifications are harmless and do not emit duplicate membership or activation events.
- A native host API should expose distinct operations for `RequestDocumentClose(Page)` and `RemoveDocumentEntry(Page)` (names may vary, semantics must remain distinct).


## Stable legacy document identity for delayed layout restore

A source recheck found a viable persisted key for editor Pages: `Page.Editor.BodyBase.Parent.UId` (with null checks at each level).

- `Body` exposes its owning `BodyContainer` through `Parent`; for a POU body this is the `PouBase`, while SFC Action and Transition bodies are owned by their respective `SFCAction` / `Transition` containers.
- `BodyContainer.UId` lazily creates a GUID when first accessed. The base type is inherited by `PouBase`, `SFCAction` and `Transition`.
- The POU, Action and Transition XML load/store paths read and write their `uid` attribute. This gives the host a better key than a caption, mutable body name or the POU file path, and it survives rename operations when the object retains its UID.
- The key provider must reject a missing `Editor`, `BodyBase` or `Parent`; it must not silently fall back to `Page.Text`.
- A newly created object whose UID has not yet been written to its project file remains a restore edge case. The resolver now reads only an existing UID and does not generate IDs while scanning. If the UID was not saved before a crash/reload, that document key is treated as missing; after project loading, missing keys are discarded while valid documents and the saved groups are retained. The Modern test harness covers this policy.
- `CaptureState` / `RestoreState` now accept caller-provided stable keys, so this identity can be supplied without coupling the pure group model to Legacy editor classes.

This finding led to the stable Page identity adapter. The adapter and source guard are documented below; it is now wired into delayed Page registration and project-scoped restore. The native tab/split UI hookup remains outstanding.


## Delayed restore model implementation update

The pure document-group model now has a model-level delayed restore path:

- BeginRestore validates the saved group tree and document keys, reconstructs all groups immediately with no Page objects, and returns a PendingDocumentGroupLayoutRestore handle.
- TryRegisterRestoredDocument accepts each actual Page instance as DesktopManager opens it and assigns it to the saved group using the stable key supplied by the future Page adapter.
- Per-group saved document order is preserved even if Page instances open in a different order. The saved active document takes precedence when it becomes available; until then, the first available document is used as a temporary active fallback.
- Pending handles are invalidated by a later BeginRestore or strict RestoreState operation. Duplicate Page instances do not consume pending keys; missing keys remain pending without removing the saved group topology.
- The strict all-at-once RestoreState API remains unchanged for callers that can resolve every document before applying the layout.

At the time of this entry, the Modern harness registered 51 checks, including delayed registration, out-of-order document opening, saved active-document precedence, duplicate-instance rejection and stale-handle invalidation. Later entries extend the harness to 53 checks; no completed CI run has yet confirmed execution.

**At the time of this entry, still not implemented:** document-group file serialization and DesktopManager.OpenEditor hookup. Later entries below record the XML store, project-scoped restore and automatic Page reopening. Still outstanding are the native Form/tab/split host and the Windows runtime lifecycle harness. The Syncfusion TabbedMDIManager remains in MainFormNew; Phase 1 remains open.


## Stable Page identity adapter

DesktopManager.TryGetDocumentLayoutKey(Page, out key) now defines the Legacy Page-to-layout-key boundary. It reads Page.Editor.BodyBase.Parent.UId, prefixes it with body-container:, and refuses Pages without an Editor, Body, or owning BodyContainer. It deliberately does not fall back to Page.Text, BodyName, or a POU-only GUID because captions/names can change and SFC Action/Transition bodies need their own owning container identity.

The Legacy MDI lifecycle source guard now checks this identity contract. The helper is now called by RegisterDocumentLayoutPage during delayed restore and by CaptureState during file-backed persistence. Saved keys are also resolved against already-loaded BodyContainer.ExistingUId values after project load, so the scan does not generate new IDs. The helper is still not connected to a native tab host. The BodyContainer.UId getter lazily creates a GUID if one is absent; if a new body's UID was not saved into the project before a crash, its saved layout key is treated as missing and skipped safely.


## Post-close cleanup no longer repeats the host close request

A lifecycle review traced the accepted user-close path end to end: WinForms invokes PageClosing, completes Form.Close, raises PageClosed, and PageClosed delegates cleanup to RemovePage. RemovePage previously called CloseMdiChild unconditionally; the legacy host then called Form.Close again for the same Page if it remained in the manager's child collection.

- RemovePage now receives an explicit closeHostedChild flag.
- PageClosed passes false because the user close has already completed; cleanup detaches callbacks, removes registries and disposes without starting a second close transaction.
- SaveAndClosePage passes true and retains the explicit host-close behavior for that separate operation.
- The source guard now verifies both branches and rejects any direct close request inside PageClosed.

This change does not replace Syncfusion or alter the native host architecture. Internal ClosePage/CloseAll direct-disposal paths remain separate and unchanged. CI must still confirm compilation and guard execution.


## Legacy Page lifecycle is now connected to the document-group model

The pure group model is no longer only a standalone utility. `DesktopManager` now owns one `DocumentGroupLayoutModel` instance and exposes it internally for the future native document host.

- `OpenEditor` registers each actual `Page` once, or activates it in its existing group if it was previously registered. The model uses Page object identity, not a caption or a newly constructed proxy.
- `PageClosed` / `RemovePage`, internal `ClosePage`, and `CloseAll` remove the same Page instance from group membership as their existing cleanup runs.
- At the time of this lifecycle integration, it was bookkeeping only. Later entries add file-backed group persistence and automatic Page reopening; this does not create split UI or replace Syncfusion. The current UI remains the Syncfusion MDI host until the native host is ready.
- The lifecycle source guard now checks registration and all three teardown paths.

The Modern shell's `TabControl` is a separate application shell and is not treated as a replacement for the Legacy `MainFormNew` MDI surface. The Legacy host must continue to embed the original `Page` Forms and preserve their cancellation, focus, Undo and editor-pane behavior.


## Active document state follows real MDI tab activation

The first lifecycle bridge registered and removed Page instances, but a further check showed that selecting an already-open MDI tab did not update the model's active document. `MainManager.OnMdiChildActivate` now calls `DesktopManager.ActivateDocumentLayoutPage` with the exact active `Page` instance. This updates group-model activation without changing focus-based Undo routing.

The native MDI source guard also had a script defect: it read DesktopManager and MainFormNew but later consumed `$manager` without loading MainManager.cs. The script now reads the declared MainManagerPath and checks the active-page bridge. This fixes the guard's own input contract; CI still needs to execute it.


## Delayed restore is now exposed to the Legacy Page opening lifecycle

- `DesktopManager.BeginDocumentLayoutRestore(state)` lets the future persistence/host layer apply the saved split/group topology before editor Pages are opened.
- `RegisterDocumentLayoutPage` now attempts to match each arriving Page using `TryGetDocumentLayoutKey` and `TryRegisterRestoredDocument` before using the active-group fallback.
- Pages absent from the saved layout continue to join the current active group; Pages matched by a saved key are inserted into their saved group and order.
- The pending restore handle is released once every saved document key has been registered.
- At the time of this delayed-restore integration, no file serializer/load-save owner invoked BeginDocumentLayoutRestore. Later entries add the project-scoped XML store and call it from MainManager.OpenProject. The native split/tab UI still does not consume the topology.


## File-backed document-group persistence

A versioned XML store now writes the recursive split tree, split orientation/ratio, group IDs, per-group document order, stable BodyContainer keys and each group's active document to `<ProjectName>.document-layout.native.xml` beside the current project file, derived from `CurrentProject.FileName`. Layout files are project-scoped.

- XML loading prohibits DTDs and disables external resolution.
- Saving uses a temporary file followed by atomic replacement.
- `MainManager.OpenProject` loads the matching project layout after `CurrentProject.LoadProject`, before the asynchronous POU load phase begins.
- DesktopManager persists model changes, but suppresses writes while delayed registration is incomplete. Shutdown first saves the pre-close snapshot and then suppresses teardown events so closing every Page does not overwrite the saved layout with an empty state.
- After `LoadPousNew` and `CurrentProject.LoadUnloadedPous`, the worker schedules restore on the UI thread. `DesktopManager.RestorePendingDocumentPages` resolves only existing BodyContainer UIDs across POU, SFC Action and Transition models, creates the real Page with `Body.GetPage()`, and opens it through `OpenEditor`. It does not generate UIDs while scanning.
- `CompleteRestoreSkippingMissing` drops unresolved keys only after project loading has finished, while retaining the saved group topology and successfully restored Pages. The saved active Page is selected afterward.
- **Still outstanding:** connect the group model to a native tab/split UI and validate full runtime behavior. Syncfusion remains the active document host.


## Persistence round-trip test

The Modern test harness now links the same Legacy `DocumentGroupLayoutStore` source and includes an executable round-trip test. It checks recursive split orientation/ratio, group identity/order, per-group document order, delayed Page registration in a different opening order, and saved active-document restoration. The harness expectation is now 53 tests, including a missing-document policy check; execution remains pending CI.


## Project-scoped restore and automatic Page reopening

The store path is now derived from `CurrentProject.FileName`, producing a separate `<ProjectName>.document-layout.native.xml` beside each project file. `MainManager.OpenProject` loads the matching layout after the project identity is established. Once all POU loading, including `CurrentProject.LoadUnloadedPous`, has finished, the worker schedules restoration on the UI thread.

The resolver scans `DefaultDevicePous`, their SFC Actions and Transitions using `BodyContainer.ExistingUId`, which reads the loaded UID without lazily generating a new one. Matching bodies are converted into real Page Forms through `Body.GetPage()` and opened through the existing `DesktopManager.OpenEditor` lifecycle. Missing keys are discarded only after the project load completes; groups and available Pages are retained. The saved active Page is selected afterward.

The Modern test harness now expects 53 registered tests, including the missing-key policy. CI execution remains unconfirmed. The native tab/split UI is still outstanding.


## Project-save ordering for lazy UIDs

`DesktopManager.SaveDocumentLayoutState` does not write until `CurrentProject.FileName` is available. `MainManager.SaveProject` writes the project first and then persists the layout, ensuring lazily-created BodyContainer UIDs are serialized before the layout refers to them. If a crash occurs before the project save, the next restore skips the unresolved key without generating a new UID during the scan.


New-project creation also resumes layout persistence and resets the document-group model immediately after assigning the new `CurrentProject`, so a previous project's groups cannot leak into a newly created project.
