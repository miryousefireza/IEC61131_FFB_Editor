# Increment 171 — Guard against reintroducing doubled PowerShell backslashes

- Added a self-check to Test-MainFormNew-DesignerEventBindings.ps1 that reads its own source and rejects any doubled consecutive backslash characters.
- The check builds the two-character token from character code 92, so the guard does not contain the very sequence it is checking for.
- This protects PowerShell single-quoted regex literals and relative Join-Path strings from the over-escaping defect corrected in Increment 169.
- No production C# code or runtime behavior changed.

**Validation:** source-level inspection confirms the self-check is placed before the other guard assertions and the current script contains no doubled-backslash sequence. Actual Windows PowerShell execution and CI are still required.
