namespace DXS.PCE.Debugging.Actions
{
    class PauseAction : UserRequestAction
    {
        public override void Execute()
        {
            InternalExecute((int)DebuggerActions.Pause, -1);
        }
    }
}
