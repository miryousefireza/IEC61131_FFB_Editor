# Phase 113 — Validate diagnostic severity values

## Change

- Reject undefined diagnostic severity enum values at the vendor-neutral contract boundary.
- Added a regression assertion for invalid severity values so malformed adapters cannot silently render them as informational diagnostics.

## Validation

Source review and `git diff --check` only. A .NET build/test run was not possible in this environment because the .NET Framework/MSBuild toolchain is unavailable.
