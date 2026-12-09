using DXS.PCE.DataTypes;
using DXS.PCE.VariableManagement;

namespace DXS.PCE.FFB.ST_IL.Blocks.Scops.VarableScope
{
    public class InputVarScope : Scope
    {
        private bool retainVar;
        private string retainVars;
        private string nonRetainVars;

        public InputVarScope(int startLine, int endLine, string body, bool retainVar) : 
            base(startLine, endLine, body)
        {
            this.retainVar = retainVar;
        }
        

        public override bool hasError()
        {
            throw new System.NotImplementedException();
        }

        public override void updateCode(VariableManager vm)
        {
            if( vm.InputVars.Count != 0 )
            {
                this.retainVars = "\tvar_input " + "retain" + "\n";
                this.nonRetainVars = "\tvar_input " + "non_retain" + "\n";
                for( int i = 0; i < vm.InputVars.Count ; i ++ )
                {
                  //  if( vm.InputVars[i].Retain )
                 //       this.retainVars += "\t\t"  + vm.InputVars[i].FullDisplayName + " : " 
                 //           + vm.InputVars[i].TypeName + ":=" + ";\n";
                 //   else 
                  //  this.nonRetainVars += "\t\t" + vm.InputVars[i].FullDisplayName + " : " + vm.InputVars[i].TypeName + ";\n";
                    this.nonRetainVars += VariableCodeGenerator.getVariabeDeclerationCode( vm.InputVars[ i ]);
                }

                Body = (this.retainVars.Split('\n').Length > 2 ? this.retainVars + "\tend_var\n\n": "") +
                       (this.nonRetainVars.Split('\n').Length > 2 ? this.nonRetainVars + "\tend_var" : "");

            }
        }
    }
}