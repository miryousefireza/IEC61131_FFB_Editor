# Phase 112 — Parser coordinates and editor offsets

## Change

- Added a vendor-neutral utility for converting one-based line/column coordinates to UTF-16 text offsets and back.
- Handles CRLF and LF documents and clamps offsets to document boundaries.
- Added regression coverage for mixed newline styles, round trips, out-of-range lines, and invalid one-based coordinates.

## Migration value

Legacy parser diagnostics commonly use one-based line/column coordinates, while the modern editor highlights source ranges by absolute offsets. This helper provides a small explicit conversion boundary for a future parser/compiler adapter.

## Validation

Source review and `git diff --check` only. A .NET build/test run was not possible in this environment because the .NET Framework/MSBuild toolchain is unavailable.
