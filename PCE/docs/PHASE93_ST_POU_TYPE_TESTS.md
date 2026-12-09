# Phase 93 — Function and Program ST wrapper coverage

## Changes

- Extended the persistence regression suite to exercise the `Function` and `Program` POU kinds in addition to `FunctionBlock`.
- Each case verifies the synthesized declaration line and confirms that the body can be saved without changing the POU type wrapper.
- The automated suite now contains eight tests.

## Validation

- Source structure and test registration checks passed locally.
- Runtime execution remains assigned to the Windows CI workflow; no local .NET Framework toolchain is available.
