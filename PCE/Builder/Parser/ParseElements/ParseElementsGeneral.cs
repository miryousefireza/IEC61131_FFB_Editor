using DXS.PCE.Builder.Parser.ParseElements.Literals;
using DXS.PCE.DataTypes;
using Enum = System.Enum;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class ParseElementsGeneral
    {
        public static ANYStringValueLiteral getIntLiteralObject(string type_name, long Value, Verifier pVerifier)
        {
            switch (type_name.ToUpper())
            {
                //'SINT' | 'INT' | 'DINT' | 'LINT'
                case "SINT":
                    {
                        return (new SINTLiteral((sbyte)(Value), pVerifier));
                    }
                case "INT":
                    {
                        return (new INTLiteral((short)(Value), pVerifier));
                    }
                case "DINT":
                    {
                        return (new DINTLiteral((int)(Value), pVerifier));
                    }
                case "LINT":
                    {
                        return (new LINTLiteral(Value, pVerifier));
                    }
                //'USINT' | 'UINT' | 'UDINT'  | 'ULINT'
                case "USINT":
                    {
                        return (new USINTLiteral((byte)(Value), pVerifier));
                    }
                case "UINT":
                    {
                        return (new UINTLiteral((ushort)(Value), pVerifier));
                    }
                case "UDINT":
                    {
                        return new UDINTLiteral((uint)Value, pVerifier);
                    }
                case "ULINT":
                    {
                        return (new ULINTLiteral((ulong)(Value), pVerifier));
                    }
                default:
                    {
                        return null;
                    }
            } /// switch end
        }

        public static ANYStringValueLiteral getRealLiteralObject(string type_name, double Value, Verifier pVerifier)
        {
            switch (type_name.ToUpper())
            {
                //'REAL' | 'LREAL'

                case "REAL":
                    {
                        return (new REALLiteral((float)Value, pVerifier));
                    }
                case "LREAL":
                    {
                        return new LREALLiteral(Value, pVerifier);
                    }
                default:
                    {
                        return null;
                    }
            } /// switch end
        }

        public static ANYStringValueLiteral getBitStringLiteralObject(string type_name, ulong Value, Verifier pVerifier)
        {
            switch (type_name.ToUpper())
            {
                //'BYTE' | 'WORD' | 'DWORD' | 'LWORD'
                case "BYTE":
                    {
                        return (new BYTELiteral((byte)Value, pVerifier));
                    }
                case "WORD":
                    {
                        return (new WORDLiteral((int)(Value), pVerifier));
                    }
                case "DWORD":
                    {
                        return (new DWORDLiteral((long)(Value), pVerifier));
                    }
                case "LWORD":
                    {
                        return (new LWORDLiteral(Value, pVerifier));
                    }

                default:
                    {
                        return null;
                    }
            } /// switch end
        }

        public ANY_INTLiteral getIntObject(ulong Value, Verifier pVerifier)
        {
            ANY_INTLiteral result;
            switch ((LiteralType)Enum.Parse(typeof(LiteralType), TypeDefsGeneral.GetAnyIntType(Value.ToString())))
            {
                case LiteralType.DINT:
                    {
                        result = new DINTLiteral((int)Value, pVerifier);
                        break;
                    }
                case LiteralType.INT:
                    {
                        result = new INTLiteral((short)Value, pVerifier);
                        break;
                    }
                case LiteralType.LINT:
                    {
                        result = new LINTLiteral((long)Value, pVerifier);
                        break;
                    }
                case LiteralType.SINT:
                    {
                        result = new SINTLiteral((sbyte)Value, pVerifier);
                        break;
                    }
                case LiteralType.UDINT:
                    {
                        result = new UDINTLiteral((uint)Value, pVerifier);
                        break;
                    }
                case LiteralType.UINT:
                    {
                        result = new UINTLiteral((ushort)Value, pVerifier);
                        break;
                    }
                case LiteralType.ULINT:
                    {
                        result = new ULINTLiteral(Value, pVerifier);
                        break;
                    }
                case LiteralType.USINT:
                    {
                        result = new USINTLiteral((byte)Value, pVerifier);
                        break;
                    }
                default:
                    {
                        result = null;
                        break;
                    }
            } // switch case end
            return result;
        }
    }
}