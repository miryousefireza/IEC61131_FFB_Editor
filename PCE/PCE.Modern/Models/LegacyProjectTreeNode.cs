using System;
using System.Collections.Generic;

namespace DXS.PCE.Modern.Models
{
    /// <summary>Read-only representation of one node from the legacy *.tree file.</summary>
    internal sealed class LegacyProjectTreeNode
    {
        public string Caption { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Guid { get; set; } = string.Empty;
        public bool IsPouNode { get; set; }
        public string SourceFilePath { get; set; } = string.Empty;
        public bool SourceFileExists { get; set; }
        public long SourceFileLength { get; set; }
        public List<LegacyProjectTreeNode> Children { get; } = new List<LegacyProjectTreeNode>();
    }
}
