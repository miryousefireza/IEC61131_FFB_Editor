# Phase 118 — Validate referenced POU source documents

- Added a project-level POU source validator that visits each unique existing POU path referenced by the legacy engineering tree.
- Plain XML ST/IL documents are counted as editable; successfully decoded compressed POU documents are counted separately as read-only.
- Invalid, unsupported, oversized, or unreadable POU files are isolated as validation issues rather than aborting the whole project report. Missing paths remain the responsibility of the existing project descriptor checks.
- Integrated the result into the modern application's Validate Active Project report and clarified that this remains a structural/source-document check, not an IEC compile or code-generation build.
- Added regression coverage for duplicate paths, missing paths, valid ST source, and an invalid POU file. The modern test executable now contains 22 registered regression checks.
- Validation: source inspection and `git diff --check`. A .NET Framework build/test run was not available in the current environment.
