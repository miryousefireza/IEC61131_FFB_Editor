# Phase 168 — Align MainFormNew guard with the native shell

## Change

- Replaced obsolete assertions in `Test-MainFormNew-DesignerEventBindings.ps1` that still expected a Syncfusion MDI adapter, XPMenus BarItems, and the old tabbed-MDI child collection.
- The guard now verifies the current production path: `NativeDocumentHost` construction from `DesktopManager.DocumentLayout`, active-document event subscription, Form identity in the native Window menu, document enumeration/selection, cancellable close requests, coordinated Close All, and host disposal.
- Removed the obsolete `SetIOPinsViewVisible` callback assertion; the current native command bridge does not expose that legacy callback.
- Preserved the existing checks for Designer event handlers, MainManager command-state routing, native ST/IL editor factory, and the separate lifecycle cleanup checks.
- No production source, menu command behavior, document model, or editor logic was changed.

## Validation

- Re-fetched the updated guard and production sources from `feacture/newGBT`.
- Confirmed the stale adapter assertions and obsolete IO-pins callback assertion are absent.
- Confirmed each newly required native-host and Window-menu source pattern exists in the current production source.
- PowerShell execution and Windows CI remain pending; this source audit does not claim that the guard or builds pass.
