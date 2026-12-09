# Phase 74 — Legacy POU source-file resolution

## Scope

Connect the read-only project tree model to the physical POU payload layout used by the legacy application, without invoking legacy UI globals or pretending the legacy model has been deserialized.

## Findings from the legacy source

- `Configs.FfbLibraryPath` resolves to `PCE/Library/Flexible Function Blocks` beneath the active project PCE directory.
- `FfbRoot.NodePath` returns that library path.
- `FfbFolder` nodes extend the parent folder path by their node name.
- `PouFarinehType.PouFilePath` appends the POU node name plus `.pou` to its parent path.
- Supported unit types are registered in `Resources/ProjectExplorer/tree-types.xml`; their classes derive from `Standard1131PouFarinehType`/`PouFarinehType`.
- `PouBase.LoadPouFrom` reads the `.pou` payload and may need `CompressionHelper` depending on project optimization/compression state.

## Implemented

- Added source-file metadata to `LegacyProjectTreeNode`.
- Added recursive resolution for POU unit nodes beneath `ffb-root` and nested `ffb-folder` nodes.
- Added path containment checks so tree captions cannot resolve outside the FFB library root.
- Added found/missing indicators and source-path tooltips to the native Project Explorer.
- Added POU payload counts and missing-payload warnings to project validation and the project summary.

## Deliberate boundary

The `.pou` payload is not parsed as plain XML here. The legacy loader supports compressed payloads and performs versioning, owner/depository registration, variable/body construction, and other initialization. Calling that loader from the native host would still pull in `MainManager`, `ProjectExplorer`, `BlockDepository`, `DebuggerDesignEngine`, parser state, and UI lifecycle dependencies. This phase therefore creates a verified file-resolution boundary only.

## Validation

- Source inspection cross-checked the path algorithm against `Configs.FfbLibraryPath`, `FfbRoot.NodePath`, `DiskFarinehType.ParentPath`, and `PouFarinehType.PouFilePath`.
- Static checks verify all supported unit types, nested folder resolution, path containment, UI status rendering, and validation reporting.
- Windows/MSBuild compilation and a real `.prj`/`.tree` project load have not been run in this environment.
