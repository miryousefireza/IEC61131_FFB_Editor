using DXS.PCE.VariableManagement;

namespace DXS.PCE.DataTypes
{
    public interface IBlockInstance
    {
        InstanceVariableManager InstanceVariableManager { get; }
        string PouName { get; }
    }
}
