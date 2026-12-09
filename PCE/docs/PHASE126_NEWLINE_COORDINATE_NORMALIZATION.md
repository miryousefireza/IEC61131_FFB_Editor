# Phase 126 — Newline Coordinate Normalization

## Scope

This phase aligns the shared editor coordinate contract with the newline handling already used by the native editor's debugger-marker mapper.

## Changes

- `EditorTextCoordinates.GetOffset` now recognizes CRLF, LF, and CR as line separators.
- `EditorTextCoordinates.GetLineColumn` uses the same newline rules, so conversion is symmetric for ordinary character offsets.
- Regression assertions cover CR-only files and mixed CRLF/CR/LF files in addition to the existing CRLF/LF checks.

## Compatibility

- Public method signatures are unchanged.
- Coordinates remain one-based line/column values and UTF-16 character offsets.
- The legacy zero-based conversion continues to delegate to the one-based conversion.
- No parser, compiler, or project-model behavior was changed.

## Validation

The source was inspected for balanced braces and project XML validity. The expected offsets for CR-only and mixed-newline examples were independently checked. The .NET test executable was not run because this environment does not provide MSBuild, dotnet, csc, mcs, or Mono.

## Remaining integration work

This is a contract-level correctness fix; it does not yet connect `PCE.Modern` to `BodyTextual`, `PouBase`, the legacy compiler, or the legacy debugger. The native editor still does not implement the full `ITextualEditor` / `IEditor` legacy surface, and Syncfusion consumers remain in the active legacy application.
