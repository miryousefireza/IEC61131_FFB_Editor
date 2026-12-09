namespace DXS.PCE.Builder.Parser.ParseElements.CFF
{
    public class Value_Expression_Simple : Value_Expression
    {
        private Simple_Value_Expression simple_Value_Expression;

        public Value_Expression_Simple(Verifier vm)
            : base(vm)
        {
        }

        public Simple_Value_Expression Simple_Value_Expression
        {
            get { return simple_Value_Expression; }
            set { simple_Value_Expression = value; }
        }
    }
}