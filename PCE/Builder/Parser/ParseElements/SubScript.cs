using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class SubScript : ParseElement
    {
        public Expression Data;

        public SubScript(Verifier pverifier, Expression expression)
            : base(pverifier)
        {
            Data = expression;
            verifier = pverifier;
        }

        
        public override bool Verify()
        {
            if (Data == null)
                return false;
            if (!Data.Verify())
                return false;
            if (
                !TypeManager.Instance.IsSubType(Data.getResultType(),
                                                TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY_INT]))
            {
                verifier.ShowVerificationError(Data.StartPosition, Data.EndPosition, "Subscript should be \"int\"");
                return false;
            }
            return true;
        }

        
        public override DataType getResultType()
        {
            return Data.getResultType();
        }

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            return Data.GetCode(identation);
        }
    }
}