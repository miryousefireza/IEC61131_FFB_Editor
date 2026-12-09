using System.Windows.Forms;

namespace DXS.PCE.Interfaces
{
    /// <summary>
    /// Defines PropertyGrid property for all class implements.
    /// </summary>
    public interface IPropertyGrid
    {
        /// <summary>
        /// When implemented by a class, gets or sets PropertyGrid.
        /// </summary>
        PropertyGrid PropertyGrid { get; set; }
    }
}