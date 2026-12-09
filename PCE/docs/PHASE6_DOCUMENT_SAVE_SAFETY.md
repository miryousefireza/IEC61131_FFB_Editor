# Phase 6 — Safer ST/IL document persistence

## Implemented

- The native editor remembers the source file encoding detected by `StreamReader` (including BOM-based UTF-8/UTF-16 variants) and reuses it on save.
- The editor detects the file's newline convention (CRLF, LF, or CR) and writes using that convention instead of silently normalizing line endings.
- Saves are staged to a uniquely named temporary file in the destination directory, then replace the original file. This reduces the chance of truncating a source file if writing fails.
- Save As restores the previous document path if the write fails.
- A `Save All` command (`Ctrl+Shift+S`) saves every modified document and stops on cancellation or the first error, leaving unsaved documents marked dirty.

## Scope and limitations

These changes apply only to `PCE.Modern`'s native ST/IL document host. They do not connect the editor to the legacy IEC parser/compiler, and do not make the legacy PCE application Syncfusion-free. The editor still uses a RichTextBox surface; this is not feature parity with the Syncfusion EditControl.

## Verification

Source-level checks confirm the .NET Framework 4.8 project declaration, encoding/newline preservation logic, temporary-file replacement, Save All menu and handler, and the existing unsaved-changes prompt. The environment does not provide MSBuild or a .NET compiler, so this phase has not been compiled or run in Visual Studio 2019. Windows integration testing is still required, especially for `File.Replace` behavior on the target filesystem and for round-tripping legacy code pages.
