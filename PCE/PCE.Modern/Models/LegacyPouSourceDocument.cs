using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using System.Xml;
using System.Xml.Linq;
using System.Text;
using DXS.PCE.Completion.Contracts;

namespace DXS.PCE.Modern.Models
{
    /// <summary>
    /// Extracts ST/IL source from a legacy .pou XML file and safely persists edits to
    /// plain XML documents. It deliberately does not instantiate PouBase or claim that
    /// the engineering model, variables, parser state, or compiler session has been loaded.
    /// </summary>
    internal sealed class LegacyPouSourceDocument : IPouSourceDocument
    {
        private XDocument? xmlDocument;
        private XElement? bodyElement;
        private byte[]? originalFileHash;
        private bool isCompressed;
        private Encoding sourceEncoding = new UTF8Encoding(false);
        private bool hadByteOrderMark;
        private string? sourceDeclarationEncoding;

        public bool CanEdit => !isCompressed;
        public bool IsCompressed => isCompressed;
        public string FilePath { get; private set; } = string.Empty;
        public string PouName { get; private set; } = string.Empty;
        public string PouType { get; private set; } = string.Empty;
        public string Language { get; private set; } = string.Empty;
        public string BodyContent { get; private set; } = string.Empty;
        public string SourceText { get; private set; } = string.Empty;
        public string UniqueId { get; private set; } = string.Empty;
        public string FullDisplayName { get; private set; } = string.Empty;
        public int VariableCount { get; private set; }
        public IReadOnlyList<LegacyPouVariable> Variables { get; private set; } = Array.Empty<LegacyPouVariable>();
        public int ActionCount { get; private set; }
        public int TransitionCount { get; private set; }
        public string InterfaceSummary { get; private set; } = string.Empty;
        public string StructureSummary { get; private set; } = string.Empty;

        public static LegacyPouSourceDocument Load(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("A POU source file path is required.", nameof(filePath));
            var fullPath = Path.GetFullPath(filePath);
            if (!File.Exists(fullPath))
                throw new FileNotFoundException("The legacy POU source file does not exist.", fullPath);

            var info = new FileInfo(fullPath);
            if (info.Length == 0)
                throw new InvalidDataException("The legacy POU file is empty.");
            if (info.Length > 16L * 1024 * 1024)
                throw new InvalidDataException("The POU file is larger than the 16 MB compressed/plain input limit.");

            var settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
                // Comments outside the ST/IL node are part of the original project
                // document and must survive a body-only edit/save round trip.
                IgnoreComments = false,
                IgnoreWhitespace = false,
                CloseInput = true
            };

            XDocument document;
            byte[] payload = File.ReadAllBytes(fullPath);
            var compressed = false;
            var hasBom = HasByteOrderMark(payload);
            Encoding encoding = DetectSourceEncoding(payload);
            try
            {
                document = ParseXml(payload, settings);
            }
            catch (Exception plainXmlException) when (plainXmlException is XmlException || plainXmlException is InvalidOperationException)
            {
                compressed = true;
                // The Legacy loader uses this exact ZetaCompressionLibrary helper when
                // project-file optimization is enabled (and as a fallback otherwise).
                // Decompress into memory only; never rewrite the user's .pou file.
                try
                {
                    payload = DecompressWithLegacyLibrary(fullPath);
                    if (payload == null || payload.Length == 0)
                        throw new InvalidDataException("The decompressor returned an empty POU payload.");
                    if (payload.Length > 32L * 1024 * 1024)
                        throw new InvalidDataException("The decompressed POU exceeds the 32 MB read-only preview limit.");
                    document = ParseXml(payload, settings);
                }
                catch (Exception decompressionException)
                {
                    throw new InvalidDataException(
                        "The POU is neither readable plain XML nor a supported Zeta-compressed XML document. Encrypted or malformed POU files cannot be previewed.",
                        new AggregateException(plainXmlException, decompressionException));
                }
            }

            var declarationEncoding = ReadDeclaredEncoding(payload, encoding);
            if (string.IsNullOrWhiteSpace(declarationEncoding) && document.Declaration != null)
                declarationEncoding = document.Declaration.Encoding;

            var root = document.Root;
            if (root == null || !string.Equals(root.Name.LocalName, "pou", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("The decoded payload is not a legacy POU XML document (expected a pou root element).");

            var name = AttributeValue(root, "name");
            var type = AttributeValue(root, "pouType");
            var uniqueId = AttributeValue(root, "uid");
            var fullDisplayName = AttributeValue(root, "fullDisplayName");
            if (string.IsNullOrWhiteSpace(name))
                name = Path.GetFileNameWithoutExtension(fullPath);

            // POUBase.LoadFrom restores the interface, actions, transitions and body
            // as separate model components. Report their persisted structure without
            // invoking that stateful loader or constructing VariableManager objects.
            var interfaceNode = root.Elements().FirstOrDefault(element =>
                string.Equals(element.Name.LocalName, "interface", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(element.Name.LocalName, "category", StringComparison.OrdinalIgnoreCase));
            var variableSections = interfaceNode == null
                ? Enumerable.Empty<XElement>()
                : interfaceNode.Elements().Where(element => IsVariableSection(element.Name.LocalName));
            var variableRecords = variableSections
                .SelectMany(section => section.Elements().Where(element =>
                    string.Equals(element.Name.LocalName, "variable", StringComparison.OrdinalIgnoreCase))
                    .Select(element => new LegacyPouVariable(
                        section.Name.LocalName,
                        AttributeValue(element, "name"),
                        ReadVariableType(element),
                        ReadInitialValue(element))))
                .ToList();
            var variableCount = variableRecords.Count;
            var interfaceSummary = interfaceNode == null
                ? "Interface metadata: not present"
                : string.Join(", ", variableSections.Select(section =>
                    section.Name.LocalName + ": " + section.Elements().Count(element =>
                        string.Equals(element.Name.LocalName, "variable", StringComparison.OrdinalIgnoreCase))));
            if (interfaceNode != null && string.IsNullOrWhiteSpace(interfaceSummary))
                interfaceSummary = "Interface metadata: present (no recognized variable sections)";

            var actionsNode = root.Elements().FirstOrDefault(element =>
                string.Equals(element.Name.LocalName, "actions", StringComparison.OrdinalIgnoreCase));
            var transitionsNode = root.Elements().FirstOrDefault(element =>
                string.Equals(element.Name.LocalName, "transitions", StringComparison.OrdinalIgnoreCase));
            var actionCount = actionsNode == null ? 0 : actionsNode.Elements().Count();
            var transitionCount = transitionsNode == null ? 0 : transitionsNode.Elements().Count();

            var bodyContainers = root.Elements().Where(element =>
                string.Equals(element.Name.LocalName, "body", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(element.Name.LocalName, "parentbody", StringComparison.OrdinalIgnoreCase)).ToList();
            var candidates = bodyContainers
                .SelectMany(container => container.Elements())
                .Where(element =>
                    string.Equals(element.Name.LocalName, "ST", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(element.Name.LocalName, "IL", StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (candidates.Count == 0)
                throw new InvalidDataException("The POU does not contain a supported ST or IL body. Graphical and SFC bodies are not opened as text.");
            if (candidates.Count > 1)
                throw new InvalidDataException("The POU contains more than one textual body node; automatic selection would be ambiguous.");

            var body = candidates[0];
            var language = body.Name.LocalName.ToUpperInvariant();
            var bodyContent = body.Value ?? string.Empty;
            var source = bodyContent;

            // Mirror BodyTextual.Text for a normal BodyST: the legacy editor/parser
            // receives the synthesized POU declaration and END_ wrapper as well as
            // the stored ST body. BodyIL.Text is the raw stored IL text.
            if (language == "ST")
            {
                var header = type;
                if (string.IsNullOrEmpty(header))
                    header = "FUNCTION_BLOCK";
                else if (string.Equals(header, "FunctionBlock", StringComparison.Ordinal))
                    header = "FUNCTION_BLOCK";
                source = header + " " + name + "\n" + bodyContent + "\nEND_" + header;
            }

            return new LegacyPouSourceDocument
            {
                FilePath = fullPath,
                xmlDocument = document,
                bodyElement = body,
                originalFileHash = ComputeHash(File.ReadAllBytes(fullPath)),
                isCompressed = compressed,
                sourceEncoding = encoding,
                hadByteOrderMark = hasBom,
                sourceDeclarationEncoding = declarationEncoding,
                PouName = name,
                PouType = type,
                Language = language,
                BodyContent = bodyContent,
                SourceText = source,
                UniqueId = uniqueId,
                FullDisplayName = fullDisplayName,
                VariableCount = variableCount,
                Variables = variableRecords,
                ActionCount = actionCount,
                TransitionCount = transitionCount,
                InterfaceSummary = interfaceSummary,
                StructureSummary = "Variables: " + variableCount + " · Actions: " + actionCount + " · Transitions: " + transitionCount
            };
        }

        /// <summary>
        /// Writes an edited ST/IL body back into the original plain-XML POU document.
        /// Compressed POUs remain read-only because the source archive does not contain
        /// the matching Zeta compressor API. The original file is protected against
        /// external modifications and replaced atomically after serialization succeeds.
        /// </summary>
        public void SaveSourceText(string sourceText)
        {
            if (!CanEdit)
                throw new InvalidOperationException("Compressed POU files are read-only until the matching legacy compression library is available.");
            if (string.IsNullOrWhiteSpace(FilePath) || xmlDocument == null || bodyElement == null)
                throw new InvalidOperationException("The POU document is not initialized for editing.");

            var expectedFileHash = originalFileHash;
            var currentBytes = File.ReadAllBytes(FilePath);
            if (expectedFileHash == null || !HashesEqual(expectedFileHash, ComputeHash(currentBytes)))
                throw new IOException("The POU file was modified outside this editor. Your edits were preserved; reopen the file before saving.");

            string bodyText;
            if (string.Equals(Language, "ST", StringComparison.OrdinalIgnoreCase))
                bodyText = ExtractStructuredTextBody(sourceText);
            else if (string.Equals(Language, "IL", StringComparison.OrdinalIgnoreCase))
                bodyText = sourceText ?? string.Empty;
            else
                throw new InvalidOperationException("Only ST and IL POU bodies can be saved by this editor.");

            var previousValue = bodyElement.Value;
            if (xmlDocument.Declaration != null && !string.IsNullOrWhiteSpace(sourceDeclarationEncoding))
                xmlDocument.Declaration.Encoding = sourceDeclarationEncoding;
            bodyElement.Value = bodyText;
            var directory = Path.GetDirectoryName(FilePath);
            if (string.IsNullOrEmpty(directory))
            {
                bodyElement.Value = previousValue;
                throw new IOException("The POU path has no parent directory.");
            }

            var temporaryPath = Path.Combine(directory, "." + Path.GetFileName(FilePath) + "." + Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                using (var stream = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                {
                    var settings = new XmlWriterSettings
                    {
                        Encoding = sourceEncoding,
                        Indent = false,
                        OmitXmlDeclaration = xmlDocument.Declaration == null,
                        NewLineHandling = NewLineHandling.None,
                        CloseOutput = false
                    };
                    using (var writer = XmlWriter.Create(stream, settings))
                        xmlDocument.Save(writer);
                }

                RestoreDeclaredEncoding(temporaryPath);
                if (!hadByteOrderMark)
                    RemoveUnexpectedPreamble(temporaryPath, sourceEncoding);

                ValidateSerializedDocument(temporaryPath, bodyText);

                // Recheck immediately before replacement to narrow the race window
                // between the initial load-time hash check and the atomic file swap.
                if (!HashesEqual(expectedFileHash, ComputeHash(File.ReadAllBytes(FilePath))))
                    throw new IOException("The POU file changed while the save was being prepared. The external version was not overwritten.");

                File.Replace(temporaryPath, FilePath, null, ignoreMetadataErrors: true);
                originalFileHash = ComputeHash(File.ReadAllBytes(FilePath));
                BodyContent = bodyText;
                SourceText = sourceText ?? string.Empty;
            }
            catch
            {
                bodyElement.Value = previousValue;
                throw;
            }
            finally
            {
                if (File.Exists(temporaryPath)) File.Delete(temporaryPath);
            }
        }

        private void ValidateSerializedDocument(string temporaryPath, string expectedBodyText)
        {
            var originalDocument = xmlDocument;
            if (originalDocument == null)
                throw new InvalidOperationException("The original POU XML document is no longer available for validation.");

            var settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
                IgnoreComments = false,
                IgnoreWhitespace = false,
                CloseInput = true
            };
            var serialized = ParseXml(File.ReadAllBytes(temporaryPath), settings);
            var root = serialized.Root;
            if (root == null || !string.Equals(root.Name.LocalName, "pou", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("The serialized POU failed its round-trip validation: the pou root element is missing.");

            var serializedName = AttributeValue(root, "name");
            var serializedType = AttributeValue(root, "pouType");
            var serializedUid = AttributeValue(root, "uid");
            if ((!string.IsNullOrEmpty(serializedName) && !string.Equals(serializedName, PouName, StringComparison.Ordinal)) ||
                !string.Equals(serializedType, PouType, StringComparison.Ordinal) ||
                !string.Equals(serializedUid, UniqueId, StringComparison.Ordinal))
                throw new InvalidDataException("The serialized POU failed round-trip validation: its identity metadata changed.");

            var bodyCandidates = root.Elements().Where(element =>
                string.Equals(element.Name.LocalName, "body", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(element.Name.LocalName, "parentbody", StringComparison.OrdinalIgnoreCase))
                .SelectMany(container => container.Elements())
                .Where(element => string.Equals(element.Name.LocalName, Language, StringComparison.OrdinalIgnoreCase))
                .ToList();
            if (bodyCandidates.Count != 1 || !string.Equals(bodyCandidates[0].Value ?? string.Empty, expectedBodyText, StringComparison.Ordinal))
                throw new InvalidDataException("The serialized POU failed round-trip validation: the edited body was not preserved exactly.");

            var originalComments = originalDocument.Nodes().OfType<XComment>()
                .Concat(originalDocument.DescendantNodes().OfType<XComment>())
                .Select(comment => comment.Value).OrderBy(value => value, StringComparer.Ordinal).ToArray();
            var serializedComments = serialized.Nodes().OfType<XComment>()
                .Concat(serialized.DescendantNodes().OfType<XComment>())
                .Select(comment => comment.Value).OrderBy(value => value, StringComparer.Ordinal).ToArray();
            if (!originalComments.SequenceEqual(serializedComments, StringComparer.Ordinal))
                throw new InvalidDataException("The serialized POU failed round-trip validation: XML comments were not preserved.");
        }

        private string ExtractStructuredTextBody(string sourceText)
        {
            var normalized = (sourceText ?? string.Empty).Replace("\r\n", "\n").Replace('\r', '\n');
            var firstBreak = normalized.IndexOf('\n');
            var lastBreak = normalized.LastIndexOf('\n');
            if (firstBreak < 0 || lastBreak <= firstBreak)
                throw new InvalidDataException("The ST source must retain its POU declaration and END_ wrapper lines.");

            var expectedHeader = GetStructuredTextHeader(PouType);
            var expectedDeclaration = expectedHeader + " " + PouName;
            var firstLine = normalized.Substring(0, firstBreak).Trim();
            var lastLine = normalized.Substring(lastBreak + 1).Trim();
            if (!string.Equals(firstLine, expectedDeclaration, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("The ST POU declaration must remain '" + expectedDeclaration + "'. Rename the POU through the project model, not in the source header.");
            if (!string.Equals(lastLine, "END_" + expectedHeader, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("The ST source must retain its matching END_" + expectedHeader + " wrapper.");

            return normalized.Substring(firstBreak + 1, lastBreak - firstBreak - 1);
        }

        private static string GetStructuredTextHeader(string pouType)
        {
            if (string.IsNullOrWhiteSpace(pouType) || string.Equals(pouType, "FunctionBlock", StringComparison.OrdinalIgnoreCase))
                return "FUNCTION_BLOCK";
            if (string.Equals(pouType, "Function", StringComparison.OrdinalIgnoreCase)) return "FUNCTION";
            if (string.Equals(pouType, "Program", StringComparison.OrdinalIgnoreCase)) return "PROGRAM";
            return pouType.ToUpperInvariant();
        }

        private static byte[] ComputeHash(byte[] content)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create()) return sha.ComputeHash(content);
        }

        private static bool HashesEqual(byte[] left, byte[] right)
        {
            if (left == null || right == null || left.Length != right.Length) return false;
            var difference = 0;
            for (var i = 0; i < left.Length; i++) difference |= left[i] ^ right[i];
            return difference == 0;
        }

        private static bool HasByteOrderMark(byte[] bytes)
        {
            return bytes.Length >= 2 && ((bytes[0] == 0xEF && bytes[1] == 0xBB && bytes.Length >= 3 && bytes[2] == 0xBF) ||
                (bytes[0] == 0xFF && bytes[1] == 0xFE) || (bytes[0] == 0xFE && bytes[1] == 0xFF) ||
                (bytes.Length >= 4 && bytes[0] == 0x00 && bytes[1] == 0x00 && bytes[2] == 0xFE && bytes[3] == 0xFF) ||
                (bytes.Length >= 4 && bytes[0] == 0xFF && bytes[1] == 0xFE && bytes[2] == 0x00 && bytes[3] == 0x00));
        }

        private static Encoding DetectSourceEncoding(byte[] bytes)
        {
            if (bytes.Length >= 4 && bytes[0] == 0x00 && bytes[1] == 0x00 && bytes[2] == 0xFE && bytes[3] == 0xFF) return new UTF32Encoding(true, true);
            if (bytes.Length >= 4 && bytes[0] == 0xFF && bytes[1] == 0xFE && bytes[2] == 0x00 && bytes[3] == 0x00) return new UTF32Encoding(false, true);
            if (bytes.Length >= 2 && bytes[0] == 0xFE && bytes[1] == 0xFF) return new UnicodeEncoding(true, true);
            if (bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xFE) return new UnicodeEncoding(false, true);
            if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF) return new UTF8Encoding(true);
            // XML's first four bytes identify UTF-16/UTF-32 even when no BOM is present.
            if (bytes.Length >= 4 && bytes[0] == 0x00 && bytes[1] == 0x3C && bytes[2] == 0x00 && bytes[3] == 0x3F) return new UnicodeEncoding(true, false);
            if (bytes.Length >= 4 && bytes[0] == 0x3C && bytes[1] == 0x00 && bytes[2] == 0x3F && bytes[3] == 0x00) return new UnicodeEncoding(false, false);
            if (bytes.Length >= 4 && bytes[0] == 0x00 && bytes[1] == 0x00 && bytes[2] == 0x00 && bytes[3] == 0x3C) return new UTF32Encoding(true, false);
            if (bytes.Length >= 4 && bytes[0] == 0x3C && bytes[1] == 0x00 && bytes[2] == 0x00 && bytes[3] == 0x00) return new UTF32Encoding(false, false);

            var prefix = Encoding.ASCII.GetString(bytes, 0, Math.Min(bytes.Length, 256));
            var match = System.Text.RegularExpressions.Regex.Match(prefix, "<\\?xml[^>]*encoding=[\"'](?<encoding>[^\"']+)[\"']", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (match.Success)
            {
                try { return Encoding.GetEncoding(match.Groups["encoding"].Value); }
                catch (ArgumentException) { throw new InvalidDataException("The POU uses an unsupported XML character encoding."); }
            }
            return new UTF8Encoding(false);
        }

        private static void RemoveUnexpectedPreamble(string path, Encoding encoding)
        {
            var preamble = encoding.GetPreamble();
            if (preamble.Length == 0) return;
            var bytes = File.ReadAllBytes(path);
            if (bytes.Length < preamble.Length) return;
            for (var i = 0; i < preamble.Length; i++) if (bytes[i] != preamble[i]) return;
            File.WriteAllBytes(path, bytes.Skip(preamble.Length).ToArray());
        }

        /// <summary>
        /// Uses the legacy Zeta decompressor when its vendor assembly is deployed beside
        /// the application or in the legacy PCE_DLL folder. Keeping this late-bound avoids
        /// making the Modern editor build depend on a vendor binary that is not shipped in
        /// this repository. Plain XML POUs remain fully readable without that assembly.
        /// </summary>
        private static byte[] DecompressWithLegacyLibrary(string filePath)
        {
            var baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            var candidates = new[]
            {
                Path.Combine(baseDirectory, "ZetaCompressionLibrary.dll"),
                Path.Combine(baseDirectory, "PCE_DLL", "ZetaCompressionLibrary.dll"),
                Path.GetFullPath(Path.Combine(baseDirectory, "..", "..", "PCE_DLL", "ZetaCompressionLibrary.dll"))
            };

            var assemblyPath = candidates.FirstOrDefault(File.Exists);
            if (assemblyPath == null)
                throw new FileNotFoundException(
                    "ZetaCompressionLibrary.dll is not deployed. The POU may be previewed only if it is plain XML; compressed POU preview requires the legacy vendor DLL.",
                    "ZetaCompressionLibrary.dll");

            var assembly = Assembly.LoadFrom(assemblyPath);
            var helperType = assembly.GetType("ZetaCompressionLibrary.CompressionHelper", throwOnError: true);
            var method = helperType.GetMethod(
                "DecompressXmlDocumentAndReturnBytes",
                BindingFlags.Public | BindingFlags.Static,
                binder: null,
                types: new[] { typeof(string) },
                modifiers: null);
            if (method == null)
                throw new MissingMethodException(helperType.FullName, "DecompressXmlDocumentAndReturnBytes");

            return method.Invoke(null, new object[] { filePath }) as byte[]
                ?? throw new InvalidDataException("The legacy decompressor returned no byte payload.");
        }

        private static string DecodeBytes(byte[] bytes, Encoding encoding)
        {
            var offset = 0;
            var preamble = encoding.GetPreamble();
            if (preamble.Length > 0 && bytes.Length >= preamble.Length)
            {
                var matches = true;
                for (var i = 0; i < preamble.Length; i++)
                {
                    if (bytes[i] != preamble[i]) { matches = false; break; }
                }
                if (matches) offset = preamble.Length;
            }
            return encoding.GetString(bytes, offset, bytes.Length - offset);
        }

        private static string ReadDeclaredEncoding(byte[] payload, Encoding encoding)
        {
            var decoded = DecodeBytes(payload, encoding);
            var prefix = decoded.Substring(0, Math.Min(decoded.Length, 512));
            var match = System.Text.RegularExpressions.Regex.Match(prefix,
                "<\\?xml[^>]*encoding=[\"'](?<encoding>[^\"']+)[\"']",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            return match.Success ? match.Groups["encoding"].Value : string.Empty;
        }

        private void RestoreDeclaredEncoding(string path)
        {
            if (string.IsNullOrWhiteSpace(sourceDeclarationEncoding)) return;
            var text = DecodeBytes(File.ReadAllBytes(path), sourceEncoding);

            var match = System.Text.RegularExpressions.Regex.Match(text,
                @"<\?xml[^>]*encoding=([""'])(?<encoding>[^""']+)\1",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if (!match.Success) return;
            var encodingGroup = match.Groups["encoding"];
            if (string.Equals(encodingGroup.Value, sourceDeclarationEncoding, StringComparison.Ordinal)) return;

            text = text.Substring(0, encodingGroup.Index) + sourceDeclarationEncoding +
                text.Substring(encodingGroup.Index + encodingGroup.Length);
            File.WriteAllText(path, text, sourceEncoding);
        }

        private static XDocument ParseXml(byte[] payload, XmlReaderSettings settings)
        {
            var encoding = DetectSourceEncoding(payload);
            var decodedText = DecodeBytes(payload, encoding);
            // The bytes are already decoded to UTF-16 characters. Remove only the
            // source-byte encoding label before handing the characters to XmlReader;
            // the original label is retained separately for byte-preserving saves.
            decodedText = System.Text.RegularExpressions.Regex.Replace(decodedText,
                @"(<\?xml[^>]*?)\s+encoding=([""'][^""']+[""'])",
                "$1", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            using (var textReader = new StringReader(decodedText))
            using (var reader = XmlReader.Create(textReader, settings))
                return XDocument.Load(reader, LoadOptions.PreserveWhitespace);
        }


        private static string ReadVariableType(XElement variable)
        {
            var typeNode = variable.Elements().FirstOrDefault(element =>
                string.Equals(element.Name.LocalName, "type", StringComparison.OrdinalIgnoreCase));
            if (typeNode == null)
                return string.Empty;

            // VariableBase stores a DataType wrapper: type/dataType/baseType/<actual type>.
            // Derived types are therefore not direct children of <type>. Resolve the
            // persisted BaseType shape recursively instead of silently dropping every
            // elementary, array, structure and derived declaration.
            var dataTypeNode = typeNode.Elements().FirstOrDefault(element =>
                string.Equals(element.Name.LocalName, "dataType", StringComparison.OrdinalIgnoreCase));
            var baseTypeNode = dataTypeNode?.Elements().FirstOrDefault(element =>
                string.Equals(element.Name.LocalName, "baseType", StringComparison.OrdinalIgnoreCase));
            if (baseTypeNode == null)
                baseTypeNode = typeNode.Descendants().FirstOrDefault(element =>
                    string.Equals(element.Name.LocalName, "baseType", StringComparison.OrdinalIgnoreCase));
            if (baseTypeNode == null)
                return string.Empty;

            var actualType = baseTypeNode.Elements().FirstOrDefault();
            return actualType == null ? string.Empty : DescribeBaseType(actualType);
        }

        private static string DescribeBaseType(XElement typeElement)
        {
            var kind = typeElement.Name.LocalName;
            if (string.Equals(kind, "derived", StringComparison.OrdinalIgnoreCase))
                return AttributeValue(typeElement, "name");

            if (string.Equals(kind, "array", StringComparison.OrdinalIgnoreCase))
            {
                var dimensions = typeElement.Elements().Where(element =>
                    string.Equals(element.Name.LocalName, "dimension", StringComparison.OrdinalIgnoreCase))
                    .Select(element => AttributeValue(element, "lower") + ".." + AttributeValue(element, "upper"))
                    .ToList();
                var nestedBase = typeElement.Elements().FirstOrDefault(element =>
                    string.Equals(element.Name.LocalName, "baseType", StringComparison.OrdinalIgnoreCase));
                var nestedType = nestedBase?.Elements().FirstOrDefault();
                var elementType = nestedType == null ? "?" : DescribeBaseType(nestedType);
                return "ARRAY" + (dimensions.Count == 0 ? string.Empty : "[" + string.Join(", ", dimensions) + "]") + " OF " + elementType;
            }

            if (string.Equals(kind, "struct", StringComparison.OrdinalIgnoreCase))
                return "STRUCT";
            if (string.Equals(kind, "enum", StringComparison.OrdinalIgnoreCase))
                return "ENUM";
            if (string.Equals(kind, "subrangeSigned", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(kind, "subrangeUnSigned", StringComparison.OrdinalIgnoreCase))
                return "SUBRANGE";
            if (string.Equals(kind, "pointer", StringComparison.OrdinalIgnoreCase))
                return "POINTER";

            // Elementary types are serialized as element names (BOOL, INT, REAL, ...).
            return kind;
        }

        private static string ReadInitialValue(XElement variable)
        {
            var initialValue = variable.Elements().FirstOrDefault(element =>
                string.Equals(element.Name.LocalName, "initialValue", StringComparison.OrdinalIgnoreCase));
            if (initialValue == null)
                return string.Empty;
            var value = initialValue.DescendantsAndSelf()
                .Select(element => AttributeValue(element, "value"))
                .FirstOrDefault(text => !string.IsNullOrWhiteSpace(text));
            return string.IsNullOrWhiteSpace(value) ? initialValue.Value.Trim() : value;
        }

        private static bool IsVariableSection(string name)
        {
            switch ((name ?? string.Empty).ToUpperInvariant())
            {
                case "LOCALVARS":
                case "TEMPVARS":
                case "INPUTVARS":
                case "OUTPUTVARS":
                case "INPUTEVENTVARS":
                case "OUTPUTEVENTVARS":
                case "INOUTVARS":
                case "EXTERNVARS":
                case "MODBUSVARS":
                case "DATAVARS":
                case "GLOBALVARS":
                case "ACCESSVARS":
                case "FBINSTANCEVARS":
                case "FUNCTIONBOCKVARS":
                    return true;
                default:
                    return false;
            }
        }

        private static string AttributeValue(XElement element, string name)
        {
            var attribute = element.Attributes().FirstOrDefault(item =>
                string.Equals(item.Name.LocalName, name, StringComparison.OrdinalIgnoreCase));
            return attribute == null ? string.Empty : attribute.Value;
        }
    }
}

namespace DXS.PCE.Modern.Models
{
    internal sealed class LegacyPouVariable
    {
        public LegacyPouVariable(string section, string name, string typeName, string initialValue)
        {
            Section = section ?? string.Empty;
            Name = name ?? string.Empty;
            TypeName = typeName ?? string.Empty;
            InitialValue = initialValue ?? string.Empty;
        }

        public string Section { get; }
        public string Name { get; }
        public string TypeName { get; }
        public string InitialValue { get; }
    }
}
