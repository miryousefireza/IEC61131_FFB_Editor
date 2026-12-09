# Phase 125 — Debugger marker mapping extraction and regression coverage

## Changes

- Extracted the source-line mapping logic from `CodeEditorView` into the reusable `DebugMarkerLineMapper` helper.
- Corrected line splitting so CRLF, LF, and CR are treated as actual line separators. The previous implementation passed escaped backslash sequences to `string.Split`, which did not split ordinary Windows or Unix source text.
- Kept the existing mapping policy: unchanged prefix lines retain their positions; unchanged suffix lines move by the line-count delta; markers in a middle block are retained only when that block's line count is unchanged; markers in resized middle blocks are discarded as ambiguous.
- Added regression coverage for mixed line endings, inserted and appended lines, removed lines, equal-sized replacement, suffix movement, and invalid one-based line numbers.

## Validation

- Reviewed the extracted helper and call site for consistent one-based line numbering.
- Verified project XML and source brace balance with static checks.
- Added seven executable regression assertions to `PCE.Modern.Tests` (23 total test cases in the console test harness).
- A .NET build/test run was not possible in this environment because the .NET Framework/MSBuild toolchain is unavailable.
- This phase does not remove Syncfusion or connect `PCE.Modern` to the legacy compiler/debugger model.
