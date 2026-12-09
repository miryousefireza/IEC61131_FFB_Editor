namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class IL_ParamElement_SimpleInstructionList : IL_ParamElement
    {
        public IL_ParamElement_SimpleInstructionList(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public string ParameterName; // it is "variable_name" in grammer
        public Il_Instructions SimpleInstructionList;

        
        public override bool Verify()
        {
            if (SimpleInstructionList != null)
                return SimpleInstructionList.Verify();
            return true;
        }
    }
}