using System;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.FFB.SFC;

namespace DXS.PCE.FFB.SFC.Compiler

{
    public class ActionBlockR : Object
    {
        public string ActionBlockName
        {
            get { return actionBlockName; }
            set { actionBlockName = value; }
        }

        public bool IsBooleanAction
        {
            get { return isBooleanAction; }
            set { isBooleanAction = value; }
        }

        public TActionQualifier ActionQualifier
        {
            get { return actionQualifier; }
            set { actionQualifier = value; }
        }

        public string ActionTime
        {
            get { return actionTime; }
            set { actionTime = value; }
        }

        public int ActionBlockIndex
        {
            get { return index; }
            set { index = value; }
        }

        public string actionBlockName = null;

        public string ActionName { get; set; }

        public bool IsVariableTime
        {
            get; set;
        }

        public VariableRefrence ResultVariable
        {
            get; set;
        } 

        public bool isBooleanAction = false;
        public TActionQualifier actionQualifier = TActionQualifier.D;
        public string actionTime = null;
        public int index = 0;
    } // end TActionBlockR
}