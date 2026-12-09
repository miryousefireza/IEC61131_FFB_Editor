# Phase 63 — Completion caret-position bridge

## Change

- Added an explicit-position overload to `AutoComplete.Parse`.
- Preserved the original overload; it delegates using the legacy editor's current caret and word.
- Updated `LegacyAutoCompleteProvider` to pass the native request's line, column, and prefix to the parser.
- Added a null-request guard.

## Scope and remaining integration requirement

This fixes the caret-position mismatch at the parser boundary. The provider still uses an `AutoComplete` instance whose `ITextualCompletionContext` supplies the active `Body`, `Buffer`, `BlockDepository`, and `VariableManager`. Therefore, a provider must be created per document/session and its completion context must refer to the same model being edited. This change does not yet connect the standalone `PCE.Modern` host to the legacy project/session lifecycle and does not remove Syncfusion from the legacy editor.

## Validation

Static checks verify that the old API remains available, the new overload accepts explicit coordinates, and the provider forwards request coordinates. Project XML and archive integrity are checked. A Visual Studio/.NET Framework build and interactive parser test are not available in this environment.
