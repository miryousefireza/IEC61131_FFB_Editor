# DLL cleanup audit — 2026-12-08

## Scope

The supplied `PCE_DLL.zip` contained 135 DLL files. The project files expect the sibling folder `FFB_Builder_sourcecodepce/PCE_DLL` (for example, `..\PCE_DLL` from `PCE_1.csproj`). The supplied folder was copied to that canonical location. The duplicate top-level `PCE_DLL` folder from the previous archive was removed.

## Removal rule

A DLL was removed when the maintained project files had no matching assembly reference/HintPath and no active assembly load or configuration binding was found. Source-token false positives were reviewed manually. OPC server, HDA, remote-channel, project-server and device-model binaries not used by the PCE editor were excluded from its runtime folder.

This is a static client-application cleanup. It cannot prove the absence of late-bound loads inside opaque third-party binaries. A Windows build and runtime smoke test remain necessary.

## Result

- DLLs supplied: **135**
- DLLs removed: **73**
- DLLs retained: **62**
- `PCE_DLL` is now at the path expected by the project files.
- Legacy `PCE_SFC_ZEF` HintPaths for TableReport, EventLogger and Communications PCE were redirected to the supplied sibling `PCE_DLL` folder.
- Added explicit references to `DXS.Corlib.dll` and `DXS.FieldBus.Foundation.dll`, because active FBD source files import `DXS.FieldBus.Foundation` and its `ParameterHandler` namespace; these had DLLs supplied but no corresponding project references.
- `DXS.DeviceModel.dll` was removed consistently with the earlier removal of the standalone DeviceModel project/source and its conditional code dependency.

## Removed DLLs

- `AlarmBar.dll`
- `ClientServerCommon.dll`
- `CoAP.NET.dll`
- `DBConnectionEditor.dll`
- `DDControls.dll`
- `DXS.DAL.Client.AE.dll`
- `DXS.DAL.Evaluation.Core.dll`
- `DXS.DeviceModel.dll`
- `DXS.HDASync.dll`
- `DXS.PCE.Reporter.dll`
- `DXS.ProjectServerBase.dll`
- `DXS.RemoteChannels.dll`
- `DXS.Servers.OPC.CoAP.dll`
- `DXS.Servers.OPC.CoAPIEC.dll`
- `DXS.Servers.OPC.Common.dll`
- `DXS.Servers.OPC.Core.dll`
- `DXS.Servers.OPC.DVB.dll`
- `DXS.Servers.OPC.IEC104.dll`
- `DXS.Servers.OPC.LWM2M.dll`
- `DXS.Servers.OPC.Modbus.dll`
- `DXS.Servers.OPC.REST.Common.dll`
- `DXS.Servers.OPC.REST.OpenHAB.dll`
- `DXS.Servers.OPC.REST.OpenMUC.dll`
- `DXS.Servers.OPC.REST.dll`
- `DXS.Servers.OPC.WebExtractor.dll`
- `DataControlsHDA.dll`
- `DataControlsHDApre.dll`
- `DebugServerClass.dll`
- `DeviceAndBlockViewer.dll`
- `DeviceToXml.dll`
- `DurationTimerScheduler.dll`
- `Dxs.FormatInterchange.dll`
- `Dxs.OpcNet30.dll`
- `F3imService.EndPoint.dll`
- `FFExplorer.dll`
- `FileServerCore.dll`
- `HMIDepIF.dll`
- `HPIEventLogging.dll`
- `HPISecurity.dll`
- `HmiInterfaces.dll`
- `ManagedF3im.dll`
- `Microsoft.Licensing.Runtime2.0.dll`
- `Modbus.Common.dll`
- `ModbusLib.dll`
- `Opc.Ua.Client.dll`
- `Opc.Ua.Core.dll`
- `OpcDaNet.dll`
- `OpcNetApi.Com.dll`
- `OpcNetApi.Xml.dll`
- `OpcNetApi.dll`
- `OpcRcw.Ae.dll`
- `OpcRcw.Comn.dll`
- `OpcRcw.Da.dll`
- `OpcRcw.Dx.dll`
- `OpcRcw.Hda.dll`
- `OpcUa.Client.dll`
- `PCESecurity.dll`
- `PSCommunicator.dll`
- `ProjectServerAgent.dll`
- `ProjectServerClient.dll`
- `ProjectServerDataTypes.dll`
- `Security.Core.dll`
- `SecurityProvider.dll`
- `XStreamF3IMTester.dll`
- `ZedGraph.dll`
- `clrzmq.dll`
- `POUBase.dll`
- `democommon.dll`
- `Debugger.dll`
- `DXSHMIDAL.dll`
- `DXSSecurity.dll`
- `Script.dll`
- `DeviceRepository.dll`

## Retained despite no direct `PCE_1.csproj` HintPath

Some assemblies are retained because source/configuration or the separately maintained Communications solution references their API or runtime role. Examples include `F3IM.dll` (the WCF F3im endpoint remains in `app.config`) and `DXS.Shared.Communications.Base.dll` / `DXS.Shared.Communications.PCE.dll` (their source projects and separate solution are included). `DXS.Corlib.dll` and `DXS.FieldBus.Foundation.dll` are explicit `PCE_1.csproj` references because active FBD source imports FieldBus types.

## Validation

- All maintained `.csproj` files parse as XML.
- All relative `HintPath` files now resolve against the supplied source tree.
- The only unresolved HintPaths are the nine absolute legacy Syncfusion installation paths in `PCE_1.csproj`; these remain known migration blockers.
- No remaining project `Reference` or `HintPath` points to any DLL in the removed list.
- The source-token matches that remain for removed names are non-assembly uses: `POUBase` is the PCE C# model class/generated C++ runtime identifier; `Debugger` is internal debugger code; `DXSHMIDAL` is a migration string literal; `DXSSecurity` is a commented alias; `Script` appears in a button caption and syntax-highlighting metadata; `DeviceRepository` is an XSD schema/type name. These do not create managed assembly references.
- Build/runtime validation has not been performed in this environment. Do not interpret this cleanup as proof that the full legacy executable builds.
