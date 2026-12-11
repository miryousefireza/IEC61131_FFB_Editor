# Phase 175 — Preserve empty native document groups after the final tab closes

## Finding

A split group is a persistent part of the user's workspace layout, not merely a container that exists while it has tabs. Closing the final document in a group must not silently collapse that group: users may switch to it, open another document there, and retain the intended split topology.

## Change and regression coverage

- Add a Windows Forms regression that creates a split group, moves a document into it, closes that group's final document, and verifies the group remains present and activatable.
- Verify that the retained empty group can accept a newly opened document and becomes active for that document.
- Raise the Modern regression harness and its source-contract guard from 89 to 90 registered tests.
- Keep the implementation unchanged: the current model already preserves empty groups, and the host rebuilds its visual tree from that model. This increment makes that lifecycle contract explicit and executable.

## Scope

This does not change `MainFormNew` production activation, the Legacy MDI fallback, split topology, or the document-close cancellation contract.

## Validation

- Source regression and source guard are committed on `feacture/newGBT`.
- Windows Forms runtime and .NET Framework CI results must still be checked. No runtime test or build success is claimed until the corresponding workflow completes successfully.
