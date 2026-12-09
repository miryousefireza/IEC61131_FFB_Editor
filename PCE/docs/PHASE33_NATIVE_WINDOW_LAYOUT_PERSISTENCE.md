# Phase 33 — Native window layout persistence

## Scope

Added a small native WinForms layout persistence service to `PCE.Modern`. It stores the main window's normal bounds, maximized state, Project Explorer visibility and width, and Output/Diagnostics visibility.

## Behavior

- Settings are stored per Windows user under `%LOCALAPPDATA%\DXS\PCE.Modern\window-layout.xml`.
- The settings file is XML and uses only .NET Framework APIs (`XmlSerializer`, `System.IO`).
- Writes go to a temporary file and then replace/move into place to avoid leaving a partially written settings file.
- Missing, malformed, or older settings do not prevent application startup.
- Window bounds are restored only when they intersect a currently attached display; restored bounds are clamped to that display's work area.
- The View > Reset Window Layout command restores the default visible panels and Project Explorer width.
- A settings write failure is reported in the Output panel and does not block application shutdown.

## Validation limits

Source-level checks only. This environment does not contain the .NET Framework 4.8 / Visual Studio build toolchain, so compilation and interactive multi-monitor WinForms testing remain outstanding.

## Not included

This is shell-level persistence only. It does not migrate the legacy Syncfusion DockingManager state format or deserialize the old `PCEDockingState` binary files.
