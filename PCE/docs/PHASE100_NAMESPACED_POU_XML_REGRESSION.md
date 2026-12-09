# Phase 100 — Namespace-qualified POU XML regression

## Changes

- Added a round-trip test for a POU document using a default XML namespace.
- The test edits the ST body and verifies that the namespace, body content, and interface variable remain present after persistence.
- This protects XML consumers that use namespace-qualified POU documents while the editor intentionally matches elements by local name.

## Validation

- The regression is registered in `PCE.Modern.Tests`.
- Static review confirms the test reparses the saved file and validates namespace and engineering metadata, not just the edited text.
- Runtime execution is pending Windows/.NET Framework 4.8 CI.
