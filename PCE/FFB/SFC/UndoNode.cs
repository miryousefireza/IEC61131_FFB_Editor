using System;

namespace DXS.PCE.FFB.SFC
{
    public class UndoNode : Object
    {
        public TUndoType UndoType = TUndoType.None;
        public SFCElement SavedElement = null;
        public SFCElement ChangedElement = null;
        public int Group = 0;
        public int ElementIndex = 0;
        public SFCElement OldFather = null;
        public bool SFCModified = false;
        public bool IsUsedSomeWhere = false;
    } // end TUndoNode
}