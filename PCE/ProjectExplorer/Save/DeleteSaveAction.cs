namespace DXS.PCE.ProjectExplorer.Save
{
    public abstract class DeleteSaveAction : SaveAction
    {
        protected string path;

        protected DeleteSaveAction(string path)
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
