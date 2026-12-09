# Phase 96 — Exercise POU persistence through the vendor-neutral contract

## Changes

- Updated the POU persistence regression tests to consume `IPouSourceDocument` rather than the concrete `LegacyPouSourceDocument` type after loading.
- Added an explicit reference from the test project to `PCE.Completion.Contracts` so the contract is a first-class test dependency.
- This verifies that the persisted source editor path is exercised through the abstraction consumed by `EditorDocumentView`, not through implementation-only members.

## Validation

- Source/solution/project wiring checks passed locally.
- The tests remain dependency-free and target .NET Framework 4.8; execution is pending the Windows CI runner.
