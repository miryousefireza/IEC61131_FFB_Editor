# Phase 92 — POU input validation regression tests

## Changes

- Extended the POU persistence regression executable with rejection tests for ambiguous files containing multiple ST/IL body nodes and XML documents containing DTD/external-entity declarations.
- The DTD case uses a temporary local file as the external entity target; the secure reader must reject the declaration before the entity content can be consumed.
- The suite now contains seven focused tests and still requires no external test framework.

## Validation

- Test source structure and `git diff --check` are checked locally.
- Runtime execution is delegated to the Windows CI workflow added in Phase 91; it cannot run in this environment without .NET Framework tooling.
