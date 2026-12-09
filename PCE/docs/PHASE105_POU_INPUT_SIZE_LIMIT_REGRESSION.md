# Phase 105 — POU input-size limit regression

## Changes

- Added tests proving that empty POU files and files larger than the 16 MiB plain/compressed input limit are rejected before XML parsing.
- The oversized fixture is created sparsely by setting its stream length, avoiding a large in-memory allocation.

## Validation

- Both boundary cases are registered in the POU persistence regression executable.
- Static review confirms the test cleans up its temporary files in a `finally` block.
- Runtime execution is pending Windows/.NET Framework 4.8 CI.
