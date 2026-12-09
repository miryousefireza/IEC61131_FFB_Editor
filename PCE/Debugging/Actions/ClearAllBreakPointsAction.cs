namespace DXS.PCE.Debugging.Actions
{
    class ClearAllBreakPointsAction : UserRequestAction
    {
        public override void Execute()
        {
            InternalExecute((int)DebuggerActions.ClearAllBreakPoints, -1);
        }
    }
}
