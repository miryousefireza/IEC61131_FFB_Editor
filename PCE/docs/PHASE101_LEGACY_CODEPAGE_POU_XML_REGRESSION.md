# Phase 101 — Declared legacy code-page POU XML regression

## Changes

- Added a regression for XML POU files that declare `windows-1252` and contain non-ASCII metadata.
- The test writes a no-BOM document using code page 1252, edits its ST body, and verifies that the declaration, non-ASCII POU name, and saved body survive.
- This protects older engineering archives that predate UTF-only XML storage.

## Validation

- The test is registered in the existing .NET Framework 4.8 test executable.
- Static review confirms the source bytes are encoded with the declared code page and are checked again after save.
- Runtime execution is pending the Windows CI runner.
