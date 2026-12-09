namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Spec_init : ParseElement
    {
        public Spec_init(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public Var_specification var_specification;
        public Var_initialization var_Initialization;
    }
}