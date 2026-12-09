using System.Xml;

using DXS.PCE.UndoRedo;

namespace DXS.PCE.ControlLibrary.XmlTreeView
{
    public class XmlTreeViewAfterDoAction
    { 
        #region Fields

        private XmlTreeViewActionType _actionType;
        private XmlTreeNode addedNode;
        private XmlTreeNode parentBeforeDrag;
        private XmlElement xmlElement;
        private XmlDocument document;
        private XmlTreeNode draggedNode;

        // rename
        private XmlTreeNode renamedNode;
        private string previousLabel;

        // delete
        private XmlTreeNode deletedNode;
        private XmlTreeNode parentBeforeDelete;

        // select
        private XmlTreeNode selectedNode;

        // save
        private XmlTreeNode savedNode;


        public XmlTreeNode DraggedNode
        {
            get { return draggedNode; }
            set { draggedNode = value; }
        }

        #endregion

        #region Constructors

        public XmlTreeViewAfterDoAction(XmlTreeViewActionType action, XmlTreeNode node, XmlElement xmlElement,
                                    XmlDocument document)
        {
            if (action == XmlTreeViewActionType.Save)
            {
                savedNode = node;
            }
            else
            {
                addedNode = node;
            }
            this._actionType = action;
            this.xmlElement = xmlElement;
            this.document = document;
        }

        public XmlTreeViewAfterDoAction(XmlTreeViewActionType action, XmlTreeNode node, XmlTreeNode parent)
            : this(action, node)
        {
            this._actionType = action;
            if (action == XmlTreeViewActionType.AddDragDropCopy || action == XmlTreeViewActionType.AddDragDropMove)
            {
                addedNode = node;
                parentBeforeDrag = parent;
            }
            else if (action == XmlTreeViewActionType.DeleteInteractive || action == XmlTreeViewActionType.DeleteNonInteractive || action == XmlTreeViewActionType.Exclude)
            {
                deletedNode = node;
                parentBeforeDelete = parent;
            }
        }

        public XmlTreeViewAfterDoAction(XmlTreeViewActionType action, XmlTreeNode node)
        {
            this._actionType = action;
            if (action == XmlTreeViewActionType.Select)
            {
                selectedNode = node;
            }
            else if (action == XmlTreeViewActionType.AddExternal || action == XmlTreeViewActionType.AddInteractive)
            {
                addedNode = node;
            }
        }

        public XmlTreeViewAfterDoAction(XmlTreeViewActionType action, XmlTreeNode renamedNode, string previousLabel)
        {
            this._actionType = action;
            this.renamedNode = renamedNode;
            this.previousLabel = previousLabel;
        }

       

        #endregion

        #region Properties

        public IUndoRedoAction UndoRedoAction { get; set; }

        public XmlTreeViewActionType ActionType
        {
            get { return _actionType; }
        }

        public XmlTreeNode AddedNode
        {
            get { return addedNode; }
        }

        public XmlTreeNode ParentBeforeDrag
        {
            get { return parentBeforeDrag; }
        }

        public XmlElement XmlElement
        {
            get { return xmlElement; }
            set { xmlElement = value; }
        }

        public XmlDocument Document
        {
            get { return document; }
        }

        public XmlTreeNode RenamedNode
        {
            get { return renamedNode; }
        }

        public string PreviousLabel
        {
            get { return previousLabel; }
        }

        public XmlTreeNode DeletedNode
        {
            get { return deletedNode; }
        }

        public XmlTreeNode ParentBeforeDelete
        {
            get { return parentBeforeDelete; }
        }

        public XmlTreeNode SelectedNode
        {
            get { return selectedNode; }
        }

        public XmlTreeNode SavedNode
        {
            get { return savedNode; }
        }

      

        #endregion
    }

    public enum XmlTreeViewActionType
    {
        AddXml,
        AddInteractive,
        AddDragDropCopy,
        AddDragDropMove,
        AddExternal,
        DeleteInteractive,
        DeleteNonInteractive,
        Exclude,
        Rename,
        Save,
        Select,
        SwitchToOnlineMode,
        SwitchToOfflineMode,
        GetRenameFromPS,
    }
}
