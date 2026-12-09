# Phase 121 — Remove unused OnlineBrowser and protobuf-net dependencies

## Changes

- Removed the `protobuf-net` assembly reference and its `PCE_DLL/protobuf-net.dll` payload.
- Removed the orphan `PCE/packages/protobuf-net.2.0.0.480` package payload. It was not listed in `PCE/packages.config`.
- Removed the `OnlineBrowser` and `OnlineBrowserClasses` assembly references from `PCE/PCE_1.csproj`. The latter DLL was already absent from the supplied tree.
- Removed the unused `using OnlineBrowserClasses;` directive from `PCE/ProjectExplorer/ProjectExplorer.cs`. No type from that namespace was used in the file.
- Removed `PCE_DLL/OnlineBrowser.dll`.
- Removed `PCE_DLL/FFNetBrowser.exe`, an orphaned executable with embedded references to `OnlineBrowser` / `OnlineBrowserClasses`; no source, project, or configuration entry in the supplied tree launches it.
- Updated `PCE/docs/MISSING_BUILD_DEPENDENCIES.txt` to remove the three obsolete dependency entries and adjust the count from 54 to 51.

## Verification performed

- Searched source, project, configuration, resource, and documentation files for `protobuf-net`, `ProtoBuf`, `OnlineBrowser`, and `OnlineBrowserClasses`; removed the active project references, unused namespace import, and stale class-diagram entries.
- Confirmed `PCE/packages.config` does not declare protobuf-net.
- Confirmed `FFNetBrowser.exe` contains references to the browser assemblies and has no source/project/config launch reference in this source tree.
- Confirmed the two DLLs and the orphan browser executable/package directory are absent after cleanup.

## Notes

- Removed the unused `DeviceFarinehType.deviceNodeInOnlineBrowser` field after confirming there were no reads or writes anywhere in the source tree.
- The source tree also contains `PCE_DLL/Client.dll`, whose metadata strings include protobuf-net/ProtoBuf names. It is not referenced by `PCE_1.csproj` or source code in the supplied tree. It was not deleted in this focused change because the binary alone does not establish that it is safe to remove from any external deployment workflow.
- Build/runtime tests were not run; the environment does not provide the .NET Framework build toolchain.
