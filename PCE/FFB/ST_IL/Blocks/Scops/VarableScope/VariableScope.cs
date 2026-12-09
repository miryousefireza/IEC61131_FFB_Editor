using System;

namespace DXS.PCE.FFB.ST_IL.Blocks.Scops.VarableScope
{
    public class VariableScope : Scope
    {
        private readonly Scope[] variablesScope;

        public VariableScope( string Body, int startLine, int endLine, int NumberOfVariableScopes )
            : base( startLine, endLine, Body){
            variablesScope = new Scope[ NumberOfVariableScopes ];
        }

        public override bool hasError()
        {
            return true;
        }

        public override void updateCode( VariableManagement.VariableManager vm )
        {
            Body = "var\n\t";
            int startLine = this.StartLine + 2;
            for (int i = 0; i < variablesScope.Length; i++)
            {
                variablesScope[ i ].updateCode(vm);
                Body += variablesScope[i].Body + "\n";
                variablesScope[ i ].StartLine = startLine;
                variablesScope[ i ].Endline = variablesScope[i].StartLine +
                                            variablesScope[i].Body.Split('\n').Length +
                                            variablesScope[i].StartLine;
                startLine = variablesScope[i].Endline + 2;
            }
            Body += "\n" + "end_var"; 
        }
    }
}