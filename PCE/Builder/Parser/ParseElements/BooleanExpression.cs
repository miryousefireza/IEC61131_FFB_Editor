namespace DXS.PCE.Builder.Parser.ParseElements
{
    public abstract class BooleanExpression : Expression
    {
        protected BooleanExpression(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public override string DefaultCast
        {
            get { return ""; }
        }
    }
}