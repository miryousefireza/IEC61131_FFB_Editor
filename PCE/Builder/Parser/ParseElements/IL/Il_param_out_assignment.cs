namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Il_param_out_assignment : Il_param_instruction
    {
        /// ['NOT'] variable_name'=>' variable:
        public Il_param_out_assignment(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public string VariableNameLeft;
        public string VariableNameRight;
        public bool IsNot;

        
        public override bool Verify()
        {
            return true;
        }
    }
}