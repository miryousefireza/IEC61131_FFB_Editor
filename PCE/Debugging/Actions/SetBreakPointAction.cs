namespace DXS.PCE.Debugging.Actions
{
    class SetBreakPointAction : UserRequestAction
    {
        private readonly int lineID;
        private readonly bool breakPointStatus;


        public SetBreakPointAction(int lineID, bool breakPointStatus)
        {
            this.lineID = lineID;
            this.breakPointStatus = breakPointStatus;
        }

        public override void Execute()
        {
            if (breakPointStatus)
                InternalExecute( (int)DebuggerActions.SetBreakPoint, lineID);
            else
                InternalExecute( (int)DebuggerActions.ClearBreakPoint, lineID);
        }
    }
}
