# Phase 91 — POU persistence regression tests

## Changes

- Added a dependency-free .NET Framework 4.8 regression-test executable for the modern POU source persistence path.
- Added five checks: ST body-only save preserving interface/actions/transitions/UID/comments; raw IL save; rejection of an invalid ST wrapper without changing the original; detection of external file modification; and UTF-8 BOM preservation.
- Exposed the internal POU source reader to the test assembly only through `InternalsVisibleTo`.
- Added the test project to `PCE.Modern.sln` and made the Windows CI workflow execute it after the Release build.

## Validation

- The test project has no external test-framework or package dependency; it uses assertions in a small executable so it remains compatible with the pinned .NET SDK 5.0.408 and .NET Framework 4.8 target.
- Project/solution XML and source structure are checked locally. The actual executable cannot be built or run in this environment because no .NET SDK/MSBuild/C# compiler is installed. The updated GitHub workflow will provide the runtime result once the remote is reachable.
