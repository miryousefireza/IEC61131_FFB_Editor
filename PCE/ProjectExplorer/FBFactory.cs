namespace DXS.PCE.ProjectExplorer
{
    public class FBFactory
    {
        private int availableCount = -1;
        private uint ddItemId; 
        public uint DdItemId
        {
            get
            {
                return ddItemId;
            }
            set
            {
                ddItemId = value;
            }
        }
        public string fbRepositoryName;

        public FBFactory(int macCount, uint ddItemId)
        {
            this.DdItemId = ddItemId;
            availableCount = macCount;
        }

        public FBFactory(int macCount, string fbName)
        {
            DdItemId = 0;
            fbRepositoryName = fbName;
            availableCount = macCount;
        }

        public bool isAvailable()
        {
            if (availableCount == 0)
                return false;
            return true;
        }

        public void useAnInstace()
        {
            if (isAvailable())
            {
                if (availableCount > 0)
                    availableCount--;
                //ToDo change Text of tree node
                if (availableCount == 0)
                    ; 
                //ToDo node.Disable
            }
        }
    }
}