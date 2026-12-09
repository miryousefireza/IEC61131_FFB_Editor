# Phase 142 — Correct encoding helper syntax and complete adapter imports

## CI finding

The Phase 141 run stopped at compilation because an automated edit duplicated a regular-expression line in `LegacyPouSourceDocument.DetectSourceEncoding`. The POU tests therefore did not execute.

## Fixes

- Restored the `if (match.Success)` branch in `DetectSourceEncoding`.
- Added the missing `DXS.PCE.FFB.FBD` namespace import required for the legacy `FbdDeviceBlock` contract.
- Preserved caret selection and current/inactive debugger markers when the adapter refreshes source text.

## Validation

The previous CI run already demonstrated that the Modern project compiles through NativeEditor before the POU encoding change. This commit corrects the reported syntax error; the next CI run must confirm both build and all 23 tests.
