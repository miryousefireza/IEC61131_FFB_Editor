# Phase 174 — Preserve user-adjusted native split ratios on resize

## Finding

`NativeDocumentHost.BuildNode` originally attached a `SizeChanged` callback that captured the immutable ratio from the initial layout snapshot. `OnSplitterMoved` updated the model after a user moved the splitter, but the callback still reapplied the captured old ratio on a later window resize.

## Change

- Keep the current split ratio alongside the split's two group identities in `SplitGroupPair`.
- Initialize that value from the layout snapshot when the split control is created.
- Update the pair's ratio when the user moves the splitter, while continuing to update `DocumentGroupLayoutModel`.
- Apply the pair's current ratio on subsequent size changes instead of the stale snapshot value.
- Add a Windows Forms regression: start at 35%, move the splitter to approximately 65%, resize the host, and assert that the rendered ratio remains aligned with the model.
- Increase the Modern regression harness and its source guard from 88 to 89 tests.

## Scope

This changes only split-ratio synchronization inside the isolated native host. It does not activate the native host in `MainFormNew` and does not change the Legacy MDI route.

## Validation

- Source, regression test, and source guard are committed on `feacture/newGBT`.
- Windows Forms runtime and .NET Framework CI results are still required. No runtime test or build success is claimed here.
