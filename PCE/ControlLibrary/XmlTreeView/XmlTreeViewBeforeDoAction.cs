using System.Xml;
using DXS.PCE.UndoRedo.Tree;

namespace DXS.PCE.ControlLibrary.XmlTreeView
{
    public class XmlTreeViewBeforeDoAction
    { 
        #region Fields

        private XmlTreeViewActionType action;

        // delete
        private XmlTreeNode nodeToBeDeleted;

        // rename
        private XmlTreeNode nodeToBeRenamed;
        private string newLabel;


        // save
        private XmlTreeNode nodeToBeSaved;

        // add
        private XmlTreeNodeType typeOfNodeToBeAdded;
        private XmlTreeNode parentNode;
        private string nameOfNodeToBeAdded;
        private XmlTreeNode draggedNode;
        private XmlTreeNode targetNode;
        private XmlElement xmlElement;
        public bool ShowConfirmation
        {
            get; set;
        }
        #endregion

        #region Constructors

        public XmlTreeViewBeforeDoAction(bool cancel, XmlTreeViewActionType action, XmlTreeNodeType typeOfNodeToBeAdded,
                                          string nameOfNodeToBeAdded, XmlTreeNode parentNode, XmlTreeNode draggedNode,
                                          XmlTreeNode targetNode, XmlElement xmlElement)
            : this(cancel, action, typeOfNodeToBeAdded,
                                          nameOfNodeToBeAdded, parentNode, draggedNode,
                                          targetNode, xmlElement,true)
        {
        }

        public XmlTreeViewBeforeDoAction(bool cancel, XmlTreeViewActionType action, XmlTreeNodeType typeOfNodeToBeAdded,
                                          string nameOfNodeToBeAdded, XmlTreeNode parentNode, XmlTreeNode draggedNode,
                                          XmlTreeNode targetNode, XmlElement xmlElement,bool showConfirmation) 

        {
            Cancel = cancel;
            this.action = action;
            this.typeOfNodeToBeAdded = typeOfNodeToBeAdded;
            this.parentNode = parentNode;
            this.nameOfNodeToBeAdded = nameOfNodeToBeAdded;
            this.draggedNode = draggedNode;
            this.targetNode = targetNode;
            this.xmlElement = xmlElement;
            ShowConfirmation = showConfirmation;
        }

        public XmlTreeViewBeforeDoAction(bool cancel, XmlTreeViewActionType action, XmlTreeNode node, TreeCompositeUndoRedoAction composite)
            
        {
         Cancel = cancel;
            this.action = action;
            if (action == XmlTreeViewActionType.DeleteInteractive || action == XmlTreeViewActionType.DeleteNonInteractive || action == XmlTreeViewActionType.Exclude)
            {
                nodeToBeDeleted = node;
            }
            else if (action == XmlTreeViewActionType.Save)
            {
                nodeToBeSaved = node;
            }
            CompositeAction = composite;
        }

        public XmlTreeViewBeforeDoAction(bool cancel, XmlTreeViewActionType action, XmlTreeNode nodeToBeRenamed,
                                          string newLabel) 
        { Cancel = cancel;
            this.action = action;
            this.nodeToBeRenamed = nodeToBeRenamed;
            this.newLabel = newLabel;
        }

        #endregion

        #region Properties

    public bool Cancel{
        set;
        get;}

        public TreeCompositeUndoRedoAction CompositeAction { get; set; }

        public XmlTreeViewActionType Action
        {
            get { return action; }
        }

        public XmlTreeNode NodeToBeDeleted
        {
            get { return nodeToBeDeleted; }
        }

        public XmlTreeNode NodeToBeRenamed
        {
            get { return nodeToBeRenamed; }
        }

        public string NewLabel
        {
            get { return newLabel; }
        }

        public XmlTreeNodeType TypeOfNodeToBeAdded
        {
            get { return typeOfNodeToBeAdded; }

            set { typeOfNodeToBeAdded = value; }
        }

        public XmlTreeNode ParentNode
        {
            get { return parentNode; }
        }

        public string NameOfNodeToBeAdded
        {
            get { return nameOfNodeToBeAdded; }
            set { nameOfNodeToBeAdded = value; }
        }

        public XmlTreeNode DraggedNode
        {
            get { return draggedNode; }
        }

        public XmlTreeNode TargetNode
        {
            get { return targetNode; }
        }

        public XmlElement XmlElement
        {
            get { return xmlElement; }
        }

        public XmlTreeNode NodeToBeSaved
        {
            get { return nodeToBeSaved; }
        }

        #endregion
    }
}

