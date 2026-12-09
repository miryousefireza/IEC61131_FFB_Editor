# Phase 109 — Diagnostic markers in the editor gutter

## Change

- Added per-line diagnostic markers to the native editor gutter.
- Error, warning, and informational diagnostics use distinct marker colors.
- When multiple diagnostics share a line, the highest severity determines the gutter marker.
- Breakpoint markers remain separate and continue to use their existing click behavior.

## Validation

Source review and `git diff --check` only. A .NET build/test run was not possible in this environment because the .NET Framework/MSBuild toolchain is unavailable.
