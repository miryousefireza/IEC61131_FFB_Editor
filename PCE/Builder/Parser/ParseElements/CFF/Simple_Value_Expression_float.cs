namespace DXS.PCE.Builder.Parser.ParseElements.CFF
{
    public class Simple_Value_Expression_float : Simple_Value_Expression
    {
        private float fvalue;

        public Simple_Value_Expression_float(Verifier vm)
            : base(vm)
        {
        }

        public float Value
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