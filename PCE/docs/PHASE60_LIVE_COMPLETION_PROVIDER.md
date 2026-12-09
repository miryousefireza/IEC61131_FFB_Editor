# Phase 60 — Live completion provider contract

## What changed

- Added `EditorCompletionRequest`, an immutable per-request snapshot containing the full source text, identifier prefix, one-based caret line/column, and current line text.
- Added `CodeEditorView.SetCompletionProvider`, allowing each editor document to supply a callback that is invoked at the moment completion is requested.
- `ShowCompletions` now prioritizes the live provider, then the existing semantic snapshot, then built-in templates.
- A provider that returns `null` or an empty sequence intentionally yields no suggestions; it does not silently fall back to generic templates.
- Results are prefix-filtered and duplicate insertion texts are collapsed. Provider exceptions are surfaced in the completion menu instead of crashing the editor.

## Important limitation

This phase adds a real invocation point but does not connect it to the legacy `AutoComplete`/`BodyContainer`/`VariableManager` model. `PCE.Modern` remains a separate executable and currently has no project-session adapter. The legacy completion engine also expects a `Body` and project services, so constructing a correct adapter requires an explicit shared session boundary; fabricating one here would produce misleading suggestions or unsafe coupling.

## Validation

- Source-level checks: provider precedence, request coordinates, explicit-empty behavior, duplicate filtering, and exception handling.
- Project XML and archive integrity checked.
- No .NET Framework 4.8 compiler/runtime is installed in this environment; Visual Studio build and interactive WinForms testing were not performed.
