# Phase 34 — ST/IL lexical highlighting

## Change

`PCE.Modern/Controls/CodeEditorView.cs` now uses a small forward scanner for editor colourization instead of independent regular-expression passes. The scanner recognizes:

- IEC block comments `(* ... *)`, including nested comment delimiters;
- line comments `//`;
- single- and double-quoted strings, including doubled quote delimiters and backslash-escaped characters;
- identifiers checked against the editor's current IEC keyword set;
- decimal numbers, fractional/exponent forms, underscore separators, and based integer forms such as `16#FF`.

The scanner emits source spans, and the WinForms view applies the existing theme colours to those spans. It does not parse IEC grammar, resolve types, validate literals, or replace the legacy parser/language services.

## Compatibility and scope

- This change is isolated to the separate `PCE.Modern` editor.
- It does not change the legacy Syncfusion editor or its `IEditor` contract.
- It does not change source text, formatting, save behavior, breakpoints, or compiler behavior.
- Unsupported or malformed tokens are left with the default editor text colour rather than treated as valid syntax.

## Validation

Source-level checks cover nested block-comment handling, line-comment termination, quoted-string handling, keyword token boundaries, and numeric literal scanning. The project targets .NET Framework 4.8 with C# 9.0. A Windows/MSBuild compile and interactive WinForms smoke test are still required; they are not available in this environment.
