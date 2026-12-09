# Phase 145 — Add CI coverage for the actual legacy PCE application

The Modern workflow builds `PCE.Modern.sln`, but it does not compile the legacy `PCE_1` application or the new `NativeTextualEditorAdapter` in that application.

This phase adds a separate Windows/MSBuild workflow that builds `PCE_1.sln` on pushes to `feacture/newGBT` and on manual dispatch. The solution includes the NativeEditor project and the legacy PCE project reference, so this build checks the adapter against the actual legacy interfaces and dependencies.

The workflow is build-only; it does not claim that runtime debugging, breakpoints, undo/redo, printing, or UI behavior have been integration-tested.
