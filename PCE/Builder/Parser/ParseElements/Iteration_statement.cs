namespace DXS.PCE.Builder.Parser.ParseElements
{
    public abstract class Iteration_statement : Statement
    {
        /// for_statement | while_statement | repeat_statement | exit_statement
        public Iteration_statement(Verifier pVerifier)
            : base(pVerifier)
        {
        }
    }
}