using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    
        public class Il_operand_Constant : Il_operand
        {
            public Il_operand_Constant(Verifier pVerifier)
                : base(pVerifier)
            {
            }

            public Constant constantValue;

            
            public override bool Verify()
            {
                if (constantValue != null)
                    return constantValue.Verify();
                else
                    return false;
            }

            
            public override DataType getResultType()
            {
                return constantValue.getResultType();
            }

            public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                           List<Mapping> mapping, ref Position generatedCodePosition, int identation)
            {
                initializationCode = "";
                generatedCode = new Dictionary<string, string>();


                return constantValue.GetCode(identation);
            }
        }
    
}