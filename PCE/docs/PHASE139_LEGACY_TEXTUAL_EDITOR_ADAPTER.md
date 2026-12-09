# Phase 139 — Connect the native editor to the legacy textual editor contract

## Changes

- Added `NativeTextualEditorAdapter` in the legacy PCE assembly. It implements `ITextualEditor` and `IPrintable`, and hosts the reusable `CodeEditorView`.
- Switched `BodyTextual.GetPage`, `BodyST`, and `BodyIL` to create/reuse the adapter instead of constructing the Syncfusion `CodeEditor`.
- Kept the legacy `BodyTextual` model, parser/compiler entry point, version/undo manager, save/reload operations, and debugger programming locations as the source of truth.
- Mapped editor edits to `TextualEditorAction`; mapped current/inactive execution lines, breakpoints, diagnostics, clipboard operations, navigation, completion items, and print preview.
- Added native editor APIs for setting breakpoints and protecting selected lines. ST declaration/footer lines are protected as they were in the legacy editor.
- Added the NativeEditor project reference and solution registration to the legacy `PCE_1` application.

## Compatibility scope

- ST/IL text continues to be stored by the existing `BodyTextual`/POU model and compiled through `BodyTextual.Compile`.
- Completion suggestions include IEC keywords, current VariableManager variables, and available function blocks.
- Breakpoint locations continue to use `TextualProgrammingLocation` and the existing `DebuggerDesignEngine`.
- The old Syncfusion `CodeEditor.cs` remains in the project as unused legacy source for now; this phase does not remove its assembly references or the Syncfusion docking/menu consumers.

## Validation

- Project XML, project references, solution registration/configurations, and source factory wiring were checked statically.
- The adapter's implemented members were checked against `IEditor`, `IUndoable`, `ICompilable`, `ITextualEditor`, and `IPrintable`.
- A .NET Framework/MSBuild build and runtime debugger/undo/print tests were not run in this environment. The GitHub Actions workflow should provide the modern-solution build result after this push; it does not compile the full legacy `PCE_1` application.
