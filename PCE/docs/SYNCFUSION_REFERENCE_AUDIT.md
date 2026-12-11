# Historical Syncfusion dependency audit (superseded)

> **Historical snapshot — superseded for current branch status.** The reference counts and active-consumer list below describe an earlier archive, not the current `feacture/newGBT` source tree. Use `PCE/BuildTools/Syncfusion-UI-Migration.md` (Current audited snapshot, Increment 161, and subsequent increments) for current status. Historical findings are retained for traceability.


## Current verified state

- `PCE_1.csproj` contains **6 direct Syncfusion assembly references**: `syncfusion.core`, `syncfusion.edit.windows`, `syncfusion.shared.base`, `syncfusion.shared.windows`, `syncfusion.tools.base`, and `syncfusion.tools.windows`.
- The six corresponding `HintPath` targets are not present in this archive. A normalized scan of every `HintPath` in `PCE_1.csproj` found exactly six unresolved paths; all six are the Syncfusion DLLs.
- The supplied `PCE_DLL` directory is present and contains the other referenced binary dependencies checked by this scan. The older statement that `PCE_DLL` was absent and 54 references were missing is stale and must not be used.
- Four active C# files contain Syncfusion namespace/type references: `FFB/ST_IL/Editor/CodeEditor.cs`, `Main/Migrate/MainFormNew.cs`, `Main/Migrate/MainFormNew.Designer.cs`, and `Main/Migrate/MainManager.cs`.
- `FFB/ST_IL/AutoComplete.cs` and `FFB/ST_IL/Editor/ContextChoiceItem.cs` no longer contain direct Syncfusion references in this snapshot.
- `Main/Migrate/CodeEditorBaseSyncSamp.cs` is not present in this snapshot and is not counted as a consumer.

## Remaining active source consumers

1. **ST/IL editor — `CodeEditor.cs`:** derives from Syncfusion `EditControl`; native replacement must preserve buffer/document behavior, selection/caret, formatting, completion integration, breakpoints/bookmarks, undo/redo, and parser/debugger interactions.
2. **Main shell — `MainFormNew.cs` and its Designer:** uses Syncfusion docking, tabbed MDI, XPMenus, and AppState serialization. The replacement must preserve window lifecycle, commands, menu state, and layout persistence.
3. **Command coordinator — `MainManager.cs`:** retains Syncfusion shell/serialization integration and coordinates the legacy window system.

## Remaining non-source metadata

- `licenses.licx` contains a Syncfusion licensing entry.
- `app.config` contains Syncfusion binding redirects.
- `PkgsDef.xml` contains legacy SyncFusion package registration metadata.
- The separate `ControlLibrary/PCETreeListView/APIs/APIsWatch.csproj` contains a `Syncfusion.Core` reference. It must be handled if that project remains in the maintained build graph.

## Safe migration order

1. Port `CodeEditor` behind the existing editor contracts and validate all parser, completion, undo/redo, breakpoint, and debugger call sites.
2. Replace `MainFormNew` docking/MDI/menu/layout behavior and migrate `MainManager` command coordination as one coherent shell change.
3. Verify whether `APIsWatch` is part of a maintained build/deployment path; migrate or retire its reference deliberately.
4. Only after source scans are clean, remove the six main-project references, licensing entry, binding redirects, and package metadata.
5. Build and regression-test on Windows with Visual Studio 2019 and .NET Framework 4.8.

## Validation limits

This is a static inventory, not a successful build. This environment has no `MSBuild`, `dotnet`, `csc`, `mcs`, or Mono. No GitHub commit is claimed; the repository connector returned an internal error and direct GitHub network access was unavailable, so a branch head could not be verified safely.


## Phase 62 update
The unused `Syncfusion.Core` reference and embedded license entry were removed from `ControlLibrary/PCETreeListView/APIs/APIsWatch.csproj`. Its source files have no Syncfusion API usage. This does not affect the active Syncfusion dependencies in the main PCE application. See `PHASE62_REMOVE_UNUSED_SYNCFUSION_FROM_INTEROP_PROJECT.md`.
