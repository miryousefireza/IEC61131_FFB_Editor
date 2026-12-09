# Phase 97 — UTF-16 POU encoding regression coverage

## Changes

- Added a persistence regression covering both UTF-16 little-endian and big-endian POU XML files.
- The test edits the ST body while asserting that the original byte-order mark, endianness, non-ASCII POU metadata, and saved body survive the round trip.
- This extends the existing UTF-8 BOM regression and protects legacy engineering projects that use UTF-16 XML.

## Validation

- The test is wired into `PCE.Modern.Tests` and runs as part of the existing Windows CI test executable.
- Static review confirms both UTF-16 encodings are exercised and the test checks the raw bytes as well as reparsed XML.
- Execution is pending a Windows/.NET Framework 4.8 runner; this environment does not currently provide `dotnet` or MSBuild.
