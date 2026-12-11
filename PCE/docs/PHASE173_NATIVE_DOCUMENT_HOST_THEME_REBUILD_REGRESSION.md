# Phase 173 — Preserve native document tab theme across layout rebuilds

## Finding

`NativeDocumentHost.ApplyColors` previously updated only the currently materialized tab controls. `BuildNode` created later tab controls with the WinForms defaults, so creating a split group or rebuilding the layout could silently lose the selected document-tab palette.

## Change

- Persist the active document-tab background and foreground colors in `NativeDocumentHost`.
- Apply those colors whenever `BuildNode` creates a new native tab group.
- Keep the existing Office 2003, Office 2007, and Visual Studio palette values unchanged.
- Add a Windows Forms regression that applies Office 2007 Blue, creates a split group, and verifies the new tab palette; it then switches to Office 2003, creates another group, and verifies that the newest palette is retained.
- Increase the Modern regression harness expectation from 87 to 88 and require the new test by the source guard.

## Scope

This is a native-host visual consistency fix. It does not activate `NativeDocumentHost` in `MainFormNew`, change document lifecycle behavior, or alter the Legacy MDI fallback.

## Validation

- The source and regression test updates are committed on `feacture/newGBT`.
- The Modern and Legacy Windows CI runs must complete before runtime behavior is considered validated. No successful Windows test or build is claimed yet.
