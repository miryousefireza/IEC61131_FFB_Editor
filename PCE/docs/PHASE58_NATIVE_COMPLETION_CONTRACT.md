# Phase 58 — Native editor semantic-completion contract

## Change

Added `EditorCompletionItem`, a small vendor-independent completion DTO, and
`CodeEditorView.SetCompletionItems(...)`.

The native editor now supports two explicit modes:

- `null`: retain the existing built-in ST/IL template suggestions.
- An empty collection: show no suggestions (the semantic engine has no valid
  candidates at the current caret position).
- A populated collection: show only the supplied semantic suggestions, filtered
  against the identifier prefix. Selecting an item inserts its `InsertText`, while
  `DisplayText` and `Description` are used for presentation.

The DTO carries an optional `ImageKey` as semantic metadata without introducing
any Syncfusion image or UI types.

## Migration purpose

This creates a narrow target contract for mapping the legacy `ContextChoiceItem`
results into the native editor. It avoids making the native editor depend on
`Syncfusion.Windows.Forms.Edit` or on the legacy `CodeEditor` class.

## Deliberate limitation

The legacy `AutoComplete` engine is **not yet connected** to `PCE.Modern`.
`PCE.Modern` still has no reference to the legacy engineering model/compiler, and
there is no adapter translating the legacy project context into
`EditorCompletionItem`. Until that bridge exists, the built-in templates remain the
active fallback in normal use. This phase does not remove any Syncfusion dependency.

## Validation

Static checks verified the DTO fields, null/empty/populated modes, prefix filtering,
insert-text behavior, LINQ import, and project XML. A Windows/.NET Framework 4.8
build and interactive UI test were not available in this environment.
