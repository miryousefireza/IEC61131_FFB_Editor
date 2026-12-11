# Phase 176 — Bridge legacy Page display to the native document host

## Change

- Extended the shell-neutral `IMdiWindowLayoutHost` contract with `HostMdiChild(Form)`.
- `DesktopManager.ShowEditor` now routes a Page to the native host when the native-host seam is active; the existing WinForms MDI path remains the fallback.
- `MainFormNew` attaches the original Page Form to `NativeDocumentHost` and places the host inside the existing `MdiClient` workspace.
- The existing Page registration in `DesktopManager` remains the source of document identity and restored group membership. The native host consumes the same `DocumentGroupLayoutModel`; it does not create proxy Forms or change editor logic.
- The native host remains opt-in through the existing host seam. This increment does not switch production startup away from the legacy adapter before lifecycle CI/runtime validation.

## Validation boundary

- Source contract guards cover native Page hosting and preservation of the legacy MDI fallback.
- Windows Forms runtime behavior, including close cancellation, activation, shutdown, dock-pane overlap and layout restoration, must be confirmed by Windows CI before production activation.
- No Syncfusion assembly/reference/package/license has been removed in this increment.
