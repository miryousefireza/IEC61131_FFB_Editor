# Phase 146 — Decode UTF-32 bytes explicitly before XML parsing

## CI finding

The Phase 145 run confirmed the Modern solution still builds, and UTF-16/Windows-1252 cases pass. UTF-32 cases still failed after using `StreamReader`; its BOM auto-detection path did not reliably preserve the UTF-32 byte order in this pipeline.

## Fix

- Added a single `DecodeBytes` helper that strips only a matching encoding preamble and decodes with the exact encoding selected by `DetectSourceEncoding`.
- XML parsing now feeds the decoded text to `XmlReader` through `StringReader`.
- Declaration capture and restoration use the same explicit decoder, avoiding a second, potentially conflicting BOM-detection pass.

## Validation

The next Modern CI run must confirm UTF-32 LE/BE with and without BOM, alongside the full POU/editor suite.
