namespace DXS.PCE.Builder.Parser.ParseElements.CFF
{
    public class Simple_Value_Expression_Exp : Simple_Value_Expression
    {
        private float fbase;
        private float fExp;

        public Simple_Value_Expression_Exp(Verifier vm)
            : base(vm)
        {
        }

        public float Base
        {
            get { return fbase; }
            set { fbase = value; }
        }

        public float Exp
        {
            get { return fExp; }
            set { fExp = value; }
        }

        public override string ToString()
        {
            return fbase + " e " + fExp;
        }
    }
}