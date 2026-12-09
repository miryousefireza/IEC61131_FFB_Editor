namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class DayHourLiteral : ParseElement
    {
        
        public int Value;

        
        public DayHourLiteral(int pValue, Verifier pVerifier)
            : base(pVerifier)
        {
            Value = pValue;
        }
    }
}