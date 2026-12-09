# Phase 99 — POU external-change conflict regression

## Changes

- Added a focused regression for concurrent edits to a plain-XML legacy POU.
- The test loads a POU into the source-document contract, modifies persisted metadata externally, and then attempts to save stale editor content.
- It asserts that saving throws `IOException` and that the externally modified bytes remain untouched.

## Validation

- The regression is registered in the `PCE.Modern.Tests` executable.
- Static review confirms the test checks both the expected conflict and byte-for-byte preservation of the external version.
- Runtime execution is pending Windows/.NET Framework 4.8 CI.
