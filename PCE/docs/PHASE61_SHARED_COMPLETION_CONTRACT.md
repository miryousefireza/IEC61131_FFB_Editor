# Phase 61 — Shared completion contract and legacy adapter

## Changes
- Added `PCE.Completion.Contracts`, a small .NET Framework 4.8 class library shared by the legacy PCE project and `PCE.Modern`.
- Moved the native editor completion request/item DTOs into the shared assembly and introduced `IEditorCompletionProvider`.
- Updated `CodeEditorView` to consume the interface rather than a private delegate type.
- Added `LegacyAutoCompleteProvider`, which adapts the existing grammar-driven `AutoComplete` engine and its `ContextChoiceItem` buffer to the shared contract.
- The legacy grammar/parser and suggestion-generation logic were not rewritten.

## Integration boundary
The adapter can now be assigned to `CodeEditorView.SetCompletionProvider` by a host that has access to the legacy session and a valid `BodyContainer` factory. The standalone `PCE.Modern` host still does not construct or own those legacy model objects, so this change establishes a real binary contract and adapter, but does not falsely claim that the standalone host is already wired to the engineering session.

## Syncfusion status
No Syncfusion reference was removed in this phase. `CodeEditor` still inherits `Syncfusion.Windows.Forms.Edit.EditControl`; docking and other UI consumers remain. Removing those references before migrating the actual consumers would break the legacy project.

## Validation
- Static source checks confirm both projects reference the shared contracts project.
- Checked that the new contract contains no WinForms or Syncfusion references.
- Checked that modern editor uses the shared provider interface and the legacy adapter maps completion items.
- XML project files and solution structure parsed successfully.
- No .NET/Visual Studio compiler is available in this environment; compile/runtime validation remains outstanding.
