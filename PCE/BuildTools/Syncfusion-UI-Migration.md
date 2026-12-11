# Syncfusion UI Migration Inventory

## Objective
Remove Syncfusion from PCE and replace the legacy Windows Forms shell with native WinForms controls while preserving engineering workflows and command behavior. Do not remove a vendor reference while source, designer, resources, serialization, or runtime paths still depend on it.

## Baseline
- Branch: `feacture/newGBT`
- Audited commit: `c0612a225fa1d940dd1218a4a4ca27059b717bb8`
- Production startup remains `DXS.PCE.Main.Migrate.MigrateFormLoader`.
- `MainFormNew` is still the live shell.
- `PCE.Modern` is a separate prototype, not yet a behavior-complete replacement.

## Active Syncfusion UI surface

| Area | Legacy implementation | Responsibilities to preserve | Native replacement |
|---|---|---|---|
| Docking | `DockingManager` in `MainFormNew.Designer.cs` | Tool-window arrangement, visibility, activation, floating, save/restore, dock events | Nested `SplitContainer`/panels, tabbed tool panes, owned forms for floating panes |
| MDI tabs | `TabbedMDIManager` in `MainFormNew.cs` | Attach/detach, tab groups, active tab, close button, context menu, group restore | Native document `TabControl` hosts and split document groups |
| Menus/toolbars | `XPMenus.MainFrameBarManager`, `BarItem`, `ParentBarItem` | File/Edit/View/Build/Tools/Window/Help commands and dynamic enabled/visible/checked state | `MenuStrip`, `ToolStrip`, shared command definitions |
| State persistence | `AppStateSerializer` and docking state | Persist user layout and restore defaults | Versioned vendor-neutral layout DTO (JSON/XML), with legacy-state migration while reader remains |
| Themes | Syncfusion visual styles and tab renderers | VS2005/Office2003/Office2007 options | Central native palette and custom ToolStrip/TabControl rendering |

## Dockable controls identified in the designer
The designer registers these controls with the docking manager:
- `pceToolbox1` — Toolbox
- `pcePropertyGrid1` — Property Grid
- `variableBrowser1` — Variable Browser
- `errorlistView1` — Errors
- `_outputView` — Output
- `projectExplorer1` — Project Explorer
- `pnlSearchResult` — Search
- `debuggingFbdInstanceWindow1` — Debugging FBD Instance
- `overviewUI1` — Overview

Preserve each control instance and its manager wiring. Move controls between host panels/forms; do not recreate them.

## Existing abstraction boundary
`IMdiWindowLayoutHost` in `MainManager.cs` isolates most shell operations from the manager. `MainFormNew` currently implements it with Syncfusion. Keep command/business logic in `MainManager`; replace the implementation behind the host boundary.

Native equivalents are required for:
- Dock visibility, activation, floating state, disable-docking, and float-all
- Save/load/default layout and layout-changed/layout-loaded notifications
- Horizontal/vertical document groups, attach/detach, MDI enumeration and selection
- Window-menu checked state and close/restore behavior
- Main-window layout suspension and UI-thread dispatch

## Implementation progress

### Native tool-pane host — first integration pass
- Added `NativeDockPanelHost.cs` and included it in the legacy `PCE_1.csproj`.
- Routed the existing `IDockPanelLayoutHost` implementation in `MainFormNew` through the native host.
- Transferred the same nine existing control instances into native WinForms tab groups: project/tool panes on the right, and output/errors/search along the bottom.
- Added show/hide, activation, floating owned forms, re-docking, a pane context menu, default visibility, and versioned XML layout persistence in `PCEDockingState.native.xml`.
- Workspace reset now deletes the native layout file as well as the legacy binary layout file.
- The Syncfusion docking manager is still constructed by the designer, but its docking is disabled for these nine panes after initialization. This is a transitional step; the designer component, resources, package references, MDI manager, menus, and theme code still depend on Syncfusion.

### Native layout persistence hardening
- Native layout saves now write to a temporary file in the same directory and atomically replace the previous XML state after the writer closes successfully.
- The loader checks the layout root and schema version. Malformed XML or an unsupported version falls back to the default native pane layout instead of blocking the editor from opening.
- This protects against partially written layout files; it does not yet import the old Syncfusion binary layout.

### Removal of the legacy docking component
- Removed the Syncfusion `DockingManager` instance from `MainFormNew.Designer.cs`, including its initialization, per-pane docking registrations, custom caption-button setup, and field declaration.
- Removed the obsolete `DockLayoutStream` and tray-location entries from `MainFormNew.resx`.
- Removed the transitional runtime calls that disabled Syncfusion docking after startup. The nine panes now enter the native host directly.
- This removes the form's direct `DockingManager` component dependency, but does **not** remove Syncfusion from the application: `TabbedMDIManager`, XPMenus, and other Syncfusion consumers remain active.
- Source-level references to `mainPageDockingManager` are now absent from the three MainFormNew source/resource files. Build and runtime verification are still pending.

### Native host lifecycle and floating-pane follow-up
- The main form now disposes the native host after it has actually closed and clears the static host references, avoiding a stale host pointing at a disposed form.
- Floating panes now expose the same context menu as docked panes, so a floating window can be re-docked without requiring the user to close it.
- Build verification remains pending; these changes have only been checked against the repository source and project inclusion.

### Known first-pass limitations
- The native host uses fixed right/bottom tab groups; arbitrary drag-and-drop docking, auto-hide strips, and tab tear-off are not implemented yet.
- Existing Syncfusion binary layouts are not imported into the native XML format. When no native XML file exists, the host uses the documented default pane visibility and grouping.
- This change has not passed a runtime smoke test yet. Verify all nine panes, floating-window close/re-dock, visibility commands, workspace reset, and restart persistence before treating Phase 1 as complete.

## Phase 2 audit — document tabs and MDI groups

The native tool-pane migration is now separated from the document-tab implementation. The active document shell still depends on Syncfusion `TabbedMDIManager`; it must not be removed as part of the docking cleanup.

### Active MDI behaviors that must be preserved
- Attach and detach the MDI container, including the `preserveWindowState` option used by the legacy shell.
- Create horizontal and vertical tab groups, and report whether each operation is currently available.
- Restore saved tab-group state after tool-pane layout loading.
- Select an existing document tab by its child Form, including documents in non-active groups.
- Close an MDI child and keep the manager's tab-removal notification in sync.
- Preserve middle-click close, close-button visibility, drop-down menu behavior, and the active document's checked state in the Window menu.
- Keep the existing document Form instances and editor controls; the migration must not reopen documents or reconstruct editor state merely to move tabs.

### Current Syncfusion touchpoints
- `TabbedMDIManager.AttachToMdiContainer` / `DetachFromMdiContainer`
- `CanCreateNewHorizontalGroup` / `CreateNewHorizontalGroup`
- `CanCreateNewVerticalGroup` / `CreateNewVerticalGroup`
- `LoadTabGroupStates` and `TabGroupHosts[].MDITabPanel`
- `TabControlAdded`, `TabControlRemoved`, `BeforeDropDownPopup`, and `ContextMenuItem.BeforePopup`
- `TabStyle`, `CloseOnMiddleButtonClick`, `CloseButtonVisible`, and `DropDownButtonVisible`

### Correct MDI child enumeration
- The Syncfusion API reference explicitly warns that attaching `TabbedMDIManager` inserts internal MDI child windows into the MDI client and that application code must use `TabbedMDIManager.MdiChildren`, not the parent Form's `MdiChildren`.
- Updated cursor propagation, MDI child enumeration, exact-child closing, and main-form shutdown to use the manager-owned child collection.
- This prevents application-wide operations from accidentally touching internal tab-host windows created by Syncfusion. It is an interim compatibility fix; it does not remove the manager.

### Exact MDI child selection
- The legacy adapter no longer searches every tab group by comparing tab captions to a child Form's caption.
- It now validates that the Form is a live child of the current MDI parent and activates that exact Form instance. This avoids selecting the wrong document when two open documents have the same title or differ only by the unsaved marker.
- The active Syncfusion manager still owns the tab/group mapping; this change does not attempt to replace its group layout behavior.

### Migration constraint
A single ordinary `TabControl` is not an equivalent replacement: it would lose the existing horizontal/vertical tab groups and saved group restoration. The next implementation must first define a native document-group model and prove that it can host the existing MDI child Forms without changing their lifetime, active-child semantics, or editor state. Until then, `TabbedMDIManager` remains in place.

## Migration phases and exit criteria

### Phase 1 — Native tool-window host
- Implement a vendor-neutral dock host behind `IMdiWindowLayoutHost`.
- Support all nine panes, hide/show/activate, close, and persisted placement.
- Support floating panes as owned forms and re-docking without disposing/recreating controls.
- Verify existing commands still address the same control instances.

### Phase 2 — Native document tabs and groups
- Replace `TabbedMDIManager` with native tab hosts.
- Preserve activation, close semantics, modified-title markers, context actions, horizontal/vertical groups, and Window-menu synchronization.
- Verify FBD, ST, IL, debugging, and other MDI child forms.

### Phase 3 — Native menus, toolbars, and themes
- Replace XPMenus with `MenuStrip`/`ToolStrip`.
- Preserve handlers and dynamic Enabled/Visible/Checked updates.
- Verify shortcuts, context menus, toolbar commands, and theme choices.

### Phase 4 — Remove vendor dependencies
Only after all active consumers are migrated:
- Remove Syncfusion namespaces/types from source and designer files.
- Replace legacy docking serialization and remove Syncfusion-specific resource entries.
- Remove Syncfusion entries from `PCE_1.csproj`, `app.config`, package definitions, and license files as applicable.
- Run full legacy and modern builds and search the complete repository.
- Remove vendor DLLs only after runtime smoke tests pass without them.

## Regression checklist
- Launch/close; restore previous layout.
- Open/close projects and multiple editor documents.
- Activate/close tabs; preserve dirty-document prompts and title markers.
- Split document area horizontally/vertically and switch active group.
- Show/hide/activate each of the nine tool panes.
- Float/re-dock panes; close/reopen floating panes.
- Reset default layout and verify persistence after restart.
- Exercise project explorer, toolbox, property grid, variable browser, output, errors, search, overview, and debugging.
- Exercise File/Edit/View/Build/Tools/Window/Help commands and shortcuts.
- Verify FBD/ST/IL editing, build, debugging, project load/save, and command-line startup.

## Safety rule
Do not switch production startup to `PCE.Modern`, delete `MainFormNew.Designer.cs`, remove Syncfusion references, or alter engineering command implementations until the relevant replacement phase passes its regression checklist.


## Increment 06 — Decouple Window commands from XPMenus sender objects

The five Window-menu handlers previously obtained their command identifier by
casting `sender` to Syncfusion `BarItem` and reading its `ID`. This made the command
dispatch path depend on the legacy menu control type, even though the downstream
operation is `MainManager.Instance.DoOnBarClick(string)`.

The handlers now pass stable string identifiers directly:

| Native command | Identifier passed to `DoOnBarClick` | Legacy Designer ID |
|---|---|---|
| Tabbed MDI | `biTabbedMDI` | `biTabbedMDI` |
| Cascade | `biWindowCascade` | `biWindowCascade` |
| Tile Horizental | `biWindowTileHorizental` | `biWindowTileHorizental` |
| Tile Vertical | `biWindowTileVertical` | `biWindowTileVertical` |
| Close All Windows | `biCloseAllWindow` | `biCloseAllWindow` |

The constants deliberately preserve the exact identifiers from
`MainFormNew.Designer.cs` (including the legacy spelling `Horizental` and the
singular `Window` in `biCloseAllWindow`). No menu item, visual style, MDI behavior,
or command implementation is changed in this increment. A future native
`ToolStripMenuItem` can call the same dispatch method without constructing or
spoofing a Syncfusion `BarItem`.

Build and runtime verification on Windows/.NET Framework 4.8 are still required.


## Increment 07 — Cumulative View-pane dispatch hardening

This increment consolidates the Window-command decoupling from increment 06 with
the cursor lifecycle correction from increment 04. The increment 06 source file
was produced from the original upload rather than the cumulative patch chain, so
applying it after increment 04 would otherwise restore the original cursor methods.
The `MainFormNew.cs` included here contains both changes.

The View pane commands already route through `MainManager.ShowControl` and the
shell-neutral `IDockPanelLayoutHost`; this increment does not replace or duplicate
their menu UI. It hardens the shared dispatch path instead:

- `ShowControl` and `SetControlVisibility` now return when the control or either
  shell host is unavailable (for example, during shutdown).
- `ShowControlNoInvoke` checks the control and dock host before reading or changing
  control bounds.
- Existing pane visibility behavior and pane instances remain unchanged.

Files included:
- `PCE/Main/Migrate/MainFormNew.cs` — cumulative cursor fix plus increment 06
  stable Window command identifiers.
- `PCE/Main/Migrate/MainManager.cs` — null-safe View-pane dispatch.
- `PCE/BuildTools/Syncfusion-UI-Migration.md` — this record.

Build and runtime verification on Windows/.NET Framework 4.8 are still required.

## Increment 08 — Remove MainManager's concrete main-form dependency

- Changed `MainManager.MainPage` from the concrete `MainFormNew` type to the WinForms `Form` abstraction.
- The property now resolves the current shell through `IMdiWindowLayoutHost.GetMainWindowForm()`; `MainManager` no longer creates the legacy shell through `MainFormNew.Instance`.
- This keeps the legacy shell as the active host while allowing a future native shell to implement the same host contract. It does not change editor, project, compiler, or MDI behavior.
- Callers must access `MainPage` after the shell has registered `MainManager.WindowLayoutHost`; before registration the property returns `null`.
- Build and runtime verification are pending for this increment.

## Increment 09 — Remove the unused MDI tab-control callback

- Removed the empty `TabbedMDIManager.TabControlAdded` event subscription and its no-op handler from `MainFormNew.cs`.
- No tab creation, activation, close, grouping, or editor lifecycle behavior was attached to this callback; all meaningful MDI behavior remains unchanged.
- This removes one unnecessary Syncfusion event delegate and makes the remaining MDI integration surface easier to audit.
- Build and runtime verification are pending.
## Increment 10 — Stabilize MDI document shutdown enumeration

- `MainFormNew` now snapshots `TabbedMDIManager.MdiChildren` before detaching the manager during application shutdown.
- Shutdown closes each still-live document from that snapshot. It no longer relies on the manager's internal child collection remaining unchanged across `DetachFromMdiContainer`.
- The same existing document Form instances are closed; no document is recreated, and editor/project/compiler logic is untouched.
- This is a lifecycle robustness change only. It does not replace `TabbedMDIManager` or change tab-group behavior.
- Build and runtime verification remain pending, including shutdown with multiple open documents and documents spread across tab groups.
## Increment 11 — Preserve MDI child close cancellation

- `IMdiWindowLayoutHost.CloseMdiChild` now relies on the WinForms `Form.Close()` lifecycle and no longer calls `Dispose()` immediately afterward.
- This preserves the ability of a document's `FormClosing` handler to cancel closing (for example, when the editor has unsaved changes).
- The method retains its existing `bool` behavior: `true` means the requested child was found and the close request was issued; `false` means it was not an MDI child.
- Build and runtime verification remain pending, especially close-cancel behavior for dirty editor documents.
## Increment 12 — Remove obsolete MDI activation callback

- Removed the unused `MainFormNew_MdiChildActivate` method and its matching shutdown unsubscription.
- The active document-activation path remains registered through `IMdiWindowLayoutHost.SubscribeMdiChildActivate`, which MainManager uses to subscribe its own `OnMdiChildActivate` handler.
- This removes a dead, never-subscribed callback without changing the active MDI activation notification path.
- Build and runtime verification remain pending.
## Increment 13 — Move last-document cleanup off Syncfusion tab events

- Removed the `TabbedMDIManager.TabControlRemoved` subscription and the `MainManager.OnMdiTabRemoved` callback.
- The existing WinForms `MdiChildActivate` subscription now performs the same variable-browser cleanup when there is no active MDI child and the host reports zero remaining MDI children.
- This keeps the cleanup tied to document lifecycle rather than the creation/removal of Syncfusion tab-control groups, and removes one more Syncfusion event dependency from the shell.
- The existing active-child behavior (activate the child and select its Window-menu entry) is unchanged.
- Build and runtime verification remain pending, including closing the last document and switching between multiple tab groups.
## Increment 14 — Make close-all MDI operation exception-safe

- `MainManager.closeWindows` now captures the MDI child forms before detaching the tab manager, matching the shutdown snapshot strategy.
- Child forms are checked for null/disposed state before `Close()` is called.
- The tabbed MDI host is reattached in a `finally` block after a successful detach, so an exception from a child close handler cannot leave the main window detached.
- Normal `Form.Close()` cancellation remains respected; this change does not force-dispose documents or suppress close exceptions.
- Build and runtime verification remain pending.
## Increment 15 — Preserve Syncfusion MDI child enumeration semantics

- The attempted replacement of `TabbedMDIManager.MdiChildren` with `Form.MdiChildren` was reverted after checking the vendor API documentation.
- Syncfusion documents that its collection excludes internal MDI windows introduced by the tab manager; the native WinForms collection is therefore not a behaviorally equivalent substitute.
- Cursor propagation, the `IMdiWindowLayoutHost.GetMdiChildren` adapter, close-request lookup, and the shutdown snapshot continue to use `TabbedMDIManager.MdiChildren`.
- MDI tab grouping, selection, and group-state restoration remain Syncfusion-dependent.

## Increment 16 — Remove ineffective MDI array initialization

- Removed `InitializeMdiChildrenArray` from `IMdiWindowLayoutHost`, its implementation, and its sole call during project loading.
- Syncfusion documents `TabbedMDIManager.MdiChildren` as returning `Form[]`. Consequently, `.Initialize()` binds to `System.Array.Initialize()`; Microsoft documents that this method does not modify reference-type arrays.
- The call therefore did not initialize the manager's internal collection or affect the returned forms. Removing the no-op also made the `Syncfusion.Runtime.Serialization` using unnecessary in `MainFormNew`.
- Build and runtime verification remain pending.

## Increment 17 — Audit MDI tab-group restoration entry points

- Confirmed that `IMdiWindowLayoutHost.RestoreTabGroupStates` is implemented by the legacy shell as a call to `TabbedMDIManager.LoadTabGroupStates()`.
- `MainManager.OnDockLayoutLoaded` is the only call site found in `MainManager.cs` that invokes this host operation. The companion `OnDockLayoutChanged` currently persists only the tool-pane layout through `DockPanelHost.SaveDockLayout("PCEDockingState")`.
- No tab-group save call or event subscription for these two handlers is present in the inspected `MainManager.cs` and `MainFormNew.cs` files. The actual persistence producer and event wiring therefore remain unverified and must be traced before replacing or removing tab-group restoration.
- No runtime or build claim is made. The Syncfusion MDI group-state path remains intentionally intact.

## Increment 18 — Trace the implicit MDI tab-group persistence lifecycle

- The persistence path is implicit in Syncfusion's API: `TabbedMDIManager.AttachToMdiContainer(Form)` automatically loads saved tab-group state, and `DetachFromMdiContainer(Form, Boolean)` automatically saves the current state to Isolated Storage. The existing `closeWindows` and shutdown detach paths therefore participate in saving even though the application has no explicit `SaveTabGroupStates` call.
- `MainFormNew` attaches the manager during construction, before project documents are necessarily opened. Syncfusion documents that a load applies only to child forms already present and is not cached for later-created forms.
- The later `MainManager.OnDockLayoutLoaded` callback is raised by `NativeDockPanelHost.LoadDockLayout` during startup, after `DoInitializeMainForm`. However, `DoInitializeMainForm` only changes tool-pane visibility; it does not create document windows. Therefore this second `LoadTabGroupStates()` call does not, by itself, restore groups for pages opened later.
- This confirms that removing the explicit restore or moving the initial attach without accounting for document creation order can change restored group placement. Keep both paths until startup and project-open lifecycle are tested.
- References: Syncfusion API documentation for `AttachToMdiContainer`, `DetachFromMdiContainer`, `LoadTabGroupStates`, and `SaveTabGroupStates`; see https://help.syncfusion.com/cr/windowsforms/Syncfusion.Windows.Forms.Tools.TabbedMDIManager.html and https://help.syncfusion.com/windowsforms/tabbedmdi/serialization-support.
- Build and runtime verification remain pending.


## Increment 19 — Verify document creation order against MDI restore timing

- Traced `MainManager.OpenProject(string)`: it loads the project model and project tree, updates the shell, and starts background POU loading. It does not call `DesktopManager.OpenEditor` or otherwise create an MDI document in the inspected completion path.
- The separate `OpenPageEditor(string)` command resolves a tree node and then calls `DesktopManager.OpenEditor(page, "", null)`. This is a later, independent document-opening operation.
- Startup calls `NativeDockPanelHost.LoadDockLayout("PCEDockingState")`, which raises `OnDockLayoutLoaded` and invokes `LoadTabGroupStates()`. Because Syncfusion applies saved group state only to child forms already loaded at the time of the call and does not cache it, the startup restore cannot reliably assign saved groups to pages opened afterwards.
- The constructor's initial `AttachToMdiContainer(this)` has the same limitation: it occurs before project/page opening. The existing explicit restore is therefore not evidence that page groups are restored after opening a project.
- No code was changed in this increment; this is a verified lifecycle constraint. A correct replacement needs a deliberate document identity + deferred group restoration strategy, or a confirmed application flow that opens all intended documents before restoring. Do not simply move `LoadTabGroupStates()` to the end of `OpenProject`, because that method does not instantiate the editor pages.
- Build/runtime verification remains pending.


## Increment 20 — Identify the application-owned document collection

- Traced `DesktopManager.OpenEditor(Page, ...)`: a page is added to `DesktopManager.Pages` before `ShowEditor` assigns its MDI parent and displays it. The collection is therefore the application's own editor-document registry, not a view of Syncfusion's internal tab controls.
- `DesktopManager.PageClosed` and `ClosePage` remove pages from that registry as their document lifecycle ends. `Page` is a WinForms `Form`, and its editor is hosted as a child control.
- The registry can provide the document set for a Syncfusion-independent layout model and avoid persisting vendor-internal MDI child windows. It must not be treated as a durable identity by itself: it stores live `Page` object references and is cleared/repopulated as editors are opened and closed.
- The existing `EditorPageCollection.FindPage(string)` compares a normalized display caption. Captions can contain contextual suffixes and unsaved markers, so they are not a safe persistence key. A replacement should use a stable document identity derived from the underlying project/model (and include project identity), then map that identity to the live `Page` instance.
- No runtime code was changed. Before implementing persistence, the next audit must establish which stable identifiers exist on the editor's underlying `BodyBase` / POU model and how duplicate views (for example, context-specific editor captions) are distinguished. Group orientation, group membership, active document, and reset-layout behavior must all be represented explicitly.
- Build/runtime verification remains pending.


## Increment 21 — Audit available model identity for editor documents

- `FarinehType` exposes a `Guid` that is populated from the tree XML's `guid` attribute (or generated when a node is added) and written back by `DoAfterSave`. `PouFarinehType` inherits this identity, so a POU editor can be associated with a persisted model GUID rather than its mutable caption.
- `Body` exposes `BodyName`, `FullBodyName`, and its owning `PouBase`, but the inspected base class has no independent document GUID. For ordinary POU editors, the owning POU's `FarinehType.Guid` is the strongest existing stable key.
- SFC action and transition bodies are owned by `SFCAction` / `Transition`; their inspected model classes expose mutable names and body references, but no persisted GUID. A composite key of POU GUID + body kind + name is therefore only conditionally stable and can change on rename.
- This identifies a safe first scope for a replacement: persist POU editor groups using the existing POU GUID, while treating action/transition identity as an unresolved design issue rather than silently relying on window captions. If those sub-editors must retain group placement across renames, the model needs a deliberate persisted identity or a rename-aware migration mechanism.
- No runtime code was changed. Do not introduce GUIDs into the model as part of the UI migration without separately reviewing project XML compatibility, copy/drag semantics, and save/load behavior.
- Build/runtime verification remains pending.


## Increment 22 — Compare the existing modern workspace with legacy MDI groups

- The separate `PCE.Modern.Forms.MainForm` already hosts documents in a native WinForms `TabControl` and stores each live editor in its `TabPage.Tag`. It supports selecting and closing tabs, but the inspected workspace has one tab strip and no horizontal/vertical document-group model.
- Its current `WindowLayoutStore` persists shell bounds, maximized state, Project Explorer visibility/width, Output visibility, and theme. It does not persist document tabs, active document, or split/group membership.
- The modern host's `LegacyPouSourceDocument.UniqueId` reads the POU file's `uid` attribute. This is a separate identity source from the legacy project's tree-node `FarinehType.Guid`; do not assume they are interchangeable without checking real project files and their save/load mapping.
- Therefore the existing modern `TabControl` is useful as a native document-hosting precedent, but it is not a behavior-equivalent replacement for the legacy Syncfusion tab groups. Reusing it as-is would lose multi-group layout and document-group persistence.
- No runtime code was changed. A native replacement still needs an explicit group container model (orientation, ordered members, active member), stable document keys, restoration after documents are created, and reset semantics. The legacy shell and the separate modern shell must not be conflated.
- Build/runtime verification remains pending.


## Increment 23 — Trace the actual editor-form hosting and close lifecycle

- `DesktopManager.ShowEditor(Page, Form)` explicitly sets `Page.TopLevel = false`, assigns `Page.MdiParent`, and then shows/activates the page. The editor page is therefore already configured as a non-top-level form, but its current parentage and activation are still WinForms MDI.
- Existing duplicate-open activation enumerates `IMdiWindowLayoutHost.GetMdiChildren()`, activates the matching form, and calls `SelectMdiChildTab`. A native document-group host can preserve this application-level behavior by resolving the page's owning group and selecting its tab; it must not rely on MDI activation events.
- `DesktopManager.PageClosing` contains a special early return for `CloseReason.MdiFormClosing`. That path deliberately skips the normal per-document save/dependency prompts during MDI-parent shutdown. A tab-host replacement cannot assume the same close reason will be generated when it closes embedded forms; it needs an explicit, exception-safe host-shutdown mode that preserves the current distinction between user close and application shutdown.
- The current document close path also depends on `Page.Closing` / `Page.Closed` events to run dependency checks, save prompts, registry removal, and undo-stack cleanup. A replacement must continue to call the normal close lifecycle for individual tabs and must not dispose pages directly when that would bypass cancellation.
- This confirms that a native tab-group host is technically plausible because pages are already `TopLevel = false`, but it is not a drop-in replacement: parent assignment, active-page resolution, close cancellation, MDI shutdown semantics, and group-aware activation must be migrated together.
- No runtime code was changed. Before changing `ShowEditor`, build a small isolated WinForms prototype to verify hosting a `Page` form inside a group panel, close cancellation, disposal, focus routing, and editor mouse/keyboard behavior. Do not remove MDI manager calls until those checks pass.
- Build/runtime verification remains pending.


## Increment 24 — Add an isolated native tab-hosting lifecycle prototype

- Extended the PCE.Modern.Tests executable with three STA-thread WinForms checks:
  1. Detach an existing MDI child form (MdiParent = null) and host that same form inside a native TabPage.
  2. Verify a canceled FormClosing keeps the editor form and its tab alive.
  3. Verify an accepted close disposes the embedded form and removes its tab through FormClosed.
- Added an explicit System.Windows.Forms reference to the test project. The test entry point is marked [STAThread] because the prototype exercises WinForms controls.
- This is deliberately an isolated prototype in the Modern test harness; it does not alter the production legacy MDI shell or the existing editor lifecycle.
- The prototype tests the most uncertain technical step: whether a live MDI child can be detached and reparented to a native tab without replacing the editor form. It does not yet test the legacy PageClosing dependency prompts, undo stack behavior, keyboard routing, graphical editor focus, or multi-group persistence.
- GitHub Actions did not report a run for these commits, and no Windows/.NET Framework execution is available in this session. Treat the prototype as added but NOT YET EXECUTED; do not infer that MDI detachment or close semantics have passed.


## Increment 25 — Verify WinForms MDI detachment semantics against .NET Framework source

- The .NET Framework WinForms implementation of the `Form.MdiParent` setter explicitly sets the form's parent to null and calls `SetTopLevel(true)` when the MDI parent is cleared.
- Therefore, the prototype must explicitly set `TopLevel = false` after detaching and before adding the same form to a `TabPage`. The test now follows that order and starts with a normal top-level form before assigning its MDI parent.
- This is a required lifecycle transition, not an optional cosmetic property assignment. Any production adapter would need to perform it in a controlled UI-thread operation and restore/recreate top-level/MDI state only if the design still supports returning to MDI.
- Reference: Microsoft .NET Framework WinForms Form.cs implementation (MdiParentInternal setter): https://dotnetframework.org/default.aspx/4%400/4%400/untmp/DEVDIV_TFS/Dev10/Releases/RTMRel/ndp/fx/src/WinForms/Managed/System/WinForms/Form%40cs/1305376/Form%40cs
- The test remains unexecuted while the Windows Actions jobs are queued. This source inspection validates the required property order only; it does not prove that the legacy editor forms can safely operate as embedded controls.

## Increment 26 — Preserve the legacy editor close lifecycle in a native tab host

Audit of `PCE/Main/Docking/DesktopManager.cs` establishes the minimum close contract for any future native document-tab host:

- `PageClosing` handles dependent edits and unsaved/dependent Undo state. It may set `CancelEventArgs.Cancel = true`; a native tab close must leave both the live `Page` and its tab intact when canceled.
- `PageClosed` performs post-close work: optional project-save prompt, `RemovePage`, and Undo-stack cleanup. The host must not independently dispose or remove the page before this event path completes.
- `PageClosing` explicitly bypasses normal per-document prompts for `CloseReason.MdiFormClosing`. Application shutdown must preserve the distinction between closing an individual tab and closing the main window.
- The current Legacy page is a `Form` (`EditorPage.cs`), and `DesktopManager.ShowEditor` assigns `TopLevel = false` before assigning its MDI parent. Moving to a TabPage changes the parent/activation model, so existing event subscriptions must remain on the same form instance.

Acceptance criteria before production migration:
1. A canceled close leaves the page registered in `DesktopManager.Pages`, keeps its tab, and preserves its Undo manager/listeners.
2. An accepted close raises the existing close events exactly once and removes the page and its Undo mapping exactly once.
3. Main-window shutdown does not accidentally invoke individual-tab prompts or leave embedded forms undisposed.
4. Switching tabs activates the intended editor without stealing or losing keyboard focus from its inner editor control.
5. The native host never removes a tab merely because a close was requested; removal follows successful FormClosed/legacy cleanup.

No production behavior was changed in this increment. The Windows CI jobs for the tab-hosting prototype are still queued, so the narrow prototype has not yet been validated by execution.

## Increment 27 — Preserve editor controls across native tab switches

- Added a WinForms regression test with two embedded document forms, each owning its own editor control.
- The test hosts both forms in separate native `TabPage` instances, switches selection in both directions, and verifies that the original child controls, parent relationships, and text state survive.
- This is intentionally a structural/lifecycle test. It does not yet prove focus routing, keyboard accelerators, graphical editor mouse capture, or legacy Undo integration.
- The Modern test count is now 27. The Windows CI run for the prior commit remains queued; this new test has not yet been executed by CI.

## Increment 28 — Assert close-event ordering and cancellation semantics

- Strengthened the canceled-close test: `FormClosing` must run exactly once, `FormClosed` must not run, and the embedded form and tab must remain alive.
- Strengthened the accepted-close test: `FormClosing` must precede `FormClosed`; tab removal is performed from `FormClosed`, and the test verifies the complete sequence.
- This provides a clearer contract for tab removal: a close request is not proof of a successful close. The host must wait for the accepted close lifecycle.

## Increment 29 — Active-document routing is a hard compatibility boundary

Inspection of `MainManager.cs` shows that the active document is not merely a visual selection:

- `MainManager.ActiveMdiChild` delegates to `IMdiWindowLayoutHost.GetActiveMdiChild()`.
- Editing commands (copy, paste, delete, undo/redo context, graphical-editor operations) resolve their target through this active-document property.
- `OnMdiChildActivate` re-activates the selected child and updates the document menu selection; when the final child disappears it clears the variable browser.
- `DoMdiChildActivated` attaches mouse handlers and updates editor-dependent UI, including I/O pin visibility and automatic checks.

Therefore, a native tab host cannot be considered compatible if it only changes `TabControl.SelectedTab`. On every tab selection it must also:
1. Expose the corresponding live `Page` through `GetActiveMdiChild()`.
2. Run the existing active-document transition path once, without recursive activation loops.
3. Keep the menu, property grid, variable browser, I/O pin view, and command routing synchronized with the selected page.
4. Clear active-document state when no document tab remains.

No production code was changed. The current native tab tests cover parentage, child-control retention, selection, and close events, but do not yet exercise MainManager's active-document integration.

## Increment 30 — Coordinated close-all and application shutdown are distinct

Further audit of `MainManager.closeWindows()`, `DoBeforeClosing()`, and `MainFormNew.DoMainPageClosing()` clarifies two separate operations:

- The user-facing Close All command snapshots all document forms, detaches the current MDI tab manager, closes each document through `Form.Close()`, and reattaches the manager in a `finally` block.
- Application shutdown first performs the project-level save/exit decision in `DoBeforeClosing()`; the main form then snapshots document forms and closes them after detaching the MDI manager.

A native host must retain these as separate workflows. In particular, embedded forms are no longer MDI children, so the framework's `CloseReason.MdiFormClosing` special case cannot be assumed to occur automatically. The replacement needs an explicit coordinated-shutdown/close-all policy that avoids prompting once per document after the project-level decision, while still honoring cancellation and cleanup.

Acceptance criteria added:
1. Close All snapshots the current document set and closes through the normal page lifecycle; if one page cancels, the host must not silently discard it.
2. Application exit performs the project-level decision once and then closes/disposes all hosted documents in a deterministic order.
3. Reattachment/host recovery is exception-safe where the operation is intended to be reversible.
4. No tab or page is removed before the corresponding close operation has been accepted.

No production code was changed.

## Increment 31 — Verify child-control preservation during actual MDI detachment

- Extended the MDI-to-TabPage prototype test to place a real editor-like `TextBox` inside the document before it becomes an MDI child.
- After detaching the same form from the MDI parent and hosting it in a native tab, the test verifies the exact child-control instance, its parent relationship, and its text state.
- This closes a gap in the earlier tests: the child-control/tab-switch test covered already-embedded forms, while this test now covers the full MDI detach and reparent transition.

## Increment 32 — Retry a document close after legacy cancellation

- Added a regression test that cancels the first embedded-form close request, verifies the form and tab remain alive, then accepts a second close request.
- The test verifies two `FormClosing` notifications, exactly one `FormClosed` notification, and tab removal only after the accepted retry.
- This models the real editor workflow where dependency or unsaved-change checks can reject a close request and the user may retry after resolving the condition.
- The Modern regression harness now contains 28 checks. Execution remains pending on GitHub Actions.


## Increment 33 — Define the missing native active-document bridge

A focused source audit of `IMdiWindowLayoutHost`, `MainFormNew`, and `MainManager` confirms the current active-document contract is read-only:

- `IMdiWindowLayoutHost` exposes `GetActiveMdiChild()` and `SelectMdiChildTab(Form)`, but has no operation for publishing a selected native document back to the application shell.
- The legacy `MainFormNew.GetActiveMdiChild()` implementation returns `this.ActiveMdiChild`, which is populated by the WinForms MDI activation model. A form hosted only inside a native `TabPage` is not automatically represented by that property.
- `MainManager.ActiveMdiChild` delegates directly to this getter. Consequently, a selected native tab can look active while command routing still resolves to null or a stale MDI child unless the host supplies an explicit bridge.
- The subscribed `OnMdiChildActivate` handler re-activates the currently reported active child and updates the Window menu selection. A native selection bridge must avoid feeding this activation path recursively.
- The existing `DoMdiChildActivated(Form)` routine contains document-dependent UI work (property/variable context, I/O pin visibility, editor checks, and mouse handler registration); the native-host integration must audit and preserve the intended call path rather than assuming that changing the selected tab performs this work.

Required design before production integration:
1. Extend the host boundary with an explicit selected-document notification or active-document setter, while keeping the legacy MDI implementation behavior unchanged.
2. Make the native host resolve its selected tab to the exact live `Page` instance, never by caption.
3. Centralize activation so each selection updates active command routing, document menu state, property/variable context, and editor-specific UI exactly once.
4. Add a reentrancy guard around activation notifications; distinguish user tab selection from programmatic activation and close-driven fallback selection.
5. Define the no-selection state and clear all document-scoped UI/context when the last tab closes.

Regression coverage required before replacing the legacy shell: select between two pages and assert that `MainManager.ActiveMdiChild` tracks the exact page; verify Undo/Redo and representative editor commands target that page; verify menu and tool-pane context switch once; close the active page and verify the next page becomes active; close the final page and verify all document-scoped context is cleared.

No production code was changed in this increment. The active-document bridge is still an implementation blocker, not a completed migration feature.


## Increment 34 — Prove native tab selection is separate from MDI activation

- Added a WinForms regression check that detaches a live MDI child, hosts that same form in a native `TabPage`, and selects the tab.
- The test asserts that the native tab is selected while the MDI parent's `ActiveMdiChild` remains null and no `MdiChildActivate` event is raised by the native tab selection.
- The Modern harness now contains 29 checks. This test is intentionally a boundary test: it confirms why a native host needs an explicit active-document bridge; it does not pretend that the bridge has already been implemented.
- Production `MainFormNew` and `MainManager` remain unchanged. CI execution is pending.


## Increment 35 — Audit the global Undo/Redo focus target

Inspection of the legacy command handlers in `MainManager.cs` establishes a second activation dependency beyond `ActiveMdiChild`:

- `CurFocusedUndoable` and `PreFocusedUndoable` are global focus targets, not properties derived from the selected document tab.
- `SetCurFocusedUndoableTo(IUndoable)` replaces the current target.
- `ClearCurFocusedUndoable()` moves the current target into `PreFocusedUndoable` and clears the current target.
- The toolbar Undo and Redo handlers call `Undo()` / `Redo()` on `curFocusedUndoable`; they do not resolve the target from `ActiveMdiChild` at click time.
- Property-grid refresh is coupled to the toolbar Undo/Redo handlers, so changing only the active page can leave both the command target and its refresh context stale.

Native-host acceptance criteria:
1. A tab activation must establish the correct focused undoable for the selected editor (or intentionally clear it when focus moves to a non-undoable surface).
2. Moving focus between editor tabs and tool panes must preserve the legacy current/previous focus semantics.
3. Closing the active document must not leave a disposed editor as `CurFocusedUndoable`; the next valid document or null must become current.
4. Toolbar Undo/Redo must be tested with two documents containing independent undo histories, proving each action affects only the intended editor and refreshes the matching property context.

No production code was changed. The native-tab prototype still does not exercise the global Undo/Redo focus target; this remains a required integration test before migration.


## Increment 36 — Prototype a native tab strip while retaining MDI documents

The active-document audit exposed a lower-risk alternative to embedding each editor Form inside a `TabPage`: keep editor Forms as real MDI children and use a native `TabControl` only as the document selector.

- Added a WinForms prototype test with two MDI document forms and two native tab headers.
- Selecting a tab activates the corresponding existing MDI child via `Form.Activate()`.
- The test asserts that `MainForm.ActiveMdiChild` tracks the selected document, the MDI child activation event is raised, and neither document is detached or disposed during switching.
- This approach may preserve the legacy active-document and close lifecycle more naturally than the earlier form-reparenting prototype. It avoids making the native `TabPage` the parent of the editor Form.
- The Modern harness now contains 30 checks. CI execution is pending; this is a prototype, not yet a production implementation.

Architecture decision still required: evaluate whether a native tab strip can be integrated with the existing MDI client area without disturbing docking/layout, and how to represent horizontal/vertical tab groups. If validated, prefer retaining MDI ownership and activating documents over detaching/reparenting every editor Form.


## Increment 37 — Preserve close cancellation with an MDI-backed native tab strip

- Added a regression test for the native-tab-strip alternative where the document remains an actual MDI child.
- The first `Form.Close()` is canceled. The test verifies the document remains undisposed, retains its MDI parent, and keeps its native tab header.
- The second close is accepted. The test verifies two `FormClosing` events, one `FormClosed` event, disposal of the document, and removal of the tab header only after `FormClosed`.
- This confirms the native tab strip can follow the existing MDI Form lifecycle instead of reimplementing editor close semantics inside a hosted TabPage.
- The Modern harness now contains 31 checks. Execution is still pending on Windows CI.


## Increment 38 — Activate the remaining MDI document after tab close

- Extended the native MDI tab-strip prototype to close the currently selected document.
- The document's `FormClosed` event removes only its matching native tab header.
- The test verifies that the remaining tab becomes selected and its corresponding MDI child becomes `ActiveMdiChild`.
- This exercises the close-driven active-document fallback that a native tab strip must preserve, not just ordinary user-driven tab switching.
- The Modern harness remains at 31 named checks; this adds assertions to the existing native MDI tab-strip test. CI execution is pending.

## Increment 39 — Resolve native MDI tab headers by exact document identity

- Added a regression check with two live MDI child forms that deliberately share the same caption.
- The prototype stores the exact document Form reference in each TabPage.Tag and activates that reference when the selected tab changes.
- The test changes one document's caption (including an unsaved marker), switches between both tabs, and asserts that ActiveMdiChild always matches the exact Form instance.
- This rules out caption-based lookup as a safe tab-to-document mapping strategy. A production adapter should retain an explicit object/reference mapping or a stable document key, and must not search by Form.Text.
- The Modern harness now contains 32 checks. This is source-level test coverage only; execution still depends on the Windows CI jobs, and no production shell code was changed.

## Increment 40 — Trace the ownership boundary for editor Undo targets

- The legacy Page remains a Form and owns its editor as a child Control; its Dispose path disposes that editor control. A native document-tab adapter must therefore preserve the same Page and editor instances if it intends to retain their undo history.
- The IUndoable contract exposes an UndoManager plus Undo/Redo operations, while MainManager stores a separate global CurFocusedUndoable/PreFocusedUndoable pair for toolbar commands.
- MainManager's toolbar Undo/Redo handlers invoke the global focused target directly; they do not derive the target from the selected tab at command time. The active-document bridge and the focus/undo bridge are consequently separate responsibilities.
- This audit confirms the consumer side and the Page/editor ownership side. It does not yet identify every control-level producer of SetCurFocusedUndoableTo/ClearCurFocusedUndoable; that producer path must be traced before changing focus behavior.
- No production code was changed. Do not automatically set CurFocusedUndoable to the selected Page during tab activation: focus may belong to a tool pane, project tree, property grid, or an inner editor control, and the legacy global focus semantics must be preserved.

## Increment 41 — Assert the no-active-document state after the final MDI close

- Strengthened the MDI-backed native tab-strip close test to assert that closing the final document clears the MDI parent's ActiveMdiChild reference.
- This complements the existing close-retry checks: the document must remain active/alive when FormClosing is canceled, and no stale active-child reference may remain after an accepted final close.
- The assertion covers the WinForms MDI lifecycle boundary only. It does not claim that MainManager's property grid, variable browser, or global Undo focus target are cleared; those application-level transitions still require integration coverage.
- The Modern harness remains at 32 named checks. The change is not yet validated by a completed Windows CI run.

## Increment 42 — Ensure activation tests exercise an actual tab change

- Source review found that WinForms selects the first TabPage by default. The native MDI tab-strip tests were assigning that already-selected page after registering SelectedIndexChanged, which could skip the activation callback and make the test fail to exercise its intended path.
- Updated both MDI tab-strip activation tests to select the second tab first and then select the first tab, forcing a real selection transition before asserting ActiveMdiChild.
- This is a test-harness correction, not a production behavior change. CI execution is still required to confirm the WinForms event sequence on the target Windows/.NET Framework runtime.

## Increment 43 — Trace the legacy focus-to-Undo ownership path

- Confirmed that GoFbdEditorBase subscribes its own WinForms Enter/Leave events to FocusEntered/FocusLeft. Enter sets MainManager.CurFocusedUndoable to that editor; Leave moves the current target to PreFocusedUndoable and clears the current target.
- LadderEditor and SFCEditor use the same Enter/Leave ownership pattern. Their focus handlers are attached to the editor controls during construction, independently of MDI child activation.
- MainManager.DoBiUndoClick and DoBiRedoClicked dispatch directly to CurFocusedUndoable. They do not resolve the target from ActiveMdiChild or the selected document tab.
- MainManager.OnMdiChildActivate separately updates active-document-dependent UI and menu state. This confirms two distinct state channels: active document selection and keyboard focus/Undo ownership.
- A native tab host must preserve both channels: selecting a document must activate its Page and run the existing MDI transition, while focus entering/leaving the editor controls must continue to own CurFocusedUndoable. Do not assign CurFocusedUndoable from the selected tab as a shortcut.
- No production code was changed. The source audit covered FBD, Ladder, SFC and the MainManager dispatch path; textual-editor focus handling and the full set of other IUndoable producers remain to be audited.

## Increment 44 — Include project tree, property grid and variable browser in the Undo focus map

- XmlTreeView implements IUndoable and uses Enter/Leave to set and clear MainManager's current Undo target.
- PCEPropertyGrid has a different rule: entering restores MainManager.PreFocusedUndoable as the current target, and leaving clears it. This preserves the editor target while editing properties rather than making the property grid itself the Undo owner.
- VariableTree also implements IUndoable, but on Enter it routes Undo to the editor associated with its VariableManager.Pou; on Leave it clears the global current target.
- These behaviors show that the legacy Undo target is determined by the focused control plus its domain-specific owner mapping, not by the active document alone. The native host must not overwrite this state during tab selection.
- CodeEditor exposes the body's UndoManager but the reviewed CodeEditor constructor contains no corresponding Enter/Leave registration to MainManager. This textual-editor path remains an explicit audit item rather than assuming it behaves like FBD/Ladder/SFC.
- The reviewed MainManager.OnMdiChildActivate handler activates the current form and updates the document menu, while DoMdiChildActivated contains the property-grid, variable-browser and editor-toolbar refresh logic. The call site for DoMdiChildActivated was not established in the inspected host path; locate and verify that wiring before using it as the native tab activation callback.
- No production code was changed. This increment records the focus ownership rules and the remaining textual-editor/activation-call-site gaps.

## Increment 45 — Remove an orphaned MDI activation hookup and guard designer bindings

- The MainFormNew designer subscribed MdiChildActivate to MainFormNew_MdiChildActivate, but MainFormNew.cs contained no such handler. The active runtime subscription is already provided through IMdiWindowLayoutHost.SubscribeMdiChildActivate by MainManager during startup.
- Removed the orphaned designer hookup; this avoids retaining an unresolved handler reference and leaves the existing MainManager subscription path as the single MDI activation registration.
- Extended Test-MainFormNew-DesignerEventBindings.ps1 to validate direct Form-level event subscriptions as well as control event subscriptions. The prior pattern only covered this.control.event and therefore missed this.MdiChildActivate.
- Added the designer binding guard to the Modern Windows CI workflow so this class of stale generated event hookup is checked on future pushes.
- This change does not add a new call to DoMdiChildActivated or alter active-document UI logic. That integration gap remains separate and must be traced before native tab production integration.

## Increment 46 — Connect MDI activation to the legacy document UI refresh

- Traced the runtime event subscription: MainManager subscribes OnMdiChildActivate through IMdiWindowLayoutHost, and MainFormNew forwards that subscription to the WinForms MdiChildActivate event.
- Found that DoMdiChildActivated contained the actual document-dependent refresh work (I/O pin visibility, overview, variable browser, property selection and editor toolbars), but the current OnMdiChildActivate handler did not call it.
- OnMdiChildActivate now forwards the current ActiveMdiChild to DoMdiChildActivated before updating the Window menu. A null active child therefore also reaches the existing PropertyGrid and variable-browser cleanup path.
- Made Page mouse-handler registration idempotent by removing each handler before adding it. Tab switching can raise repeated activation events; without this, mouse interactions could be delivered multiple times to the same MainManager handlers.
- Restricted these mouse-handler registrations to Page instances because the handlers cast ActiveMdiChild to Page and are editor-document interactions, not generic MDI-window interactions.
- Extended the Windows CI source guard to require the activation refresh call and the remove-before-add pattern for MouseDown, MouseUp and MouseMove.
- This change intentionally leaves CurFocusedUndoable untouched. Undo routing remains governed by the legacy focused-control Enter/Leave handlers, not by selected document tabs.
- Source-level checks confirmed the refresh call and all three idempotent event pairs. The Legacy .NET Framework 4.8 workflow is queued; runtime build/test confirmation is pending.

## Increment 47 — Verify MDI refresh ordering, not just the presence of a call

- Tightened the Windows source guard to isolate MainManager.OnMdiChildActivate and verify that DoMdiChildActivated(ActiveMdiChild) occurs before the Window-menu selection update.
- This guards the intended transition order: refresh document-dependent panes and editor toolbars for the newly active document, then update the Window menu selection.
- The guard also fails explicitly if it cannot isolate the activation handler, avoiding a false pass if the method is renamed or its surrounding source structure changes.
- This is static source validation; the queued .NET Framework workflows remain necessary to validate compilation and runtime behavior.


## Increment 56 — Make direct editor-page disposal safe for optional state

A focused call-site audit of `DesktopManager.ClosePage(Page)` found that the method unconditionally dereferenced `page.Editor.UndoManager`. The method is also used for temporary import/save pages and editor-count eviction, so the editor or its UndoManager may be absent.

- Added a null-page early return and captured the optional editor/undoable references before cleanup.
- Removed the editor-change listener and UndoManager-to-page mapping only when an UndoManager exists.
- Detached the page's `Closing` and `Closed` handlers so direct disposal does not leave the DesktopManager subscribed.
- Cleared `BodyBase.Page` only when it still points to the page being disposed, avoiding clearing a newer page association.
- Preserved removal from the application-owned `Pages` registry and final disposal.
- Extended the Windows source guard to assert the null/optional-state checks, listener and event detachment, conditional body-page cleanup, registry removal, and disposal.

Validation in this increment is source-level only. The guard has not been executed in this environment, and no .NET Framework build or Windows runtime test is claimed. The GitHub Actions workflows are the required follow-up verification.


## Increment 57 — Trace textual-editor focus ownership and Undo routing

A focused audit compared the legacy Syncfusion-backed `CodeEditor` with the current vendor-neutral `NativeTextualEditorAdapter` and the shared Undo dispatch path.

- `CodeEditor` exposes the body's `UndoManager` and creates `TextualEditorAction` instances, but its `OnLeave` override only calls the base implementation; no Enter/Leave or GotFocus/LostFocus handler in that class registers it with `MainManager.SetCurFocusedUndoableTo` / `ClearCurFocusedUndoable`.
- `NativeTextualEditorAdapter` also exposes the body's Undo manager and pushes `TextualEditorAction`, but its constructor does not wire focus ownership to the MainManager global target. Its child `CodeEditorView` is the actual focusable surface, so attaching focus handlers only to the wrapper would need validation against WinForms child focus behavior.
- `TextualEditorAction.Undo/Redo` delegates to `body.Editor`, while the toolbar Undo/Redo handlers dispatch to `MainManager.CurFocusedUndoable`. These are separate routes: an action knows how to reverse a text edit, but this alone does not establish which target the global toolbar should invoke.
- Repository search found explicit focus ownership handlers for FBD, Ladder, SFC, XmlTreeView, VariableTree, and the property grid, but no equivalent registration in either textual-editor class.

No production focus behavior was changed: the active textual-editor lifecycle and desired legacy semantics need a Windows focus/Undo regression test before adding handlers. Required test: focus the text surface, verify toolbar Undo/Redo acts on its Body's manager; move focus to the property grid and back; switch documents; close the active document; and ensure no disposed textual editor remains the global target.

This increment is an audit finding, not a claim that the textual editor is necessarily active in every legacy configuration. `BodyST` contains commented construction of the old `CodeEditor`, while the native adapter is the concrete vendor-neutral implementation. GitHub connectivity was restored after Increment 56: Increment 56's three repository files were committed to `feacture/newGBT`; Windows CI is still queued and no build/runtime pass is claimed.


## Increment 58 — Release editor-to-page links before bulk CloseAll cleanup

A deeper audit of `DesktopManager.CloseAll()` and its project-close / Excel-import call sites found that it called `CleanUpEditor()` before clearing `BodyBase.Page`. The graphical editor's cleanup clears its own `Body` reference, so the caller could no longer reliably detach the model's back-reference to the disposed Page. The bulk path also relied only on the final Undo dictionary clear and did not explicitly detach per-editor change listeners or Page lifecycle handlers.

- Changed `CloseAll()` to iterate a stable snapshot of `Pages`, avoiding collection-enumerator invalidation if cleanup changes the live registry in a future editor implementation.
- Captured the editor and optional `IUndoable` before cleanup; when an UndoManager exists, detached the `UndoStackChangedEvent` listener and removed its map entry.
- Detached `Page.Closing` / `Page.Closed` handlers and cleared `BodyBase.Page` only when it still referenced the Page being closed, before invoking `CleanUpEditor()`.
- Preserved the bulk-close policy: no per-document save/discard prompts were introduced; editor cleanup, `SetEditorToNull()`, Page disposal, and final collection/dictionary clearing remain in the close-all path.
- Extended the Windows source guard to check the snapshot, optional Undo cleanup, event detachment, Body back-reference ordering, cleanup, and disposal.

The change is source-reviewed but not yet validated on Windows. The PowerShell guard, .NET Framework build, and project-close / Excel-import runtime flows must pass CI before treating the cleanup lifecycle as verified.


## Increment 59 — Make EditorPageCollection removal resilient to cleanup exceptions

A focused review of the custom `EditorPageCollection.Remove(Page)` override found that its catch block retried `CleanUpEditor()` and `Dispose()` but did not guarantee `SetEditorToNull()` or `base.Remove(value)`. If cleanup failed a second time, the exception could escape and leave a disposed/partially cleaned Page in the live collection.

- Added a null-page guard and captured the editor reference before cleanup.
- Isolated notification, editor cleanup, and editor disposal into separate best-effort steps; each failure is reported through the existing `MainManager.WriteError` logger without preventing later teardown steps.
- Always detaches the Page's collection-change handler, clears its editor reference, and calls `base.Remove(value)` after the cleanup attempts.
- Extended the Modern source guard to verify cleanup/disposal ordering and that collection removal follows both attempts.

This protects the collection registry from a failed editor cleanup but does not prove that every editor's partial cleanup is recoverable. Windows runtime tests should exercise a throwing `CleanUpEditor()` and verify the Page is removed, editor disposal is attempted, and the caller can still dispose the Page.


## Increment 60 — Verify exception boundaries in collection removal guard

- Tightened the Modern source guard added in Increment 59: it now requires `CleanUpEditor()` and `Dispose()` to be in separate `try/catch` blocks and requires each exception to be reported through `MainManager.WriteError`.
- This prevents the source guard from passing merely because cleanup/disposal calls exist while their failure handling has been removed or reordered.
- No production code changed. PowerShell execution and Windows CI remain pending.


## Increment 61 — Make normal document removal tolerate optional editor state

A fresh source read of the current branch showed that `DesktopManager.RemovePage` still dereferenced `(page.Editor).UndoManager` and `page.Editor.BodyBase` unconditionally, despite the direct-close and bulk-close paths already supporting optional editor/Undo state.

- Added a null-Page guard and captured the editor, `IUndoable`, and optional UndoManager once before teardown.
- Kept the existing save/discard decision, but only queries saved state when an UndoManager exists.
- Detaches Page lifecycle handlers and removes the Undo mapping/listener only when the captured UndoManager exists.
- Clears `BodyBase.Page` only when it still points to this Page.
- Preserved collection removal, MDI-host close, and Page disposal ordering.
- Extended the Windows source guard to check the optional-state and back-reference cleanup path.

This is a source-reviewed lifecycle correction. PowerShell guard execution, .NET Framework CI, and Windows close/cancel runtime tests are still required; no build or runtime pass is claimed.


## Increment 62 — Ensure bulk close disposes editors even after cleanup failures

A source audit of the current `CloseAll()` implementation found that it called `CleanUpEditor()` and then nulled the Page's editor reference. Unlike `EditorPageCollection.Remove`, it did not explicitly call `editor.Dispose()`; after `SetEditorToNull()`, the Page's own Dispose override could no longer dispose that editor. Also, an exception from one editor's cleanup could abort the entire bulk close loop.

- Wrapped editor cleanup and editor disposal in separate best-effort exception boundaries, logging each failure and continuing the bulk close.
- Explicitly disposes the captured editor before clearing the Page's editor reference.
- Preserved the stable Page snapshot, optional Undo cleanup, lifecycle event detachment, Body back-reference detachment, and final collection clearing.
- Extended the Windows source guard to require both exception boundaries and the editor-disposal-before-Page-detachment order.

This is source-level correction only. The Windows source guard, .NET Framework CI, and real project-close/import flows still need successful execution; no test pass is claimed.


## Increment 63 — Keep bulk close progressing when Page disposal throws

- Added a separate exception boundary around each Page's final `Dispose()` call in `DesktopManager.CloseAll()`.
- A failing Page disposal is logged without preventing later pages in the stable snapshot from being processed or the final registries from being cleared.
- Extended the Windows source guard to require this best-effort Page disposal boundary.
- No change was made to normal single-document close prompts or cancellation semantics.

Validation remains source-only pending the Windows PowerShell guard and .NET Framework CI; no runtime pass is claimed.


## Increment 64 — Isolate the normal-close teardown stages

- Split `RemovePage` teardown into independent best-effort steps for collection removal, MDI-host close, and final Page disposal.
- A failure in collection removal or the MDI host no longer skips the later disposal attempt.
- Each failure is reported through `MainManager.WriteError`.
- Extended the Windows source guard to require all three independent exception boundaries.

The change preserves the accepted-close path and its existing save/discard decision. Validation is still pending Windows CI and runtime close/cancel tests.


## Increment 65 — Isolate direct-close registry removal from Page disposal

- Wrapped the `Pages.Remove(page)` call in `ClosePage` so a registry-removal failure is logged but does not suppress the final Page disposal attempt.
- Wrapped final Page disposal independently and logs failures through the existing application logger.
- Extended the Windows source guard to require both boundaries.
- The direct-close policy remains unchanged: this path still does not introduce normal document save/discard prompts, because it is used for temporary pages and editor-count eviction.

Windows runtime validation is still required, especially for temporary pages and eviction.


## Increment 66 — Guard native-shell close preflight and cancellation

A focused audit of the standalone native WinForms shell confirmed that `CloseAllDocumentTabs` first snapshots and prompts for every editable document, and only then removes tabs. A Cancel therefore does not leave the workspace half-closed. Single-tab close and application exit also consult the dirty-document decision before removal/exit.

- Added source-level assertions for the bulk-close preflight-before-removal order.
- Added checks that single-tab close confirms before removing its tab.
- Added checks that application exit sets `e.Cancel` when a document rejects closing and saves layout only after preflight succeeds.
- Wired this into the existing Modern workflow step that already runs `Test-NoSyncfusionInModern.ps1`.

This guards the current standalone native shell. It does not imply that the shell has replaced the legacy Syncfusion MDI host; production host integration and legacy editor/model parity remain outstanding.


## Increment 67 — Reconfirm the remaining Syncfusion removal boundary

A review of `Test-LegacySyncfusionBoundary.ps1` and the Modern project confirms that the current state is a controlled boundary, not a completed repository-wide removal:

- The Modern host, Modern tests, completion contracts, and shared layer are guarded against compile-time Syncfusion references.
- The legacy allowlist still contains active/known consumers in `CodeEditor.cs`, `MainFormNew.Designer.cs`, `MainFormNew.cs`, `MainManager.cs`, and the legacy project/config/license/package metadata.
- Syncfusion vendor files remain under `PCE_DLL`; these binaries and XML documentation are not yet removed.
- The standalone native shell still has an explicit “compiler migration pending” state and does not yet replace the legacy engineering object model, FBD/Ladder/SFC editors, or the legacy MDI document host.

The safe next major migration is to replace the remaining legacy UI consumers behind stable contracts, then remove the legacy project references/configuration and finally delete unused vendor binaries. Removing the allowlist or DLLs before those consumers are replaced would break the legacy build.


## Increment 68 — Preserve normal collection semantics for absent pages

- Added an early return in `EditorPageCollection.Remove` when the supplied Page is null or is not currently in `Items`.
- This prevents a Remove call for an unrelated/already-removed Page from disposing its editor as a side effect; it restores the expected no-op behavior of a collection removal for a missing item.
- Extended the source guard to require the membership check before notification or cleanup.

Windows regression coverage should still exercise removal of an absent Page and confirm its editor remains alive.


## Increment 69 — Preserve active-document state across native-host close cancellation

- Added a Windows Forms regression test that starts with two documents in one native tab group and attempts to close the active document.
- The first close is canceled and must leave the document registered and active; the second close is accepted and must dispose it, activate the remaining document, and publish the active-document change.
- Extended `Test-NativeDocumentHostContract.ps1` to require the new test in the harness.
- No production lifecycle code or legacy MDI behavior changed.

The test is registered in the Windows Forms harness but has not been executed in this environment. Windows CI must run the full harness and source guard before this close/activation sequence is considered runtime-verified.

## Increment 70 — Exercise native ST/IL breakpoint and Undo/Redo behavior

- Extended the Windows Forms regression harness with a live `CodeEditorView` test. It inserts a source line through the editor's replacement API and verifies that a breakpoint remains attached to the unchanged source line.
- The same test removes a source line and verifies that the breakpoint shifts back with the unchanged line rather than remaining at its old numeric line.
- Added a native editor Undo/Redo regression that edits a selected source range and verifies restoration in both directions.
- The Modern harness now registers 65 tests. These are integration tests against the native WinForms editor control, not source-only checks.
- No production editor behavior or legacy model logic changed in this increment. The adapter's parser/compiler, project completion provider, debugger integration, print bridge, and `BodyTextual` contract remain unchanged.

**Validation status:** The tests are registered in the Windows .NET Framework 4.8 workflow. The latest Legacy and Modern workflow runs for commit `4a2e0fd16e2ac785355007ab3fcca6d732e78b8a` were still queued at the time of this update. No build, PowerShell guard, or Windows runtime pass is claimed.

**Remaining boundary:** This coverage does not remove the legacy Syncfusion-based `CodeEditor.cs` compilation unit or prove that every old editor interaction has parity. The legacy boundary guard and runtime validation remain required.

## Increment 71 — Add a repository-wide legacy CodeEditor symbol boundary guard

- Added `Test-LegacyCodeEditorReferenceBoundary.ps1`. It scans tracked-source areas under PCE for the exact `CodeEditor` type token, including source, project, resource, configuration and XML files; `CodeEditorView` is not treated as the legacy type.
- The guard permits the implementation file, its resource, and the project registration, but fails if another in-repository file refers to the legacy type. It reports file and line locations.
- Registered the guard in both Windows workflows so the legacy implementation can be considered for removal only after CI confirms the reference scan and a separate compatibility review is complete.
- The guard explicitly does not claim to detect external plugins or separately deployed assemblies that load the public type by reflection.

**Validation status:** Source and workflow wiring are committed; PowerShell execution and both Windows workflows remain unverified until Actions completes.

**Gate:** No Syncfusion source, project reference, resource, license or DLL was removed in this increment. Stage 1 remains open.
## Increment 72 — Expand native ST/IL editor interaction coverage

- Expanded the native WinForms editor regression harness from 65 to 69 registered tests.
- Added checks for Find Next wrap-around, case-insensitive Replace All across repeated occurrences, navigation clamping to the final line/column, and selecting the exact compiler-diagnostic source range.
- Together with the preceding breakpoint insertion/deletion and Undo/Redo tests, this exercises several native editor interactions through the actual `CodeEditorView` control rather than only testing helper algorithms.
- The exact legacy `CodeEditor` symbol boundary guard is now included in both Windows workflows. It permits only the old implementation/resource/project registration and reports other in-repository references; external plugin loading remains outside the scan's proof boundary.

**Validation status:** The latest Modern workflow for commit `a30b49bc3c1dbf4f3aca77624bd8354d896b5787` was queued. The 69 tests and PowerShell guards have not yet been executed by Windows CI. No runtime pass is claimed.

**Remaining Phase 1 work:** Replace the production XPMenus/menu-toolbar surface and Syncfusion TabbedMDIManager in the live `MainFormNew` host, complete runtime verification, then remove Syncfusion references/resources only after all consumers are gone.
## Increment 73 — Establish a vendor-neutral catalog for the legacy main-menu commands

- Added `PCE/Main/Migrate/NativeMainMenuCommandCatalog.cs`, a WinForms/Syncfusion-type-free inventory of all 47 click-bound commands in `MainFormNew.Designer.cs`.
- Each entry preserves the designer field key, current menu group, displayed caption, handler method name, and the known hidden state of Replace. Existing oddities such as `biSaveAs` routing to `biSaveAll_Click`, the current Find captions, and the legacy `Builld Project` caption are intentionally retained as source facts rather than silently corrected.
- Added a Modern regression test for the 47 entries, group totals, unique keys, handler presence, and selected compatibility quirks. The registered Modern test count is now 70.
- Added `Test-NativeMainMenuCommandCatalog.ps1` and registered it in both Windows workflows. The guard compares every catalog key/handler pair with the Designer's actual Click binding and checks that both sides contain exactly 47 unique commands.

**Source-level validation:** An independent comparison of the fetched Designer and catalog found 47 bindings on each side, 47 unique keys on each side, and no handler/key differences. The test is registered and the catalog is linked into the Modern test project.

**Not yet validated:** The PowerShell guard and 70-test executable have not run in Windows CI. The catalog is migration metadata only; it does not yet create a visible MenuStrip/ToolStrip or replace the live XPMenus controls.

**Gate:** MainFormNew still uses XPMenus and TabbedMDIManager. No Syncfusion reference, designer component, resource, license, config entry, or DLL was removed. Phase 1 remains open.
## Increment 74 — Verify menu captions and visibility as well as handler routing

- Strengthened `Test-NativeMainMenuCommandCatalog.ps1` so each of the 47 native catalog entries must also match the legacy Designer's exact `Text` caption and explicit hidden state, in addition to its Click handler.
- This catches accidental label normalization, lost ampersands/ellipsis, and exposure of commands that are currently hidden. It retains the existing command catalog and does not change any legacy UI behavior.
- An independent source comparison of all 47 catalog entries against the current Designer found no caption or visibility mismatches.

**Validation status:** The enhanced PowerShell guard is registered in both workflows but has not yet been executed by Windows CI. No PowerShell or WinForms runtime pass is claimed.

**Gate:** This is still a migration contract, not the replacement UI. The visible MainFormNew menu and toolbar are still Syncfusion-backed; Phase 1 remains open.
## Increment 75 — Host the native MenuStrip in the live Legacy MainFormNew

- Added `NativeMainMenuBuilder`, which creates standard WinForms `MenuStrip`, `ToolStripMenuItem`, and `ToolStripSeparator` controls from the verified 47-command catalog. It preserves the seven top-level menu order, the Open / Select Tools / View-Window submenus, the current captions, hidden Replace state, legacy keyboard shortcuts, and available ImageList icons.
- The builder resolves the existing private `MainFormNew` event handlers by their catalogued method names. A source comparison confirmed that all 47 handler methods exist in `MainFormNew.cs`.
- `MainFormNew` now installs the native MenuStrip as `MainMenuStrip` and hides only the legacy XPMenus `bar1`; the other legacy XPMenus toolbar bars and `TabbedMDIManager` are intentionally still active.
- Existing MainManager enable/visibility callbacks for Save, Save As, Print, Build, Rebuild, Check Page, Copy, Paste, Close Project, Cancel Load, Close Current Page, Open Local Project, New Project, Export and Import are mirrored to the corresponding native menu items. The Window menu rebuilds its document list from the live MDI children and activates the selected Form.
- The native builder is compiled by `PCE_1.csproj` and linked into `PCE.Modern.Tests`. A new regression test covers root ordering, submenu nesting, handler resolution count, shortcut keys, and hidden Replace. Registered Modern tests now total 71.
- Added `Test-NativeMainMenuIntegration.ps1` to both Windows workflows. It guards production wiring, all 47 handler names, native menu installation, key state callbacks, and the dynamic MDI document list.

**Source-level validation:** All 47 catalogued handlers were found in `MainFormNew.cs`; the native builder, project includes, test registration, and both workflow guard steps were re-read from the branch. No missing handler was found.

**Not yet validated:** The 71-test executable, PowerShell integration guard, Legacy build, and Modern build have not completed in Windows CI. No runtime pass is claimed.

**Remaining Syncfusion boundary:** The hidden legacy `bar1` is still instantiated by the Designer; the seven XPMenus toolbar bars, `MainFrameBarManager`, and `TabbedMDIManager` remain. The native menu does not yet replace those toolbars or the MDI tab manager. No Syncfusion assembly, package, redirect, license, installer metadata, or DLL was removed. Phase 1 remains open.

## Increment 90 — Revalidated production Syncfusion boundary

- Re-inspected the current source and confirmed two independent active production consumers remain: \`MainFormNew\` (Syncfusion Tools: \`TabbedMDIManager\` and XPMenus) and \`CodeEditor\` (Syncfusion Edit \`EditControl\`).
- Confirmed the native MenuStrip/ToolStrip surface coexists with legacy XPMenus objects. Legacy bars are hidden at runtime, but their designer construction, field references, and command-state mirroring remain; hidden is not equivalent to removed.
- Confirmed the native dock host has already removed the old \`DockingManager\` component from \`MainFormNew.Designer.cs\`; this does not remove the Tools assembly because MDI and XPMenus still use it.
- Reconfirmed six direct Syncfusion references in \`PCE/PCE_1.csproj\`, four binding redirects in \`PCE/app.config\`, one licensing entry, and SyncFusion installer metadata in \`PCE/PkgsDef.xml\`.
- No production source, tests, project references, packages, licensing, config, or binaries were changed by the Increment 90 audit itself.
- Next safe implementation boundary: complete native document-host parity for the active \`TabbedMDIManager\` responsibilities, then remove the manager from the live shell in a separately tested increment. The editor migration remains a separate blocking track.
- Do not remove vendor references or binaries until both production consumers and any remaining designer/resource/runtime paths are gone and Windows builds/guards pass.

**Gate:** Phase 1 remains open; no DLL/reference cleanup or later migration phase is permitted.


## Increment 91 — Native MDI bridge audit

- Reconciled the IMdiWindowLayoutHost contract with the current native document-host capabilities before any production connection.
- Found and corrected a stale direct-close path in MainManager.ApplyBarItemClick("Close"): the command now captures the active Form once and calls WindowLayoutHost.CloseMdiChild(activeDocument).
- Extended Test-NativeMdiLifecycleContract.ps1 to require host-routed close and reject direct ActiveMdiChild.Close() in the command dispatcher.
- Confirmed native equivalents exist for document enumeration, active document, cancellable close, close-all snapshot and exact document selection. The bridge to the live shell is still absent.
- Explicit blockers remain: old MDI attach/detach and Tile/Cascade semantics, split-group creation eligibility/placement, restore ordering, hosted-form locking, theme parity and native Window-menu selection synchronization.
- No production host connection was made and no Syncfusion dependency was removed.

**Gate:** Phase 1 remains open. Complete and Windows-test the missing bridge operations before connecting NativeDocumentHost to MainFormNew.


## Increment 92 — Native document-group contract

- Expanded `INativeDocumentPageHost` to expose horizontal/vertical group eligibility and creation plus exact-Form movement between adjacent groups.
- The implementation delegates to existing `NativeDocumentHost` group operations and the shared `DocumentGroupLayoutModel`; no document identity or lifecycle behavior was redesigned.
- Extended the existing Page-host contract regression to exercise both split orientations and adjacent-group movement through the interface. The registered test count remains 86.
- Updated `Test-NativeDocumentHostContract.ps1` to require the expanded interface and regression coverage.
- Source files were committed and re-read. The PowerShell guard, Modern test executable, .NET Framework 4.8 builds and Windows Forms runtime tests have **not** been run here.

**Gate:** This is a preparatory contract increment only. The adapter into `IMdiWindowLayoutHost` / `MainFormNew` is still missing, so `TabbedMDIManager`, XPMenus, Syncfusion EditControl and all vendor references/binaries remain. Do not remove Syncfusion dependencies yet.


## Increment 93 — Prepare the MDI adapter for the native document host

- Added conditional `NativeDocumentHost` delegation in `MainFormNew` for horizontal/vertical group eligibility and creation, document enumeration, active-document lookup, document selection and cancellable close requests.
- Retained the existing `TabbedMDIManager` implementation as the fallback. Since `nativeDocumentHost` is still not instantiated or assigned, current production behavior remains on the legacy path.
- Main-window shutdown now uses the native host's stable `CloseAllDocuments` snapshot if a host exists, otherwise it preserves the legacy detach-and-close sequence. Added native-host disposal in `FormClosed`.
- The dynamic Window menu now enumerates documents through the shared `GetMdiChildren` facade.
- Expanded the PowerShell source guard to require native delegation and legacy fallback for these paths.
- Changes were committed and re-read. .NET Framework 4.8 builds, Modern tests, PowerShell guards and Windows Forms lifecycle tests remain **unverified**.

**Gate:** This is adapter preparation only. The native host is not created or parented in the form. ActiveDocumentChanged wiring, control placement, MDI attach/detach, Tile/Cascade behavior, restore sequencing, hosted-form locking and theme parity remain unresolved. CodeEditor still consumes Syncfusion EditControl. Do not remove vendor DLLs or references yet.


## Increment 94 — Native active-document event bridge

- Added `IMdiWindowLayoutHost.IsNativeDocumentHostActive` so shared document activation logic can distinguish real MDI children from Forms embedded in the native document surface.
- Added a dedicated `MainFormNew.NativeDocumentHost_ActiveDocumentChanged` callback that forwards native tab selection into the existing `MainManager.OnMdiChildActivate` refresh pipeline.
- Updated `MainManager.OnMdiChildActivate` to call `Form.Activate()` only on the legacy MDI path. Native TabControl selection already activates the hosted document; calling top-level Form activation on an embedded Form is not the correct native path.
- Extended the source guard to require the host-mode property, event callback and guarded activation behavior.
- Source changes were committed. Builds, Modern tests, PowerShell guards and Windows runtime validation remain **unverified**.

**Gate:** The native event is not yet subscribed, the host is not instantiated or parented in the production form, and lifecycle integration is incomplete. Keep Syncfusion MDI/XPMenus and all related dependencies.


## Increment 95 — Coordinate Close All for the native document host

- Added `IMdiWindowLayoutHost.CloseAllMdiChildren` to the shell-neutral contract.
- `MainFormNew` delegates to `NativeDocumentHost.CloseAllDocuments` when the native host exists; the legacy fallback snapshots `TabbedMDIManager.MdiChildren` and closes each original Form through `Close()`.
- `MainManager.closeWindows` now avoids detaching/reattaching the legacy MDI manager when documents are hosted natively. This is required because native-hosted documents are no longer MDI children, and the host shutdown flag must remain visible to `PageClosing`.
- Extended the source guard to require the native close-all route and legacy fallback.
- Source changes were committed. Builds, Modern tests, PowerShell guards and Windows runtime validation remain **unverified**.

**Gate:** The native close-all bridge is prepared but the native host is still not instantiated or connected. Attach/Detach, Tile/Cascade, Restore, theme parity and Window-menu synchronization remain. Do not remove Syncfusion dependencies yet.


## Increment 96 — حفظ انتخاب سند در منوی Window با هویت Form

- قرارداد `IMdiWindowLayoutHost.SelectMdiChildMenuItem` از دریافت متن پنجره به دریافت نمونه‌ی دقیق `Form` تغییر کرد.
- مسیر `MainManager.OnMdiChildActivate` اکنون همان `ActiveMdiChild` را به میزبان می‌فرستد؛ انتخاب آیتم منو با `ReferenceEquals` انجام می‌شود، نه مقایسه‌ی Caption.
- این تغییر از تداخل اسناد هم‌نام جلوگیری می‌کند و هویت واقعی سند را در منوی Window حفظ می‌کند؛ رفتار فعال‌سازی و مسیر MDI قدیمی تغییر نکرده است.
- گارد `Test-NativeMdiLifecycleContract.ps1` اکنون امضای قرارداد و مقایسه‌ی هویتی را الزام می‌کند و مقایسه‌ی متنی را رد می‌کند.

**وضعیت اعتبارسنجی:** تغییرات منبع و گارد ثبت شده‌اند؛ اجرای PowerShell، تست‌های WinForms و هر دو Build ویندوز هنوز تأیید نشده‌اند.

**مرز مهاجرت:** این اصلاح یک گام تکمیلی در پل منوی Window است. میزبان NativeDocumentHost هنوز در محیط تولید ساخته/متصل نشده و هیچ مرجع، DLL، لایسنس یا تنظیم Syncfusion حذف نشده است. مرحله‌ی اول همچنان باز است.


## Increment 97 — Native document tab theme bridge

- `NativeDocumentHost` اکنون سبک‌های `Vs2005`، `Office2003` و `Office2007` را از قرارداد مشترک دریافت می‌کند و پالت Office 2007 (Blue/Black/Silver) را روی سطح سند، نوار فهرست اسناد و TabControlهای گروه اعمال می‌کند.
- `MainFormNew` سبک انتخاب‌شده را به میزبان اسناد بومی نیز می‌فرستد؛ مسیر قدیمی Syncfusion فقط در حالت میزبان بومی غیرفعال باقی می‌ماند.
- رسم حاشیه‌ی تب‌های بومی اکنون از رنگ فعال تم استفاده می‌کند.
- گارد منبع برای وجود مسیر تم بومی و ادامه‌ی اعمال تم به NativeDockPanelHost گسترش یافت.

**اعتبارسنجی:** تغییرات منبع و گارد ثبت شده‌اند؛ Build ویندوز و اجرای PowerShell هنوز تأیید نشده‌اند. میزبان بومی هنوز در سازنده‌ی فرم اصلی متصل نشده و وابستگی‌های Syncfusion حذف نشده‌اند.


## Increment 98 — Restore tab groups from the shared native model

- `RestoreTabGroupStates` now checks whether the native document host is active. In native mode it rebuilds the native split/tab surface from `DocumentGroupLayoutModel`; otherwise it retains `TabbedMDIManager.LoadTabGroupStates` unchanged.
- The PowerShell source guard requires both the native route and the legacy fallback.
- No saved-state format or restore identity logic changed.

**Validation:** source checks only; Windows build/runtime tests and PowerShell execution remain unverified. No Syncfusion references or binaries were removed.


## Increment 99 — همگام‌سازی تم Office و Cursor اسناد

- تغییر تم Office 2007 اکنون علاوه بر NativeDockPanelHost به NativeDocumentHost فعال نیز منتقل می‌شود.
- مسیرهای WaitCursor، DefaultCursor و بازیابی Cursor به جای خواندن مستقیم `TabbedMDIManager.MdiChildren` از قرارداد `IMdiWindowLayoutHost.GetMdiChildren` استفاده می‌کنند؛ در نتیجه اسناد میزبانی‌شده‌ی بومی نیز هنگام عملیات طولانی وضعیت Cursor را دریافت می‌کنند.
- گارد منبع برای مسیر تم Office 2007 و پیمایش اسناد از طریق میزبان فعال گسترش یافت.

**اعتبارسنجی:** بررسی منبع؛ Build ویندوز و اجرای PowerShell هنوز تأیید نشده‌اند. وابستگی‌های Syncfusion حذف نشده‌اند.


## Increment 100 — حذف وابستگی Syncfusion Edit.Windows از پروژه PCE

- `BodyST` و `BodyIL` از قبل `NativeTextualEditorAdapter` را به‌عنوان ویرایشگر فعال می‌سازند؛ `CodeEditor` قدیمی در مسیر اجرایی داخل مخزن ارجاع مستقیمی ندارد (گارد مرز ارجاع آن را بررسی می‌کند).
- ثبت کامپایل `CodeEditor.cs` و EmbeddedResource مربوط به `CodeEditor.resx` از `PCE_1.csproj` حذف شد.
- Reference مربوط به `syncfusion.edit.windows` و Binding Redirect مربوط به `Syncfusion.Edit.Windows` نیز حذف شدند. فایل‌های قدیمی روی دیسک نگه داشته شده‌اند و DLL از پوشه‌ی `PCE_DLL` هنوز حذف نشده است.
- Referenceهای `Syncfusion.Core`، `Shared` و `Tools` عمداً باقی ماندند، چون مصرف‌کننده‌های ابزار/MDI هنوز مهاجرت کامل نشده‌اند.
- گارد `Test-LegacyCodeEditorReferenceBoundary.ps1` اکنون عدم ثبت CodeEditor قدیمی و نبود Edit.Windows reference/redirect را الزام می‌کند و حضور NativeTextualEditorAdapter را بررسی می‌کند.

**اعتبارسنجی:** فقط تغییرات منبع ثبت شده‌اند؛ Buildهای .NET Framework 4.8 و اجرای PowerShell هنوز تأیید نشده‌اند. DLL فیزیکی هنوز حذف نشده است.


## Increment 101 — جداسازی قرارداد تم بومی و آزمون پالت‌ها

- وابستگی `NativeDocumentHost` به namespace فرم اصلی حذف شد؛ میزبان بومی اکنون از enumهای مستقل `NativeDocumentVisualStyle` و `NativeDocumentOffice2007Theme` استفاده می‌کند. این جداسازی باعث می‌شود پروژه‌ی تست میزبان، بدون کامپایل‌کردن MainManager و اجزای Syncfusion، خود میزبان را بسازد.
- `MainFormNew` سبک و تم قدیمی را به enumهای بومی نگاشت می‌کند.
- یک تست واقعی به `PCE.Modern.Tests` افزوده شد که پالت Office 2003، Office 2007 Blue/Black و Vs2005 را روی TabControl بومی بررسی می‌کند؛ شمارنده‌ی تست از 86 به 87 افزایش یافت.
- گارد منبع با امضای مستقل جدید هماهنگ شد.

**اعتبارسنجی:** تست به کد افزوده شده، اما اجرای آن و Build ویندوز هنوز تأیید نشده است.


## Increment 102 — خوانایی تب و دکمه‌ی بستن در تم تیره

- پس‌زمینه‌ی تب انتخاب‌شده اکنون از نسخه‌ی روشن‌شده‌ی رنگ فعال میزبان ساخته می‌شود؛ در تم Office 2007 Black دیگر متن روشن روی زمینه‌ی سفیدِ ثابت قرار نمی‌گیرد.
- رنگ ضربدر بستن تب نیز از `ForeColor` تم جاری می‌آید، نه `SystemColors.ControlText` ثابت.
- گارد منبع هر دو رفتار را بررسی می‌کند.

**اعتبارسنجی:** تغییر منبع ثبت شده؛ تست تصویری/اجرای WinForms و Build ویندوز هنوز انجام نشده‌اند.


## Increment 103 — پاک‌سازی فایل‌های جانبی ویرایشگر Syncfusion بازنشسته

- فایل resource قدیمی `CodeEditor.resx` که دیگر در پروژه ثبت/کامپایل نمی‌شود، حذف شد.
- فایل مستندات اسمبلی `syncfusion.edit.windows.xml` نیز پس از حذف Reference آن از پروژه حذف شد. DLL اجرایی این اسمبلی در `PCE_DLL` وجود نداشت و هیچ DLL دیگری در این مرحله حذف نشد.
- گارد مرز CodeEditor دیگر resource حذف‌شده را به‌عنوان فایل legacy فهرست نمی‌کند.

**اعتبارسنجی:** تغییرات فایل و گارد ثبت شده‌اند؛ Build ویندوز و اجرای PowerShell هنوز تأیید نشده‌اند.


## Increment 104 — مالکیت و چرخه‌ی عمر رویداد میزبان بومی

- متد `SetNativeDocumentHost` اضافه شد تا هنگام جایگزینی میزبان، اشتراک `ActiveDocumentChanged` از نمونه‌ی قبلی جدا و به نمونه‌ی جدید متصل شود.
- `FormClosed` اکنون ابتدا میزبان را از فرم جدا می‌کند (و رویداد را unsubscribe می‌کند) و سپس آن را Dispose می‌کند.
- این متد فقط پل مالکیت/رویداد را آماده می‌کند؛ میزبان تولیدی همچنان تا عبور از دروازه‌ی تست چرخه‌ی عمر ویندوز ساخته یا متصل نمی‌شود.
- گارد منبع برای subscribe/unsubscribe و ترتیب پاک‌سازی به‌روزرسانی شد.

**اعتبارسنجی:** بررسی منبع؛ اجرای PowerShell و تست WinForms هنوز تأیید نشده‌اند.


## Increment 105 — هماهنگ‌سازی گاردهای مهاجرت با ویرایشگر بازنشسته

- گارد مرز NativeDocumentHost اکنون setter کنترل‌شده‌ی `SetNativeDocumentHost` را مجاز می‌داند، اما ساخت میزبان یا انتساب مستقیم خارج از این seam را همچنان ممنوع می‌کند؛ بنابراین شرط عدم اتصال تولیدی حفظ شده است.
- گارد میزبان بومی با تست جدید تم‌ها و شمار 87 تست هماهنگ شد.
- `Test-LegacySyncfusionBoundary` دیگر `CodeEditor.cs` را مصرف‌کننده‌ی فعال نمی‌شمارد؛ آن فایل فقط به‌عنوان منبع تاریخیِ کامپایل‌نشده نگه داشته می‌شود.


## Increment 106 — اصلاح گاردهای امضای مستقل تم بومی

- گارد چرخه‌ی عمر MDI با نگاشت `DockingHostVisualStyle` به `NativeDocumentVisualStyle` و نگاشت تم Office 2007 به enum مستقل میزبان هماهنگ شد.
- این اصلاح صرفاً قرارداد بررسی منبع را با کد واقعی هم‌راستا می‌کند؛ رفتار زمان اجرا تغییر نکرد.


## Increment 107 — اصلاح گاردهای قدیمی CodeEditor

- گارد رویدادهای Designer دیگر ادعا نمی‌کند `CodeEditor.cs` در پروژه کامپایل می‌شود؛ اکنون عدم ثبت آن و باقی‌ماندن `NativeTextualEditorAdapter.cs` را الزام می‌کند.
- پیام‌های گارد مرز CodeEditor با وضعیت فعلی هماهنگ شدند: فقط فایل سورس قدیمی به‌عنوان مرجع تاریخی باقی است؛ resource و ثبت کامپایل حذف شده‌اند.


## Increment 108 — تکمیل helper گارد میزبان بومی

- تابع `Get-SourceSection` که گارد برای بررسی seam تزریق کنترل‌شده‌ی میزبان استفاده می‌کند، به خود اسکریپت اضافه شد؛ اجرای مستقل گارد دیگر به helper اسکریپت دیگری وابسته نیست.


## Increment 109 — انتقال وضعیت فرمان‌ها به منوی بومی

- callbackهای وضعیت فرمان‌های File/Edit/Build/Tools دیگر propertyهای BarItem قدیمی را تغییر نمی‌دهند؛ مستقیماً وضعیت MenuStrip و ToolStrip بومی را از طریق `SetNativeCommandEnabled/Visible` به‌روز می‌کنند.
- مقدار اولیه‌ی Export/Import نیز فقط روی فرمان بومی تنظیم می‌شود.
- گارد Designer به‌جای وابستگی به BarItemهای Syncfusion، مسیر به‌روزرسانی native command را الزام می‌کند.
- `pbiIOPinsView` و زیرساخت MDI/XPMenus عمداً باقی مانده‌اند؛ بنابراین Referenceهای Syncfusion هنوز قابل حذف نیستند.


## Increment 110 — حذف خواندن وضعیت اولیه از BarItemهای قدیمی

- مقدار اولیه‌ی Export/Import اکنون مستقیماً از `MainManager.CurrentProject` به کنترل‌های native می‌رود؛ خواندن مقدار از BarItemهای مخفی Syncfusion حذف شد.
- گارد منبع نوشتن propertyهای Enabled/Visible روی BarItemهای legacy را ممنوع می‌کند.


## Increment 111 — حذف سورس بازنشسته‌ی Syncfusion CodeEditor

- پس از حذف Compile entry، EmbeddedResource، Reference و Binding Redirect و تأیید نبود ارجاع در BodyST/BodyIL، فایل 55KB `PCE/FFB/ST_IL/Editor/CodeEditor.cs` نیز حذف شد؛ ویرایشگر فعال ST/IL همان `NativeTextualEditorAdapter` باقی می‌ماند.
- گارد مرز CodeEditor اکنون حذف فیزیکی فایل و نبود هرگونه ارجاع باقیمانده در سورس/پروژه/config را الزام می‌کند.
- این حذف به معنای اثبات نبود مصرف‌کننده‌ی reflection در افزونه‌های خارجی نیست؛ اسمبلی اجرایی Edit.Windows قبلاً از PCE حذف شده بود.


## Increment 112 — پاک‌سازی فهرست مصرف‌کنندگان Syncfusion پس از حذف CodeEditor

- مسیر CodeEditor که قبلاً به‌عنوان سورس تاریخیِ کامپایل‌نشده از گارد مصرف‌کنندگان Syncfusion مستثنا می‌شد، از allowlist حذف شد؛ فایل دیگر در شاخه وجود ندارد.


## Increment 113 — حذف وابستگی متنی Syncfusion از MainManager

- سه کامنت قدیمی در `MainManager.cs` که نام Syncfusion را ذکر می‌کردند به توضیح‌های vendor-neutral تبدیل شدند؛ کد اجرایی این فایل از قبل هیچ API مربوط به Syncfusion مصرف نمی‌کرد.
- `MainManager.cs` از allowlist مصرف‌کنندگان فعال در گارد مرز Syncfusion حذف شد.


## Increment 114 — Route project import through the MDI host contract

- Replaced the direct `MainManager.tabbedMDIManager.MdiChildren` access in the Excel project-import cleanup path with `MainManager.WindowLayoutHost.GetMdiChildren()`.
- The operation still snapshots the open document Forms before closing them and still uses each Form's normal `Close()` lifecycle, so cancellable close behavior is preserved.
- The host facade keeps the legacy TabbedMDIManager as the current implementation while allowing the same caller to work with the future native document host.
- Extended `Test-NativeMdiLifecycleContract.ps1` to require host-based enumeration and reject direct TabbedMDIManager access from project import.

**Validation:** source change and guard assertions were committed. PowerShell execution, Windows Forms runtime validation and both .NET Framework 4.8 CI builds remain unverified. No Syncfusion reference or binary was removed.


## Increment 115 — Route legacy shell shutdown through the MDI host contract

- The legacy branch of `DoMainPageClosing` now captures its document snapshot through `IMdiWindowLayoutHost.GetMdiChildren()` and detaches through `IMdiWindowLayoutHost.DetachFromMdiContainer(false)`.
- The current facade implementation still delegates to `TabbedMDIManager`, so the active legacy shell keeps the same detach and close sequence. The native-host branch continues to use `NativeDocumentHost.CloseAllDocuments()`.
- Updated the MDI lifecycle guard to assert both the shell-neutral shutdown route and the legacy fallback implementation. The guard still checks snapshot-before-detach-before-close ordering.

**Validation:** source and guard changes committed; PowerShell, Windows build and runtime MDI shutdown tests remain unverified. No Syncfusion dependency or binary was removed.


## Increment 116 — Route document close enumeration through the MDI facade

- `IMdiWindowLayoutHost.CloseMdiChild` and the legacy fallback of `CloseAllMdiChildren` now enumerate Forms through `GetMdiChildren()` rather than reading `TabbedMDIManager.MdiChildren` at each call site.
- Exact Form identity checks, normal cancellable `Form.Close()`, stable close-all snapshots and the native-host close-all path remain unchanged.
- The lifecycle guard now requires the single-document close path to use the facade.

**Validation:** source and guard committed; PowerShell, Windows build and runtime close/cancel scenarios remain unverified. The Syncfusion adapter remains the active fallback and no dependency was removed.


## Increment 117 — Isolate the XPMenus hosted-form lock from native documents

- `IMdiWindowLayoutHost.LockHostedFormForMdiChanges` now returns immediately when `NativeDocumentHost` is active. Native-hosted Forms do not participate in XPMenus toolbar merging, so the legacy manager lock is not applied on that path.
- The legacy shell continues to set `LockHostedFormForMDIChanges` exactly as before while the native host is absent.
- Extended the lifecycle guard to require this separation and retain the legacy fallback.

**Validation:** source and guard committed; Windows build/runtime validation and PowerShell execution remain unverified. The production native host remains disconnected.


## Increment 118 — Remove orphaned Syncfusion API documentation

- Deleted 21 Syncfusion XML documentation files from `PCE_DLL` whose assemblies are not referenced by any project or build metadata in the supplied workspace.
- Retained the four documentation files corresponding to the still-declared Shared and Tools references: `syncfusion.shared.base.xml`, `syncfusion.shared.windows.xml`, `syncfusion.tools.base.xml` and `syncfusion.tools.windows.xml`.
- No DLL, project Reference, binding redirect, license entry or package metadata was changed in this cleanup.

**Validation:** workspace-wide metadata search found no references to the 21 deleted documentation filenames. The active-reference documentation files were re-fetched from the branch and confirmed present. This is artifact cleanup only; Windows build and runtime tests remain unverified.


## Increment 119 — Guard the remaining Syncfusion deployment artifacts

- Extended `Test-LegacySyncfusionBoundary.ps1` to inventory Syncfusion-named DLL/XML artifacts under `PCE_DLL`.
- The guard now permits only the active `syncfusion.tools.windows.dll` and the four XML documentation files associated with the still-declared Shared/Tools references. Any reintroduced orphaned vendor artifact fails the guard.
- This guard complements Increment 118; it does not remove or alter any active binary, project reference, license or binding redirect.

**Validation:** guard source committed. PowerShell execution and Windows build remain unverified.


## Increment 120 — Introduce an isolated legacy Syncfusion MDI adapter

- Added `LegacySyncfusionMdiAdapter` to contain the current `TabbedMDIManager`, XPMenus bar visibility, hosted-form lock, tab-group operations, theme styling and MDI enumeration calls.
- Added the source to the legacy PCE project and tracked it explicitly in the Syncfusion boundary allowlist.
- The adapter is not yet wired into `MainFormNew`; current production behavior is unchanged. Subsequent increments will move call sites behind this adapter before removing the form's direct Syncfusion dependency.

**Validation:** source/project/guard changes committed. Build and PowerShell execution remain unverified; no existing Syncfusion consumer or reference was removed.


## Increment 121 — Route legacy MDI initialization and teardown through the adapter

- `MainFormNew` now constructs `LegacySyncfusionMdiAdapter` after Designer initialization and passes the existing manager, eight legacy bars, I/O Pins parent item and theme provider.
- Hiding legacy bars and configuring/attaching the TabbedMDIManager are delegated to the adapter; popup theme event handlers were moved out of MainFormNew and are now owned by the adapter.
- FormClosed disposes the adapter to unsubscribe its event handlers. No manager, designer control or active behavior was removed.

**Validation:** source and lifecycle guard committed. PowerShell, Legacy/Modern builds and runtime event behavior remain unverified.


## Increment 122 — Route I/O Pins visibility through the legacy adapter

- Replaced the direct `pbiIOPinsView.Visible` assignment in `MainFormNew` with `LegacySyncfusionMdiAdapter.SetIOPinsViewVisible`.
- The adapter owns the remaining legacy ParentBarItem visibility operation; the existing MainManager callback and FBD-page visibility decision are unchanged.
- Extended the Designer/event guard to require the adapter route.

**Validation:** source and guard committed; PowerShell and Windows build/runtime validation remain unverified.


## Increment 123 — Move the hosted-form lock behind the adapter

- `MainFormNew.IMdiWindowLayoutHost.LockHostedFormForMdiChanges` now delegates to `LegacySyncfusionMdiAdapter` after the existing native-host early return.
- The adapter owns the actual `MainFrameBarManager.LockHostedFormForMDIChanges` assignment. Native-hosted documents continue to bypass the XPMenus lock.
- The lifecycle guard now reads the adapter source and checks both the native bypass and the legacy assignment.

**Validation:** source and guard committed; PowerShell/build/runtime checks remain unverified.


## Increment 124 — Route legacy tab-group restoration through the adapter

- The legacy fallback in `MainFormNew.RestoreTabGroupStates` now calls `LegacySyncfusionMdiAdapter.RestoreTabGroupStates()` instead of accessing the manager directly.
- The adapter retains the exact `TabbedMDIManager.LoadTabGroupStates()` call. Native-host restoration continues to use `NativeDocumentHost.RefreshLayout()`.
- The lifecycle guard now verifies both the shell-level delegation and the adapter's legacy implementation.

**Validation:** source and guard committed; PowerShell and Windows build/runtime verification remain unverified.


## Increment 125 — Route tab-group operations through the legacy adapter

- Horizontal/vertical group eligibility and creation in `MainFormNew` now delegate to `LegacySyncfusionMdiAdapter` for the legacy fallback.
- Native-host delegation remains unchanged. The adapter retains the exact four TabbedMDIManager operations.
- Updated the native document-host contract guard to verify both paths.

**Validation:** source and guard committed; PowerShell, Windows build and group interaction tests remain unverified.


## Increment 126 — Move legacy MDI attach, detach and enumeration behind the adapter

- `IMdiWindowLayoutHost` attach/detach and document enumeration now delegate to `LegacySyncfusionMdiAdapter` in the legacy mode.
- NativeDocumentHost continues to provide document enumeration when active. The adapter retains the exact TabbedMDIManager attach/detach and MdiChildren operations.
- Updated the MDI lifecycle guard to verify the adapter boundary. The native document-host guard already checks the shell-neutral enumeration path.

**Validation:** source and lifecycle guard committed; PowerShell and Windows build/runtime verification remain unverified.


## Increment 127 — Move legacy MDI tab styling behind the adapter

- `MainFormNew.SetDockingVisualStyle` now delegates the legacy fallback to `LegacySyncfusionMdiAdapter.SetDockingVisualStyle`.
- The adapter preserves the existing Office2003/VS2005 `TabRendererWhidbey` selection; the native host styling path and Office2007 theme handling remain unchanged.
- The lifecycle guard now verifies both native styling and the legacy adapter fallback.

**Validation:** source and guard committed; PowerShell and Windows theme/runtime checks remain unverified.


## Increment 128 — Remove MainFormNew's direct Syncfusion namespace dependency

- Removed `using Syncfusion.Windows.Forms.Tools` from `MainFormNew.cs`; all remaining MDI/XPMenus operations in the form now call the isolated adapter.
- Removed `MainFormNew.cs` from the active Syncfusion consumer allowlist. The Designer and `LegacySyncfusionMdiAdapter.cs` remain tracked as the actual remaining consumers.
- No UI control, manager, project reference or runtime behavior was removed.

**Validation:** source and boundary guard committed. The guard has not yet been executed locally; Windows build/runtime verification remains unverified.


## Increment 129 — Remove obsolete XPMenus click event bindings

- Removed `47` Designer Click subscriptions from the hidden Syncfusion XPMenus controls. The controls remain constructed for the legacy MDI/menu-manager boundary, but they no longer own command dispatch.
- Native MenuStrip/ToolStrip items continue to dispatch through `ResolveNativeMenuHandler` to the existing command handlers; no handler implementation was deleted.
- Extended the Designer guard to reject any Click subscription on a Syncfusion XPMenus field while continuing to validate remaining WinForms event bindings.

**Validation:** Designer and guard source committed. PowerShell, Windows build and native menu interaction tests remain unverified.


## Increment 130 — Keep the legacy adapter compatible with the PCE language baseline

- Replaced C# throw expressions in `LegacySyncfusionMdiAdapter` with conventional constructor null checks and removed an unused `System.Drawing` import.
- No API, lifecycle, MDI behavior or Syncfusion dependency changed.

**Validation:** source committed; compiler version and Windows build remain unverified in this environment.


## Increment 131 — Align the native menu guard with the adapter boundary

- Updated `Test-NativeMainMenuIntegration.ps1` to require `MainFormNew` to hide legacy bars through `LegacySyncfusionMdiAdapter`, rather than expecting direct BarStyle manipulation in the form.
- The guard now reads the adapter and verifies that the legacy bars are still hidden there. The 47 native command handler checks remain unchanged.

**Validation:** guard source committed; PowerShell execution and Windows menu interaction tests remain unverified.


## Increment 132 — Move legacy initial command state to the native menu

- Removed eight obsolete `Enabled`/`Visible` assignments from hidden XPMenus Designer items.
- Preserved the one non-default state that affects a catalogued native command: `biPrint` is initialized disabled through `SetNativeCommandEnabled("biPrint", false)`. The hidden Replace item remains represented as `Visible = false` in the native command catalog; the unlisted hidden Appearance item remains absent.
- Extended Designer and native-menu guards to reject old XPMenus state assignments and require the native Print state.

**Validation:** source and guards committed; PowerShell and Windows menu runtime tests remain unverified.


## Increment 133 — Introduce a shell-neutral MDI adapter contract

- Added `IMdiDocumentHostAdapter` for initialization, I/O Pins visibility, hosted-form lock, restore, visual style, group operations, attach/detach and document enumeration.
- `LegacySyncfusionMdiAdapter` now implements that contract. Its legacy-bar hiding is performed internally during initialization.
- `MainFormNew` stores the interface rather than the concrete Syncfusion adapter type. The concrete implementation is still constructed at the composition boundary; no production MDI behavior changed.

**Validation:** source and guard changes committed; PowerShell and Windows build/runtime verification remain unverified.


## Increment 134 — Use a vendor-neutral MDI adapter field in MainFormNew

- Renamed the MainFormNew field from `legacySyncfusionMdiAdapter` to `mdiDocumentHostAdapter`; its declared type remains `IMdiDocumentHostAdapter`.
- Updated the Designer, MDI lifecycle, native document-host and native menu guards to use the neutral field name. The concrete Syncfusion adapter remains isolated at construction and in its own source file.

**Validation:** source and guard references committed; PowerShell and Windows build/runtime verification remain unverified.


## Increment 135 — Isolate legacy adapter construction from MainFormNew

- Moved the concrete `LegacySyncfusionMdiAdapter` construction into a dedicated partial-class composition file, `MainFormNew.LegacyAdapter.cs`.
- `MainFormNew` now calls `CreateMdiDocumentHostAdapter()` and stores only the `IMdiDocumentHostAdapter` interface; its main implementation no longer references the concrete Syncfusion adapter or Designer manager fields.
- Added the composition file to the legacy project and the boundary allowlist. The Designer guard verifies the composition seam and its required legacy components.

**Validation:** source, project and guards committed; PowerShell and Windows build/runtime verification remain unverified.


## Increment 136 follow-up — Keep MDI composition in the existing partial class

- Consolidated `CreateMdiDocumentHostAdapter()` into `MainFormNew.Designer.cs`, which already owns the manager fields. Removed the standalone helper compile entry and boundary allowlist item; no additional source file is required on the feature branch.
- The composition method now passes only the retained TabbedMDIManager, MainFrameBarManager, I/O Pins placeholder and theme provider. The removed Bar array is no longer referenced.
- The Designer guard reads the existing partial file for the composition method.

**Validation:** branch references corrected and committed. The temporary helper was created on the default branch by the file-creation endpoint and was immediately deleted there in a separate revert commit; it is not part of this feature branch.


## Increment 137 — Align native menu validation with the Bar-free Designer

- Updated `Test-NativeMainMenuIntegration.ps1` to validate the Designer directly and reject legacy XPMenus Bar fields/constructors.
- Removed its obsolete dependency on the adapter's former Bar-hiding implementation. The guard still requires native MenuStrip construction, all 47 handler mappings, dynamic Window-menu document activation and the disabled Print state.

**Validation:** guard source committed; PowerShell and Windows menu/runtime validation remain unverified.


## Increment 138 — Remove the obsolete XPMenus menu-item model

- Removed 63 `BarItem`/`ParentBarItem` fields, constructors, property blocks and the `MainFrameBarManager.Items.AddRange` registration from MainFormNew Designer. The native command catalog and MenuStrip now own the visible menu hierarchy.
- Removed the unattached I/O Pins placeholder and its `MainManager.SetIOPinsViewVisible` callback; source inspection showed the item was registered only in the manager item collection and was not attached to any Bar (all Bars were removed in Increment 136).
- The empty MainFrameBarManager component remains solely for the legacy hosted-form lock. TabbedMDIManager remains active.
- Updated Designer/native-menu guards to reject XPMenus menu-item construction.

**Validation:** source and guards committed. PowerShell, Legacy/Modern builds and runtime MDI/menu behavior remain unverified.


## Increment 139 — Move TabbedMDIManager setup and popup wiring into the adapter

- Removed the remaining TabbedMDIManager property assignments and `BeforeDropDownPopup` event hookup from Designer. This also removes the Designer reference to the deleted `tabbedMDIManager_BeforeDropDownPopup` method.
- Moved the existing image size, `NeedUpdateHostedForm`, theme enablement and popup event subscription into `LegacySyncfusionMdiAdapter.Initialize()`. Attach and tab renderer setup remain owned by the adapter.
- Extended the MDI lifecycle guard to verify the retained configuration and adapter-owned popup event.

**Validation:** source and guard committed; PowerShell and Windows build/runtime verification remain unverified.


## Increment 140 — Remove MainFrameBarManager and the XPMenus hosted-form lock

- Removed the now-empty `MainFrameBarManager` component, its Designer field/initialization and serialized BarPositionInfo resource. All XPMenus Bars and menu items had already been removed.
- Removed the XPMenus hosted-form lock method from `IMdiWindowLayoutHost`, `MainFormNew`, `IMdiDocumentHostAdapter`, `LegacySyncfusionMdiAdapter` and the MainManager load call. With no legacy bars/items or merge targets, the lock had no remaining UI to protect.
- The adapter now requires only `TabbedMDIManager` and the theme provider. The native menu/toolbar remains independent of XPMenus.
- Updated lifecycle and native-menu guards to reject reintroduction of the old lock or XPMenus components.

**Validation:** source/resource/guard changes committed. PowerShell, Legacy/Modern builds and runtime MDI behavior remain unverified.


## Increment 141 — Move TabbedMDIManager construction out of Designer

- `LegacySyncfusionMdiAdapter` now creates `TabbedMDIManager` using the existing form component container. Its initialization, popup event ownership and teardown remain in the adapter.
- Removed the TabbedMDIManager field and constructor from `MainFormNew.Designer.cs`, plus any serialized manager resources. The Designer no longer contains any Syncfusion type.
- Removed the Designer from the direct Syncfusion consumer allowlist and updated composition/native-menu guards.

**Validation:** source/resource/guard changes committed; PowerShell and Windows build/runtime verification remain unverified.


## Increment 142 — Enforce the single-consumer Syncfusion boundary

- Extended `Test-LegacySyncfusionBoundary.ps1` to require `LegacySyncfusionMdiAdapter.cs` to be the only remaining C# source file with Syncfusion API references.
- The guard also rejects reintroduction of XPMenus/MainFrameBarManager APIs inside the adapter and verifies the remaining TabbedMDIManager compatibility surface.
- Existing project/config/license and deployment-artifact checks remain in place.

**Validation:** guard source committed; PowerShell execution and Windows build remain unverified.


## Increment 143 — Align lifecycle tests with the isolated MDI adapter

- Updated the native document-host contract guard to expect legacy enumeration and detach through `mdiDocumentHostAdapter`, not direct `TabbedMDIManager` access from MainFormNew.
- Added a boundary assertion that MainFormNew remains vendor-neutral and all legacy MDI APIs stay inside `LegacySyncfusionMdiAdapter`.
- Retained the explicit gate that prohibits production construction/assignment of `NativeDocumentHost` outside the controlled injection seam until Windows lifecycle tests pass.

**Validation:** guard source committed. The branch now has 30 migration increments since Increment 114; PowerShell, Windows build and runtime MDI tests remain unverified.


## Increment 144 — Repair the Syncfusion artifact boundary guard

- Corrected the PCE_DLL inventory filename filter in Test-LegacySyncfusionBoundary.ps1. The previous pattern accidentally contained a line break inside the quoted regular expression, so the intended DLL/XML filename match was not reliably applied.
- The filter is now anchored to complete filenames ending in .dll or .xml, case-insensitively. The existing expected-artifact comparison remains unchanged; no vendor binary or project reference was removed.
- This is a validation-guard repair, not evidence that the Windows build or PowerShell suite has passed.

**Validation:** source inspection confirms the corrected expression; PowerShell execution and Windows CI remain unverified.


## Increment 144 follow-up — Verify the complete PowerShell filter line

- Replaced the entire malformed pipeline line rather than performing a partial text substitution. The artifact filter now has a closed regex string, closing parenthesis and pipeline separator on one line.
- The next pipeline stage remains the existing path projection and expected-vs-actual comparison.

**Validation:** verified the fetched source line and pipeline sequence; the PowerShell script itself has not been executed in this environment.


## Increment 151 — گسترش اسکن مرز Syncfusion به منابع و تنظیمات سریال‌شده

- دامنه اسکن Guard به فایل‌های `.resx`، `.settings`، `.manifest`، `.props`، `.targets` و `.json` گسترش یافت؛ این فایل‌ها نیز می‌توانند نام نوع‌ها، اسمبلی‌ها یا تنظیمات وابسته به Syncfusion را نگه دارند.
- بررسی فایل‌های C#، پروژه، config، license، XML و DLL/XMLهای پوشه Vendor بدون تغییر باقی ماند.

**اعتبارسنجی:** تغییر Guard در شاخه ثبت شد؛ اجرای PowerShell و CI ویندوز برای تأیید نبودن موارد باقی‌مانده لازم است.


## Increment 152 — پوشش metadata بسته‌ها و Workflowها در Guard

- اسکن مرز Syncfusion اکنون فایل‌های YAML مربوط به CI، فایل‌های NuGet `.nuspec` و تنظیمات آزمون `.runsettings` را نیز پوشش می‌دهد.
- این تکمیل، ارجاع‌های احتمالی باقی‌مانده در تعریف بسته و pipeline را بدون تغییر در منطق برنامه شناسایی می‌کند.

**اعتبارسنجی:** Guard به‌روزرسانی و ثبت شد؛ اجرای PowerShell و CI هنوز باید نتیجه واقعی را تأیید کنند.


## Increment 153 — ثبت وضعیت واقعی اتصال NativeDocumentHost به مسیر تولید

- بررسی سورس جاری نشان داد `MainFormNew` میزبان `NativeDocumentHost` را با همان `DesktopManager.DocumentLayout` می‌سازد و پس از ایجاد Handle، سطح آن را دوباره داخل MDI client قرار می‌دهد.
- مسیر `DesktopManager.ShowEditor` نمونه اصلی `Page` را از طریق `IMdiWindowLayoutHost.HostMdiChild` به میزبان Native تحویل می‌دهد؛ بازسازی Form یا بازکردن مجدد سند انجام نمی‌شود.
- Guard چرخه عمر این مسیر را بررسی می‌کند: ساخت میزبان، parenting پس از Handle، تحویل Page، بستن/لغو بستن و Dispose هنگام FormClosed.
- بنابراین وضعیت فعلی دیگر صرفاً «bridge آماده ولی غیرفعال» نیست؛ مسیر Native در سورس production فعال است. این موضوع به‌تنهایی اثبات سلامت runtime نیست.

**اعتبارسنجی:** قراردادهای منبعی در `Test-NativeDocumentHostContract.ps1` موجودند. اجرای واقعی Windows Forms، PowerShell Guardها و Legacy/Modern CI هنوز باید موفق شوند؛ حذف نهایی DLLها یا اعلام تکمیل مرحله ۱ تا آن زمان مجاز نیست.


## Increment 154 — تکمیل اسکن باینری‌ها و بسته‌های Syncfusion

- اسکن artifactها از پوشه `PCE_DLL` به کل درخت `PCE` نیز گسترش یافت تا بسته‌های NuGet و DLLهای باقیمانده در پوشه‌های packages/bin از قلم نیفتند.
- فایل‌های `dll`، `xml`، `nupkg` و `pdb` با نام Syncfusion بررسی می‌شوند؛ مسیرهای vendor فقط در صورت وجود پیمایش می‌شوند تا Guard در نبود پوشه اختیاری خطای کاذب ندهد.

**اعتبارسنجی:** منطق Guard و ثبت مستندات به‌روزرسانی شد؛ اجرای PowerShell و CI ویندوز همچنان مرجع نتیجه است.


## Increment 155 — اصلاح نهایی بلوک اسکن artifactها

- بلوک اسکن vendor پس از بازبینی متن ذخیره‌شده بازنویسی شد تا مرزهای بخش و ساختار PowerShell سالم و یکتا باشند.
- جست‌وجوی artifactهای Syncfusion در `PCE` و `PCE_DLL` با پسوندهای DLL/XML/NuGet/PDB حفظ شد.

**اعتبارسنجی:** متن اسکریپت پس از ثبت دوباره دریافت و بررسی می‌شود؛ اجرای PowerShell و CI ویندوز همچنان لازم است.


## Increment 156 — یکپارچه‌سازی کامل Guard مرز Syncfusion

- اسکریپت `Test-LegacySyncfusionBoundary.ps1` به‌صورت کامل و بدون بلوک تکراری بازنویسی شد.
- اسکن متنی فایل‌های کد/پروژه/config/metadata، artifactهای Syncfusion در `PCE` و `PCE_DLL`، ارجاعات اسمبلی پروژه و اتصال NativeDocumentHost را در یک مسیر منسجم بررسی می‌کند.

**اعتبارسنجی:** متن اسکریپت ثبت شد؛ تا اجرای PowerShell و CI ویندوز، نتیجه اجرایی تأییدشده محسوب نمی‌شود.



## Increment 157 — همگام‌سازی Guard منوی Native با میزبان اسناد فعال

- Guard منوی Native دیگر به فراخوانی حذف‌شدهٔ `mdiDocumentHostAdapter.Initialize()` وابسته نیست.
- قرارداد مورد انتظار اکنون ساخت `NativeDocumentHost` با مدل مشترک `DesktopManager.DocumentLayout` و گزارش فعال‌بودن آن از طریق `IMdiWindowLayoutHost.IsNativeDocumentHostActive` است.
- پیام پایانی Guard نیز اصلاح شد تا وضعیت فعلی را درست بیان کند: میزبان تب‌های اسناد در مسیر تولید `NativeDocumentHost` است و این Guard دیگر ادعای باقی‌ماندن `TabbedMDIManager` ندارد.

**اعتبارسنجی:** سورس Guard با MainFormNew فعلی تطبیق داده شد؛ اجرای PowerShell و نتیجهٔ Buildهای Windows هنوز باید توسط CI تأیید شود.


## Increment 158 — Guard native document-layout restore against a missing host

- Fixed `IMdiWindowLayoutHost.RestoreTabGroupStates`: the previous null check returned only when the host existed, then unconditionally dereferenced the host on the null path. The method now safely returns when the native host is unavailable and refreshes the layout only when an instance exists.
- Extended `Test-NativeDocumentHostContract.ps1` to enforce the null-safe restore contract.

**Validation:** source and contract guard were committed. PowerShell execution, WinForms runtime, and Windows CI results remain unverified.


## Increment 159 — Remove the obsolete installer prerequisite

- Removed the Syncfusion application prerequisite (legacy Essential Suite registry probe) from `PCE_DLL/PkgsDef.xml` and removed its package links for the Engineer and Operator Work Stations.
- Confirmed the active `PCE/PCE_1.csproj` has no Syncfusion assembly references, `PCE/app.config` has no Syncfusion redirects, and the PCE license inputs are Janus-only.
- Extended `Test-LegacySyncfusionBoundary.ps1` to fail if the legacy installer package manifest reintroduces Syncfusion.
- This removes an obsolete installer prerequisite only; it does not claim all historical/vendor traces across the repository have been deleted.

**Validation:** Git source/manifest review only. Windows builds and PowerShell execution remain pending.


## Increment 160 — Run the Syncfusion boundary guard in legacy CI

- Added `Test-LegacySyncfusionBoundary.ps1` to the Legacy PCE .NET Framework 4.8 workflow before MSBuild configuration/build. The legacy build now enforces the same no-Syncfusion source/project/config/license/package/vendor-artifact boundary already checked by the modern workflow.
- The guard also checks the installer manifest, preventing the removed Syncfusion prerequisite from returning unnoticed.

**Validation:** workflow YAML/source reviewed in Git. The current Legacy and Modern Actions runs are queued; no successful build is claimed.


## Current audited snapshot — 2026-12-11 (Increment 161)

This snapshot supersedes the historical baseline statements above when describing the current branch state. Earlier sections are retained as migration history, not as claims about the present implementation.

- `MainFormNew` is still the production shell, but its nine tool panes are hosted by `NativeDockPanelHost` and its document tabs use the active `NativeDocumentHost` wired to `DesktopManager.DocumentLayout`. The old designer no longer constructs a Syncfusion docking component; stale comments implying otherwise have been corrected.
- `PCE/PCE_1.csproj` has no Syncfusion assembly references; `PCE/app.config` has no Syncfusion binding redirects; the PCE license inputs are Janus-only.
- `PCE_DLL/PkgsDef.xml` no longer declares the Syncfusion Essential Suite prerequisite or links it to Engineer/Operator packages.
- `Test-LegacySyncfusionBoundary.ps1` scans PCE source/project/config/license/metadata, Syncfusion-named vendor artifacts under PCE and PCE_DLL, the installer manifest, project references, and NativeDocumentHost activation. Both Legacy and Modern CI workflows invoke the guard.
- Remaining repository occurrences in migration notes, historical phase documents, and guard scripts are retained intentionally as audit history/tooling; they are not evidence of a runtime dependency by themselves.
- CI for commit `b43744eb85a9846354a587aab6e03d212785d90a` was queued at the time of this audit. No successful Windows build or runtime smoke test is claimed by this snapshot.


## Increment 162 — Guard active MainFormNew designer and shell types

- Extended the legacy Syncfusion boundary guard to strip C# comments and explicitly reject active `TabbedMDIManager`, `DockingManager`, or `XPMenus` type references in `MainFormNew.cs` and `MainFormNew.Designer.cs`.
- The check is intentionally scoped to the production shell files and active code, so explanatory migration comments and similarly named native command identifiers do not trigger false positives.
- A source audit found only historical comments in `MainFormNew.cs`; the designer has no remaining legacy manager declarations or initialization.

**Validation:** guard logic and current shell source reviewed in Git; Windows PowerShell execution and CI are pending.


## Increment 163 — Clarify native menu command ID comments

- Reworded the menu command-ID comment in `MainFormNew.cs`: the native WinForms menu is already in place, so the text now describes preservation of historical command IDs instead of implying a future XPMenus replacement.
- No command values or menu behavior were changed.

**Validation:** source-only comment correction; Windows build/runtime validation remains pending.


## Increment 164 — Remove stale Syncfusion shell metadata from MainFormNew resources

- Audited the current MainFormNew.resx against its Designer and code-behind. The resource file still contained TrayLocation metadata for mainFrameBarManager1 and tabbedMDIManager, even though neither component is constructed or referenced by the current form.
- Removed only those two orphaned metadata entries. The unrelated popupMenu1.TrayLocation entry was retained because its ownership was not established by this audit.
- Extended Test-LegacySyncfusionBoundary.ps1 to reject reintroduction of either removed Syncfusion component's serialized tray metadata.
- No active form behavior, resource payload, or unrelated component metadata was changed.

**Validation:** source/resource comparison and post-edit Git reads are required; PowerShell execution and Windows CI remain pending. This increment does not establish successful build or runtime behavior.


## Increment 165 — Mark superseded dependency inventories as historical

- Updated the titles and opening notices of SYNCFUSION_REMAINING_DEPENDENCIES.md and SYNCFUSION_REFERENCE_AUDIT.md to identify their old archive findings as historical, not current branch status.
- Preserved the original findings for traceability and pointed readers to the current audited snapshot and subsequent increments in this migration tracker.
- This is a documentation accuracy change only; no source, project references, or runtime behavior changed.

**Validation:** both updated documents were written to the feature branch. Build and runtime verification remain pending.

## Increment 166 — Audit current Syncfusion boundary before shell changes

- Re-fetched the legacy WinForms shell, manager, project references, editor factories, Designer, and resources to establish the current dependency boundary.
- Recorded that the manager's host contract is a migration seam, while the actual shell/editor and project dependency inventory must be independently verified before removing any assembly or licensing inputs.
- No production code, project reference, editor path, or runtime behavior was changed in this audit.

**Validation:** source inventory was re-fetched from the feature branch; no build or runtime success is claimed.


## Increment 167 — Remove unused Syncfusion menu bindings from MainManager

- Removed the XPMenus namespace import and manager properties that existed only to retain Syncfusion `BarItem` and `ParentBarItem` references.
- Removed the corresponding one-time assignments from `MainFormNew.SetMainManagerControls()` after confirming the properties had no other repository consumers.
- Existing command methods and click forwarding remain in place; this source audit does not establish compatibility with unknown external binaries compiled against the former public properties.

**Validation:** re-fetched both changed files and confirmed the removed property declarations, assignments, and XPMenus import are absent. No build or runtime smoke test is claimed.


## Increment 168 — Align MainFormNew lifecycle guard with the native shell

- Replaced stale assertions that expected a removed Syncfusion MDI adapter, XPMenus fields, and legacy tabbed-MDI child enumeration.
- The guard now checks the current NativeDocumentHost production path, active-document event ownership, exact Form identity in the Window menu, document enumeration and selection, cancellable close requests, coordinated Close All, and host disposal.
- Removed the obsolete IO-pins callback assertion while retaining the current native command-state and ST/IL factory checks.
- No production runtime code or engineering behavior changed.

**Validation:** source-level assertions were compared against freshly fetched production files; Windows PowerShell execution and both Windows CI builds remain pending.


## Increment 169 — Repair MainFormNew lifecycle guard regexes

- Corrected over-escaped backslashes in PowerShell regex literals and Join-Path arguments. PowerShell single-quoted strings preserve backslashes, so the previous doubled forms did not express the intended regex whitespace/grouping tokens or clean relative paths.
- Updated the lifecycle guard's DesktopManager.RemovePage boundary to the actual current signature: RemovePage(Page page, bool save, bool closeHostedChild).
- Kept the cleanup requirements intact, including optional UndoManager handling, event/listener detachment, Body/Page unlinking, collection removal, hosted-child close isolation, and Page disposal.
- Added PCE/docs/PHASE169_REPAIR_MAINFORM_LIFECYCLE_GUARD_REGEX.md.
- No production C# code or runtime behavior changed.

**Validation:** the updated guard was re-fetched with no doubled-backslash sequences; DesktopManager.cs and EditorPageCollection.cs were re-fetched to confirm the guarded signatures and cleanup paths. Windows PowerShell execution and both Windows CI workflows remain unverified; source inspection alone is not a passing test.


## Increment 170 — Isolate the Designer event-match collection

- Renamed the script-local `$matches` collection to `$designerEventMatches` at its declaration, iteration sites, and final count output.
- This avoids collision with PowerShell's automatic `$Matches` variable, which is populated by the `-match` operator later in the same guard.
- No assertions, production code, or runtime behavior changed.
- Added `PCE/docs/PHASE170_ISOLATE_DESIGNER_EVENT_MATCH_COLLECTION.md`.

**Validation:** the updated script was re-fetched from the feature branch and all three references use the explicit collection name. PowerShell execution and Windows CI remain pending.


## Increment 171 — Guard against reintroducing doubled PowerShell backslashes

- Added a self-check to Test-MainFormNew-DesignerEventBindings.ps1 that reads its own source and rejects doubled consecutive backslash characters.
- The checked token is assembled from character code 92, avoiding a literal doubled-backslash sequence in the guard itself.
- This protects the PowerShell single-quoted regex literals and relative Join-Path strings from the over-escaping defect fixed in Increment 169.
- Added PCE/docs/PHASE171_GUARD_POWERSHELL_BACKSLASH_ESCAPING.md.
- No production C# code or runtime behavior changed.

**Validation:** source inspection confirms the self-check is placed before the remaining assertions and the current script has no doubled-backslash sequence. Windows PowerShell execution and CI are still required.


## Increment 172 — Repair native document-host and modern guard matching

- Corrected the doubled-backslash regular expression in Test-NativeDocumentHostContract.ps1 so its INativeDocumentPageHost group-operation check matches the intended interface declarations and method signatures.
- Corrected two diagnostics that described the already-enforced 90-test runner total as 89.
- Normalized the MainForm relative path in Test-NoSyncfusionInModern.ps1 to single Windows path separators before passing it to Join-Path.
- Added PCE/docs/PHASE172_REPAIR_NATIVE_DOCUMENT_GUARDS.md.
- No production C# code, test cases, or runtime behavior changed.

**Validation:** source inspection confirmed the interface regex matches the current native-host source, project-path regexes match the current project file, the regression runner has 90 registered tests, and all relevant diagnostics agree on 90. The PCE PowerShell guards were scanned for doubled-backslash whitespace regexes; remaining doubled escapes are intentional literal-path regexes. Windows PowerShell execution and CI remain pending.


## Increment 173 — Cancel main-window shutdown when a native document remains open

- MainFormNew_FormClosing previously ignored the result of NativeDocumentHost.CloseAllDocuments(). A child Page could cancel FormClosing and remain hosted while the main window still proceeded to close and dispose the host.
- DoMainPageClosing now returns bool; MainFormNew_FormClosing cancels the parent close when the native host reports that any document remains.
- If a child close is canceled or a close handler throws, document-layout persistence is resumed and the surviving layout is saved before returning failure. Successful shutdown keeps the existing persistence suspension to preserve the pre-close layout snapshot.
- Extended Test-NativeMdiLifecycleContract.ps1 to verify the parent-close cancellation bridge and persistence recovery paths.
- Added PCE/docs/PHASE173_CANCEL_MAIN_WINDOW_ON_RETAINED_DOCUMENT.md.

**Validation:** source-level checks confirm the updated boolean signature, e.Cancel propagation, cancellation/exception recovery, and existing ResumeDocumentLayoutPersistence implementation. The NativeDocumentHost regression harness already checks that canceled child closes remain hosted and CloseAllDocuments returns false. Windows PowerShell execution, the 90-test Modern executable, and both Windows CI builds remain pending.


## Increment 174 — Align native-host contract guard with cancellable shell shutdown

- After Increment 173 changed DoMainPageClosing from void to bool and made MainFormNew_FormClosing propagate a failed document close through e.Cancel, Test-NativeDocumentHostContract.ps1 still asserted the former void call pattern.
- Updated the shutdown assertions to require the scoped shutdown flag, `if (!DoMainPageClosing()) e.Cancel = true`, the finally reset, and the boolean DoMainPageClosing signature.
- No production code or test behavior changed; this removes a stale source-guard expectation that would reject the intended cancellation fix.
- Added PCE/docs/PHASE174_ALIGN_NATIVE_HOST_GUARD_WITH_SHUTDOWN.md.

**Validation:** re-fetched MainFormNew and both lifecycle guards; confirmed the revised patterns match the current production shutdown block and boolean signature. PowerShell execution and CI remain pending.


## Increment 175 — Verify persistence recovery on canceled child close

- Tightened Test-NativeMdiLifecycleContract.ps1 to verify the complete canceled-child branch, rather than only checking that recovery calls occur somewhere in the shutdown method.
- The guard now requires the failed CloseAllDocuments() condition to resume document-layout persistence, save the surviving layout, and return false before the parent close is canceled.
- No production code or runtime behavior changed.
- Added PCE/docs/PHASE175_GUARD_CANCELED_CLOSE_PERSISTENCE.md.

**Validation:** the new regular expression was checked against the current DoMainPageClosing source block. Windows PowerShell execution and CI remain pending.


## Increment 176 — Repair the Syncfusion inventory helper

- The audit helper used `$matches` as its result list while executing `-match`; PowerShell's automatic `$Matches` is case-insensitive and replaced that list with a hashtable. The collection is now named `$syncfusionMatches`.
- Path trimming now passes an explicit `char[]` for backslash and slash rather than relying on string-to-character-array method binding.
- `Test-LegacySyncfusionBoundary.ps1` now guards both conditions so the inventory helper remains executable and reliable.
- Added `PCE/docs/PHASE176_REPAIR_SYNCFUSION_INVENTORY_HELPER.md`.
- No production C# code or runtime behavior changed.

**Validation:** source re-fetch and static checks confirm the renamed collection, explicit separator array, and corresponding guard assertions. Windows PowerShell execution and Windows CI remain pending.


## Current branch snapshot — Increment 177 review

**Reviewed branch:** `feacture/newGBT`  
**Reviewed commit:** `fd705dabee2a20ec5cf6d692d30b34394b216bfd`  
**Rull stage:** Stage 1 remains open; this snapshot supersedes older baseline statements above where they conflict with the current branch.

### Source state verified at the reviewed commit

- `MainFormNew.cs` and its Designer no longer contain active Syncfusion shell types; the current shell uses WinForms `MenuStrip`/`ToolStrip` controls and the native Window-command path.
- `NativeDocumentHost` is created by `MainFormNew` and is connected to the shared document-layout model. The host owns the native document tabs/groups and routes cancellable close requests through the original Form instances.
- The legacy Syncfusion `CodeEditor.cs` is excluded from the Legacy project; `NativeTextualEditorAdapter.cs` remains included and is the ST/IL editor path. The retired source-boundary guard checks that the old source and project registration do not return.
- The current Legacy project file, application configuration, and installer package metadata contain no Syncfusion references.
- The current Syncfusion boundary guard scans source/config/resource/project metadata and checks for vendor artifacts under `PCE` and `PCE_DLL`; its execution result must still come from CI, not from this source review.

### Validation state

- The Modern and Legacy Windows .NET Framework 4.8 workflows for the reviewed commit were created, but both were still pending/queued at review time.
- The Modern regression harness registers 90 tests, including native document close cancellation, shutdown snapshot handling, exception reset, host recreation, and original Form-parent restoration. Registration and source assertions do not establish that the tests passed.
- Windows PowerShell execution, both CI builds, and interactive runtime checks remain **unverified**. In particular, real editor workflows, document grouping/activation, close prompts, pane docking/floating, and layout persistence still require successful Windows validation.

### Gate

Do not mark Stage 1 complete or begin Stage 2 based on this source snapshot. Keep the migration in Stage 1 until the Windows workflows and the required UI regression scenarios have passed and their results are recorded in `Rull.md`.


## Increment 178 — پاک‌سازی آخرین قطعات کامنت‌شده API پوسته قدیمی

- ممیزی متن کامل `MainManager.cs` پنج خط کامنت‌شده از APIهای قدیمی `mainFrameBarManager1` و `mainPageDockingManager` را پیدا کرد. این خطوط دیگر در مسیر اجرایی استفاده نمی‌شدند و پس از مهاجرت منو/Toolbar و Docking صرفاً قطعه‌کد منسوخ باقی مانده بودند.
- هر پنج خط حذف شدند؛ هیچ فراخوانی اجرایی، فرمان، event handler یا رفتار زمان اجرا تغییر نکرد.
- در snapshot جاری درخت مخزن، هیچ فایل DLL/EXE/NuGet package یا فایل پروژه/تنظیمات/مجوزی با نام یا ارجاع Syncfusion پیدا نشد. ۲۰ مسیر باقی‌مانده‌ای که نام Syncfusion دارند، فقط ابزار ممیزی و مستندات تاریخی/مهاجرت هستند؛ این موارد وابستگی کامپایل یا زمان اجرا نیستند.
- فایل‌های باینری سایر Vendorها عمداً دست‌نخورده ماندند؛ حذف آن‌ها خارج از محدوده مهاجرت Syncfusion است.

**اعتبارسنجی:** `MainManager.cs` پس از تغییر از شاخه دوباره خوانده و پنج الگوی قدیمی در آن بررسی می‌شود. اجرای Guard و Buildهای ویندوزی هنوز از طریق CI لازم است؛ حذف قطعات کامنت‌شده به‌تنهایی معیار تکمیل مرحله ۱ نیست.


## Increment 179 — Remove the stale product-name comment from the native shell

- Reworded the obsolete `TabbedMDIManager` comment in `MainFormNew.cs` to describe the former tab manager generically.
- This is a comment-only cleanup. No executable code, document-host contract, or window behavior changed.
- A fresh audit of the main shell, designer/resources, project, application config, license inputs, installer metadata, and `MainManager.cs` found no active Syncfusion references. Audit scripts and historical migration records remain intentionally retained.

**Validation:** the comment-only change is recorded in commit `7d18dfd956a83b6c7da6f527d7f0e74318214e41`. Windows guard execution, builds, and runtime tests still require CI confirmation; Stage 1 remains open.
