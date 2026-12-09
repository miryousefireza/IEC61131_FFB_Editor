using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;

namespace DXS.PCE.Modern.Models
{
    /// <summary>
    /// Reads the legacy .prj container metadata without changing the file or
    /// pretending that the legacy engineering object model has been loaded.
    /// </summary>
    internal sealed class LegacyProjectDescriptor
    {
        public string FilePath { get; private set; } = string.Empty;
        public string ProjectName { get; private set; } = string.Empty;
        public string ProjectType { get; private set; } = "Not specified";
        public string ProjectVersion { get; private set; } = "Not specified";
        public string ControlStrategiesVersion { get; private set; } = "Not specified";
        public string FlexiblesVersion { get; private set; } = "Not specified";
        public string ApplicationBuildVersion { get; private set; } = "Not specified";
        public string ResourcesBuildVersion { get; private set; } = "Not specified";
        public string DefaultPinSpacing { get; private set; } = "Not specified";
        public int RootElementCount { get; private set; }
        public bool HasGlobalVariableManager { get; private set; }
        public List<string> GlobalVariableNames { get; } = new List<string>();
        public int GlobalVariableEntryCount { get; private set; }
        public bool HasProjectVersionNode { get; private set; }
        public bool HasPceDirectory { get; private set; }
        public bool HasTreeFile { get; private set; }
        public string TreeFilePath { get; private set; } = string.Empty;
        public string FlexibleFunctionBlocksPath { get; private set; } = string.Empty;
        public int PouNodeCount { get; private set; }
        public int ExistingPouFileCount { get; private set; }
        public List<string> MissingPouFiles { get; } = new List<string>();
        public List<string> InvalidPouPaths { get; } = new List<string>();
        public List<string> PouFilePaths { get; } = new List<string>();
        public List<LegacyProjectTreeNode> TreeNodes { get; } = new List<LegacyProjectTreeNode>();
        public int TreeNodeCount { get; private set; }
        public SortedDictionary<string, int> TreeNodeTypeCounts { get; } = new SortedDictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        public List<string> PceDataFiles { get; } = new List<string>();
        public string ProjectDirectory => Path.GetDirectoryName(FilePath) ?? string.Empty;

        public static LegacyProjectDescriptor Load(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("A project file path is required.", nameof(filePath));
            if (!File.Exists(filePath))
                throw new FileNotFoundException("The selected PCE project file does not exist.", filePath);

            var settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
                IgnoreComments = true,
                IgnoreWhitespace = true
            };

            XDocument document;
            using (var reader = XmlReader.Create(filePath, settings))
                document = XDocument.Load(reader, LoadOptions.None);

            var root = document.Root;
            if (root == null || !string.Equals(root.Name.LocalName, "project", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("The selected file is not a recognized PCE .prj document (expected a <project> root element).");

            var descriptor = new LegacyProjectDescriptor
            {
                FilePath = Path.GetFullPath(filePath),
                ProjectName = Path.GetFileNameWithoutExtension(filePath),
                ProjectType = AttributeValue(root, "ProjectType"),
                DefaultPinSpacing = AttributeValue(root, "defaultPinSpacing"),
                RootElementCount = root.Elements().Count(),
                HasGlobalVariableManager = root.Elements().Any(e => string.Equals(e.Name.LocalName, "GlobalVariableManager", StringComparison.OrdinalIgnoreCase)),
                HasProjectVersionNode = root.Elements().Any(e => string.Equals(e.Name.LocalName, "PCEProjectVersion", StringComparison.OrdinalIgnoreCase))
            };

            var globalManagerNode = root.Elements().FirstOrDefault(e => string.Equals(e.Name.LocalName, "GlobalVariableManager", StringComparison.OrdinalIgnoreCase));
            if (globalManagerNode != null)
            {
                foreach (var variableNode in globalManagerNode.Descendants().Where(e => string.Equals(e.Name.LocalName, "variable", StringComparison.OrdinalIgnoreCase)))
                {
                    descriptor.GlobalVariableEntryCount++;
                    var variableName = AttributeValue(variableNode, "name");
                    if (!string.Equals(variableName, "Not specified", StringComparison.OrdinalIgnoreCase))
                        descriptor.GlobalVariableNames.Add(variableName);
                }
            }

            var versionNode = root.Elements().FirstOrDefault(e => string.Equals(e.Name.LocalName, "PCEProjectVersion", StringComparison.OrdinalIgnoreCase));
            if (versionNode != null)
            {
                descriptor.ProjectVersion = AttributeValue(versionNode, "SaveProjectVersion");
                descriptor.ControlStrategiesVersion = AttributeValue(versionNode, "ControlStrategies");
                descriptor.FlexiblesVersion = AttributeValue(versionNode, "Flexibes");
                descriptor.ApplicationBuildVersion = AttributeValue(versionNode, "PceApplicationLastBuildVersion");
                descriptor.ResourcesBuildVersion = AttributeValue(versionNode, "PceResourcesLastBuildVersion");
            }

            var pcePath = Path.Combine(descriptor.ProjectDirectory, "PCE");
            descriptor.HasPceDirectory = Directory.Exists(pcePath);
            if (descriptor.HasPceDirectory)
            {
                descriptor.PceDataFiles.AddRange(Directory.EnumerateFiles(pcePath, "*", SearchOption.TopDirectoryOnly)
                    .OrderBy(path => Path.GetFileName(path), StringComparer.OrdinalIgnoreCase));
                var expectedTree = Path.Combine(pcePath, descriptor.ProjectName + ".tree");
                descriptor.TreeFilePath = File.Exists(expectedTree)
                    ? expectedTree
                    : descriptor.PceDataFiles.FirstOrDefault(path => string.Equals(Path.GetExtension(path), ".tree", StringComparison.OrdinalIgnoreCase)) ?? string.Empty;
                descriptor.HasTreeFile = !string.IsNullOrEmpty(descriptor.TreeFilePath);
                if (descriptor.HasTreeFile)
                    descriptor.LoadTreeFile();
            }

            descriptor.IndexPouSourceFiles();
            return descriptor;
        }

        private void LoadTreeFile()
        {
            var settings = new XmlReaderSettings
            {
                // Legacy *.tree files declare a local DTD. Ignore the declaration and
                // never resolve external entities while reading project metadata.
                DtdProcessing = DtdProcessing.Ignore,
                XmlResolver = null,
                IgnoreComments = true,
                IgnoreWhitespace = true
            };

            XDocument treeDocument;
            using (var reader = XmlReader.Create(TreeFilePath, settings))
                treeDocument = XDocument.Load(reader, LoadOptions.None);

            var root = treeDocument.Root;
            if (root == null || !string.Equals(root.Name.LocalName, "tree-nodes", StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("The PCE tree file does not contain the expected <tree-nodes> root element: " + TreeFilePath);

            foreach (var node in root.Elements().Where(e => string.Equals(e.Name.LocalName, "tree-node", StringComparison.OrdinalIgnoreCase)))
                TreeNodes.Add(ReadTreeNode(node));
        }

        private LegacyProjectTreeNode ReadTreeNode(XElement element)
        {
            var type = AttributeValue(element, "type");
            var node = new LegacyProjectTreeNode
            {
                Caption = AttributeValue(element, "caption"),
                Type = type,
                Guid = AttributeValue(element, "guid")
            };

            TreeNodeCount++;
            var typeKey = string.Equals(type, "Not specified", StringComparison.OrdinalIgnoreCase) ? "(unspecified)" : type;
            TreeNodeTypeCounts[typeKey] = TreeNodeTypeCounts.TryGetValue(typeKey, out var count) ? count + 1 : 1;

            foreach (var child in element.Elements().Where(e => string.Equals(e.Name.LocalName, "tree-node", StringComparison.OrdinalIgnoreCase)))
                node.Children.Add(ReadTreeNode(child));
            return node;
        }


        private void IndexPouSourceFiles()
        {
            if (!HasPceDirectory)
                return;

            // This is the exact legacy FfbRoot.NodePath layout from Configs.FfbLibraryPath:
            // <project>/PCE/Library/Flexible Function Blocks.
            FlexibleFunctionBlocksPath = Path.Combine(ProjectDirectory, "PCE", "Library", "Flexible Function Blocks");
            foreach (var rootNode in TreeNodes)
                IndexPouSourceFiles(rootNode, string.Empty);
        }

        private void IndexPouSourceFiles(LegacyProjectTreeNode node, string currentFolder)
        {
            var type = node.Type ?? string.Empty;
            var caption = node.Caption ?? string.Empty;

            if (string.Equals(type, "ffb-root", StringComparison.OrdinalIgnoreCase))
            {
                currentFolder = FlexibleFunctionBlocksPath;
            }
            else if (string.Equals(type, "ffb-folder", StringComparison.OrdinalIgnoreCase))
            {
                if (!string.IsNullOrEmpty(currentFolder) && !string.IsNullOrWhiteSpace(caption))
                {
                    if (TryResolveContainedPath(FlexibleFunctionBlocksPath, currentFolder, caption, out var candidateFolder))
                        currentFolder = candidateFolder;
                    else
                    {
                        currentFolder = string.Empty;
                        InvalidPouPaths.Add("Folder node has an invalid or out-of-root path: " + caption);
                    }
                }
            }
            else if (IsPouTreeNodeType(type) && !string.IsNullOrEmpty(currentFolder) &&
                     !string.IsNullOrWhiteSpace(caption) && !string.Equals(caption, "Not specified", StringComparison.OrdinalIgnoreCase))
            {
                node.IsPouNode = true;
                PouNodeCount++;
                var fileName = caption.EndsWith(".pou", StringComparison.OrdinalIgnoreCase) ? caption : caption + ".pou";
                if (!TryResolveContainedPath(FlexibleFunctionBlocksPath, currentFolder, fileName, out var candidateFile))
                {
                    InvalidPouPaths.Add("POU node has an invalid or out-of-root path: " + caption);
                }
                else
                {
                    node.SourceFilePath = candidateFile;
                    PouFilePaths.Add(node.SourceFilePath);
                    node.SourceFileExists = File.Exists(node.SourceFilePath);
                    if (node.SourceFileExists)
                    {
                        node.SourceFileLength = new FileInfo(node.SourceFilePath).Length;
                        ExistingPouFileCount++;
                    }
                    else
                    {
                        MissingPouFiles.Add(node.SourceFilePath);
                    }
                }
            }

            foreach (var child in node.Children)
                IndexPouSourceFiles(child, currentFolder);
        }

        private static bool TryResolveContainedPath(string rootDirectory, string parentDirectory, string childName, out string resolvedPath)
        {
            resolvedPath = string.Empty;
            try
            {
                var root = Path.GetFullPath(rootDirectory).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                    + Path.DirectorySeparatorChar;
                var candidate = Path.GetFullPath(Path.Combine(parentDirectory, childName));
                if (!candidate.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                    return false;
                resolvedPath = candidate;
                return true;
            }
            catch (Exception exception) when (exception is ArgumentException || exception is IOException || exception is NotSupportedException)
            {
                return false;
            }
        }

        private static bool IsPouTreeNodeType(string type)
        {
            // Confirmed against Resources/ProjectExplorer/tree-types.xml and the
            // corresponding PouFarinehType-derived unit classes in the legacy source.
            switch (type)
            {
                case "ST-unit":
                case "IL-unit":
                case "FBD-unit":
                case "SFC-unit":
                case "Ladder-unit":
                case "External-unit":
                case "ExternalFBD-unit":
                    return true;
                default:
                    return false;
            }
        }

        private static string AttributeValue(XElement element, string name)
        {
            var attribute = element.Attributes().FirstOrDefault(a => string.Equals(a.Name.LocalName, name, StringComparison.OrdinalIgnoreCase));
            var value = attribute == null ? null : attribute.Value;
            if (string.IsNullOrWhiteSpace(value))
                return "Not specified";
            return value!.Trim();
        }

        public string ToSummaryText()
        {
            return string.Join(Environment.NewLine, new[]
            {
                "LEGACY PCE PROJECT — READ-ONLY CONTAINER INSPECTION",
                string.Empty,
                "Project: " + ProjectName,
                "File: " + FilePath,
                "Project type: " + ProjectType,
                "Save project version: " + ProjectVersion,
                "Control strategies version: " + ControlStrategiesVersion,
                "Flexibles version: " + FlexiblesVersion,
                "PCE application build version: " + ApplicationBuildVersion,
                "PCE resources build version: " + ResourcesBuildVersion,
                "Default pin spacing: " + DefaultPinSpacing,
                "Top-level XML elements: " + RootElementCount.ToString(CultureInfo.InvariantCulture),
                "GlobalVariableManager node: " + (HasGlobalVariableManager ? "present" : "not found"),
                "Global variable entries: " + GlobalVariableEntryCount.ToString(CultureInfo.InvariantCulture),
                "Global variables with names: " + GlobalVariableNames.Count.ToString(CultureInfo.InvariantCulture),
                string.Join(Environment.NewLine, GlobalVariableNames.Select(name => "  " + name)),
                "PCEProjectVersion node: " + (HasProjectVersionNode ? "present" : "not found"),
                "PCE data directory: " + (HasPceDirectory ? "present" : "not found"),
                "PCE tree file: " + (HasTreeFile ? TreeFilePath : "not found"),
                "Project tree nodes: " + TreeNodeCount.ToString(CultureInfo.InvariantCulture),
                "Flexible Function Blocks directory: " + (Directory.Exists(FlexibleFunctionBlocksPath) ? FlexibleFunctionBlocksPath : "not found"),
                "POU nodes in engineering tree: " + PouNodeCount.ToString(CultureInfo.InvariantCulture),
                "POU source files found: " + ExistingPouFileCount.ToString(CultureInfo.InvariantCulture),
                "POU source files missing: " + MissingPouFiles.Count.ToString(CultureInfo.InvariantCulture),
                "Unsafe POU/folder paths ignored: " + InvalidPouPaths.Count.ToString(CultureInfo.InvariantCulture),
                "PCE data files: " + PceDataFiles.Count.ToString(CultureInfo.InvariantCulture),
                string.Empty,
                "Tree node types:",
                string.Join(Environment.NewLine, TreeNodeTypeCounts.Select(pair => "  " + pair.Key + ": " + pair.Value.ToString(CultureInfo.InvariantCulture))),
                string.Empty,
                "POU file paths are resolved using the legacy FfbRoot layout; source files are indexed, not deserialized.",
                "The legacy engineering objects, editors and compiler are not loaded by this read-only tree inspection."
            });
        }
    }
}
