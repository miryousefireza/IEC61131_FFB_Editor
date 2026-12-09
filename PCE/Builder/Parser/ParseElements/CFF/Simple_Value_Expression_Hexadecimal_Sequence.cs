namespace DXS.PCE.Builder.Parser.ParseElements.CFF
{
    public class Simple_Value_Expression_Hexadecimal_Sequence : Simple_Value_Expression
    {
        //private byte[] fValue;
        //public byte[] Value
        //{
        //    get
        //    {
        //        return fValue;
        //    }
        //    set
        //    {
        //        fValue = value;
        //    }
        //}
        private string hexVal;

        public Simple_Value_Expression_Hexadecimal_Sequence(Verifier vm)
            : base(vm)
        {
        }

        public string HexVal
        {
            get { return hexVal; }
            set { hexVal = value; }
        }

        public override string ToString()
        {
            return hexVal;
        }
    }
}