# Phase 144 — Decode POU XML using the detected source encoding

## CI finding

After correcting the test fixtures and declaration preservation, the UTF-16 BOM, Windows-1252, and BOM-less UTF-16 tests passed. UTF-32 LE/BE BOM and BOM-less UTF-32 tests still failed because `ParseXml` passed the raw byte stream directly to `XmlReader`.

## Fix

- `ParseXml` now detects the source encoding first, decodes the bytes through a `StreamReader` with BOM detection enabled, and passes the decoded text to `XmlReader`.
- This uses the same encoding detection logic already used for save/round-trip preservation, including UTF-32 byte-order detection.

## Validation

A new CI run must confirm the UTF-32 cases and the complete 23-test POU/editor suite.
