namespace DXS.PCE.ProjectExplorer.Save
{
    public abstract class AddSaveAction : SaveAction
    {
        protected string path;

        protected AddSaveAction(string path)
        {
            this.path = path;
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
