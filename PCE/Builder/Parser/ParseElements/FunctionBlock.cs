using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class FunctionBlock : BasePOU
    {
        public FunctionBlock(Verifier pVerifier)
            : base(pVerifier)
        {
            pouType = PouType.FunctionBlock;
        }

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            return
                body.GetCode(out initializationCode, out generatedCode, mapping, ref generatedCodePosition, identation);
        }
    }
}