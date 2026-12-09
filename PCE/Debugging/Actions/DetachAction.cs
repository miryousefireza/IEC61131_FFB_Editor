namespace DXS.PCE.Debugging.Actions
{
    class DetachAction : UserRequestAction
    {
        public override void Execute()
        {
            InternalExecute((int)DebuggerActions.Detach, -1);
        }
    }
}
