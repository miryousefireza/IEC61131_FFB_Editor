using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Reflection;
using System.Xml;
using System.Xml.Linq;

namespace DXS.PCE.Modern.Models
{
    /// <summary>
    /// Read-only extraction of ST/IL text from a plain or Zeta-compressed legacy .pou XML file.
    /// This deliberately does not instantiate PouBase or claim that the engineering
    /// model, variables, parser state, or compiler session has been loaded.
    /// </summary>
    internal sealed class LegacyPouSourceDocument
    {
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
                throw new InvalidDataException("The POU file is larger than the 16 MB compressed/plain read-only preview limit.");

            var settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
                IgnoreComments = true,
                IgnoreWhitespace = false,
                CloseInput = true
            };

            XDocument document;
            byte[] payload = File.ReadAllBytes(fullPath);
            try
            {
                document = ParseXml(payload, settings);
            }
            catch (Exception plainXmlException) when (plainXmlException is XmlException || plainXmlException is InvalidOperationException)
            {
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

        private static XDocument ParseXml(byte[] payload, XmlReaderSettings settings)
        {
            using (var stream = new MemoryStream(payload, writable: false))
            using (var reader = XmlReader.Create(stream, settings))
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
