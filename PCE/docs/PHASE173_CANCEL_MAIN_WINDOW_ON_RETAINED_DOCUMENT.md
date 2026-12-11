# Increment 173 — Cancel main-window shutdown when a native document remains open

## Finding

`MainFormNew_FormClosing` invoked `DoMainPageClosing`, but ignored the boolean result already exposed by `NativeDocumentHost.CloseAllDocuments()`. If any embedded Page canceled its `FormClosing`, the document host correctly retained that Page, yet the main window continued closing and subsequently disposed the host. This diverged from the legacy MDI parent-close contract.

The shutdown path also suspended document-layout persistence before closing documents. When a child canceled or a close handler threw, the application remained usable but persistence stayed suspended.

## Changes

- `DoMainPageClosing` now returns `bool` and reports success only when the native host closes every document.
- `MainFormNew_FormClosing` sets `e.Cancel = true` when that operation reports an incomplete close.
- On cancellation or exception, the shutdown path resumes layout persistence and saves the surviving document layout, then keeps the main window open.
- Successful shutdown retains the existing persistence suspension so the pre-close layout snapshot is not overwritten by teardown events.
- Extended `Test-NativeMdiLifecycleContract.ps1` to assert the close-cancellation bridge, persistence recovery, and surviving-layout save.

## Validation

- Re-fetched MainFormNew, DesktopManager, and the lifecycle guard from the feature branch.
- Confirmed the source-level assertions match the new boolean shutdown contract, both failure recovery paths, and the existing `ResumeDocumentLayoutPersistence` implementation.
- Existing native-host regression coverage verifies that `CloseAllDocuments()` returns false and retains canceled documents; the lifecycle guard now verifies that MainFormNew propagates that result to `FormClosing`.
- Windows PowerShell execution, the 90-test Modern regression executable, and both Windows CI builds are still required; none is claimed as passing here.
