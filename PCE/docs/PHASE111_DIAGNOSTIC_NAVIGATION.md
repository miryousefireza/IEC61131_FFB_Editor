# Phase 111 — Navigate directly to an editor diagnostic

## Change

- Added `NavigateToDiagnostic` to the vendor-neutral editor surface.
- The native editor selects the diagnostic source span, scrolls it into view, focuses the editor, and briefly displays its message.
- Invalid diagnostic indices return `false` without changing the selection.
- The document view forwards the operation to its editor control.

## Validation

Source review and `git diff --check` only. A .NET build/test run was not possible in this environment because the .NET Framework/MSBuild toolchain is unavailable.
