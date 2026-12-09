# Phase 78 — Compressed legacy POU read-only preview

## Scope

The native ST/IL POU preview now recognizes the same Zeta-compressed XML representation handled by the legacy `PouBase.LoadPouFrom` path. It first attempts to parse the file as ordinary XML. If that fails, it calls `CompressionHelper.DecompressXmlDocumentAndReturnBytes(filePath)` from the existing `ZetaCompressionLibrary` dependency and parses the returned bytes in memory.

## Safety

- The original `.pou` file is never rewritten.
- Decompressed bytes are held in memory only.
- The compressed/plain input remains limited to 16 MB.
- Decompressed payloads larger than 32 MB are rejected before XML parsing. The legacy helper returns a complete `byte[]`, so this is a post-decompression size check rather than a hard cap on the helper's temporary allocation.
- XML DTD processing remains prohibited and `XmlResolver` remains disabled.
- The preview still requires a `pou` XML root and a single ST or IL body.
- Encrypted payloads are not decrypted by this native preview. Legacy encryption is a separate AES path and is intentionally not guessed or reimplemented here.
- `PouBase`, `VariableManager`, parser, depository, undo/redo, and compiler state are still not instantiated.

## Dependency

`PCE.Modern.csproj` now references the repository's existing `PCE_DLL/ZetaCompressionLibrary.dll` with `Private=true`, so the assembly is copied beside the Modern executable at build time. No Syncfusion dependency was added.

## Validation

- Confirmed the legacy source calls the same `CompressionHelper.DecompressXmlDocumentAndReturnBytes` API for optimized `.pou` files and as a decompression fallback.
- Confirmed `PCE_DLL/ZetaCompressionLibrary.dll` exists in the source archive.
- Parsed `PCE.Modern.csproj` as XML and checked the reference path resolves within the repository.
- Static source assertions verified the plain-XML-first path, post-decompression size rejection, secure XML settings, and absence of writes to the source file.
- A real .NET Framework 4.8 build and runtime test were not possible in this environment.
