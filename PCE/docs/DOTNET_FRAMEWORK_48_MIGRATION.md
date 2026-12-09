# .NET Framework 4.8 migration baseline

## Target

The maintained Visual Studio solution is now configured for .NET Framework 4.8. The native WinForms host (`PCE.Modern`) also targets `net48` and uses C# 9 syntax so it can be opened with Visual Studio 2019 16.11.

## Changes in this slice

- Retargeted `PCE_1.csproj` and `DXS.EventLogger.csproj` from .NET Framework 4.0 to 4.8.
- Removed the standalone `DeviceModel` project and its source/resources. Removed the remaining conditional `PCE_1` code dependency on `DXS.DeviceModel`.
- Kept the legacy application and its engineering/compiler source in the solution as the reference implementation.
- Kept the native WinForms host as a separate startup project; it provides native ST/IL editing and project-folder browsing.
- Added a .NET Framework 4.8 runtime configuration for the host.
- Added `build-net48-vs2019.cmd` to invoke the Visual Studio 2019 MSBuild installation when present.
- Corrected a pattern-matching construct that is not legal in the selected C# language version.

## Important current limitations

This is a retargeting and host-preparation milestone, not a completed application replacement. The native host does not yet instantiate the legacy PCE project/session model or call the original `Builder` compiler/code-generator pipeline. FBD, Ladder, and SFC editors are not yet connected to the native host. The legacy `PCE_1` project still contains Syncfusion references and Syncfusion-based UI code; Syncfusion has **not** been removed from the complete solution.

The original parser, compiler, and code generation sources remain in `PCE_1.csproj`; their method bodies have not been rewritten as part of this migration slice. The next integration task is to establish a supported service boundary between the native host and the legacy engineering model, then migrate editor surfaces while comparing outputs against the legacy application.

## Build prerequisites

- Visual Studio 2019 16.11 with the **.NET desktop development** workload.
- .NET Framework 4.8 Developer Pack / Targeting Pack.
- The repository's existing `PCE_DLL`, `packages`, resource, template, grammar, and configuration dependencies at their expected relative paths.
- Any proprietary third-party assemblies referenced by the legacy project, including the currently retained Syncfusion assemblies.

Run `build-modern-host-vs2019.cmd` to build the native host independently of legacy vendor DLLs. Run `build-net48-vs2019.cmd` to build the complete legacy solution after restoring all dependencies listed in `MISSING_BUILD_DEPENDENCIES.txt`. Neither build has been executed in this Linux working environment.

## Dependency availability check

A static scan of `PCE_1.csproj` found 59 explicit `HintPath` references. Five package paths were corrected from `..\packages\...` to `packages\...`, matching the actual repository layout; the `Microsoft.Bcl.Build` import path was corrected the same way and its target file is present. After removing the unused `protobuf-net`, `OnlineBrowser`, and `OnlineBrowserClasses` references, fifty-one other referenced binaries remain unavailable at their expected paths in the supplied source tree; several are expected under the absent `PCE_DLL` directory, and the legacy project also contains machine-specific Syncfusion absolute paths. Consequently, the legacy solution cannot be build-verified from this source archive alone. The proprietary/vendor binaries and package restore inputs must be supplied before a Windows build can be completed.


## Dependency cleanup

See [DLL_CLEANUP_AUDIT.md](DLL_CLEANUP_AUDIT.md) for the static audit of the supplied `PCE_DLL` folder, removed binaries, corrected HintPaths, and remaining build limitations.


## Legacy project-container inspection

The native `PCE.Modern` host now offers **Open legacy PCE project** for `.prj` files. It parses the real legacy `<project>` XML container read-only, displays project type/version attributes and the presence of `GlobalVariableManager`, `PCEProjectVersion`, the `PCE` data folder, and the `.Tree` file, and populates the project-folder explorer. Double-clicking a `.prj` entry opens this inspection view rather than treating it as ST source. This is a first integration bridge only: it does not deserialize the legacy object graph, load `GlobalVariableManager` into the engineering model, or enable editing/building of the project.

See [DLL_CLEANUP_AUDIT.md](DLL_CLEANUP_AUDIT.md) for the supplied dependency folder cleanup and corrected HintPaths.
