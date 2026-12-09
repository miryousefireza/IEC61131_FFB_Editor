namespace DXS.PCE.ProjectExplorer.Save
{
    public abstract class RenameSaveAction : SaveAction
    {
        protected string path;
        protected string prevLabel;

        protected RenameSaveAction(string path, string prevLabel)
        {
            this.path = path;
            this.prevLabel = prevLabel;
        }

        public override void UpdatePath(string oldPrefix, string newPrefix)
        {
            if (!path.StartsWith(oldPrefix))
            {
                return;
            }
            path = path.Replace(oldPrefix, newPrefix);
        }
    }
}
