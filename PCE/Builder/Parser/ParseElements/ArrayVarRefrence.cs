using System.Collections.Generic;
using DXS.PCE.Builder.Parser.ParseElements.Literals;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class ArrayVarRefrence : VariableRefrence
    {
        
        public override string Name
        {
            get { return SubscriptedVariableRefrence.Name; }
        }

        
        public VariableRefrence SubscriptedVariableRefrence;

        
        public SubScripts subScripts;

        
        public ArrayVarRefrence(Verifier pverifier)
            : base(pverifier)
        {
        }

        
        public override bool Verify()
        {
            if (SubscriptedVariableRefrence == null)
                return false;
            if (!SubscriptedVariableRefrence.Verify())
                return false;
            var var = Variable;
            if (var == null)
            {
                return false;
            }

            //ResultVarType resVarType = new ResultType(typeof(Array_Type),var.VarType);
            var VarComposition = this.getVariableManagerComposition();
            if (VarComposition != TComposition.Array)
            {
                // Checking that Variable/Identifier is defined as "Structure"
                var resType = SubscriptedVariableRefrence.getVariableManagerType();
                if (!(resType.GetLeafType().BaseType is Array))
                {
                    verifier.ShowVerificationError(StartPosition, EndPosition,
                                                   "Variable/Identifier \"" + Name + "\" is not defined as \"Array\"");
                    return false;
                }


                string CellTypeName = SubscriptedVariableRefrence.getVariableManagerType().Name;

                /// Subrange Count Checking
                var datatype = TypeManager.Instance.GetDataType(CellTypeName);
                var type = (Array)datatype.GetLeafType().BaseType;
                if (type.Dimension.Count != subScripts.Count)
                {
                    if (subScripts.Count > 0)
                        verifier.ShowVerificationError(subScripts[this.subScripts.Count - 1].EndPosition,
                                                       subScripts[this.subScripts.Count - 1].EndPosition,
                                                       "Wrong array subscript count: This vaiable declared with \"" +
                                                       type.Dimension.Count + "\" SubRanges");
                    else
                        verifier.ShowVerificationError(this.StartPosition, this.EndPosition,
                                                       "Wrong array subscript count: This vaiable declared with \"" +
                                                       type.Dimension.Count + "\" SubRanges");
                    return false;
                }

                for (int i = 0; i <= subScripts.Count - 1; i++)
                {
                    if (!subScripts[i].Verify())
                        return false;
                    /// Subrange Type Checking
                    if (
                        !TypeManager.Instance.IsSubType(subScripts[i].getResultType(),
                                                        TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY_INT]))
                    {
                        verifier.ShowVerificationError(StartPosition, EndPosition, "Array Subscript should be integer");
                        return false;
                    }
                    /// Subrange Range Checking
                    if (subScripts[i].Data is ANY_INTLiteral)
                    {
                        //						if (type.Dimension!=null) 
                        //remove above line => removed, to be tested
                        if (!type.Dimension[i].IsInRange((int)((ANY_INTLiteral)subScripts[i].Data).ANYINT_Value))
                        {
                            verifier.ShowVerificationError(subScripts[i].StartPosition, subScripts[i].EndPosition,
                                                           "Subscript out of Range");
                            return false;
                        }
                    }
                }
            }
            return true;
        }

        public override string DefaultCast
        {
            get { return ""; }
        }

        public override DataType NonCastResultType
        {
            get
            {
                var arrayType = SubscriptedVariableRefrence.getResultType();
                var arrayTypeManagerdataType = TypeManager.Instance.GetDataType(arrayType.Name).GetLeafType();
                if (arrayTypeManagerdataType == null || !(arrayTypeManagerdataType.BaseType is Array))
                    return TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY];
                var arrayTypeManagerType = (Array)arrayTypeManagerdataType.BaseType;
                return TypeManager.Instance.GetDataType(arrayTypeManagerType.BaseType.ToString());
            }
        }
        
        public override TComposition getVariableManagerComposition()
        {
            return SubscriptedVariableRefrence.getVariableManagerComposition();
        }

        
        public override DataType getVariableManagerType()
        {
            var ArrayType = SubscriptedVariableRefrence.getVariableManagerType();
            // to find cell type
            var arraydataType = TypeManager.Instance.GetDataType(ArrayType.Name);
            if (!(arraydataType.BaseType is Array))
                return null;
            var array = (Array)arraydataType.BaseType;
            return TypeManager.Instance.GetDataType(array.BaseType.ToString()).GetLeafType();
        }

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            return SubscriptedVariableRefrence.GetCode(identation) + "[" + subScripts.GetCode(identation) + "]";
        }

        public override string ToST()
        {
            var res="";
            res = Name + "[" + subScripts.ToST() + "]" ;
            return res;
        }
    }
}