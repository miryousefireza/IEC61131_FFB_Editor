# Phase 21 — Deduplicate Syncfusion.Core reference

## Change

Removed the second `Syncfusion.Core` reference entry from `PCE_1.csproj`. The project already references the same case-insensitive assembly identity as `syncfusion.core` with an explicit HintPath to the legacy Syncfusion installation. The duplicate entry had no independent HintPath or distinct assembly identity.

The `Syncfusion.Core` license entry in `licenses.licx` and the binding redirect in `app.config` were intentionally retained: they serve licensing/runtime metadata and are not duplicate project-reference declarations.

## Validation

- Project XML parses successfully.
- Exactly one `syncfusion.core` project reference remains in `PCE_1.csproj`.
- The main project now has six Syncfusion reference entries instead of seven.
- This does not remove the Syncfusion runtime dependency. Active Syncfusion editor and shell/docking APIs still require the remaining assemblies.
- No build was run because the current environment does not include the Windows/.NET Framework build toolchain.
