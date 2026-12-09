using System;
using System.Collections;

namespace DXS.PCE.FFB.SFC.Compiler
{
    public class ActionBlockList : ArrayList
    {
        public ActionBlockR getItems(int Index)
        {
            ActionBlockR result = null;
            // Undeclared identifier: 'List'
            result = (ActionBlockR) this[Index];
            return result;
        }

        public void SetItems(int Index, ActionBlockR Value)
        {
            // Undeclared identifier: 'List'
            this[Index] = Value;
        }
    } // end TActionBlockList
}