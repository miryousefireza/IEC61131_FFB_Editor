namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class DayLiteral : ParseElement
    {
        
        public int Value;

        
        public DayLiteral(int pValue, Verifier pVerifier)
            : base(pVerifier)
        {
            Value = pValue;
        }

        
        public override string ToString()
        {
            return Value.ToString();
        }
    }
}