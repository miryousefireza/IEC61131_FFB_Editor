# Phase 106 — Graphical POU body safety regression

## Changes

- Added a test for a POU containing only an FBD graphical body.
- The test asserts that the ST/IL source loader rejects the document instead of presenting graphical XML as editable text.
- This guards against accidental corruption of graphical engineering documents through the native text editor.

## Validation

- The regression is registered in `PCE.Modern.Tests`.
- Static review confirms the fixture contains a graphical body and no ST/IL node, and expects `InvalidDataException`.
- Runtime execution is pending Windows/.NET Framework 4.8 CI.
