namespace DXS.PCE.Builder.Parser.ParseElements
{
    public abstract class Selection_statement : Statement
    {
        
        public Selection_statement(Verifier pVerifier)
            : base(pVerifier)
        {
        }
    } //if_statement | case_statement
}