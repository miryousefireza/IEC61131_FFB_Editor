# Phase 89 — Vendor-neutral POU source document contract

## Changes

- Added `IPouSourceDocument` to `PCE.Completion.Contracts`.
- The contract exposes only POU identity/path, language, editor source text, editability, and a save operation.
- `LegacyPouSourceDocument` implements the contract while retaining responsibility for legacy XML parsing and safe persistence.
- `EditorDocumentView` now consumes the contract rather than the concrete XML model, so the document host no longer needs to know how a POU file is parsed or serialized.

## Boundaries

The contract contains no Syncfusion, WinForms, compiler, parser, variable-manager, or legacy project-model types. This does not yet hydrate `PouBase` or connect parser/debugger state; it is a source-document seam only.

## Validation

- The Modern project already references `PCE.Completion.Contracts`; no new external package or vendor assembly is required.
- `git diff --check` and source-boundary checks are run for this batch.
- A .NET Framework 4.8 build remains pending because the current environment has no .NET SDK/MSBuild/C# compiler.
