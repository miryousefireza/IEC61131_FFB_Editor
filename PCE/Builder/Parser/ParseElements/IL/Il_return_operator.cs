using System;
using System.Collections.Generic;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Il_return_operator : ParseElement
    {
        public Il_return_operatorEnum Value;

        public Il_return_operator(string val, Verifier pVerifier)
            : base(pVerifier)
        {
            Value = (Il_return_operatorEnum)Enum.Parse(typeof(Il_return_operatorEnum), val.ToUpper());
        }

        
        public override bool Verify()
        {
            return true;
        }

        //RAZAVI
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            string localIdent = ConfigFile.getTabs(identation);
            generatedCode = new Dictionary<string, string>();


            switch (Value)
            {
                case Il_return_operatorEnum.RET:
                    {
                        return localIdent + "return ;";
                    }
                case Il_return_operatorEnum.RETC:
                    {
                        return localIdent + "if ((int)(Accumulator)) return ;";
                    }
                case Il_return_operatorEnum.RETCN:
                    {
                        return localIdent + "if !((int)(Accumulator)) return ;";
                    }
            }

            return "";
        }
    }
}