namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Il_assign_out_operator : ParseElement
    {
        public Il_assign_out_operator(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public string VariableName;
        public bool not;
    }

}