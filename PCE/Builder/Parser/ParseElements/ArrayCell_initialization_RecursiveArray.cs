using System.Collections.Generic;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class ArrayCell_initialization_RecursiveArray : ArrayCell_initialization
    {
        private ArrayCell_initialization_RecursiveArray(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        
        public Array_Initialization Value;

        
        //public override Value toValue
        //{
        //    get
        //    {
        //    return Value.toValue;
        //}
        //   }
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            return Value.GetCode(identation);
        }
    }
}