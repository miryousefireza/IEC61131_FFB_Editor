using DXS.PCE.FFB.ST_IL.Blocks;
using DXS.PCE.FFB.ST_IL.Blocks.Scops;
using DXS.PCE.FFB.ST_IL.Blocks.Scops.VarableScope;
using DXS.PCE.VariableManagement;

namespace DXS.PCE.FFB.ST_IL.Blocks
{
    public class FBlock : Block
    {
        private ReturnTypeScope returnType;
        private InputVarScope inputVarScope;
        
        public FBlock( string name, int startLine, int endLine, VariableManager vm )
            :base( vm, name ){
            base.startLine = startLine;
            base.endLine = endLine;
            startToken = "function";
            endToken = "end_function";
            inputVarScope = new InputVarScope( 1, 1, "", false );
            inputVarScope.updateCode(vm);

            base.initiateBody( name + " : \n" + inputVarScope.Body );
        }

        public FBlock( string name, VariableManager vm )
            :this( name, 1, 3,vm ){
            
        }

        public void setReturnType( int line ,string type )
        {
            if( returnType == null )
            {
                returnType = new ReturnTypeScope( line, type );
            }else
            {
                returnType.setReturnType( type );
                returnType.StartLine = returnType.Endline = line;
            }
        }

        public void updateVars()
        {
            inputVarScope.updateCode(vm);
            base.initiateBody(name + " : \n" + inputVarScope.Body);

        }
    }
}



class ReturnTypeScope : Scope
{
   // string 
    private string returnType;

    public ReturnTypeScope( int line ,string returnType ) : base( line, line, returnType)
    {
        this.returnType = returnType;
    }

    public void setReturnType(string type)
    {
        returnType = type;
    }

    public override bool hasError()
    {
        return true ;   
    }

    public override void updateCode(VariableManager vm)
    {
        throw new System.NotImplementedException();
    }
}

