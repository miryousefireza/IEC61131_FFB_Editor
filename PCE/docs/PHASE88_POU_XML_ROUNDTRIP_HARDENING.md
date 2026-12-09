# Phase 88 — POU XML round-trip hardening

## Changes

- XML comments are now retained by the secure reader. This matters because the modern editor now writes the parsed XML document back after a body-only edit; dropping comments during load would have caused unrelated project metadata comments to disappear on save.
- XML whitespace remains preserved and serialization remains non-indenting.
- The save operation now checks the original file hash once before preparing the temporary document and again immediately before the atomic replacement. This narrows the window in which an external writer could otherwise be overwritten.
- The plain/compressed input-size error now describes the shared 16 MB input limit rather than incorrectly calling all POU reads read-only previews.

## Validation

- `git diff --check` passed.
- Source-level delimiter and project-boundary checks from Phase 87 remain applicable; this change adds no project references or UI dependency.
- A .NET Framework 4.8 build and Windows round-trip test remain pending because this environment has no .NET SDK, MSBuild, or C# compiler.
