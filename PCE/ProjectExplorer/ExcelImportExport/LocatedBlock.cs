using DXS.PCE.FFB.FBD.Control;

namespace DXS.PCE.ProjectExplorer.ExcelImportExport
{
    public class LocatedBlock
    {
        private readonly string location;
        private readonly string parentBlockInstanceNames;
        private readonly FbdFunctionFunctionBlockBase block;

        public LocatedBlock(FbdFunctionFunctionBlockBase block, string location, string parentBlockInstanceNames)
        {
            this.block = block;
            this.location = location;
            this.parentBlockInstanceNames = parentBlockInstanceNames;
        }

        public string Location
        {
            get { return location; }
        }

        public string ParentBlockInstanceNames
        {
            get { return parentBlockInstanceNames; }
        }

        public FbdFunctionFunctionBlockBase Block
        {
            get { return block; }
        }
    }
}