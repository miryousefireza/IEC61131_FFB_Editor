# Phase 1 — Increment 90: Revalidated Syncfusion production boundary

## Objective
Re-inspect the latest source and establish the active Syncfusion dependency boundary without deleting vendor references prematurely.

## Result
Two independent active production consumers remain and must be migrated separately before Syncfusion assemblies can be removed.

### A. MainFormNew — Syncfusion Tools

\`PCE/Main/Migrate/MainFormNew.cs\` remains the live shell adapter and imports \`Syncfusion.Windows.Forms.Tools\`. Active \`TabbedMDIManager\` responsibilities include:

- attach/detach from the MDI container;
- document enumeration and active-child coordination;
- horizontal/vertical document group creation and group-state restore;
- close-button, middle-click close, dropdown and context-menu behavior;
- close-all and shutdown snapshots;
- theme/style assignment for tab renderers and popup menus.

The source also manipulates the legacy \`mainFrameBarManager1\` to coordinate MDI changes.

The native \`MenuStrip\` and seven native \`ToolStrip\` instances already exist, but the generated designer still creates XPMenus \`MainFrameBarManager\`, bars, \`BarItem\` and \`ParentBarItem\` objects. The old bars are hidden at runtime, not removed. \`MainFormNew.cs\` still references legacy BarItems to mirror enabled/visible state and hides legacy bars using Syncfusion \`BarStyle\`. The native menu surface is therefore not yet independent of XPMenus.

The former Syncfusion \`DockingManager\` component is absent from the current \`MainFormNew.Designer.cs\` path; native tool panes are hosted by \`NativeDockPanelHost\`. This only closes the docking-manager subtask.

### B. CodeEditor — Syncfusion Edit

\`PCE/FFB/ST_IL/Editor/CodeEditor.cs\` still declares:

\`\`\`csharp
public class CodeEditor : EditControl, ITextualEditor, ITextualCompletionContext, IPrintable
\`\`\`

It imports Syncfusion Edit namespaces and calls vendor APIs during construction, including \`Configurator.Open\`, \`KeyBindingProcessor.LoadBindingsFromXML\`, \`ApplyConfiguration\`, \`Configurator.GetLanguage\`, and \`TransferFocusOnTab\`. It also relies on editor-specific event arguments, controller interfaces, printing, folding, completion, and editing behavior. The newer \`CodeEditorView\` and vendor-neutral ST/IL configuration snapshot model do not yet prove compatibility with this legacy surface.

### C. Dependency metadata

Six direct Syncfusion references remain in \`PCE/PCE_1.csproj\`:

- \`syncfusion.core\`
- \`syncfusion.edit.windows\`
- \`syncfusion.shared.base\`
- \`syncfusion.shared.windows\`
- \`syncfusion.tools.base\`
- \`syncfusion.tools.windows\`

Also present: four Syncfusion binding redirects in \`PCE/app.config\`, one Syncfusion licensing entry in \`PCE/licenses.licx\`, SyncFusion installer metadata in \`PCE/PkgsDef.xml\`, and vendor DLLs/XML documentation under \`PCE_DLL\`.

These are downstream artifacts, not safe cleanup targets while the two production consumers remain.

## Recommended sequence

1. Complete and Windows-test native document-group host parity against every \`IMdiWindowLayoutHost\` operation used by the live shell.
2. Replace \`TabbedMDIManager\` in \`MainFormNew\` while preserving Form identity, group operations, close cancellation, shutdown and persistence.
3. Remove XPMenus construction and command-state mirroring only after every live command is owned by the native command catalog and verified.
4. Separately migrate \`CodeEditor\` configuration, lexing, folding, completion/context choice, key bindings/chords, body synchronization, diagnostics/breakpoints, printing and lifecycle.
5. Re-scan source, designer, resources, generated files and runtime configuration. Only then remove project references, redirects, license entry, installer metadata, DLLs and XML docs.

## Validation and limits

- Source scan and dependency inventory were performed against the Increment 90 Library archive.
- Confirmed \`MainFormNew\` imports Syncfusion Tools and calls \`TabbedMDIManager\` APIs.
- The designer contains 168 textual \`XPMenus\` occurrences and 46 textual \`TabbedMDIManager\`/field occurrences; these are raw token counts, not unique API counts.
- Confirmed \`CodeEditor\` inherits Syncfusion \`EditControl\`.
- Confirmed six direct project references, four redirects, licensing and installer metadata.
- No .NET SDK, MSBuild, Mono or PowerShell executable is available in this environment; C# build, Modern tests, Windows Forms runtime checks and Guards were not run.
- No production source or Syncfusion dependency was removed in Increment 90.

## Gate

Phase 1 remains incomplete. The immediate blockers are the live MDI/XPMenus shell and legacy Syncfusion EditControl. Do not remove Syncfusion references, DLLs, licensing, redirects or installer metadata until both tracks are migrated and validated on Windows.
