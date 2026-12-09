# Phase 73 — Native editor selection, completion, and metadata-open fixes

## Changes

### Completion insertion range

`CodeEditorView.ShowCompletions` previously referenced `wordStart` without declaring it. This was a compile-blocking defect. The completion request now computes the prefix start and, when the caret is inside or immediately after a valid identifier, uses the shared lexical scanner to select the complete identifier range for replacement. This prevents completion from leaving an old identifier suffix behind when invoked with the caret in the middle of a name.

### Multi-line indentation

`Tab` and `Shift+Tab` now indent/unindent every line touched by a non-empty selection. The editor applies line edits bottom-up and remaps both selection endpoints against the edits, preserving the selected source range. A single-line Tab still inserts four spaces at the caret; Shift+Tab unindents the current line when there is no selection. Unindent removes up to four leading spaces, or one leading tab.

### Metadata preview routing

`.xml`, `.tree`, `.project`, and `.pce` files are now classified as read-only metadata previews. The existing `ProjectMetadata` branch in `OpenDocument` was unreachable because these extensions were previously classified as unsupported. The preview remains size-limited and read-only; no metadata is rewritten.

## Scope and non-claims

- No legacy compiler, project/session model, FBD/Ladder/SFC editor, or debugger was integrated in this phase.
- No Syncfusion reference or vendor binary was removed.
- The native editor remains based on WinForms `RichTextBox`; this is not feature parity with Syncfusion EditControl.
- A Windows/.NET Framework 4.8 build and GUI regression test could not be run in this environment (no `dotnet`, `msbuild`, or C# compiler is installed). The previous undefined completion variable is fixed in source, but build success is not claimed.

## Manual regression checks for VS2019 / Windows

1. Open an ST/IL file and invoke Ctrl+Space with the caret at the end of an identifier; choose a suggestion and confirm the complete identifier is replaced.
2. Repeat with the caret in the middle of an identifier; confirm the suffix is not duplicated.
3. Select text spanning multiple lines, press Tab, and confirm each touched line receives four spaces while the selection remains on the same source text.
4. Repeat with Shift+Tab for lines containing four spaces, fewer than four spaces, a tab, and no indentation.
5. Open `.xml` and `.tree` files from the project explorer; confirm they open read-only and large files over 2 MB are rejected from preview.
6. Save and reopen ST/IL files using LF, CRLF, UTF-8, and BOM-marked encodings to confirm the existing save-preservation behavior remains intact.
