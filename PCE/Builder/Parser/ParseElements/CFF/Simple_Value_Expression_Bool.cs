namespace DXS.PCE.Builder.Parser.ParseElements.CFF
{
    public class Simple_Value_Expression_Bool : Simple_Value_Expression
    {
        private bool fValue;

        public Simple_Value_Expression_Bool(Verifier vm)
            : base(vm)
        {
        }

        public bool Value
        {
            get { return fValue; }
            set { fValue = value; }
        }

        public override string ToString()
        {
            return Value.ToString();
        }
    }
}