using System;
using System.Collections.Generic;
using System.Text;
using DXS.PCE.Builder.Parser.calitha.goldparser;

namespace DXS.PCE.Builder.Parser.Semantic
{
    public static class SemanticsIL
    {
        public static void Apply(Rule production, SyntaxStack stack)
        {
            SemanticIL_Program.Apply(production,stack);
            SemanticIL_SubrangeEnum.Apply(production, stack);
            SemanticIL_Declarations.Apply(production, stack);
            SemanticIL_Subscript.Apply(production, stack);
            SemanticIL_Program.Apply(production, stack);
            SemanticIL_Instructions.Apply(production, stack);
        }
    }    
}
    