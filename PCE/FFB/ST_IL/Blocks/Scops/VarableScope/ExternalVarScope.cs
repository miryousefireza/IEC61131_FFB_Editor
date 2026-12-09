using DXS.PCE.VariableManagement;

namespace DXS.PCE.FFB.ST_IL.Blocks.Scops.VarableScope
{
    public class ExternalVarScope : Scope
    {
        public ExternalVarScope(int startLine, int endLine, string body) : 
            base(startLine, endLine, body)
        {
        }


        public override bool hasError()
        {
            throw new System.NotImplementedException();
        }

        public override void updateCode(VariableManager vm)
        {
            throw new System.NotImplementedException();
        }
    }
}