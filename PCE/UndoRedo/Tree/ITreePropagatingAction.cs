using DXS.PCE.DataTypes;

namespace DXS.PCE.UndoRedo.Tree
{
    public interface ITreePropagatingAction
    {
        bool isPropagatable();
        PouBase GetContainerPou();
    }
}