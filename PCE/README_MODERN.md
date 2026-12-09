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
- ST/IL POU source editing: double-clicking a resolved POU node opens the existing body in the native editor. Plain-XML POU files support guarded body-only save with identity/interface preservation, external-change detection and atomic replacement; compressed POU files remain read-only. The reader enforces input/decompressed size limits and disables DTD/external XML resolution.
- POU editing does not hydrate `PouBase`, `BodyST`/`BodyIL`, `VariableManager`, version/undo state, depository, parser/compiler or debugger. A full legacy session adapter and compiler integration remain pending.

- Legacy ST/IL POU documents use the native syntax-aware editor surface (line numbers, syntax coloring, diagnostics markers, caret/zoom status). Only the persisted ST/IL body is editable; POU identity, interface variables, actions and transitions remain unchanged.

- Read-only legacy POU preview reports persisted interface variable counts, action/transition counts, UID and display name; this is not a loaded engineering model.


### Legacy POU preview format support

The native ST/IL editor can edit the existing body in plain-XML `.pou` files. Saving preserves the other persisted POU XML sections, checks for external file changes, and atomically replaces the original file. POU identity and interface metadata are not editable in this slice. Zeta-compressed POU files remain read-only; preview requires the matching legacy decompression DLL to be deployed, and compressed write-back is not implemented. Encrypted payloads and full `PouBase`/compiler session loading remain outside the current native-host scope.

### POU interface inspection and project validation

The native view of plain or Zeta-compressed ST/IL `.pou` files lists persisted interface variable declarations in the Output pane. This is a read-only XML inspection of section/name/type/serialized initial value; it does not instantiate the legacy POU or variable-management runtime. The Validate Project command also checks every unique existing POU source referenced by the engineering tree, reports valid plain-XML ST/IL sources, decoded compressed read-only sources, and unreadable/unsupported POU files separately. This remains source-document validation, not IEC parsing, compilation or code generation.
