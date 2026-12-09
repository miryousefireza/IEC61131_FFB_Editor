# Phase 141 — Preserve declared POU XML encodings and correct encoding fixtures

## CI findings

The Phase 140 build succeeded, but 5 of 23 POU regression tests failed:
- UTF-16/UTF-32 BOM tests wrote UTF-16/UTF-32 bytes while retaining an XML declaration that incorrectly said UTF-8.
- BOM-less UTF-16/UTF-32 tests prepended a second XML declaration to a document that already had one, producing malformed XML.
- The Windows-1252 round-trip did not retain the original declaration spelling.

## Changes

- Corrected the UTF-16/UTF-32 test fixtures so their XML declaration matches the actual byte encoding.
- Removed the duplicate XML declaration from BOM-less UTF-16/UTF-32 fixtures.
- Captured the original XML declaration's encoding name when loading a POU.
- Restored that exact declaration encoding after serialization, without changing the source byte encoding or BOM policy.

## Validation

A new GitHub Actions run is required to confirm all 23 POU/editor tests pass. The source change is limited to POU encoding metadata preservation; it does not change parser/compiler behavior or POU model structure.
