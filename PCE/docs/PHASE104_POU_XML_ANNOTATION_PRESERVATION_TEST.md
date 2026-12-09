# Phase 104 — POU XML annotation preservation regression

## Changes

- Added a save round-trip test containing comments inside the interface, inside the body container, and after the POU element.
- Added a document-level processing instruction and verified it survives the body-only edit.
- This expands preservation coverage beyond the single root-level comment in the original regression.

## Validation

- The test is registered in `PCE.Modern.Tests` and validates the reparsed XML tree.
- Static review confirms all three comment locations and the processing instruction are explicitly asserted.
- Runtime execution is pending Windows/.NET Framework 4.8 CI.
