# Real Application Integration — Progress

## Slice completed: legacy project tree ingestion

The native .NET Framework 4.8 host now reads two layers of the legacy project format:

1. The `.prj` XML container: project type, version metadata, default pin spacing, and the presence of `GlobalVariableManager`.
2. The project-specific `PCE/<project-name>.tree` file (falling back to the first `.tree` file in `PCE`): the actual nested `tree-nodes/tree-node` hierarchy, captions, node types, and GUIDs.

The project descriptor also extracts the names of persisted global variables from `GlobalVariableManager` XML and enumerates the top-level PCE data files. The Project Explorer displays the parsed legacy engineering hierarchy and a separate PCE data-files branch. Supported text/XML files can be opened from that branch.

The `.tree` parser ignores the legacy DTD declaration and disables external XML resolution. This is a read-only ingestion path; it does not deserialize legacy node classes, instantiate FBD/Ladder/SFC graph objects, or write back to project files.

## Slice completed: legacy POU source-file resolution (Phase 74)

The native project descriptor now follows the actual legacy FFB library layout from `Configs.FfbLibraryPath`: `<project>/PCE/Library/Flexible Function Blocks`. It resolves supported POU unit nodes (`ST-unit`, `IL-unit`, `FBD-unit`, `SFC-unit`, `Ladder-unit`, `External-unit`, and `ExternalFBD-unit`) to their `.pou` payload files, including nested `ffb-folder` paths. The Project Explorer marks each POU node as source-found or source-missing and exposes the resolved path as a tooltip. Project validation reports resolved/missing POU payload counts.

Path resolution is constrained to the legacy FFB root; malformed or traversal-style tree captions are ignored and reported instead of being allowed to escape the project directory. The payloads are only indexed, not deserialized: legacy `.pou` files may be compressed and require the original `PouBase.LoadPouFrom`/compression/versioning lifecycle. No claim is made that ST/IL bodies, FBD graphs, or the compiler are connected yet.

See `PHASE74_LEGACY_POU_SOURCE_RESOLUTION.md`.

## Slice completed: read-only ST/IL extraction from legacy POU files (Phase 75)

Double-clicking a resolved ST-unit or IL-unit now opens a read-only native preview of its body text. `LegacyPouSourceDocument` reads bounded-size plain XML `.pou` files with DTD/external resolution disabled, follows the legacy `body`/`ParentBody` direct-child `ST`/`IL` structure, and preserves the stored body text. It explicitly rejects malformed, compressed/encrypted, ambiguous, and graphical/SFC payloads rather than treating them as editable text. The Project Explorer retains the original POU node and resolved path. See `PHASE75_READ_ONLY_LEGACY_ST_IL_POU_PREVIEW.md`.

This is source extraction only. It does not instantiate `PouBase`, `BodyST`/`BodyIL`, `VariableManager`, version/undo state, `BlockDepository`, parser/compiler, or debugger. The native preview is read-only until a complete legacy session and serialization adapter exists.

## Next integration boundary

The next substantial step is to load each legacy tree-node type through the corresponding legacy node factory and deserialize its POU/diagram payload into the original engineering model. That code currently depends on the old `XmlTreeView`, `MainManager`, and editor lifecycle, so it cannot safely be called from the modern host without isolating those services first. Compiler/build integration remains separate and is not represented as complete.

## Validation status

- Source-level inspection confirms the legacy project loader uses `PCE/<name>.Tree` and then `ProjectExplorer.OpenProject(treeFile)`; this slice reads that same project-specific tree file.
- The included `Resources/NEWLoad/NewProject.tree` fixture conforms to the expected `tree-nodes` root and nested `tree-node` elements.
- XML parser behavior was checked against the included tree fixture with external DTD resolution disabled.
- A Windows/MSBuild compile and GUI execution have not been performed in this environment.

## Slice completed: IEC identifier-context validation (Phase 71)

The shared IEC 61131 lexical scanner now distinguishes a valid identifier run from a contiguous run that merely contains identifier characters. Both completion-prefix extraction and identifier-range lookup require the first character to be a letter or underscore, matching the scanner's identifier-start rule. This prevents numeric literals and digit-leading text from being offered as identifiers while retaining digits within valid names. See `PHASE71_IDENTIFIER_START_VALIDATION.md` for the regression matrix.



## Slice completed: native editor selection and metadata routing (Phase 73)

The native editor now replaces the full identifier range on completion, fixing a previously undeclared completion-range variable, and supports selection-aware multi-line Tab/Shift+Tab indentation with selection remapping. The project explorer's `.xml`, `.tree`, `.project`, and `.pce` file types now reach the existing size-limited read-only metadata preview instead of the unsupported-file path. See `PHASE73_NATIVE_EDITOR_SELECTION_AND_COMPLETION_FIXES.md`.

This remains a UI/editor hardening slice only. It does not bridge the legacy project model or compiler, and Windows/.NET Framework 4.8 build validation is still pending.

## Slice completed: native ST/IL POU preview surface (Phase 76)

The read-only POU preview now uses the same native `CodeEditorView` as ordinary ST/IL documents instead of a plain `RichTextBox`. It displays the correct ST/IL language in the status bar and gains the editor's syntax coloring, line-number gutter, caret status, zoom, and navigation while remaining read-only. This does not change the serialization or legacy-model boundary: no `PouBase`/`VariableManager` hydration or POU save path is claimed. See `PHASE76_NATIVE_ST_IL_POU_PREVIEW_EDITOR.md`.


## Phase 77 — POU persisted interface inspection
- Extended native read-only ST/IL POU inspection to report persisted POU UID/display name, recognized interface variable-section counts, action count, and transition count.
- Implemented against the actual legacy serialization contract: `PouBase.GetXml`, `VariableManagerBase.StoreTo/LoadFrom`, and `VarCollection.LoadFrom`.
- This remains XML structure inspection; no `PouBase` or `VariableManager` objects are created and no legacy global/session state is touched.
- Static assertions and project XML parsing passed. A real .NET Framework build/GUI test remains outstanding.


## Phase 78 — compressed POU preview support

The native read-only ST/IL POU preview now falls back to the same `ZetaCompressionLibrary.CompressionHelper.DecompressXmlDocumentAndReturnBytes` method used by the legacy POU loader when ordinary XML parsing fails. The Modern project references the existing `PCE_DLL/ZetaCompressionLibrary.dll` with copy-local enabled. Decompressed content is parsed in memory only; payloads over 32 MB are rejected after the legacy helper returns (the helper materializes a full byte array); input remains limited to 16 MB and secure XML reader settings remain enabled. Encrypted POU payloads are still unsupported, and no legacy engineering model objects are constructed. See `PHASE78_COMPRESSED_POU_READ_ONLY_PREVIEW.md`.

## Phase 79 — POU interface variable inventory

The read-only POU preview now exposes the persisted variable declarations (section, name, derived type, and any serialized initial-value text) in the native Output pane. This remains XML inspection only: no legacy `VariableManager` lifecycle or compiler state is created. See `PHASE79_POU_INTERFACE_VARIABLE_INSPECTION.md`.

## Phase 82 — Legacy variable type decoding

The read-only POU variable inspector now follows the actual persisted serializer shape `type/dataType/baseType/<actual type>`. It reports derived names, elementary IEC type element names, array dimensions and element types, and summary labels for structure, enum, subrange, and pointer declarations. This corrects the previous direct-child lookup, which missed the serialized wrapper and returned empty type names. The change remains XML-only: it does not instantiate legacy type, POU, variable-manager, or global session objects, and it does not modify project files. Static source checks were performed; a Windows/.NET Framework build and comparison against representative real POU fixtures remain outstanding.
