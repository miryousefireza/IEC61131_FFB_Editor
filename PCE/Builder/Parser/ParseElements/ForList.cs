namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class ForList : ParseElement
    {
        public ForList(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public Expression FromExpression;
        public Expression ToExpression;
        public Expression ByExpression;

        
        public override bool Verify()
        {
            bool result = true;
            if (!(FromExpression.Verify()) ||
                !(ToExpression.Verify()))
                result = false;
            if (ByExpression != null)
                if (!ByExpression.Verify())
                    result = false;
            return result;
        }
    }
}