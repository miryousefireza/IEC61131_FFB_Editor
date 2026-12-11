# Historical Syncfusion dependency inventory (superseded)

> **Historical snapshot — superseded for current branch status.** This inventory describes an earlier Library archive and must not be read as the present state of `feacture/newGBT`. For the current audited state, see `PCE/BuildTools/Syncfusion-UI-Migration.md` (Current audited snapshot, Increment 161, and subsequent increments). The historical findings below are retained for traceability.


The current Library archive contains the `PCE_DLL` directory. A path-normalized scan of `PCE_1.csproj` found that all referenced `HintPath` files are present except the six Syncfusion DLLs below. This corrects the older audit that incorrectly reported the whole `PCE_DLL` directory missing.

## Main project references still present

- `syncfusion.core`
- `syncfusion.edit.windows`
- `syncfusion.shared.base`
- `syncfusion.shared.windows`
- `syncfusion.tools.base`
- `syncfusion.tools.windows`

The current C# consumers are `FFB/ST_IL/Editor/CodeEditor.cs`, `Main/Migrate/MainFormNew.cs`, `Main/Migrate/MainFormNew.Designer.cs`, and `Main/Migrate/MainManager.cs`. The editor uses Syncfusion `EditControl`; the shell uses docking, tabbed MDI, XPMenus, and state serialization.

`AutoComplete.cs`, `ContextChoiceItem.cs`, and `CodeEditorBaseSyncSamp.cs` are not active Syncfusion consumers in this archive: the first two have already been decoupled from direct Syncfusion interfaces, and the sample file is absent.

## Additional metadata

- `licenses.licx` still contains a Syncfusion licensing entry.
- `app.config` still contains Syncfusion binding redirects.
- `PkgsDef.xml` still contains package registration metadata.
- The separate `ControlLibrary/PCETreeListView/APIs/APIsWatch.csproj` currently has only framework references and no Syncfusion reference; it is not a current Syncfusion project-reference blocker.

## Migration status

`PCE.Modern` is a separate native WinForms host targeting .NET Framework 4.8. It has no Syncfusion assembly reference, but it is not yet connected to the legacy project/session model, compiler, FBD/Ladder/SFC editors, or debugger. It cannot yet replace the legacy application.

Do not delete the six remaining references until the four active C# consumers and the separate API project have been migrated or explicitly removed from the maintained build graph. Windows/VS2019 regression testing remains required.
