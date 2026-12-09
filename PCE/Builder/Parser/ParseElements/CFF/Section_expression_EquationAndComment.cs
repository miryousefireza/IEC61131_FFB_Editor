namespace DXS.PCE.Builder.Parser.ParseElements.CFF
{
    public class Section_expression_EquationAndComment : Section_expression
    {
        private string comment;
        private Equation equation;

        public Section_expression_EquationAndComment(Verifier verifier)
            : base(verifier)
        {
        }

        public string Comment
        {
            get { return comment; }
            set { comment = value; }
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