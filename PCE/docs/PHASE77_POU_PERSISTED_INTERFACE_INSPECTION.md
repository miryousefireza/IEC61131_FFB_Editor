# Phase 77 — Read-only POU interface and structure inspection

## Scope

The native host now reports the persisted structure of a plain XML legacy `.pou` alongside its read-only ST/IL source preview. This is an inspection layer only; it does not instantiate `PouBase`, `VariableManager`, parsers, depositories, undo/redo state, or compiler services.

## Legacy format findings

The legacy `PouBase.GetXml()` stores the POU root attributes and writes the variable interface as a direct `<interface>` child. `VariableManagerBase.StoreTo()` writes the return type and variable-section elements under that interface. `VariableManagerBase.LoadFrom()` recognizes these sections: `LOCALVARS`, `TEMPVARS`, `INPUTVARS`, `OUTPUTVARS`, `INPUTEVENTVARS`, `OUTPUTEVENTVARS`, `INOUTVARS`, `EXTERNVARS`, `MODBUSVARS`, `DATAVARS`, `GLOBALVARS`, `ACCESSVARS`, `FBINSTANCEVARS`, and `FUNCTIONBOCKVARS`; each variable collection reads direct `<variable>` children.

`PouBase.LoadFrom()` separately restores actions, transitions, and body data. It also performs stateful operations involving the function-block depository and variable manager, which is why the native host does not call it yet.

## Implemented

- Read root `uid` and `fullDisplayName` attributes.
- Count direct `<variable>` entries in the recognized persisted interface sections.
- Count action and transition entries from their direct containers.
- Report the interface section counts and aggregate structure in the output pane and tab tooltip.
- Preserve the existing secure XML reader settings and 16 MB limit.
- Keep ST/IL preview read-only and do not save changes to `.pou` files.

## Limitations

Counts are structural counts from the persisted XML, not semantic validation of variable definitions. They do not resolve derived types, validate duplicate identifiers, compute effective variable classes, or construct the legacy `VariableManager`. Compressed/encrypted POU payloads remain unsupported by this native read-only reader.

## Validation

Static source assertions and project XML parsing passed. A real .NET Framework 4.8 build and GUI test were not run in this environment.
