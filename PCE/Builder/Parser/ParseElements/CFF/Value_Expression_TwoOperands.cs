namespace DXS.PCE.Builder.Parser.ParseElements.CFF
{
    public class Value_Expression_TwoOperands : Value_Expression
    {
        private Simple_Value_Expression lhssimple_Value_Expression;
        private char op;

        private Value_Expression rhs_Value_Expression;
        private Simple_Value_Expression rhssimple_Value_Expression;

        public Value_Expression_TwoOperands(Verifier vm)
            : base(vm)
        {
        }

        public Simple_Value_Expression LHSSimple_Value_Expression
        {
            get { return lhssimple_Value_Expression; }
            set { lhssimple_Value_Expression = value; }
        }

        public char Op
        {
            get { return op; }
            set { op = value; }
        }

        public Value_Expression RHS_Value_Expression
        {
            get { return rhs_Value_Expression; }
            set { rhs_Value_Expression = value; }
        }

        public Simple_Value_Expression RHSSimple_Value_Expression
        {
            get { return rhssimple_Value_Expression; }
            set { rhssimple_Value_Expression = value; }
        }

        public override string ToString()
        {
            if (rhssimple_Value_Expression != null)
                return lhssimple_Value_Expression.ToString() + op + rhssimple_Value_Expression;
            else
                return lhssimple_Value_Expression.ToString() + op + rhs_Value_Expression;
        }
    }
}