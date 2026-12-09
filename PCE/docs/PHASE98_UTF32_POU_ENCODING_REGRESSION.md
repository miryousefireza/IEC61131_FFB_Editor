# Phase 98 — UTF-32 POU encoding regression coverage

## Changes

- Added round-trip persistence coverage for UTF-32 little-endian and big-endian POU XML.
- The regression edits an IL body and verifies the original BOM/endianness and exact body content after XML reparsing.
- Together with Phase 97, the persistence suite now explicitly covers UTF-8, UTF-16, and UTF-32 byte-order-mark cases.

## Validation

- The new test is registered in the existing `PCE.Modern.Tests` executable.
- Static review confirms both UTF-32 endiannesses are tested against the bytes written to disk and the parsed XML body.
- Runtime execution remains pending Windows/.NET Framework 4.8 CI; this environment has no `dotnet` or MSBuild executable.
