using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.Interfaces;
using DXS.PCE.UndoRedo;

namespace DXS.PCE.UndoRedo.Tree
{
    public abstract class XmlTreeUndoRedoAction : SingleUndoRedoAction
    {
        protected XmlTreeView treeView;

        protected XmlTreeUndoRedoAction(IUndoRedoStack stack, IUndoable owner)
            : base(stack, owner)
        {
            treeView = (XmlTreeView) stack;
        }
    }
}