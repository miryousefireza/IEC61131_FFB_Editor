using System;
using DXS.PCE.Interfaces;

namespace DXS.PCE.DataTypes.ErrorElements
{
    public delegate void OccurError(OccurErrorArgs args);

    public class ErrorDoubleClickedArgs : EventArgs
    {
        public IPage Editor;
        public EditorErrorElementBase Error;
    }
}