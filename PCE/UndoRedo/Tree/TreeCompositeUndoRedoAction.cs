using DXS.PCE.DataTypes;

namespace DXS.PCE.UndoRedo.Tree
{
    public class TreeCompositeUndoRedoAction : CompositeUndoRedoAction, ITreePropagatingAction
    {
        public bool isPropagatable()
        {
            foreach (IUndoRedoAction action in actions)
                if(action is ITreePropagatingAction && ((ITreePropagatingAction)action).isPropagatable())
                    return true;
            return false;
        }

        public PouBase GetContainerPou()
        {
            PouBase pou = null;
            foreach (IUndoRedoAction action in actions)
                if(action is ITreePropagatingAction)
                {
                    pou = ((ITreePropagatingAction) action).GetContainerPou();
                    if(pou != null)
                        break;
                }
            return pou;
        }
    }
}