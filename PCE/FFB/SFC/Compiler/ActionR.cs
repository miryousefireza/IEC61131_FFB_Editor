using System;

namespace DXS.PCE.FFB.SFC.Compiler
{
    public class ActionR
    {
        public string Name
        {
            get { return FName; }
            set { FName = value; }
        }

        public bool IsBooleanAction
        {
            get { return FIsBooleanAction; }
            set { FIsBooleanAction = value; }
        }

        public TActionType ActionType
        {
            get { return FActionType; }
            set { FActionType = value; }
        }

        public string AssignVariable
        {
            get { return FAssignVariable; }
            set { FAssignVariable = value; }
        }

        public string AssignExpression
        {
            get { return FAssignExpression; }
            set { FAssignExpression = value; }
        }

        public FBInvocationStatus FBInvocationStatus
        {
            get { return FFBInvocationStatus; }
            set { FFBInvocationStatus = value; }
        }

        public string Guard
        {
            get { return FGuard; }
            set { FGuard = value; }
        }

        public string FName = null;
        public bool FIsBooleanAction = false;
        private TActionType FActionType = TActionType.Assignment;
        public string FAssignVariable = null;
        public string FAssignExpression = null;
        public FBInvocationStatus FFBInvocationStatus = null;
        public string FGuard = null;
    } // end TActionR
}