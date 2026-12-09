# Phase 57 — AutoComplete multi-document isolation

## Change

`FFB/ST_IL/AutoComplete.cs` previously stored executable completion handlers in a static `Hashtable`. Those handlers were instance delegates bound to the first `AutoComplete` object created. Because each `CodeEditor` owns its own `AutoComplete`, later editor instances could execute handlers against the first editor's context and populate or clear the wrong completion buffer.

The implementation now separates two concerns:

- `nonTerminalTokens` remains static metadata for the parser. Its keys are the recognized non-terminal names; the parser uses `ContainsKey` to decide whether a grammar action is handled specially.
- `nonTerminalActions` is an instance-level table. Each `AutoComplete` creates its own delegates, bound to its own editor context.
- The non-expected token list is initialized once and remains private to `AutoComplete`.
- The constructor rejects a null completion context explicitly.

## Compatibility and scope

- The public `AutoComplete.NonTerminalTokens` property remains available to the parser and keeps the same recognized keys.
- The completion generation methods, parser interaction, symbol names, and candidate construction logic are unchanged.
- This is a targeted correctness fix; it does not remove Syncfusion or connect the Native host to the legacy compiler/editor model.

## Validation

- Confirmed the only external use of `NonTerminalTokens` is a `ContainsKey` check in `LALRParser`; no consumer depends on the old delegate values.
- Confirmed each instance initializes its own handler table and `addExpected` dispatches through that table.
- Confirmed the five handler keys match the original implementation.
- Project XML and archive integrity checks are performed for the delivered snapshot.
- A .NET Framework 4.8 build and multi-window UI test were not run in this environment because Visual Studio/MSBuild/.NET Framework build tools are unavailable.

## Remaining work

The principal Syncfusion dependency remains the legacy `CodeEditor : Syncfusion.Windows.Forms.Edit.EditControl` and its large surface of vendor-specific editor APIs. Removing that dependency safely still requires a staged replacement of the editor control and its UI integration, followed by a Windows build and regression testing.
