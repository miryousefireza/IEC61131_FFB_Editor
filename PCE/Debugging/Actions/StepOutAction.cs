namespace DXS.PCE.Debugging.Actions
{
    class StepOutAction : UserRequestAction
    {
        public override void Execute()
        {
            InternalExecute((int)DebuggerActions.StepOut, -1);
        }
    }
}
