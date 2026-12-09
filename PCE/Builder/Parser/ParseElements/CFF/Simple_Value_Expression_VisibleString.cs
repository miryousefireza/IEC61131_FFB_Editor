namespace DXS.PCE.Builder.Parser.ParseElements.CFF
{
    public class Simple_Value_Expression_VisibleString : Simple_Value_Expression
    {
        private string fValue;

        public Simple_Value_Expression_VisibleString(Verifier vm)
            : base(vm)
        {
        }

        public string Value
        {
            get { return fValue; }
            set { fValue = value; }
        }

        public override string ToString()
        {
            return Value;
        }
    }

}