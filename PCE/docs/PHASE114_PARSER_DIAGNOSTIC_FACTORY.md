# Phase 114 — Create editor diagnostics from parser coordinates

## Change

- Added `EditorDiagnostic.FromLineColumn` as a convenience factory for parser/compiler adapters.
- The factory uses the shared CRLF/LF-aware coordinate converter and preserves severity, code, message, and source length.
- Added a regression assertion that constructs a diagnostic from a one-based parser position.

## Validation

Source review and `git diff --check` only. A .NET build/test run was not possible in this environment because the .NET Framework/MSBuild toolchain is unavailable.
