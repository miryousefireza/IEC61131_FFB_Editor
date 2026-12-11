# Increment 176 — Repair the Syncfusion inventory helper

## Findings

The standalone `Find-SyncfusionUsage.ps1` helper stored its result list in `$matches` and then used PowerShell's `-match` operator. PowerShell variable names are case-insensitive, so the operator's automatic `$Matches` hashtable overwrote the result list; the next `.Add()` call could no longer append a finding.

The helper and the Legacy boundary guard also passed a two-character single-quoted backslash string to `String.TrimStart`, where an explicit `char[]` is the unambiguous contract.

## Changes

- Renamed the inventory result list to `$syncfusionMatches`, avoiding collision with automatic `$Matches`.
- Changed path trimming to pass an explicit `char[]` containing backslash and slash characters.
- Extended `Test-LegacySyncfusionBoundary.ps1` to guard the inventory helper against reintroducing either defect.
- No production C# code or runtime behavior changed.

## Validation

- Re-fetched the helper and boundary guard from the feature branch.
- Confirmed the helper no longer references `$matches` and uses the explicit character array for path trimming.
- Confirmed the Legacy boundary guard checks both conditions before reporting success.
- Windows PowerShell execution and both Windows CI builds are still required; source inspection is not a passing test result.
