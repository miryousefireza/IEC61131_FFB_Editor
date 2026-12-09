namespace DXS.PCE.Builder.Parser.ParseElements.CFF
{
    public class Equation : ParseElement
    {
        private string leftSide;
        private Value_ExpressionList valueList;

        public Equation(Verifier pverifier)
            : base(pverifier)
        {
        }

        public string LeftSide
        {
            get { return leftSide; }
            set { leftSide = value; }
        }

        public Value_ExpressionList ValueList
        {
            get { return valueList; }
            set { valueList = value; }
        }

        //public override string GetCode(out string initializationCode, List<Mapping> mapping,
        //                               ref Position generatedCodePosition, int identation)
        //{
        //    throw new NotImplementedException();
        //}
    }
}