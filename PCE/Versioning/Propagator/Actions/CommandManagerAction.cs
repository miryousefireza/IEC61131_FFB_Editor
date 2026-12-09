namespace DXS.PCE.Versioning.Propagator.Actions
{
    public abstract class CommandManagerAction
    {
        protected bool isSaved = false;

        public bool IsSaved
        {
            get { return isSaved; }
            set { isSaved = value; }
        }
    }
}