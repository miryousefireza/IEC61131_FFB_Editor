namespace DXS.PCE.Builder.Parser.ParseElements
{
    public abstract class VariableName : ParseElement
    {
        public VariableName(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public abstract string Name { get; set; }
    }
}