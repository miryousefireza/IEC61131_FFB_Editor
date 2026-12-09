# Phase 103 — BOM-less UTF-32 POU XML regression

## Changes

- Added BOM-less UTF-32 little-endian and big-endian POU round-trip tests.
- The tests use the XML declaration and byte signature for encoding detection, edit an IL body, and assert that no BOM is introduced and the exact body survives.

## Validation

- Both UTF-32 byte orders are registered in the POU persistence test executable.
- Static review confirms this complements the BOM-prefixed UTF-32 tests in Phase 98.
- Runtime execution is pending Windows/.NET Framework 4.8 CI.
