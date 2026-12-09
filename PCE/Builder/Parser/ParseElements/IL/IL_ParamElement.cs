namespace DXS.PCE.Builder.Parser.ParseElements
{
    public abstract class IL_ParamElement : ParseElement
    {
        public IL_ParamElement(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public IL_ParamType paramType;
    }
}