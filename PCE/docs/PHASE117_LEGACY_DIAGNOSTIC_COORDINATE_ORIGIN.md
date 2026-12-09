# Phase 117 — Legacy diagnostic coordinate origin

- Corrected `LegacyDiagnosticMapper` to translate legacy `TextualEditorElement` zero-based line/column coordinates into the modern editor contract's one-based coordinates.
- The conversion is grounded by the existing legacy editor and error-list navigation paths, which add one to stored line and column values before navigating.
- Added a named zero-based-to-offset conversion helper and regression checks for the first character, a later CRLF line, and invalid negative coordinates. Invalid legacy diagnostic coordinates are ignored; valid zero-based origin positions are retained.
- Validation: source inspection and `git diff --check`. A .NET Framework build/test run was not available in the current environment.
