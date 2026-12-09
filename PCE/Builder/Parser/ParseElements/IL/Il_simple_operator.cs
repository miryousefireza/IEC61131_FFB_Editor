namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Il_simple_operator : ParseElement
    {
        public string StringValue;
        public Il_simple_operatorEnum Value;

        public Il_simple_operator(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public Il_simple_operator(Il_simple_operatorEnum op, Verifier pVerifier)
            : base(pVerifier)
        {
            Value = op;
        }

        public Il_simple_operator(string opStr, Verifier pVerifier)
            : base(pVerifier)
        {
            StringValue = opStr;
            Value = Parse(opStr);
        }

        
        public override bool Verify()
        {
            return Value != Il_simple_operatorEnum.None;
        }

        public static bool IsSimpleOperator(string strOp)
        {
            return Parse(strOp) != Il_simple_operatorEnum.None;
        }

        public static Il_simple_operatorEnum Parse(string Pil_simple_Op)
        {
            switch (Pil_simple_Op.ToUpper())
            {
                case "LD":
                    {
                        return Il_simple_operatorEnum.LD;
                    }
                case "LDN":
                    {
                        return Il_simple_operatorEnum.LDN;
                    }
                case "ST":
                    {
                        return Il_simple_operatorEnum.ST;
                    }
                case "STN":
                    {
                        return Il_simple_operatorEnum.STN;
                    }
                case "NOT":
                    {
                        return Il_simple_operatorEnum.NOT;
                    }
                case "S":
                    {
                        return Il_simple_operatorEnum.S;
                    }
                case "R":
                    {
                        return Il_simple_operatorEnum.R;
                    }
                case "S1":
                    {
                        return Il_simple_operatorEnum.S1;
                    }
                case "R1":
                    {
                        return Il_simple_operatorEnum.R1;
                    }
                case "CLK":
                    {
                        return Il_simple_operatorEnum.CLK;
                    }
                case "CU":
                    {
                        return Il_simple_operatorEnum.CU;
                    }
                case "CD":
                    {
                        return Il_simple_operatorEnum.CD;
                    }
                case "PV":
                    {
                        return Il_simple_operatorEnum.PV;
                    }
                case "IN":
                    {
                        return Il_simple_operatorEnum.IN;
                    }
                case "PT":
                    {
                        return Il_simple_operatorEnum.PT;
                    }
            } //swith end
            return Il_simple_operatorEnum.None;
        }

        public bool IsSetAccumulatorOperator()
        {
            switch (Value)
            {
                case Il_simple_operatorEnum.LD:
                    {
                        return true;
                    }
                case Il_simple_operatorEnum.LDN:
                    {
                        return true;
                    }
                default:
                    return false;
            } //switch end		
        }
    }
}