# Phase 110 — Diagnostic counts in the editor status bar

## Change

- Added a compact status-bar summary for error, warning, and informational diagnostic counts.
- Refresh the counts whenever a new diagnostic snapshot is applied.
- Clear the summary at the same time stale diagnostics are invalidated by source replacement or editing.

## Validation

Source review and `git diff --check` only. A .NET build/test run was not possible in this environment because the .NET Framework/MSBuild toolchain is unavailable.
