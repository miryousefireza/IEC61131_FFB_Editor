# Phase 115 — Adapt legacy textual errors to modern diagnostics

## Change

- Added `LegacyDiagnosticMapper` to the legacy PCE project.
- Maps `TextualErrorElement` ranges from one-based parser line/column values into the vendor-neutral `EditorDiagnostic` contract.
- Preserves message, legacy error type, and error/warning severity.
- Ignores graphical diagnostics because they do not have textual source spans.
- The legacy project already references `PCE.Completion.Contracts`; no new Syncfusion dependency or project reference was introduced.

## Migration value

This is the first concrete bridge from the legacy parser/compiler error model to the new editor surface. The remaining host integration is to pass the returned snapshot to an `IEditorSurface` instance once the legacy editor host is replaced.

## Validation

Source review and `git diff --check` only. A .NET build/test run was not possible in this environment because the .NET Framework/MSBuild toolchain is unavailable.
