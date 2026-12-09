namespace DXS.PCE.Builder.Parser.ParseElements
{
    public abstract class CaseValue : ParseElement
    {
        public CaseValue(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public CaseValueType caseValueType;
    }
}