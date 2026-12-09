using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.Interfaces;

namespace DXS.PCE.Interfaces
{
    /// <summary>
    /// Defines compile method for all class implements.
    /// </summary>
    public interface ICompilable
    {
        /// <summary>
        /// When implemented by a class, compiles ICompilable.
        /// </summary>
        /// <returns></returns>
        bool Compile(BodyContainer bodyContainer,ErrorElementCollection ErrorsList);
    }
}