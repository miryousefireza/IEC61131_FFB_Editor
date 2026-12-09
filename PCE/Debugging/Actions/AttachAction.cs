namespace DXS.PCE.Debugging.Actions
{
    class AttachAction : UserRequestAction
    {
        public override void Execute()
        {
            InternalExecute((int)DebuggerActions.Attach,-1);
        }
    }
}
