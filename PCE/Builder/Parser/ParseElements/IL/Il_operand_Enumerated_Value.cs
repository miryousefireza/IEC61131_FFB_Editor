using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Il_operand_Enumerated_Value : Il_operand
    {
        public Il_operand_Enumerated_Value(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public Enumerated_Value enumeratedValue;

        
        public override bool Verify()
        {
            if (enumeratedValue != null)
                return enumeratedValue.Verify();
            return false;
        }

        
        public override DataType getResultType()
        {
            return enumeratedValue.getResultType();
        }
    }
}