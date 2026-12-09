using System;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Il_call_operator : ParseElement
    {
        public Il_call_operatorEnum Value;

        public Il_call_operator(string val, Verifier pVerifier)
            : base(pVerifier)
        {
            Value = (Il_call_operatorEnum)Enum.Parse(typeof(Il_call_operatorEnum), val.ToUpper());
        }

        
        public override bool Verify()
        {
            return true;
        }
    }
}