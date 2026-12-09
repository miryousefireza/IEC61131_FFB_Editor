using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Interfaces
{
    public interface IPinBase
    {
        string Name { get; set; }

        List<GraphicalEditorElement> ConnectedElements { get; }
    }
}