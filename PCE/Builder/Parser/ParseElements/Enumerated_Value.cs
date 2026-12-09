using System;
using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Enumerated_Value : Expression
    {
        
        public string enumerated_type_name;

        
        public string enumerated_value;

        
        public Enumerated_Value(Verifier pVerifier,
                                string pEnumerated_type_name,
                                string pEnumerated_value)
            : base(pVerifier)
        {
            enumerated_type_name = pEnumerated_type_name;
            enumerated_value = pEnumerated_value;
        }

        
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            return enumerated_value;
        }

        public DataType DataType
        {
            get {
                return enumerated_type_name.Trim() != "" ? TypeManager.Instance.GetDataType(enumerated_type_name) : TypeManager.Instance.FindEnum(enumerated_value);
            }
        }

        
        public override bool Verify()
        {
            if (enumerated_type_name.Trim() == "")
            {
                if (TypeManager.Instance.FindEnumType(enumerated_type_name) == null)
                {
                    verifier.ShowVerificationError(StartPosition, EndPosition,
                                                   "Undeclared Enumerated " + enumerated_value);
                    return false;
                }
            }
            else if (TypeManager.Instance.FindEnum(enumerated_type_name, enumerated_value) == null)
            {
                verifier.ShowVerificationError(StartPosition, EndPosition,
                                               "Undeclared Enumerated " + enumerated_type_name + "." + enumerated_value);
                return false;
            }
            return true;
        }

        public override string DefaultCast
        {
            get { return ""; }
        }

        public override DataType NonCastResultType
        {
            get { return DataType; }
        }
    }
}