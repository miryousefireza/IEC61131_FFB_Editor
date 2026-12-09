using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class EnumeratedOrVariable : Expression
    {
        
        public Enumerated_Value enumerated_Value;

        
        public bool IsVariable;

        
        public string RawName;

        
        public VariableRefrence variableRefrence;

        
        public EnumeratedOrVariable(string pName, Verifier pVerifier)
            : base(pVerifier)
        {
            RawName = pName;
        }

        
        public Expression Data
        {
            get
            {
                if (IsVariable)
                    return variableRefrence;
                else
                    return enumerated_Value;
            }
        }

        
        public override bool Verify()
        {
            DataType eType = TypeManager.Instance.FindEnumType(RawName);
            if (eType != null)
            {
                IsVariable = false;
                enumerated_Value = new Enumerated_Value(verifier, eType.Name, RawName);
                enumerated_Value.StartPosition = StartPosition;
                enumerated_Value.EndPosition = EndPosition;
            }
            else
            {
                IsVariable = true;
                variableRefrence = new SimpleVarRefrence(verifier, RawName);
                variableRefrence.StartPosition = StartPosition;
                variableRefrence.EndPosition = EndPosition;
            }
            return Data.Verify();
        }

        
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            generatedCode = new Dictionary<string, string>();


            if (IsVariable)
            {
                initializationCode = "";
                return variableRefrence.GetCode(identation);
            }
            else
            {
                initializationCode = "";
                return enumerated_Value.GetCode(identation);
            }
        }

        public override string DefaultCast
        {
            get { return null; }
        }

        public override DataType NonCastResultType
        {
            get
            {
                return IsVariable ? variableRefrence.getResultType() : enumerated_Value.getResultType();
            }
        }

        
        public override string ToString()
        {
            return Data.ToString();
        }
    }
}