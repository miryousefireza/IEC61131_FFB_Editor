namespace DXS.PCE.Debugging.Actions
{
    class StepInAction : UserRequestAction
	{
        public override void Execute()
        {
            InternalExecute((int)DebuggerActions.StepIn, -1);
        }
	}
}
