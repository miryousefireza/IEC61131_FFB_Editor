# Increment 169 — Repair MainFormNew lifecycle guard regexes

## Finding

A source audit of `Test-MainFormNew-DesignerEventBindings.ps1` found that a subset of PowerShell single-quoted regular-expression strings had been double-escaped. In PowerShell single-quoted strings, backslashes are literal; the doubled forms therefore searched for literal backslashes instead of regex whitespace, grouping, and punctuation tokens. The same over-escaping appeared in a few `Join-Path` arguments.

The guard also searched for an obsolete two-argument `DesktopManager.RemovePage` signature, while the current implementation is `RemovePage(Page page, bool save, bool closeHostedChild)`.

## Changes

- Normalized doubled backslashes to single regex/path separators throughout the guard.
- Updated the RemovePage method boundary to the current three-argument signature.
- Kept the cleanup assertions intact: optional UndoManager handling, listener detachment, Page event detachment, Body/Page unlinking, collection removal, hosted-child close isolation, and Page disposal.
- No production C# code or runtime behavior changed.

## Validation

- Re-fetched the updated guard and confirmed there are no remaining doubled-backslash sequences.
- Re-fetched `DesktopManager.cs` and confirmed the current RemovePage signature and the cleanup sequence targeted by the guard.
- Re-fetched `EditorPageCollection.cs` and confirmed the membership guard, editor cleanup/disposal, editor-reference clearing, and base collection removal.
- Windows PowerShell execution and the Windows CI workflows are still required; source inspection alone does not establish that the guard executes successfully.
