namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Il_expr_operator : ParseElement
    {
        public string StringValue;
        public Il_expr_operatorEnum Value;

        public Il_expr_operator(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public Il_expr_operator(Il_expr_operatorEnum il_expr_operatorEnum, Verifier pVerifier)
            : base(pVerifier)
        {
            Value = il_expr_operatorEnum;
        }

        public Il_expr_operator(string pValue, Verifier pVerifier)
            : base(pVerifier)
        {
            StringValue = pValue;
            Value = Parse(pValue);
        }

        public static bool Is_expr_oprator(string opStr)
        {
            return Parse(opStr) != Il_expr_operatorEnum.None;
        }

        public static Il_expr_operatorEnum Parse(string Pil_exp_Op)
        {
            switch (Pil_exp_Op.ToUpper())
            {
                case "AND":
                    {
                        return Il_expr_operatorEnum.AND;
                    }
                case "&":
                    {
                        return Il_expr_operatorEnum.ANDSign;
                    }
                case "OR":
                    {
                        return Il_expr_operatorEnum.OR;
                    }
                case "XOR":
                    {
                        return Il_expr_operatorEnum.XOR;
                    }
                case "ANDN":
                    {
                        return Il_expr_operatorEnum.ANDN;
                    }
                case "&N":
                    {
                        return Il_expr_operatorEnum.AndSignN;
                    }
                case "ORN":
                    {
                        return Il_expr_operatorEnum.ORN;
                    }
                case "XORN":
                    {
                        return Il_expr_operatorEnum.XORN;
                    }
                case "ADD":
                    {
                        return Il_expr_operatorEnum.ADD;
                    }
                case "SUB":
                    {
                        return Il_expr_operatorEnum.SUB;
                    }
                case "MUL":
                    {
                        return Il_expr_operatorEnum.MUL;
                    }
                case "DIV":
                    {
                        return Il_expr_operatorEnum.DIV;
                    }
                case "MOD":
                    {
                        return Il_expr_operatorEnum.MOD;
                    }
                case "GT":
                    {
                        return Il_expr_operatorEnum.GT;
                    }
                case "GE":
                    {
                        return Il_expr_operatorEnum.GE;
                    }
                case "EQ ":
                    {
                        return Il_expr_operatorEnum.EQ;
                    }
                case "LT":
                    {
                        return Il_expr_operatorEnum.LT;
                    }
                case "LE":
                    {
                        return Il_expr_operatorEnum.LE;
                    }
                case "NE":
                    {
                        return Il_expr_operatorEnum.NE;
                    }
            } //swith end
            return Il_expr_operatorEnum.None;
        }

        
        public override bool Verify()
        {
            return Value != Il_expr_operatorEnum.None;
        }
    }
}