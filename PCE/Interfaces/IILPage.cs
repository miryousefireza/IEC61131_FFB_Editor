using DXS.PCE.Interfaces;

namespace DXS.PCE.Interfaces
{
    /// <summary>
    /// Defines ResetColoring, ICompilable interface methods for all class implements.
    /// </summary>
    public interface IILPage : ICompilable
    {
        /// <summary>
        /// When implemented by a class, sets colors of editor according to il language
        /// </summary>
        void ResetColoring();
    }
}