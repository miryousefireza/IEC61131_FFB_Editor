using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;

namespace DXS.PCE.Main.Docking
{
    // Persists only the serializable group topology and stable document keys.
    // Live Page instances remain owned by DesktopManager and are resolved later.
    internal static class DocumentGroupLayoutStore
    {
        private const string FileSuffix = ".document-layout.native.xml";
        private const string RootName = "DocumentLayout";
        private const string CurrentVersion = "1";

        private static string GetPath(string projectFilePath)
        {
            if (String.IsNullOrWhiteSpace(projectFilePath))
                throw new ArgumentException("A project file path is required.", "projectFilePath");

            string fullProjectPath = Path.GetFullPath(projectFilePath);
            string projectDirectory = Path.GetDirectoryName(fullProjectPath);
            string projectName = Path.GetFileNameWithoutExtension(fullProjectPath);
            if (String.IsNullOrWhiteSpace(projectDirectory) || String.IsNullOrWhiteSpace(projectName))
                throw new ArgumentException("The project file path is invalid.", "projectFilePath");

            return Path.Combine(projectDirectory, projectName + FileSuffix);
        }

        internal static DocumentGroupLayoutState Load(string projectFilePath)
        {
            if (String.IsNullOrWhiteSpace(projectFilePath))
                return null;

            string path = GetPath(projectFilePath);
            if (!File.Exists(path))
                return null;

            var settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
                IgnoreComments = true,
                IgnoreWhitespace = true
            };

            var document = new XmlDocument { XmlResolver = null };
            using (var reader = XmlReader.Create(path, settings))
                document.Load(reader);

            XmlElement root = document.DocumentElement;
            if (root == null || root.Name != RootName ||
                root.GetAttribute("version") != CurrentVersion)
                throw new InvalidDataException("The saved document layout has an unsupported format.");

            string activeGroupId = RequiredAttribute(root, "activeGroupId");
            var rootChildren = ElementChildren(root);
            bool hasTree = false;
            bool hasGroups = false;
            foreach (XmlElement child in rootChildren)
            {
                if (child.Name == "Tree" && !hasTree) hasTree = true;
                else if (child.Name == "Groups" && !hasGroups) hasGroups = true;
                else throw new InvalidDataException("The saved document layout contains an unexpected element.");
            }
            if (!hasTree || !hasGroups || rootChildren.Count != 2)
                throw new InvalidDataException("The saved document layout must contain one Tree and one Groups element.");

            XmlElement treeElement = SingleChild(root, "Tree");
            XmlElement groupsElement = SingleChild(root, "Groups");
            var treeNodes = ElementChildren(treeElement);
            if (treeNodes.Count != 1)
                throw new InvalidDataException("The saved document layout must contain exactly one root node.");

            var groups = new List<DocumentGroupState>();
            foreach (XmlElement groupElement in ElementChildren(groupsElement))
            {
                if (groupElement.Name != "DocumentGroup")
                    throw new InvalidDataException("The saved document layout contains an unknown group record.");

                string id = RequiredAttribute(groupElement, "id");
                var documents = new List<DocumentGroupDocumentState>();
                foreach (XmlElement documentElement in ElementChildren(groupElement))
                {
                    if (documentElement.Name != "Document")
                        throw new InvalidDataException("The saved document layout contains an unknown document record.");

                    string key = RequiredAttribute(documentElement, "key");
                    bool active;
                    if (!Boolean.TryParse(RequiredAttribute(documentElement, "active"), out active))
                        throw new InvalidDataException("A saved document active marker is invalid.");
                    documents.Add(new DocumentGroupDocumentState(key, active));
                }
                groups.Add(new DocumentGroupState(id, documents));
            }

            return new DocumentGroupLayoutState(ReadNode(treeNodes[0]), activeGroupId, groups);
        }

        internal static void Save(string projectFilePath, DocumentGroupLayoutState state)
        {
            if (state == null)
                throw new ArgumentNullException("state");

            string path = GetPath(projectFilePath);
            string directory = Path.GetDirectoryName(path);
            if (!Directory.Exists(directory))
                Directory.CreateDirectory(directory);

            string temporaryPath = path + ".tmp";
            try
            {
                var settings = new XmlWriterSettings
                {
                    Indent = true,
                    CloseOutput = true
                };
                using (var writer = XmlWriter.Create(temporaryPath, settings))
                {
                    writer.WriteStartDocument();
                    writer.WriteStartElement(RootName);
                    writer.WriteAttributeString("version", CurrentVersion);
                    writer.WriteAttributeString("activeGroupId", state.ActiveGroupId ?? String.Empty);

                    writer.WriteStartElement("Tree");
                    WriteNode(writer, state.Root);
                    writer.WriteEndElement();

                    writer.WriteStartElement("Groups");
                    foreach (DocumentGroupState group in state.Groups)
                    {
                        writer.WriteStartElement("DocumentGroup");
                        writer.WriteAttributeString("id", group.Id);
                        foreach (DocumentGroupDocumentState document in group.Documents)
                        {
                            writer.WriteStartElement("Document");
                            writer.WriteAttributeString("key", document.Key);
                            writer.WriteAttributeString("active", XmlConvert.ToString(document.IsActive));
                            writer.WriteEndElement();
                        }
                        writer.WriteEndElement();
                    }
                    writer.WriteEndElement();

                    writer.WriteEndElement();
                    writer.WriteEndDocument();
                }

                if (File.Exists(path))
                    File.Replace(temporaryPath, path, null);
                else
                    File.Move(temporaryPath, path);
            }
            finally
            {
                if (File.Exists(temporaryPath))
                    File.Delete(temporaryPath);
            }
        }

        private static void WriteNode(XmlWriter writer, DocumentGroupLayoutNodeSnapshot node)
        {
            if (node == null)
                throw new InvalidDataException("The document layout tree is incomplete.");

            if (node.IsGroup)
            {
                writer.WriteStartElement("Group");
                writer.WriteAttributeString("id", node.GroupId);
                writer.WriteEndElement();
                return;
            }

            writer.WriteStartElement("Split");
            writer.WriteAttributeString("orientation", node.Orientation.Value.ToString());
            writer.WriteAttributeString("ratio", XmlConvert.ToString(node.Ratio.Value));
            WriteNode(writer, node.First);
            WriteNode(writer, node.Second);
            writer.WriteEndElement();
        }

        private static DocumentGroupLayoutNodeSnapshot ReadNode(XmlElement element)
        {
            if (element.Name == "Group")
            {
                if (ElementChildren(element).Count != 0)
                    throw new InvalidDataException("A document group node cannot contain child nodes.");
                return new DocumentGroupLayoutNodeSnapshot(
                    RequiredAttribute(element, "id"), null, null, null, null);
            }

            if (element.Name != "Split")
                throw new InvalidDataException("The saved document layout contains an unknown tree node.");

            DocumentGroupSplitOrientation orientation;
            if (!Enum.TryParse(RequiredAttribute(element, "orientation"), false, out orientation) ||
                !Enum.IsDefined(typeof(DocumentGroupSplitOrientation), orientation))
                throw new InvalidDataException("The saved split orientation is invalid.");

            double ratio;
            if (!Double.TryParse(RequiredAttribute(element, "ratio"), NumberStyles.Float,
                    CultureInfo.InvariantCulture, out ratio) ||
                Double.IsNaN(ratio) || Double.IsInfinity(ratio) || ratio <= 0.0 || ratio >= 1.0)
                throw new InvalidDataException("The saved split ratio is invalid.");

            var children = ElementChildren(element);
            if (children.Count != 2)
                throw new InvalidDataException("A split node must contain exactly two child nodes.");

            return new DocumentGroupLayoutNodeSnapshot(null, orientation, ratio,
                ReadNode(children[0]), ReadNode(children[1]));
        }

        private static string RequiredAttribute(XmlElement element, string name)
        {
            string value = element.GetAttribute(name);
            if (String.IsNullOrWhiteSpace(value))
                throw new InvalidDataException("A required document layout attribute is missing: " + name);
            return value;
        }

        private static XmlElement SingleChild(XmlElement parent, string name)
        {
            XmlElement result = null;
            foreach (XmlElement child in ElementChildren(parent))
            {
                if (child.Name != name)
                    continue;
                if (result != null)
                    throw new InvalidDataException("The saved document layout contains a duplicate " + name + " element.");
                result = child;
            }
            if (result == null)
                throw new InvalidDataException("The saved document layout is missing " + name + ".");
            return result;
        }

        private static List<XmlElement> ElementChildren(XmlElement parent)
        {
            var result = new List<XmlElement>();
            foreach (XmlNode child in parent.ChildNodes)
            {
                if (child.NodeType == XmlNodeType.Element)
                    result.Add((XmlElement)child);
            }
            return result;
        }
    }
}