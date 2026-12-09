using System.Collections.Generic;
using DXS.PCE.DataTypes.ErrorElements;

namespace DXS.PCE.DataTypes
{
    public interface IContainerElement
    {
        bool Check(ErrorElementCollection ErrorsList);
        List<GraphicalEditorElement> GraphicalElementsBase{ get; }
        void DoBeforeDelete();
        void PreDispose();
    }
}