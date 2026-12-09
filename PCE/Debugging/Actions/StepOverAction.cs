namespace DXS.PCE.Debugging.Actions
{
    class StepOverAction : UserRequestAction
    {
        public override void Execute()
        {
            InternalExecute((int)DebuggerActions.StepOver, -1);
        }
    }
}
