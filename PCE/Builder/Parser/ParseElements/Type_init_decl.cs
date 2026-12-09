namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Type_init_decl : ParseElement
    {
        public Type_init_decl(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public string TypeName;
        public Spec_init spec_init;
    }
}