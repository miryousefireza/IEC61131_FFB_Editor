using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class DOUBLE_CHAR_STRING_LITERAL : ANY_STRING
    {
        //		private WSTRINGValue FValue;
        //		public string Value
        //		{
        //			get { return FValue.Value;}
        //			set { FValue.Value = value;}
        //		}

        
        public DOUBLE_CHAR_STRING_LITERAL(string pValue, Verifier pVerifier)
            : base(pValue, pVerifier)
        {
            //			FValue = new WSTRINGValue(pValue);
        }

        
        public override DataType Type
        {
            get
            {
                ///DataType result = new DataType ();
                DataType result;
                result = (TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.WSTRING]);
                //result.Add(base.Type); 
                return result;
            }
        }

        
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            string inner = (Value == null) ? "" : Value.ToString();
            return ("\"" + inner + "\"");
        }

        
        public override bool Verify()
        {
            return true;
        }

        ///Overrided "toValue"
        ////		public override Value toValue
        ////		{
        ////			get{return FValue;}
        ////		}
    }
}