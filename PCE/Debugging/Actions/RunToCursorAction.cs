namespace DXS.PCE.Debugging.Actions
{
    class RunToCursorAction : UserRequestAction
    {
        public RunToCursorAction(int lineID)
        {
            this.lineID = lineID;
        }

        private readonly int lineID;

        public override void Execute()
        {
            InternalExecute((int)DebuggerActions.RunToCursor, lineID);
        }
    }
}
