namespace DXS.PCE.Builder.Parser.ParseElements.CFF
{
    public class Simple_Value_Expression_integer : Simple_Value_Expression
    {
        private int fvalue;

        public Simple_Value_Expression_integer(Verifier vm)
            : base(vm)
        {
        }

        public int Value
        {
            get { return fvalue; }
            set { fvalue = value; }
        }

        public override string ToString()
        {
            return Value.ToString();
        }
    }
}