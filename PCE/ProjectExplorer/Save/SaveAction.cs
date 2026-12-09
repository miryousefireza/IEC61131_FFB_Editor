using DXS.PCE.ProjectExplorer.NewVersionControl;

namespace DXS.PCE.ProjectExplorer.Save
{
    public abstract class SaveAction : Action 
    {
        public abstract void UpdatePath(string oldPrefix, string newPrefix);
    }
}
