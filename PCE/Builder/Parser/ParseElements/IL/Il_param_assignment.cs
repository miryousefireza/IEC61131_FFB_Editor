namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Il_param_assignment : Il_param_instruction
    {
        ///il_assign_operator ( il_operand | ( '(' EOL {EOL} simple_instr_list ')' ) )
        public Il_param_assignment(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public string VariableName; // VariableName ':='
        public Il_operand il_operand;
        public Il_Instructions simple_instr_list;

        
        public override bool Verify()
        {
            bool result = true;
            if (il_operand != null)
                if (!il_operand.Verify())
                    result = false;
            if (simple_instr_list != null)
                if (!simple_instr_list.Verify())
                    result = false;
            return result;
        }
    }
}