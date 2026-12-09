# PCE Modern — .NET Framework 4.8 WinForms migration host

The `PCE.Modern` host targets **.NET Framework 4.8** and uses native Windows Forms controls. Visual Studio 2019 (16.11) is suitable; Visual Studio 2022 also works. The legacy PCE projects remain available alongside this migration host.

## Requirements

1. Windows 10/11.
2. Visual Studio 2019 16.11 or Visual Studio 2022.
3. In Visual Studio Installer, install **.NET desktop development**.
4. Install the **.NET Framework 4.8 Developer Pack / Targeting Pack** if it is not already present.

Open `PCE.Modern.sln`, set `PCE.Modern` as the startup project, then build and run. The project is SDK-style but targets `net48`; it does not require the .NET 8 SDK.

## Implemented in this migration host
- Native shell window layout persistence (window bounds/maximized state, Project Explorer visibility/width, Output visibility; per-user XML under LocalAppData).

- Native WinForms shell with menu, toolbar, project explorer, tabbed documents, output pane and status bar.
- Open, edit, save and Save As for ST/IL and text source files.
- Unsaved-change prompts and multi-document tabs.
- ST/IL syntax colouring, line numbers, identifier-range-aware completion insertion, selection-aware multi-line Tab/Shift+Tab indentation, find, undo/redo and breakpoint gutter with line-aware marker remapping when source lines are inserted or deleted.
- Size-limited read-only previews for project XML/tree metadata files.
- Per-monitor V2 DPI awareness via the application manifest.
- No Syncfusion package or assembly references in `PCE.Modern`.

## Migration boundary — important

This host is a UI migration slice, **not yet a complete replacement for the legacy PCE engineering application**. The original IEC project/session model, compiler/build pipeline, FBD graph editor and serializer, toolbox, property panels, device communications and full language services have not yet been ported or connected. The Build command reports this limitation rather than claiming a successful IEC build.

The original `PCE_1.csproj` and its legacy dependencies remain available for reference. Do not remove legacy projects or Syncfusion source dependencies until their replacements are implemented and regression-tested.

The ST/IL editor colourizer uses a forward lexical scanner for nested block comments, line comments, quoted strings, keywords, and common numeric literal forms; this is not a full IEC parser or compiler.

## Latest integration slice

- Legacy POU source-file resolution: native project-tree nodes are mapped to `.pou` payload paths under the legacy `PCE/Library/Flexible Function Blocks` layout; existence and missing payloads are surfaced.
- Read-only ST/IL POU body preview: double-clicking a resolved ST/IL unit extracts the direct body text from plain XML `.pou` files. The reader has a 16 MB limit and disables DTD/external XML resolution; compressed/encrypted and graphical/SFC payloads are rejected explicitly.
- POU source previews are not editable and do not hydrate `PouBase`, `BodyST`/`BodyIL`, `VariableManager`, version/undo state, depository, parser/compiler or debugger. A real legacy session adapter and safe serializer remain pending.

- Legacy ST/IL POU previews now use the native syntax-aware editor surface (line numbers, syntax coloring, caret/zoom status) while remaining explicitly read-only; they are not yet connected to the legacy engineering object model or serializer.

- Read-only legacy POU preview reports persisted interface variable counts, action/transition counts, UID and display name; this is not a loaded engineering model.


### Legacy POU preview format support

The read-only ST/IL preview supports ordinary XML `.pou` files and the Zeta-compressed XML format used by the legacy project optimizer. Decompression is in-memory only; payloads over 32 MB are rejected after the legacy helper materializes the expanded byte array. Encrypted payloads and full `PouBase`/compiler session loading remain outside the current native-host scope.

### Read-only POU interface inspection

The native preview of plain or Zeta-compressed ST/IL `.pou` files also lists persisted interface variable declarations in the Output pane. This is a read-only XML inspection of section/name/type/serialized initial value; it does not instantiate the legacy POU or variable-management runtime.
