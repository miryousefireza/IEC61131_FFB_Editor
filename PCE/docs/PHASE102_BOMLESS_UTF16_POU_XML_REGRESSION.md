# Phase 102 — BOM-less UTF-16 POU XML regression

## Changes

- Added tests for BOM-less UTF-16 little-endian and big-endian XML documents identified by their XML declaration and byte signature.
- The tests edit the ST body and assert that the file remains BOM-less and can be reparsed with the expected body.

## Validation

- Both endiannesses are registered in the `PCE.Modern.Tests` run.
- Static review confirms raw-byte checks distinguish BOM-less input from BOM-prefixed cases covered by Phase 97.
- Runtime execution is pending Windows/.NET Framework 4.8 CI.
