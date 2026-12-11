# Increment 172 — Repair native document-host and modern guard matching

## Findings

A repository-wide review of the PowerShell build guards found three source-level issues:

- `Test-NativeDocumentHostContract.ps1` contained a doubled-backslash regular expression for the `INativeDocumentPageHost` group-operation contract. In a PowerShell single-quoted string this reaches .NET Regex as a literal-backslash sequence, so the intended whitespace and multiline matching was not performed.
- The same guard correctly counted 90 registered regression tests and checked for `/90`, but two diagnostic messages incorrectly described the total as 89.
- `Test-NoSyncfusionInModern.ps1` passed a project-relative path with doubled separators to `Join-Path`; it now uses ordinary single Windows path separators.

## Changes

- Corrected the interface-contract regex while preserving the explicit group-creation and adjacent-group-movement checks.
- Corrected both regression-count diagnostics to report 90.
- Normalized the MainForm path passed to `Join-Path`.
- No production C# code, test cases, or runtime behavior changed.

## Validation

- Re-fetched the updated scripts and current host/project sources from the feature branch.
- Confirmed the corrected interface regex matches the current `INativeDocumentPageHost` declaration and all six group-operation members.
- Confirmed the native-host and toolbar project-reference regexes match the current project file.
- Confirmed the Modern runner has 90 registered `Run(...)` calls and the guard's count assertions/messages consistently use 90.
- Scanned all PCE BuildTools PowerShell scripts for doubled-backslash whitespace regexes. Remaining doubled backslashes are intentional regex escapes for literal Windows path separators or the slash/backslash character class.
- Windows PowerShell execution and Windows CI are still required; source inspection is not a passing build/test result.
