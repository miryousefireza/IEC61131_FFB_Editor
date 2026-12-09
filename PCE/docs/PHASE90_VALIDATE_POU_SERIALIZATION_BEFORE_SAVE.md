# Phase 90 — Validate POU serialization before replacement

## Changes

- The save path now reparses the temporary XML file with the same secure XML-reader policy before touching the original file.
- It verifies that the root is still a POU, persisted POU name/type/UID remain stable, exactly one body for the current language exists, and the edited body text round-trips exactly.
- It also verifies that the XML comment contents are unchanged. Together with whitespace preservation from Phase 88, this catches serialization damage before the original file is replaced.
- The external-file hash is checked again immediately before the final atomic replacement.

## Validation

- `git diff --check` and source delimiter checks passed for the changed source.
- A representative XML fixture was used to verify the intended body-only update and retention of comments, interface declarations, actions, and UID.
- A .NET Framework 4.8 build/runtime test remains pending; no C# toolchain is installed in this environment.
