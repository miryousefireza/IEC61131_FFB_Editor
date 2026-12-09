namespace DXS.PCE.Debugging.Actions
{
    class RunAction : UserRequestAction
    {
        public override void Execute()
        {
            InternalExecute( (int)DebuggerActions.Run, -1);
        }
    }
}
