# Phase 95 — Extend the vendor-neutral guard to regression tests

## Changes

- Added `PCE/PCE.Modern.Tests` to the existing no-Syncfusion source/project guard.
- The same comment-aware scan now covers the Modern application, its regression-test executable, shared contracts, and shared language code.
- This prevents test helpers or fixtures from introducing a Syncfusion compile-time dependency while the legacy host is being migrated.

## Validation

- The Modern, test, contracts, and shared source trees were scanned locally; no active Syncfusion references were found.
- `git diff --check` passed. The Windows PowerShell guard and .NET build remain pending remote CI execution.
