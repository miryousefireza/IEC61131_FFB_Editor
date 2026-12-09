# Phase 62 — Remove unused Syncfusion dependency from the interop helper project

## Changes
- Removed the `Syncfusion.Core` assembly reference from `ControlLibrary/PCETreeListView/APIs/APIsWatch.csproj`.
- Removed that project's embedded `licenses.licx` item and the corresponding license file.

## Evidence and scope
- The `APIs` project source files contain no `using Syncfusion` directives, Syncfusion type references, or Syncfusion licensing calls.
- The main PCE project compiles these interop helper source files directly; it does not consume the `APIsWatch.csproj` output as a project reference. The `.csproj` is included as content for the legacy tree-control folder.
- The active PCE application still uses Syncfusion controls elsewhere. Its main project references, root licensing metadata, and runtime binding redirect are intentionally retained.

## Validation
- Parsed the edited legacy project XML.
- Searched the interop helper source folder for Syncfusion namespaces/types; no source usages found.
- Confirmed the APIsWatch project no longer declares Syncfusion.Core or an embedded Syncfusion license.
- No .NET Framework compiler or Visual Studio build is available in this environment; the project must still be built in the supported Windows toolchain.
