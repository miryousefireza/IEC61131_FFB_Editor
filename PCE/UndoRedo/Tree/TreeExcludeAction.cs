using System.Windows.Forms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.Interfaces;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;

namespace DXS.PCE.UndoRedo.Tree
{
    public class TreeExcludeAction : SingleUndoRedoAction, ILogicalAction
    {
        private ShadedNode shadedNode;
        private DiskFarinehType pouFarinehType;

        public TreeExcludeAction(ShadedNode shadedNode, IUndoRedoStack stack, IUndoable owner)
            : base(stack, owner)
        {
            this.shadedNode = shadedNode;
        }

        public override string Description
        {
            get { return "Tree Exclude"; }
        }

        public override void Undo()
        {
            if (shadedNode != null)
                pouFarinehType = shadedNode.IncludeInProject(false);
        }

        public override void Redo()
        {
            if(pouFarinehType != null)
                shadedNode = pouFarinehType.ExcludeFromProject(false);
        }

        public override void finalize()
        {
        }

        public bool isActionOrTransition()
        {
            throw new System.NotImplementedException();
        }
    }
   
    public class TreeIncludeAction : SingleUndoRedoAction, ILogicalAction
    {
        private ShadedNode shadedNode;
        private TreeNode parentNode;
        private DiskFarinehType pouFarinehType;

        public TreeIncludeAction(DiskFarinehType pouFarinehType, IUndoRedoStack stack, IUndoable owner)
            : base(stack, owner)
        {
            this.pouFarinehType = pouFarinehType;
        }

        public override string Description
        {
            get { return "Tree Include"; }
        }

        public override void Undo()
        {
            if (pouFarinehType != null)
            {
                shadedNode = pouFarinehType.ExcludeFromProject(false);
                parentNode = MainManager.Instance.ProjectExplorerTree.FindNode(shadedNode.Node.Parent.Text);
            }
        }

        public override void Redo()
        {
            if (shadedNode != null)
                pouFarinehType = shadedNode.IncludeInProject(parentNode, false);
        }

        public override void finalize()
        {
        }

        public bool isActionOrTransition()
        {
            throw new System.NotImplementedException();
        }
    }
}
