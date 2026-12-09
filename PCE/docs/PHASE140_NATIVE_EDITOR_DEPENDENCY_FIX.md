# Phase 140 — Complete the NativeEditor source extraction

## CI finding

The Phase 139 GitHub Actions run passed both Syncfusion-boundary guards and restore, but the Modern solution build failed because `CodeEditorView` uses `DebugMarkerLineMapper`, which was not yet compiled into `PCE.NativeEditor`.

## Fix

- Added `DebugMarkerLineMapper.cs` as a linked compile item in `PCE.NativeEditor`.
- Excluded the same source file from `PCE.Modern` to prevent duplicate type definitions.
- The Modern test project already references NativeEditor, so its existing line-mapping regression tests continue to target the shared type.

## Validation

This change addresses the exact missing-type errors reported by the Phase 139 CI build. A new CI run is required to confirm the complete solution build and tests.
