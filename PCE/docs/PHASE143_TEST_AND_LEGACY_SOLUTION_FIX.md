# Phase 143 — Repair test string escaping and register NativeEditor in the legacy solution

## Changes

- Fixed the UTF-16/UTF-32 BOM test string literals so C# sees escaped quotes rather than invalid backslash sequences.
- Registered `PCE.NativeEditor` in `PCE_1.sln` with Debug/Release mappings for Any CPU, Itanium, and x86 solution platforms.
- Added the NativeEditor project dependency to the legacy PCE_1 solution project.

## Validation

The prior CI run failed during test-project compilation on the two malformed string literals. The next run must confirm that the Modern solution builds and the POU regression suite executes. The legacy `PCE_1` project still needs its own MSBuild validation.
