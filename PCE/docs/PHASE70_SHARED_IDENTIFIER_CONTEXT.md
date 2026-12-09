# Phase 70 — Shared identifier context for IEC 61131-3 editors

## Changes

- Extended `Iec61131LexicalScanner` with a safe, editor-independent identifier-prefix helper.
- Added `TryGetIdentifierRange` to locate the complete identifier at a source offset.
- Replaced the native editor's private backward character loop in completion requests with the shared helper.
- Kept the caret offset zero-based and clamped the prefix helper to the valid source range, including empty documents and selections at either edge.

## Migration value

The native completion UI no longer owns its own identifier-boundary algorithm. The shared language layer now supplies both lexical spans and caret-to-identifier context, which is a prerequisite for moving legacy completion away from editor-vendor token APIs. This phase does not yet remove the Syncfusion `EditControl` base class or references.

## Validation

- Static source checks confirm the completion path calls `GetIdentifierPrefix`.
- Boundary cases covered by source-level checks: null/empty source, negative caret, caret beyond document end, caret at start/end, and identifier ranges at token edges.
- Project XML and ZIP integrity are checked in the phase packaging step.
- A .NET Framework 4.8 build and WinForms runtime test were not available in this environment.
