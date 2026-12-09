# Phase 79 — Read-only POU interface variable inspection

## Scope

Extend the native POU preview from section counts to a read-only declaration inventory. The preview now extracts each persisted variable's section, name, declared derived type, and an initial-value display when one is stored in the XML.

## Compatibility and safety

- Extraction follows the legacy serializer's persisted shape: variable entries are children named `variable`; names are stored in the `name` attribute; declared types are stored under `type/derived` in the `name` attribute; optional initial values are stored under `initialValue`.
- No `PouBase`, `VariableManager`, `VarCollection`, parser, global depository, undo manager, or compiler objects are instantiated.
- The POU file remains read-only. The preview does not normalize or rewrite XML.
- The native Output pane lists the extracted declarations after the interface summary.
- The initial-value display is a best-effort textual representation of persisted XML, not an evaluated IEC value.

## Validation

Static checks cover project XML well-formedness, C# source structure, presence of the new extraction paths, and the unchanged read-only boundary. A .NET Framework build and Windows GUI test still require a Windows machine with the .NET Framework 4.8 Developer Pack and Visual Studio Build Tools; those tests are not claimed here.
