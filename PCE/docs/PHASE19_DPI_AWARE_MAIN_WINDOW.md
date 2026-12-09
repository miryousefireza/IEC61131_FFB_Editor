# Phase 19 — DPI-aware WinForms main window

## Changes
- Enabled the project's existing Win32 application manifest instead of suppressing it.
- Declared the legacy application System-DPI-aware (`dpiAware=true`) in `Properties/app.manifest`.
- Switched `MainFormNew` from font-based to DPI-based WinForms autoscaling.
- Kept the .NET Framework 4.8 target and the existing x86 platform target unchanged.

## Compatibility note
This is the conservative System-DPI-aware mode, not Per-Monitor-V2. The application still contains legacy Syncfusion controls and older third-party WinForms components; per-monitor dynamic DPI transitions should not be enabled until those controls are tested on multiple monitors. Existing forms may need individual layout validation at 125%, 150%, and 200% scaling.

## Validation
- XML parsing of the manifest, application config, and project file is required and is checked when packaging.
- No Visual Studio/MSBuild installation is available in this environment, so compilation and interactive DPI testing are not claimed.
