# Phase 20 — Remove unused Syncfusion GroupBar contracts

## Changes

- Removed the unused `IGeneratorTextBox` contract and its empty `IFBDPage` / `ILadderPage` marker interfaces. These interfaces were only declared in their own files; no production class implemented or consumed them.
- Removed the unused `GroupBarItem` fields, object construction, and designer initialization blocks from `PCEToolbox`.
- Renamed the already-native Ladder toolbox field from `gvcSyncfusion` to `gvLadderToolbox` and its selection handler to `gvLadderToolbox_ItemSelected`. Updated all call sites in `MainManager`.
- Removed the corresponding three `Compile` entries from `PCE_1.csproj` and deleted the three dead source files.

## Validation performed

- `PCE_1.csproj` parses as XML.
- All `Compile` and `EmbeddedResource` paths declared by `PCE_1.csproj` exist in the source tree.
- No remaining source/project references to `GroupBar`, `GroupBarItem`, `IGeneratorTextBox`, `IFBDPage`, `ILadderPage`, or `gvcSyncfusion` were found.
- The legacy project still has seven Syncfusion assembly references and ten C# files containing the word `Syncfusion`. These remaining references include the legacy ST/IL editor and the main docking/menu infrastructure; they have not been removed because doing so without replacing their runtime behavior would break the application.

## Limitations

A full build was not run: this environment has no `MSBuild`, `xbuild`, `dotnet`, `csc`, or `mcs`. This phase is a source-level cleanup, not proof of a successful Windows/Visual Studio build. The remaining Syncfusion dependencies still prevent claiming a complete Syncfusion removal.
