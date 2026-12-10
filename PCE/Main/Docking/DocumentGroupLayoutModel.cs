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

    public sealed class DocumentGroupDocumentState
    {
        internal DocumentGroupDocumentState(string key, bool active)
        {
            Key = key;
            IsActive = active;
        }
        public string Key { get; private set; }
        public bool IsActive { get; private set; }
    }

    public sealed class DocumentGroupState
    {
        internal DocumentGroupState(string id, IList<DocumentGroupDocumentState> documents)
        {
            Id = id;
            Documents = new ReadOnlyCollection<DocumentGroupDocumentState>(documents);
        }
        public string Id { get; private set; }
        public IList<DocumentGroupDocumentState> Documents { get; private set; }
    }

    public sealed class DocumentGroupLayoutState
    {
        internal DocumentGroupLayoutState(DocumentGroupLayoutNodeSnapshot root, string activeGroupId,
            IList<DocumentGroupState> groups)
        {
            Root = root;
            ActiveGroupId = activeGroupId;
            Groups = new ReadOnlyCollection<DocumentGroupState>(groups);
        }
        public DocumentGroupLayoutNodeSnapshot Root { get; private set; }
        public string ActiveGroupId { get; private set; }
        public IList<DocumentGroupState> Groups { get; private set; }
    }

    public sealed class PendingDocumentGroupLayoutRestore
    {
        internal readonly DocumentGroupLayoutModel Owner;
        internal readonly object Generation;
        internal readonly Dictionary<string, string> GroupByDocumentKey;
        internal readonly Dictionary<string, int> DocumentIndexByKey;
        internal readonly List<string> OrderedDocumentKeys;
        internal readonly HashSet<string> ActiveDocumentKeys;
        internal readonly HashSet<string> RegisteredDocumentKeys;

        internal PendingDocumentGroupLayoutRestore(DocumentGroupLayoutModel owner, object generation,
            Dictionary<string, string> groupByDocumentKey, Dictionary<string, int> documentIndexByKey,
            List<string> orderedDocumentKeys, HashSet<string> activeDocumentKeys)
        {
            Owner = owner;
            Generation = generation;
            GroupByDocumentKey = groupByDocumentKey;
            DocumentIndexByKey = documentIndexByKey;
            OrderedDocumentKeys = orderedDocumentKeys;
            ActiveDocumentKeys = activeDocumentKeys;
            RegisteredDocumentKeys = new HashSet<string>(StringComparer.Ordinal);
        }

        public int RemainingDocumentCount
        {
            get { return GroupByDocumentKey.Count - RegisteredDocumentKeys.Count; }
        }

        public bool IsComplete { get { return RemainingDocumentCount == 0; } }

        public IList<string> GetRemainingDocumentKeys()
        {
            return new ReadOnlyCollection<string>(OrderedDocumentKeys
                .Where(key => !RegisteredDocumentKeys.Contains(key)).ToList());
        }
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
            internal double Ratio;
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
        private object restoreGeneration = new object();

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
        public event EventHandler SplitRatioChanged;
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

        // The caller supplies stable document keys and owns serialization of this immutable snapshot.
        public DocumentGroupLayoutState CaptureState(Func<object, string> getDocumentKey)
        {
            if (getDocumentKey == null) throw new ArgumentNullException("getDocumentKey");
            var capturedKeys = new HashSet<string>(StringComparer.Ordinal);
            var capturedGroups = new List<DocumentGroupState>();
            foreach (var item in Flatten(root, null, null))
            {
                var documents = new List<DocumentGroupDocumentState>();
                foreach (var document in item.Group.Documents)
                {
                    var key = getDocumentKey(document);
                    if (string.IsNullOrEmpty(key))
                        throw new InvalidOperationException("Every document must have a stable, non-empty persistence key.");
                    if (!capturedKeys.Add(key))
                        throw new InvalidOperationException("Document persistence keys must be unique.");
                    documents.Add(new DocumentGroupDocumentState(key,
                        ReferenceEquals(item.Group.ActiveDocument, document)));
                }
                capturedGroups.Add(new DocumentGroupState(item.Group.Id, documents));
            }
            return new DocumentGroupLayoutState(GetLayoutTree(), activeGroupId, capturedGroups);
        }

        public void RestoreState(DocumentGroupLayoutState state, Func<string, object> resolveDocument)
        {
            if (state == null) throw new ArgumentNullException("state");
            if (resolveDocument == null) throw new ArgumentNullException("resolveDocument");

            var restoredGroups = new Dictionary<string, GroupNode>(StringComparer.Ordinal);
            var restoredDocuments = new Dictionary<object, string>(new ReferenceComparer());
            var stateGroups = new Dictionary<string, DocumentGroupState>(StringComparer.Ordinal);
            var allKeys = new HashSet<string>(StringComparer.Ordinal);
            foreach (var groupState in state.Groups)
            {
                if (groupState == null || string.IsNullOrEmpty(groupState.Id) ||
                    stateGroups.ContainsKey(groupState.Id))
                    throw new ArgumentException("The saved layout contains an invalid or duplicate group.", "state");
                stateGroups.Add(groupState.Id, groupState);
            }

            var restoredRoot = BuildRestoredTree(state.Root, restoredGroups, stateGroups);
            if (restoredGroups.Count == 0 || restoredGroups.Count != stateGroups.Count ||
                string.IsNullOrEmpty(state.ActiveGroupId) || !restoredGroups.ContainsKey(state.ActiveGroupId))
                throw new ArgumentException("The saved layout tree and group records do not match.", "state");

            foreach (var pair in restoredGroups)
            {
                var groupState = stateGroups[pair.Key];
                object activeDocument = null;
                var activeDocumentCount = 0;
                foreach (var documentState in groupState.Documents)
                {
                    if (documentState == null || string.IsNullOrEmpty(documentState.Key) ||
                        !allKeys.Add(documentState.Key))
                        throw new ArgumentException("The saved layout contains an invalid or duplicate document key.", "state");
                    var document = resolveDocument(documentState.Key);
                    if (document == null || restoredDocuments.ContainsKey(document))
                        throw new ArgumentException("A saved document key could not be resolved uniquely.", "state");
                    pair.Value.Documents.Add(document);
                    restoredDocuments.Add(document, pair.Key);
                    if (documentState.IsActive)
                    {
                        activeDocumentCount++;
                        activeDocument = document;
                    }
                }
                if ((pair.Value.Documents.Count == 0 && activeDocumentCount != 0) ||
                    (pair.Value.Documents.Count != 0 && activeDocumentCount != 1))
                    throw new ArgumentException("Every non-empty group must have exactly one active document.", "state");
                pair.Value.ActiveDocument = activeDocument;
            }

            var oldActiveGroup = activeGroupId;
            var oldActiveDocument = ActiveDocument;
            root = restoredRoot;
            groups.Clear();
            foreach (var pair in restoredGroups) groups.Add(pair.Key, pair.Value);
            documentGroups.Clear();
            foreach (var pair in restoredDocuments) documentGroups.Add(pair.Key, pair.Value);
            activeGroupId = state.ActiveGroupId;
            restoreGeneration = new object();

            if (oldActiveGroup != activeGroupId)
            {
                var groupHandler = ActiveGroupChanged;
                if (groupHandler != null) groupHandler(this, EventArgs.Empty);
            }
            if (!ReferenceEquals(oldActiveDocument, ActiveDocument))
                RaiseActiveDocumentChanged();
            OnMembershipChanged();
        }

        // Rebuilds the saved group topology immediately, while allowing Page forms to be
        // registered later as DesktopManager opens them after project load.
        public PendingDocumentGroupLayoutRestore BeginRestore(DocumentGroupLayoutState state)
        {
            if (state == null) throw new ArgumentNullException("state");

            var restoredGroups = new Dictionary<string, GroupNode>(StringComparer.Ordinal);
            var stateGroups = new Dictionary<string, DocumentGroupState>(StringComparer.Ordinal);
            var groupByDocumentKey = new Dictionary<string, string>(StringComparer.Ordinal);
            var documentIndexByKey = new Dictionary<string, int>(StringComparer.Ordinal);
            var orderedDocumentKeys = new List<string>();
            var activeDocumentKeys = new HashSet<string>(StringComparer.Ordinal);

            foreach (var groupState in state.Groups)
            {
                if (groupState == null || string.IsNullOrEmpty(groupState.Id) ||
                    stateGroups.ContainsKey(groupState.Id) || groupState.Documents == null)
                    throw new ArgumentException("The saved layout contains an invalid or duplicate group.", "state");
                stateGroups.Add(groupState.Id, groupState);

                var activeCount = 0;
                var documentIndex = 0;
                foreach (var documentState in groupState.Documents)
                {
                    if (documentState == null || string.IsNullOrEmpty(documentState.Key) ||
                        groupByDocumentKey.ContainsKey(documentState.Key))
                        throw new ArgumentException("The saved layout contains an invalid or duplicate document key.", "state");
                    groupByDocumentKey.Add(documentState.Key, groupState.Id);
                    documentIndexByKey.Add(documentState.Key, documentIndex++);
                    orderedDocumentKeys.Add(documentState.Key);
                    if (documentState.IsActive)
                    {
                        activeCount++;
                        activeDocumentKeys.Add(documentState.Key);
                    }
                }
                if ((groupState.Documents.Count == 0 && activeCount != 0) ||
                    (groupState.Documents.Count != 0 && activeCount != 1))
                    throw new ArgumentException("Every non-empty group must have exactly one saved active document.", "state");
            }

            var restoredRoot = BuildRestoredTree(state.Root, restoredGroups, stateGroups);
            if (restoredGroups.Count == 0 || restoredGroups.Count != stateGroups.Count ||
                string.IsNullOrEmpty(state.ActiveGroupId) || !restoredGroups.ContainsKey(state.ActiveGroupId))
                throw new ArgumentException("The saved layout tree and group records do not match.", "state");

            var oldActiveGroup = activeGroupId;
            var oldActiveDocument = ActiveDocument;
            root = restoredRoot;
            groups.Clear();
            foreach (var pair in restoredGroups) groups.Add(pair.Key, pair.Value);
            documentGroups.Clear();
            activeGroupId = state.ActiveGroupId;
            restoreGeneration = new object();

            if (oldActiveGroup != activeGroupId)
            {
                var groupHandler = ActiveGroupChanged;
                if (groupHandler != null) groupHandler(this, EventArgs.Empty);
            }
            if (!ReferenceEquals(oldActiveDocument, ActiveDocument))
                RaiseActiveDocumentChanged();
            OnMembershipChanged();

            return new PendingDocumentGroupLayoutRestore(this, restoreGeneration, groupByDocumentKey,
                documentIndexByKey, orderedDocumentKeys, activeDocumentKeys);
        }

        // Returns false for a key that is not part of this pending restore or was
        // already registered. A saved active document takes precedence over the
        // first available document when Pages are opened in a different order.
        public bool TryRegisterRestoredDocument(PendingDocumentGroupLayoutRestore pending, string documentKey, object document)
        {
            if (pending == null) throw new ArgumentNullException("pending");
            if (pending.Owner != this) throw new ArgumentException("The pending restore belongs to another layout model.", "pending");
            if (!ReferenceEquals(pending.Generation, restoreGeneration)) return false;
            if (string.IsNullOrEmpty(documentKey)) throw new ArgumentException("A document key is required.", "documentKey");
            if (document == null) throw new ArgumentNullException("document");

            string groupId;
            GroupNode group;
            if (!pending.GroupByDocumentKey.TryGetValue(documentKey, out groupId) ||
                pending.RegisteredDocumentKeys.Contains(documentKey) ||
                !groups.TryGetValue(groupId, out group))
                return false;
            if (documentGroups.ContainsKey(document))
                throw new InvalidOperationException("The document is already registered.");

            var savedIndex = pending.DocumentIndexByKey[documentKey];
            var insertionIndex = pending.RegisteredDocumentKeys.Count(key =>
                pending.GroupByDocumentKey[key] == groupId &&
                pending.DocumentIndexByKey[key] < savedIndex);
            pending.RegisteredDocumentKeys.Add(documentKey);
            group.Documents.Insert(insertionIndex, document);
            documentGroups.Add(document, groupId);
            if (pending.ActiveDocumentKeys.Contains(documentKey) || group.ActiveDocument == null)
                SetGroupActiveDocument(group, document);
            OnMembershipChanged();
            return true;
        }

        // Once the project model has been fully loaded, unresolved keys represent
        // deleted or unavailable documents. Drop only those keys while retaining all
        // saved groups and every Page that was successfully registered.
        public int CompleteRestoreSkippingMissing(PendingDocumentGroupLayoutRestore pending)
        {
            if (pending == null) throw new ArgumentNullException("pending");
            if (pending.Owner != this)
                throw new ArgumentException("The pending restore belongs to another layout model.", "pending");
            if (!ReferenceEquals(pending.Generation, restoreGeneration))
                throw new InvalidOperationException("The pending restore has been superseded.");

            var missingKeys = pending.GetRemainingDocumentKeys().ToList();
            foreach (var key in missingKeys)
            {
                pending.GroupByDocumentKey.Remove(key);
                pending.DocumentIndexByKey.Remove(key);
                pending.ActiveDocumentKeys.Remove(key);
            }
            pending.OrderedDocumentKeys.RemoveAll(key => !pending.RegisteredDocumentKeys.Contains(key));
            return missingKeys.Count;
        }

        private static Node BuildRestoredTree(DocumentGroupLayoutNodeSnapshot snapshot,
            IDictionary<string, GroupNode> restoredGroups, IDictionary<string, DocumentGroupState> stateGroups)
        {
            if (snapshot == null)
                throw new ArgumentException("The saved layout tree is incomplete.", "state");
            if (snapshot.IsGroup)
            {
                if (string.IsNullOrEmpty(snapshot.GroupId) || snapshot.Orientation.HasValue ||
                    snapshot.Ratio.HasValue || snapshot.First != null || snapshot.Second != null ||
                    !stateGroups.ContainsKey(snapshot.GroupId) || restoredGroups.ContainsKey(snapshot.GroupId))
                    throw new ArgumentException("The saved layout contains an invalid group node.", "state");
                var group = new GroupNode(snapshot.GroupId);
                restoredGroups.Add(group.Id, group);
                return group;
            }
            if (snapshot.GroupId != null || !snapshot.Orientation.HasValue ||
                !Enum.IsDefined(typeof(DocumentGroupSplitOrientation), snapshot.Orientation.Value) ||
                !snapshot.Ratio.HasValue || double.IsNaN(snapshot.Ratio.Value) ||
                double.IsInfinity(snapshot.Ratio.Value) || snapshot.Ratio.Value <= 0.0 ||
                snapshot.Ratio.Value >= 1.0 || snapshot.First == null || snapshot.Second == null)
                throw new ArgumentException("The saved layout contains an invalid split node.", "state");
            return new SplitNode(snapshot.Orientation.Value, snapshot.Ratio.Value,
                BuildRestoredTree(snapshot.First, restoredGroups, stateGroups),
                BuildRestoredTree(snapshot.Second, restoredGroups, stateGroups));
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

        // splitRatio is the fraction assigned to the first child of the new split node.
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

        // Allows a native host to make an empty group active when its surface receives focus.
        public bool ActivateGroup(string groupId)
        {
            if (string.IsNullOrEmpty(groupId) || !groups.ContainsKey(groupId)) return false;
            SetActiveGroup(groupId);
            return true;
        }

        // Updates the split separating two groups. The group IDs may identify any
        // descendant groups on the corresponding sides of the same split node.
        public bool UpdateSplitRatio(string firstGroupId, string secondGroupId, double splitRatio)
        {
            if (double.IsNaN(splitRatio) || double.IsInfinity(splitRatio) ||
                splitRatio <= 0.0 || splitRatio >= 1.0)
                throw new ArgumentOutOfRangeException("splitRatio", "The split ratio must be greater than zero and less than one.");
            if (string.IsNullOrEmpty(firstGroupId) || string.IsNullOrEmpty(secondGroupId) ||
                firstGroupId == secondGroupId || !groups.ContainsKey(firstGroupId) || !groups.ContainsKey(secondGroupId))
                return false;

            if (!UpdateSplitRatio(root, firstGroupId, secondGroupId, splitRatio))
                return false;
            EventHandler handler = SplitRatioChanged;
            if (handler != null) handler(this, EventArgs.Empty);
            return true;
        }

        private static bool UpdateSplitRatio(Node node, string firstGroupId, string secondGroupId, double ratio)
        {
            var split = node as SplitNode;
            if (split == null) return false;
            if (ContainsGroup(split.First, firstGroupId) && ContainsGroup(split.Second, secondGroupId))
            {
                split.Ratio = ratio;
                return true;
            }
            if (ContainsGroup(split.First, secondGroupId) && ContainsGroup(split.Second, firstGroupId))
            {
                split.Ratio = 1.0 - ratio;
                return true;
            }
            return UpdateSplitRatio(split.First, firstGroupId, secondGroupId, ratio) ||
                UpdateSplitRatio(split.Second, firstGroupId, secondGroupId, ratio);
        }

        private static bool ContainsGroup(Node node, string groupId)
        {
            var group = node as GroupNode;
            if (group != null) return group.Id == groupId;
            var split = (SplitNode)node;
            return ContainsGroup(split.First, groupId) || ContainsGroup(split.Second, groupId);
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
