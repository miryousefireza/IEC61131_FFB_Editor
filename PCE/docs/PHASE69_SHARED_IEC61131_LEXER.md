# Phase 69 — Shared IEC 61131-3 lexical scanner

## Changes

- Extracted the native ST/IL editor's lexical scan into `Shared/Language/Iec61131LexicalScanner.cs`.
- Added shared token categories and source spans for comments, strings, keywords, and numeric literals.
- Kept the existing lexical behavior: nested `(* ... *)` comments, `//` line comments, doubled/escaped quote handling, IEC based literals, decimal fractions, and exponents.
- Updated `PCE.Modern` syntax highlighting and completion identifier-boundary checks to use the shared scanner.
- Added the same source file to the legacy `PCE_1.csproj` compile list and linked it into `PCE.Modern.csproj`, so both project surfaces compile one implementation rather than separate copies.

## Migration boundary

This phase does **not** replace Syncfusion syntax coloring in the legacy `CodeEditor`. Its current `ApplyConfiguration` / `Configurator` path is still active and must be migrated only after its visual and language behavior can be validated against the shared scanner. No Syncfusion assembly references or DLLs were removed in this phase.

## Validation

- Parsed all 10 project files as XML successfully.
- Verified both projects include the shared source file.
- Verified the native editor calls the shared scanner and uses its identifier rules.
- Verified scanner coverage for nested comments, line comments, quoted strings, doubled quotes, based numeric literals, and exponent literals.
- A .NET Framework 4.8 build and interactive WinForms regression test were not run in this environment.
