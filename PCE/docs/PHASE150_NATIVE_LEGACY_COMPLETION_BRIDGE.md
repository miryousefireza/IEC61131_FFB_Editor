# Phase 150 — Use the legacy grammar completion engine in the native ST/IL editor

## Change

- `NativeTextualEditorAdapter` now implements `ITextualCompletionContext`.
- The adapter owns one `AutoComplete` instance per textual editor document. This preserves the completion engine's per-editor handler state and prevents one open document from borrowing another document's caret/context.
- Completion requests from `CodeEditorView` are routed through `LegacyAutoCompleteProvider` to the existing `AutoComplete.Parse(BodyContainer, line, column, currentWord)` overload.
- The adapter supplies the active `BodyTextual`, current VariableManager, BlockDepository, one-based caret coordinates, current word, and the completion buffer.
- Removed the former adapter-local completion provider that generated only a limited set of suggestions.

## Preserved ownership

The existing grammar/parser and completion-generation logic remain in `PCE_1`. The native editor is a UI surface; it does not replace the IEC parser, type system, function/function-block depositories, or POU model.

## Validation

- The Modern .NET Framework 4.8 workflow for commit `c10d49c` completed successfully.
- The Legacy PCE workflow for the same commit was still running when this phase note was written. Its result must be checked separately.
- No claim is made here that the full Syncfusion dependency has been removed or that the native main shell is integrated.
