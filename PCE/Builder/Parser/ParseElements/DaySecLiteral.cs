namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class DaySecLiteral : ParseElement
    {
        
        public float Value;

        
        public DaySecLiteral(float pDaySec, Verifier pVerifier)
            : base(pVerifier)
        {
            Value = pDaySec;
        }
    }

}