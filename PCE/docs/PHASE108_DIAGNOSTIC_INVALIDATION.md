# Phase 108 — Invalidate stale diagnostics on source edits

## Change

- Clear the current diagnostic snapshot when a document's source text is replaced.
- Clear diagnostics on interactive edits before notifying the document host.
- Prevent old compiler/parser offsets from highlighting unrelated text after the document changes.
- The host can repopulate diagnostics through `IEditorSurface.SetDiagnostics` after its next analysis pass.

## Validation

Source review and `git diff --check` only. A .NET build/test run was not possible in this environment because the .NET Framework/MSBuild toolchain is unavailable.
