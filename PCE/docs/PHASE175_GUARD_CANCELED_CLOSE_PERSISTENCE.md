# Increment 175 — Verify persistence recovery on canceled child close

- Tightened `Test-NativeMdiLifecycleContract.ps1` to verify the complete canceled-child branch, not merely the presence of the recovery calls elsewhere in the shutdown method.
- The guard now requires the failed `CloseAllDocuments()` condition to resume document-layout persistence, save the surviving layout, and return `false` before the parent close is canceled.
- No production code or runtime behavior changed.

**Validation:** the new regular expression was checked against the current `DoMainPageClosing` source block. Windows PowerShell execution and CI remain pending.
