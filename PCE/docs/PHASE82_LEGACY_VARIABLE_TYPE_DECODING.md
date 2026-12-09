# Phase 82 — Legacy variable type decoding

## Problem

The read-only inspector previously looked for `<derived>` directly below `<type>`. The legacy serializer writes a wrapper structure: `type/dataType/baseType/<actual type>`. The previous lookup therefore missed elementary and derived declarations and could leave the displayed type empty.

## Change

`LegacyPouSourceDocument.ReadVariableType` now follows the persisted wrapper. The type description handles:

- derived type names;
- elementary types serialized as element names (for example BOOL, INT, REAL);
- arrays, including dimensions and recursively described element type;
- summary labels for structures, enums, subranges, and pointers.

## Safety boundary

This remains read-only XML inspection. It does not construct legacy `DataType`, `BaseType`, `TypeManager`, `PouBase`, or `VariableManager` instances. It does not write to project or POU files.

## Validation

The source change was checked against the serializer shape established from the legacy implementation. Static checks and archive integrity checks were performed in the development workspace. A Windows/.NET Framework 4.8 build and comparison against representative real POU fixtures are still required; this phase does not claim those tests passed.
