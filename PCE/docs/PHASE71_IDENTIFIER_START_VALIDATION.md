# Phase 71 — IEC identifier-start validation

## Change

Hardened the shared `Iec61131LexicalScanner` identifier helpers. `GetIdentifierPrefix` and `TryGetIdentifierRange` now require the beginning of a contiguous identifier-part run to satisfy IEC identifier-start rules (letter or underscore).

This prevents numeric literals and digit-leading text from being treated as completion identifiers while preserving valid identifiers containing digits after their first character.

## Behavior checks

| Source / caret or offset | Expected result |
|---|---|
| `Motor2`, caret after `Motor2` | `Motor2` |
| `_Motor2`, caret after `_Motor2` | `_Motor2` |
| `Motor2`, offset on `2` | range for `Motor2` |
| `123`, caret after `123` | empty prefix |
| `16#FF`, caret after `16#FF` | empty prefix |
| `123abc`, caret after `123abc` | empty prefix (digit-leading run is not an identifier) |
| empty source / out-of-range caret | empty prefix (caret is clamped) |

## Scope and limitations

This is a lexical-context correction only. It does not add a grammar parser, change legacy project serialization, or claim that the native editor is integrated with the complete legacy compiler. No Syncfusion dependency was removed in this phase.

## Validation

- Source-level assertions verified both public helpers enforce `IsIdentifierStart`.
- Project XML and archive integrity checks are performed for the phase archive.
- A .NET Framework 4.8 build/runtime test is not available in this execution environment; no build success is claimed.
