namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class DayMinLiteral : ParseElement
    {
        
        public int Value;

        
        public DayMinLiteral(int pValue, Verifier pVerifier)
            : base(pVerifier)
        {
            Value = pValue;
        }
    }
}