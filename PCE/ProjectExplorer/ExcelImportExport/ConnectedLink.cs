namespace DXS.PCE.ProjectExplorer.ExcelImportExport
{
    public class ConnectedLink
    {
        private readonly string source;
        private readonly string sourceParentType;
        private readonly string dest;
        private readonly string destParentType;

        public ConnectedLink(string source, string sourceParentType, string dest, string destParentType)
        {
            this.source = source;
            this.sourceParentType = sourceParentType;
            this.dest = dest;
            this.destParentType = destParentType;
        }

        public string Source
        {
            get { return source; }
        }

        public string SourceParentType
        {
            get { return sourceParentType; }
        }

        public string Dest
        {
            get { return dest; }
        }

        public string DestParentType
        {
            get { return destParentType; }
        }
    }
}