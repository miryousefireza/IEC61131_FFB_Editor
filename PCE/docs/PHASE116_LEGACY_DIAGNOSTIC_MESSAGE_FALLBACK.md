# Phase 116 — Defensive legacy diagnostic message mapping

## Change

- Added a safe fallback message when a legacy textual error has a null/blank description.
- Prefer the legacy textual error type as the fallback, then use a stable generic message.
- Prevents malformed legacy error metadata from violating the modern diagnostic contract's required-message invariant.

## Validation

Source review and `git diff --check` only. A .NET build/test run was not possible in this environment because the .NET Framework/MSBuild toolchain is unavailable.
