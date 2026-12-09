# Phase 30 — Native editor zoom controls

## Changes

The native `PCE.Modern` ST/IL editor now supports adjustable text zoom without changing the document contents or persisted encoding:

- `Ctrl + Plus` / `Ctrl + Add`: increase zoom.
- `Ctrl + Minus` / `Ctrl + Subtract`: decrease zoom.
- `Ctrl + 0`: restore 100% zoom.
- `Ctrl + Mouse Wheel`: adjust zoom while the editor has focus.
- View menu and toolbar controls expose Zoom In, Zoom Out and Reset Zoom.
- The editor status strip displays the current zoom percentage.
- Zoom is bounded to 75%–175% to keep the editing surface usable.

The feature uses the native WinForms `RichTextBox.ZoomFactor` property. It is isolated to the native `PCE.Modern` editor and does not change the legacy engineering parser, compiler, project serialization, or old editor behavior.

## Validation and limitations

- Source-level inspection confirms the new handlers are wired to the editor, menu and toolbar.
- The project targets .NET Framework 4.8, where `RichTextBox.ZoomFactor` is available.
- A Windows build and interactive DPI/zoom test were not possible in this environment because Visual Studio/MSBuild and a Windows runtime are unavailable.
- This phase does not remove the six remaining Syncfusion assembly references. The legacy editor, main docking manager and XPMenus remain dependent on Syncfusion and require a larger compatibility migration.
