namespace DXS.PCE.FFB.ST_IL.Blocks.Scops
{
    public abstract class Scope
    {
        private int startLine, endline;
        private string body;

        public Scope( int startLine, int endLine, string body )
        {
            StartLine = startLine;
            Endline = endLine;
            Body = body;
        }

        public int StartLine
        {
            get { return startLine; }
            set { startLine = value; }
        }

        public int Endline
        {
            get { return endline; }
            set { endline = value; }
        }

        public string Body
        {
            get { return body; }
            set { body = value; }
        }

        public abstract bool hasError();
        public abstract void updateCode( VariableManagement.VariableManager vm );
    }
}