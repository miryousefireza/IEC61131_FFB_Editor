using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;

namespace DXS.PCE.Language
{
    /// <summary>
    /// Read-only snapshot of one legacy editor language definition. Vendor-specific attributes
    /// and nested nodes are retained instead of being normalized before their semantics are verified.
    /// </summary>
    public sealed class LegacyLanguageConfiguration
    {
        private LegacyLanguageConfiguration(string name, IDictionary<string, string> attributes,
            IEnumerable<LegacyConfigurationNode> formats, IEnumerable<LegacyConfigurationNode> extensions,
            IEnumerable<LegacyConfigurationNode> lexems, IEnumerable<LegacyConfigurationNode> splits)
        {
            Name = name ?? string.Empty;
            Attributes = new ReadOnlyDictionary<string, string>(
                new Dictionary<string, string>(attributes, StringComparer.Ordinal));
            Formats = new ReadOnlyCollection<LegacyConfigurationNode>(formats.ToList());
            Extensions = new ReadOnlyCollection<LegacyConfigurationNode>(extensions.ToList());
            Lexems = new ReadOnlyCollection<LegacyConfigurationNode>(lexems.ToList());
            Splits = new ReadOnlyCollection<LegacyConfigurationNode>(splits.ToList());
        }

        public string Name { get; private set; }
        public IReadOnlyDictionary<string, string> Attributes { get; private set; }
        public IReadOnlyList<LegacyConfigurationNode> Formats { get; private set; }
        public IReadOnlyList<LegacyConfigurationNode> Extensions { get; private set; }
        public IReadOnlyList<LegacyConfigurationNode> Lexems { get; private set; }
        public IReadOnlyList<LegacyConfigurationNode> Splits { get; private set; }

        /// <summary>
        /// Loads direct bindings while retaining nested BindingList chord groups as child nodes.
        /// </summary>
        public static IReadOnlyList<LegacyConfigurationNode> LoadBindingList(string xml)
        {
            var document = LoadDocument(xml);
            var bindings = document.Root == null ? null : document.Root.DescendantsAndSelf()
                .FirstOrDefault(element => element.Name.LocalName == "Bindings");
            if (bindings == null)
                throw new InvalidDataException("The keyboard configuration has no Bindings element.");

            return new ReadOnlyCollection<LegacyConfigurationNode>(
                bindings.Elements().Select(LegacyConfigurationNode.Read).ToList());
        }

        /// <summary>Loads every ConfigLanguage entry from the legacy language-array XML.</summary>
        public static IReadOnlyList<LegacyLanguageConfiguration> LoadLanguageArray(string xml)
        {
            var document = LoadDocument(xml);
            var languages = document.Descendants()
                .Where(element => element.Name.LocalName == "ConfigLanguage")
                .Select(ReadLanguage)
                .ToList();
            return new ReadOnlyCollection<LegacyLanguageConfiguration>(languages);
        }

        /// <summary>
        /// Loads lexems from a standalone legacy ST or IL file. The supplied language name is
        /// metadata only; no language rules are inferred from the filename.
        /// </summary>
        public static LegacyLanguageConfiguration LoadStandaloneLexems(string xml, string languageName)
        {
            var document = LoadDocument(xml);
            var lexemContainer = document.Root == null ? null : document.Root.DescendantsAndSelf()
                .FirstOrDefault(element => element.Name.LocalName == "lexems");
            if (lexemContainer == null)
                throw new InvalidDataException("The standalone configuration has no lexems element.");

            return new LegacyLanguageConfiguration(languageName,
                new Dictionary<string, string>(StringComparer.Ordinal),
                Enumerable.Empty<LegacyConfigurationNode>(),
                Enumerable.Empty<LegacyConfigurationNode>(),
                lexemContainer.Elements().Select(LegacyConfigurationNode.Read),
                Enumerable.Empty<LegacyConfigurationNode>());
        }

        private static LegacyLanguageConfiguration ReadLanguage(XElement element)
        {
            return new LegacyLanguageConfiguration(
                (string)element.Attribute("name") ?? string.Empty,
                element.Attributes().Where(attribute => !attribute.IsNamespaceDeclaration)
                    .ToDictionary(attribute => attribute.Name.LocalName, attribute => attribute.Value,
                        StringComparer.Ordinal),
                ReadContainer(element, "formats"),
                ReadContainer(element, "extensions"),
                ReadContainer(element, "lexems"),
                ReadContainer(element, "splits"));
        }

        private static IEnumerable<LegacyConfigurationNode> ReadContainer(XElement parent, string name)
        {
            var container = parent.Elements().FirstOrDefault(element => element.Name.LocalName == name);
            return container == null
                ? Enumerable.Empty<LegacyConfigurationNode>()
                : container.Elements().Select(LegacyConfigurationNode.Read);
        }

        private static XDocument LoadDocument(string xml)
        {
            if (xml == null) throw new ArgumentNullException(nameof(xml));
            var settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
                IgnoreComments = false,
                IgnoreWhitespace = false,
                MaxCharactersInDocument = 8 * 1024 * 1024
            };
            using (var input = new StringReader(xml))
            using (var reader = XmlReader.Create(input, settings))
                return XDocument.Load(reader, LoadOptions.PreserveWhitespace);
        }
    }

    /// <summary>
    /// Loss-preserving XML node for legacy formats, lexems, sublexems, extensions and splits.
    /// </summary>
    public sealed class LegacyConfigurationNode
    {
        private LegacyConfigurationNode(string name, IDictionary<string, string> attributes,
            string text, IEnumerable<LegacyConfigurationNode> children)
        {
            Name = name ?? string.Empty;
            Attributes = new ReadOnlyDictionary<string, string>(
                new Dictionary<string, string>(attributes, StringComparer.Ordinal));
            Text = text ?? string.Empty;
            Children = new ReadOnlyCollection<LegacyConfigurationNode>(children.ToList());
        }

        public string Name { get; private set; }
        public IReadOnlyDictionary<string, string> Attributes { get; private set; }
        public string Text { get; private set; }
        public IReadOnlyList<LegacyConfigurationNode> Children { get; private set; }

        public string GetAttribute(string name)
        {
            string value;
            return name != null && Attributes.TryGetValue(name, out value) ? value : null;
        }

        internal static LegacyConfigurationNode Read(XElement element)
        {
            var attributes = element.Attributes()
                .Where(attribute => !attribute.IsNamespaceDeclaration)
                .ToDictionary(attribute => attribute.Name.LocalName, attribute => attribute.Value,
                    StringComparer.Ordinal);
            var text = string.Concat(element.Nodes().OfType<XText>().Select(node => node.Value));
            return new LegacyConfigurationNode(element.Name.LocalName, attributes, text,
                element.Elements().Select(Read));
        }
    }
}