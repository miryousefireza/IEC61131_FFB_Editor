using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.VariableManagement;

namespace DXS.PCE.Interfaces
{
    /// <summary>
    /// Defines events , pou and BlockDepository properties 
    /// for all class implements.
    /// </summary>
    public interface IPOUPage
    {
        /// <summary>
        /// When implemented by a class, gets or sets pou page of 
        /// current instance.
        /// </summary>
//		POU POUPage { get; set; }
        Body Body { get; set; }

        /// <summary>
        /// When implemented by a class, gets or sets type of its pou.
        /// </summary>
        PouType POUType { get; set; }

        /// <summary>
        /// When implemented by a class, gets or sets BlockDepository.
        /// </summary>
        VariableManager VariableManager { get; set; }

        BlockDepository BlockDepository { get; }
        event TNotifyEvent OnChange;
    }
}