# Phase 32 — Preserve breakpoint locations while editing

## Changes

- The native ST/IL editor now remaps gutter breakpoints when lines are inserted or deleted.
- Breakpoints in an unchanged prefix retain their line numbers. Breakpoints in an unchanged suffix move with the suffix.
- When the edited middle region changes its line count, breakpoints inside that ambiguous region are cleared rather than silently pointing at unrelated code.
- Breakpoint-change notifications are raised when remapping changes the set, and the gutter is repainted immediately.
- Updated the PCE project README to describe the current .NET Framework 4.8 native host and the remaining Syncfusion/compiler migration boundary.

## Validation

- Source-level checks cover the remapping algorithm and its call site.
- Project XML and ZIP integrity are checked for the phase archive.
- A Windows/.NET Framework 4.8 compile and interactive editor test are not available in this environment; this phase is not build-verified.

## Behavior note

Breakpoint positions are line-based, not bound to parsed IEC symbols. If the user edits the exact line containing a breakpoint while changing the number of lines in that edited region, the breakpoint is intentionally removed because its intended statement cannot be inferred safely.
