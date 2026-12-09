# Phase 122 – HPIProjectInfo and OPC.Common configuration audit

## Changes

- Removed `PCE_DLL/DXS.Servers.OPC.Common.dll.config`: the archive contains no matching `DXS.Servers.OPC.Common.dll`, and repository source/project/config files contain no external reference to this config.
- Removed the unused `HPIProjectInfo` reference from `PCE/Communications/DXS.Shared.Communications.PCE/DXS.Shared.Communications.PCE.csproj`: no source file in that project uses its API.
- Removed `HPIProjectInfo.pdb` and `HPIProjectInfo.xml` sidecar files.

## Retained dependency

`PCE_DLL/HPIProjectInfo.dll` was **not** deleted. Binary metadata/string inspection found references to `HPIProjectInfo` in `PCE_DLL/DepMgt.dll`, `PCE_DLL/EventViewer.dll`, and `PCE_DLL/DXS.Shared.Communications.PCE.dll`. `DepMgt.dll` is directly referenced by `PCE/PCE_1.csproj` and `MainManager.cs` imports `DepMgt.Shared`; removing the HPI assembly without replacing or removing that dependency chain would be unsafe. The binary references are evidence of a dependency, not proof of every runtime code path.

## Validation

- Confirmed no remaining source/project/config reference to `DXS.Servers.OPC.Common` outside the deleted file.
- Confirmed the HPI reference was removed from the communications project and no HPI API usage exists in that project's C# source.
- XML parsing and .NET build were not executed in this environment.
