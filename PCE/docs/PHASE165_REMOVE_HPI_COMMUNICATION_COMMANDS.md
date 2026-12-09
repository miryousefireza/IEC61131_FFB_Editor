# Phase 165 — Remove obsolete HPI communication commands

## Changes

- Removed the three unused HPI communication command-state properties from `MainManager`:
  - `BiHpiCommunication`
  - `BiHpiCommunicationProvide`
  - `BiHpiCommunicationRecieve`
- Removed their enable/disable updates from `DoActiveMenu`.
- Removed the empty `DoBindToHpiPS` method and the call made after POU loading.
- Re-fetched `MainManager.cs` after the change and confirmed that none of the three command names, their callback replacements, or `DoBindToHpiPS` remain.
- The active `MainFormNew.cs` and its Designer did not contain controls or event handlers for these commands.

## DLL boundary

- `PCE_DLL/HPISecurity.dll` and `PCE_DLL/HPIEventLogging.dll` were already removed in the earlier PCE DLL cleanup.
- `PCE_DLL/HPIProjectInfo.dll` is retained. The earlier binary inspection recorded references to it in `DepMgt.dll`, `EventViewer.dll`, and `DXS.Shared.Communications.PCE.dll`. The first two are direct dependencies of the legacy PCE application. Deleting `HPIProjectInfo.dll` without resolving those binary dependencies could cause runtime type-loading failures; the current source tree does not provide replacements for those proprietary assemblies.
- `DXS.Shared.Communications.Base.dll` and `DXS.Shared.Communications.PCE.dll` are retained because their separate source solution implements HMI-to-PCE inter-process navigation (including opening a Function Block). That is distinct from the three unused HPI menu commands.
- The HPIProjectInfo reference was already removed from the Communications.PCE project because none of its current C# source uses that API. The retained DLL relationship is a binary dependency question, not a remaining source-level HPI command.

## Validation limits

- Source-file edits were re-fetched and checked on branch `feacture/newGBT`.
- GitHub Actions was triggered for the change; the runs were queued at the time of this audit. No successful build or runtime smoke test is claimed.
