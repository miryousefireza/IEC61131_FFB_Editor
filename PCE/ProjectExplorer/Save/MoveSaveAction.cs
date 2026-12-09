namespace DXS.PCE.ProjectExplorer.Save
{
    public abstract class MoveSaveAction : SaveAction
    {
        protected string from;
        protected string to;

        protected MoveSaveAction(string from, string to)
        {
            this.from = from;
            this.to = to;
        }

        public override void UpdatePath(string oldPrefix, string newPrefix)
        {
            if (!from.StartsWith(oldPrefix) || !to.StartsWith(oldPrefix))
            {
                return;
            }
            from = from.Replace(oldPrefix, newPrefix);
            to = to.Replace(oldPrefix, newPrefix);
        }
    }
}
