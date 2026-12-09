# .NET Framework 4.8 WinForms migration status

## Target decision

The migration host `PCE.Modern` now targets **.NET Framework 4.8 (`net48`)**, not .NET 8. This allows development with Visual Studio 2019 16.11 and the .NET Framework 4.8 Developer/Targeting Pack.

## Compatibility changes made

- Changed the SDK-style Windows Forms project target from `net8.0-windows` to `net48`.
- Switched to `Microsoft.NET.Sdk.WindowsDesktop` and retained native WinForms.
- Removed the .NET 8-only `ApplicationConfiguration.Initialize()` entry point and replaced it with the .NET Framework WinForms initialization calls.
- Kept PerMonitorV2 DPI awareness in the application manifest.
- Updated user-facing labels and setup documentation to identify .NET Framework 4.8.
- The migration host itself contains no Syncfusion references.

## Still outstanding

This is not a completed port of the full engineering product. The legacy IEC project/session model, compiler/build pipeline, FBD graph editor and serialization, toolbox, property panels, device communications, and full language services still need to be migrated and integrated. The existing legacy projects and their dependencies must remain intact until replacements pass regression tests.

## Verification

The current execution environment does not provide Windows, the .NET Framework 4.8 targeting pack, or MSBuild. Therefore compilation and runtime behavior have **not** been verified here. The solution must be built and tested on Windows using Visual Studio 2019 16.11 or Visual Studio 2022 with the .NET Framework 4.8 Developer Pack installed.
