namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class IL_ParamElement_SimpleInstructionListBoolean : IL_ParamElement_SimpleInstructionList
    {
        public IL_ParamElement_SimpleInstructionListBoolean(bool Value, Verifier pVerifier)
            : base(pVerifier)
        {
            IsNot = Value;
        }

        public bool IsNot = false;
    }
}