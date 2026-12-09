using DXS.PCE.Builder.Parser.ParseElements.IL;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class IL_ParamElement_ilOperandBoolean : IL_ParamElement_ilOperand
    {
        public IL_ParamElement_ilOperandBoolean(bool Value, Verifier pVerifier)
            : base(pVerifier)
        {
            IsNot = Value;
        }

        public bool IsNot = false;
    }
}