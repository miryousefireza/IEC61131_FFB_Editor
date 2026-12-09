# Phase 66 - Decouple textual diagnostics from Janus view items

## Changes

- Added `ITextualEditor.ApplyDiagnostic(ErrorElementBase)` to the textual editor contract.
- The legacy `CodeEditor` now applies diagnostic underlines through the domain error model. Its existing `ApplyErrorItemUnderLine(JanusViewItem)` method remains as a compatibility adapter for the legacy error-list refresh path.
- Replaced `DesktopManager.CodeEditorApply(Body, JanusViewItem)` with `ApplyTextualDiagnostic(Body, ErrorElementBase)`. The desktop manager now targets `ITextualEditor` and no longer needs a Janus view-item or concrete `CodeEditor` cast for this operation.
- `MainManager.AddErrorItemToView` passes the original `ErrorElementBase` to the desktop manager. Janus remains responsible for rendering the error-list row only.

## Correctness note

`MakeErrorJanusViewItem` stores the `ErrorElementBase` directly in `JanusViewItem.Tag`. The previous `CodeEditor.ApplyErrorItemUnderLine` implementation only accepted `OccurErrorArgs` from `Tag`, so the normal error-list creation path could skip underlining. The new adapter accepts both the domain error directly and the older `OccurErrorArgs` wrapper, preserving compatibility while fixing the ordinary path.

## Scope and remaining work

- Diagnostic decoration now crosses the editor boundary as a domain model, not a third-party UI row.
- The legacy `CodeEditor` still uses Syncfusion for text rendering, parse coordinates, formatting, and underlines. This phase does not remove those dependencies.
- The legacy error list remains Janus-based; only its coupling to the textual editor has been reduced.
- The native editor is not yet connected to the legacy compiler/error pipeline.

## Validation

Static checks confirm the interface declaration and implementation, the new desktop-manager route, and removal of the old Janus-based desktop-manager method. ZIP integrity and project XML are checked. No Visual Studio/.NET Framework 4.8 compilation or interactive debugger test was available.
