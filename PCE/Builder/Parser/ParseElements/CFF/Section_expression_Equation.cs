namespace DXS.PCE.Builder.Parser.ParseElements.CFF
{
    public class Section_expression_Equation : Section_expression
    {
        private Equation equation;

        public Section_expression_Equation(Verifier verifier)
            : base(verifier)
        {
        }

        public Equation Equation
        {
            get { return equation; }
            set { equation = value; }
        }

        public override string ToString()
        {
            return Equation.ToString();
        }
    }
}