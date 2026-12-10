# Phase 172 — Native document tab selection regression coverage

## Change

- Added `TestNativeDocumentHostTabSelection` to the Modern Windows Forms regression harness.
- The test creates two real document Forms in one model group, resolves their native `TabPage` instances, selects each tab in turn, and verifies that both `DocumentGroupLayoutModel.ActiveDocument` and `NativeDocumentHost.ActiveDocument` follow the user's selection.
- The test also verifies that the host publishes `ActiveDocumentChanged` notifications for tab-selection changes.
- Added the test name to `Test-NativeDocumentHostContract.ps1` so the source guard requires this coverage.
- Updated the harness's expected test count from 61 to 62.

## Scope

This is regression-test coverage only. It does not connect `NativeDocumentHost` to `MainFormNew`, change MDI behavior, or alter editor/Undo business logic.

## Validation

- Source-level inspection confirms the test is registered and the expected test count is 62.
- The source guard lists the new test by exact method name.
- Runtime execution, PowerShell Guard execution, and .NET Framework build remain pending a Windows environment; this container has no `pwsh`, `dotnet`, `msbuild`, or `mono` executable.

## Migration gate

Phase 1 remains open. Native document-host integration and the remaining Syncfusion menu/MDI replacement work must still be completed and validated before Phase 2 may begin.
