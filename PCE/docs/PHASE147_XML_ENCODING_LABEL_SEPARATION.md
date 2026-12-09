# Phase 147 — Separate XML character decoding from the source-byte encoding label

## CI finding

The Phase 146 run still failed only on UTF-32. The source bytes were decoded explicitly, but `XmlReader` continued to process the XML declaration's `encoding="utf-32"` label while consuming an already-decoded .NET string.

## Fix

- Before parsing the decoded character stream, remove only the XML declaration's `encoding` attribute.
- Preserve the original declaration encoding separately in `sourceDeclarationEncoding`.
- Restore that exact encoding label and original byte encoding when saving the POU.

This separates two distinct concerns: decoding the source bytes correctly, and retaining the original encoding metadata for round-trip serialization.

## Validation

The next CI run must confirm the UTF-32 LE/BE BOM and BOM-less tests and the complete 23-test suite.
