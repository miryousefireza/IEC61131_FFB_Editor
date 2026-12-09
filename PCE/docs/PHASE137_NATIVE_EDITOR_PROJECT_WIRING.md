# Phase 137 — Restore NativeEditor project wiring

## Problem found

The Phase 136 host imports `DXS.PCE.NativeEditor.Workspace.NativeDockWorkspace`, and `PCE.Modern.Tests.csproj` already references `PCE.NativeEditor.csproj`, but the repository snapshot did not contain that project file. `PCE.Modern.csproj` also lacked a project reference despite compiling code that uses the workspace namespace. The solution did not list the missing project.

## Changes

- Added `PCE/PCE.NativeEditor/PCE.NativeEditor.csproj` as a .NET Framework 4.8 Windows Forms class library using C# 9.
- Added a project reference from `PCE.Modern` to `PCE.NativeEditor`.
- Added `PCE.NativeEditor` to `PCE.Modern.sln` with Debug/Release Any CPU configurations.
- Kept the workspace implementation vendor-neutral and unchanged.

## Validation

- Project XML parsing and relative project-reference existence checks pass.
- Solution project paths and project GUID configuration entries were checked statically.
- A .NET Framework/MSBuild build and execution of the test harness were not run in this environment.

## Scope

This fixes project wiring only. It does not replace the legacy Syncfusion `CodeEditor`, `MainFormNew`, or `MainManager`, and it does not claim complete Syncfusion removal or integration of the legacy compiler/model into `PCE.Modern`.
