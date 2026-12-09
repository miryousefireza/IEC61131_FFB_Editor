using System;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Il_jump_operator : ParseElement
    {
        public Il_jump_operatorEnum Value;

        public Il_jump_operator(string val, Verifier pVerifier)
            : base(pVerifier)
        {
            Value = (Il_jump_operatorEnum)Enum.Parse(typeof(Il_jump_operatorEnum), val.ToUpper());
        }

        /// <summary>
        /// Overrided Verify
        /// </summary>
        /// <returns></returns>
        public override bool Verify()
        {
            return true;
        }
    }
}