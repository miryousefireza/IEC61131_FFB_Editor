namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Il_Instruction_return : Il_Instruction
    {
        public Il_return_operator il_return_operator;

        public Il_Instruction_return(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public Il_Instruction_return(Il_return_operator Value, Verifier pVerifier)
            : base(pVerifier)
        {
            il_return_operator = Value;
        }

        /// <summary>
        /// Overrided Verify
        /// </summary>
        /// <returns></returns>
        public override bool Verify()
        {
            if (il_return_operator != null)
                return il_return_operator.Verify();
            return false;
        }
    }
}