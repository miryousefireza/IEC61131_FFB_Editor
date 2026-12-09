# Phase 120 — PCE_DLL dependency cleanup audit

## Scope
Reviewed the complete `PCE_DLL` directory from the supplied source archive (139 entries), the main `PCE/PCE_1.csproj` assembly references, project/source/configuration text, and exact-name references to the candidate files.

This is a static repository audit. No .NET build or runtime smoke test was possible in the current environment.

## Removed as unreferenced/orphaned

| Removed path | Size | Evidence |
|---|---:|---|
| `PCE_DLL/F3IM.dll` | 3,821,636 bytes | No project `Reference`/`HintPath` or exact file-name/path reference was found in the source/configuration files. The only F3IM-related application configuration was an unused WCF endpoint/binding in `PCE/app.config`; no source/generated service proxy references `ServiceReference.IF3imService`. |
| `PCE_DLL/ModbusMaster.exe` | 19,968 bytes | No process launch, project reference, deployment item, or exact file-name reference found. Occurrences of “ModbusMaster” are NModbus API documentation terminology, not this executable. |
| `PCE_DLL/ModbusMaster.pdb` | 28,160 bytes | Debug symbols paired with the removed, unreferenced executable. |
| `PCE_DLL/DXS.DeviceModel.dll.config` | 21,123 bytes | No `DXS.DeviceModel.dll` exists anywhere in the supplied archive, and no project/source/config reference to this sidecar was found. |
| `PCE_DLL/DXS.DeviceMossdel.pdb` | 1,539,584 bytes | Orphan debug-symbol file: no corresponding assembly exists in the archive and no project/source reference was found. The unusual `Mossdel` spelling is preserved here as it appeared in the source archive. |

The unused `system.serviceModel` block in `PCE/app.config` was also removed. It contained only the obsolete F3IM endpoint, its binding, and the associated endpoint behavior/extension.

## Kept intentionally

Other binaries in `PCE_DLL` were not deleted merely because they lack a direct `<Reference>` in `PCE_1.csproj`. Several are potential transitive/runtime dependencies, are referenced by another project, or are tied to the existing legacy UI/runtime. In particular:
- `NModbus4.dll` remains in the NuGet package directory; Modbus-related POU/model functionality exists in source. The unrelated `ModbusMaster.exe` sample/helper was removed.
- `HPIProjectInfo.dll` is referenced by another project.
- Libraries such as `CBOR.dll`, `COSE.dll`, `CoAP.dll`, `Castle.Core.dll`, and `BouncyCastle.Crypto.dll` may be runtime/transitive dependencies; no unsafe deletion was made.
- Syncfusion files remain until the active legacy UI consumers and assembly references are migrated. This cleanup does not claim Syncfusion has been removed.

## Validation limits
- ZIP/source static inspection only.
- No build, application launch, integration test, or runtime dependency tracing was performed.
- The remaining unreferenced-looking binaries should be reviewed against actual deployment/runtime scenarios before further deletion.
