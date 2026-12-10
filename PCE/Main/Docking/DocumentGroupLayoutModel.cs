using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;

namespace DXS.PCE.Main.Docking
{
    public enum DocumentGroupSplitOrientation { Horizontal, Vertical }

    public sealed class DocumentGroupSnapshot
    {
        internal DocumentGroupSnapshot(string id, IList<object> documents, object activeDocument, DocumentGroupSplitOrientation? parentSplitOrientation, double? parentSplitRatio)
        {
            Id = id;
            Documents = new ReadOnlyCollection<object>(documents);
            ActiveDocument = activeDocument;
            ParentSplitOrientation = parentSplitOrientation;
            ParentSplitRatio = parentSplitRatio;
        }
        public string Id { get; private set; }
        public IList<object> Documents { get; private set; }
        public object ActiveDocument { get; private set; }
        public DocumentGroupSplitOrientation? ParentSplitOrientation { get; private set; }
        public double? ParentSplitRatio { get; private set; }
    }

    public sealed class DocumentGroupLayoutNodeSnapshot
    {
        internal DocumentGroupLayoutNodeSnapshot(string groupId, DocumentGroupSplitOrientation? orientation,
            double? ratio, DocumentGroupLayoutNodeSnapshot first, DocumentGroupLayoutNodeSnapshot second)
        {
            GroupId = groupId;
            Orientation = orientation;
            Ratio = ratio;
            First = first;
            Second = second;
        }

        public bool IsGroup { get { return GroupId != null; } }
        public string GroupId { get; private set; }
        public DocumentGroupSplitOrientation? Orientation { get; private set; }
        public double? Ratio { get; private set; }
        public DocumentGroupLayoutNodeSnapshot First { get; private set; }
        public DocumentGroupLayoutNodeSnapshot Second { get; private set; }
    }

    // A pure layout model: it owns document identity and split topology, never Form parenting.
    public sealed class DocumentGroupLayoutModel
    {
        private abstract class Node { }
        private sealed class GroupNode : Node
        {
            internal readonly string Id;
            internal readonly List<object> Documents = new List<object>();
            internal object ActiveDocument;
            internal GroupNode(string id) { Id = id; }
        }
        private sealed class GroupInfo
        {
            internal readonly GroupNode Group;
            internal readonly DocumentGroupSplitOrientation? ParentOrientation;
            internal readonly double? ParentRatio;
            internal GroupInfo(GroupNode group, DocumentGroupSplitOrientation? orientation, double? ratio)
            { Group = group; ParentOrientation = orientation; ParentRatio = ratio; }
        }
        private sealed class SplitNode : Node
        {
            internal readonly DocumentGroupSplitOrientation Orientation;
            internal readonly double Ratio;
            internal Node First;
            internal Node Second;
            internal SplitNode(DocumentGroupSplitOrientation orientation, double ratio, Node first, Node second)
            { Orientation = orientation; Ratio = ratio; First = first; Second = second; }
        }
        private sealed class ReferenceComparer : IEqualityComparer<object>
        {
            public new bool Equals(object x, object y) { return ReferenceEquals(x, y); }
            public int GetHashCode(object value) { return RuntimeHelpers.GetHashCode(value); }
        }

        private readonly Dictionary<string, GroupNode> groups = new Dictionary<string, GroupNode>(StringComparer.Ordinal);
        private readonly Dictionary<object, string> documentGroups = new Dictionary<object, string>(new ReferenceComparer());
        private Node root;
        private string activeGroupId;

        public DocumentGroupLayoutModel()
        {
            var initial = new GroupNode(NewId());
            root = initial;
            groups.Add(initial.Id, initial);
            activeGroupId = initial.Id;
        }

        public event EventHandler ActiveGroupChanged;
        public event EventHandler ActiveDocumentChanged;
        public event EventHandler DocumentMembershipChanged;
        public string ActiveGroupId { get { return activeGroupId; } }
        public object ActiveDocument
        {
            get { GroupNode group; return groups.TryGetValue(activeGroupId, out group) ? group.ActiveDocument : null; }
        }

        public IList<DocumentGroupSnapshot> GetGroups()
        {
            var result = new List<DocumentGroupSnapshot>();
            foreach (var item in Flatten(root, null, null))
            {
                var group = item.Group;
                result.Add(new DocumentGroupSnapshot(group.Id, new List<object>(group.Documents),
                    group.ActiveDocument, item.ParentOrientation, item.ParentRatio));
            }
            return new ReadOnlyCollection<DocumentGroupSnapshot>(result);
        }

        public DocumentGroupLayoutNodeSnapshot GetLayoutTree()
        {
            return CreateSnapshot(root);
        }

        private static DocumentGroupLayoutNodeSnapshot CreateSnapshot(Node node)
        {
            var group = node as GroupNode;
            if (group != null)
                return new DocumentGroupLayoutNodeSnapshot(group.Id, null, null, null, null);
            var split = (SplitNode)node;
            return new DocumentGroupLayoutNodeSnapshot(null, split.Orientation, split.Ratio,
                CreateSnapshot(split.First), CreateSnapshot(split.Second));
        }

        public string CreateSplitGroup(string targetGroupId, DocumentGroupSplitOrientation orientation, bool insertAfter, double splitRatio = 0.5)
        {
            if (!Enum.IsDefined(typeof(DocumentGroupSplitOrientation), orientation))
                throw new ArgumentOutOfRangeException("orientation");
            if (double.IsNaN(splitRatio) || double.IsInfinity(splitRatio) || splitRatio <= 0.0 || splitRatio >= 1.0)
                throw new ArgumentOutOfRangeException("splitRatio", "The split ratio must be greater than zero and less than one.");
            GroupNode target;
            if (string.IsNullOrEmpty(targetGroupId) || !groups.TryGetValue(targetGroupId, out target))
                throw new ArgumentException("The target group does not exist.", "targetGroupId");
            var created = new GroupNode(NewId());
            var split = insertAfter
                ? new SplitNode(orientation, splitRatio, target, created)
                : new SplitNode(orientation, splitRatio, created, target);
            root = Replace(root, target, split);
            groups.Add(created.Id, created);
            OnMembershipChanged();
            return created.Id;
        }

        public void AddDocument(object document, string groupId)
        {
            if (document == null) throw new ArgumentNullException("document");
            GroupNode group;
            if (string.IsNullOrEmpty(groupId) || !groups.TryGetValue(groupId, out group))
                throw new ArgumentException("The target group does not exist.", "groupId");
            if (documentGroups.ContainsKey(document))
                throw new InvalidOperationException("The document is already registered.");
            group.Documents.Add(document);
            SetGroupActiveDocument(group, document);
            documentGroups.Add(document, group.Id);
            SetActiveGroup(group.Id);
            OnMembershipChanged();
        }

        public bool MoveDocument(object document, string targetGroupId)
        {
            if (document == null) throw new ArgumentNullException("document");
            GroupNode target;
            if (string.IsNullOrEmpty(targetGroupId) || !groups.TryGetValue(targetGroupId, out target))
                throw new ArgumentException("The target group does not exist.", "targetGroupId");
            string sourceId;
            if (!documentGroups.TryGetValue(document, out sourceId)) return false;
            if (sourceId == targetGroupId) return ActivateDocument(document);
            var source = groups[sourceId];
            source.Documents.Remove(document);
            if (ReferenceEquals(source.ActiveDocument, document))
                source.ActiveDocument = source.Documents.Count == 0 ? null : source.Documents[source.Documents.Count - 1];
            target.Documents.Add(document);
            SetGroupActiveDocument(target, document);
            documentGroups[document] = target.Id;
            SetActiveGroup(target.Id);
            OnMembershipChanged();
            return true;
        }

        public bool ActivateDocument(object document)
        {
            if (document == null) return false;
            string groupId;
            if (!documentGroups.TryGetValue(document, out groupId)) return false;
            SetGroupActiveDocument(groups[groupId], document);
            SetActiveGroup(groupId);
            return true;
        }

        public bool RemoveDocument(object document)
        {
            if (document == null) return false;
            string groupId;
            if (!documentGroups.TryGetValue(document, out groupId)) return false;
            var group = groups[groupId];
            group.Documents.Remove(document);
            documentGroups.Remove(document);
            if (ReferenceEquals(group.ActiveDocument, document))
                SetGroupActiveDocument(group, group.Documents.Count == 0 ? null : group.Documents[group.Documents.Count - 1]);
            OnMembershipChanged();
            return true;
        }

        public bool RemoveEmptyGroup(string groupId)
        {
            GroupNode group;
            if (string.IsNullOrEmpty(groupId) || !groups.TryGetValue(groupId, out group) ||
                group.Documents.Count != 0 || groups.Count == 1) return false;
            var wasActiveGroup = activeGroupId == group.Id;
            var previousActiveDocument = ActiveDocument;
            root = Remove(root, group);
            groups.Remove(group.Id);
            if (wasActiveGroup)
            {
                activeGroupId = Flatten(root, null, null).First().Group.Id;
                var groupHandler = ActiveGroupChanged;
                if (groupHandler != null) groupHandler(this, EventArgs.Empty);
                if (!ReferenceEquals(previousActiveDocument, ActiveDocument)) RaiseActiveDocumentChanged();
            }
            OnMembershipChanged();
            return true;
        }

        private void SetActiveGroup(string id)
        {
            if (activeGroupId == id) return;
            var previousDocument = ActiveDocument;
            activeGroupId = id;
            var groupHandler = ActiveGroupChanged;
            if (groupHandler != null) groupHandler(this, EventArgs.Empty);
            if (!ReferenceEquals(previousDocument, ActiveDocument))
                RaiseActiveDocumentChanged();
        }

        private void SetGroupActiveDocument(GroupNode group, object document)
        {
            if (ReferenceEquals(group.ActiveDocument, document)) return;
            group.ActiveDocument = document;
            if (activeGroupId == group.Id) RaiseActiveDocumentChanged();
        }

        private void RaiseActiveDocumentChanged()
        {
            var handler = ActiveDocumentChanged;
            if (handler != null) handler(this, EventArgs.Empty);
        }
        private void OnMembershipChanged()
        {
            var handler = DocumentMembershipChanged;
            if (handler != null) handler(this, EventArgs.Empty);
        }
        private static string NewId() { return Guid.NewGuid().ToString("N"); }
        private static IEnumerable<GroupInfo> Flatten(Node node, DocumentGroupSplitOrientation? parentOrientation, double? parentRatio)
        {
            var group = node as GroupNode;
            if (group != null) { yield return new GroupInfo(group, parentOrientation, parentRatio); yield break; }
            var split = (SplitNode)node;
            foreach (var item in Flatten(split.First, split.Orientation, split.Ratio)) yield return item;
            foreach (var item in Flatten(split.Second, split.Orientation, split.Ratio)) yield return item;
        }
        private static Node Replace(Node current, GroupNode target, Node replacement)
        {
            if (ReferenceEquals(current, target)) return replacement;
            var split = current as SplitNode;
            if (split == null) return current;
            split.First = Replace(split.First, target, replacement);
            split.Second = Replace(split.Second, target, replacement);
            return split;
        }
        private static Node Remove(Node current, GroupNode target)
        {
            var split = current as SplitNode;
            if (split == null) return current;
            if (ReferenceEquals(split.First, target)) return split.Second;
            if (ReferenceEquals(split.Second, target)) return split.First;
            split.First = Remove(split.First, target);
            split.Second = Remove(split.Second, target);
            return split;
        }
    }
}
