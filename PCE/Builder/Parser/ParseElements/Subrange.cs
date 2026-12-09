using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Subrange : Constant
    {
        public Subrange(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public int RangeStart;
        public int RangeEnd;

        public bool IsInRange(int Value)
        {
            return ((Value >= RangeStart) && (Value <= RangeEnd));
        }

        public int ElementCount
        {
            get { return RangeEnd - RangeStart + 1; }
        }
        public override Value toValue
        {

            get { return new LiteralValue(""); }
        }

        protected override string getSimpleCode()
        {
            return "";
        }

        public override string DefaultCast
        {
            get { return ""; }
        }

    }
}