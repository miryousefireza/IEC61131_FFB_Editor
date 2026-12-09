using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class SimpleVarRefrence : VariableRefrence
    {
        public override string Name
        {
            get { return varName.Name; }
        }

        public VariableName varName;

        
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();

            
            string result = varName.Name;
      
            return result;
        }

        public override string ToST()
        {
            return this.Name;
        }

        public SimpleVarRefrence(Verifier pverifier, string pName)
            : base(pverifier)
        {
            varName = new SymbolicVarName(pName, pverifier);
        }

        public SimpleVarRefrence(Verifier pverifier, DirectVariableName pName)
            : base(pverifier)
        {
            varName = new DirectVariableName(pName, pverifier); // Name syntax is an array of integers and "."
        }

        
        public override bool Verify()
        {
            if (varName == null)
                return false;
            if (varName is DirectVariableName)
                return true;
            var var = Variable;
            if (var == null)
            {
                return false;
            }
            if (varName is SymbolicVarName)
                // in order to Correct varName refrence's Case Sensivity to make var refrence's varName exactly equal to variable name (because generated code might may be case-senesitive)
                varName.Name = var.Name;

            //DataType resType = getResultType()[0];
            //if (this.ResultVarType!=resType)
            //{
            //    verifier.ShowVerificationError(StartPosition,EndPosition,"Variable/Identifier \""+this.Name+"\" is not defined as "+resType.Name+"\"");
            //    return false;							
            //}
            return true;
        }

        
        public override DataType NonCastResultType
        {
            get
            {
                if (varName is DirectVariableName)
                {
                    switch (((DirectVariableName) varName).directVarSize)
                    {
                        case DirectVarSize.X:
                            return TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.BOOL];
                        case DirectVarSize.None:
                            goto case DirectVarSize.X;
                        case DirectVarSize.B:
                            return TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.BYTE];
                        case DirectVarSize.W:
                            return TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.WORD];
                        case DirectVarSize.D:
                            return TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.DWORD];
                        case DirectVarSize.L:
                            return TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.LWORD];
                        default:
                            return TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.LWORD];
                    }
                }
                var var = verifier.VariableManager.getVariableByName(Name);
                var res = var != null ? var.ActualType : TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY];
                return res;
            }
        }

        public override DataType getVariableManagerType()
        {
            var var = VariableManager.getVariableByName(Name);
            if (var == null)
                return TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY];
            var dt = var.VariableType();
            return dt != null ? dt.GetLeafType() : TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY];
            //return TypeManager.Instance.getDataType(((Derived)var.VariableType()).Name);
        }

        
        public override TComposition getVariableManagerComposition()
        {
            var var = VariableManager.FindVariable(Name);
            return var == null ? TComposition.None : TypeManager.Instance.GetDataType(var.TypeName).getComposition();
        }

        public override string DefaultCast
        {
            get { return ""; }
        }

    }
}