# Phase 177 — Keep native document commands out of the legacy MDI manager

## Change

- When the native document host is active, `DetachFromMdiContainer` no longer forwards to the legacy `TabbedMDIManager`; the native host owns the original Page Forms inside the MDI client workspace.
- `AttachToMdiContainer` now restores the native workspace to the front instead of reattaching the Syncfusion manager.
- When the native host is absent, both operations continue to use the legacy adapter unchanged.

## Scope

- No changes to Page close prompts, model registration, split topology, persistence, or editor logic.
- The legacy adapter remains available as the fallback and Syncfusion is not yet removed from project references or deployment.
- MDI cascade/tile commands are unchanged and remain a separate compatibility item before production activation.

## Validation

- The lifecycle source guard verifies native ownership and the retained legacy fallback.
- Windows runtime validation remains required for MDI client layering, floating/detach interactions, and all document lifecycle scenarios.
