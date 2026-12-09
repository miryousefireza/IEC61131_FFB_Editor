using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Var_specification_ARRAY : Var_specification
    {
        public Var_specification_ARRAY(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public Subranges ArraySubranges;
        public string ArrayTypeName;

        
        public override bool VerifyInitialization(Var_initialization var_initialization)
        {
            bool result = true;
            if (!(var_initialization is Var_Initialization_array))
            {
                verifier.ShowVerificationError(var_initialization.StartPosition, var_initialization.EndPosition,
                                               "Number of initialization cells differs from number of number of declaration cells");
                return false;
            }
            Var_Initialization_array array_Initialization = (Var_Initialization_array)var_initialization;
            DataType cellType = TypeManager.Instance.GetDataType(ArrayTypeName);
            if (ArraySubranges.Count == 1)
            {
                if (ArraySubranges[0].ElementCount != array_Initialization.array_Initialization.CellCount)
                {
                    verifier.ShowVerificationError(this.StartPosition, array_Initialization.EndPosition,
                                                   "Wrong Number of initialization cells: \"" +
                                                   ArraySubranges[0].ElementCount +
                                                   " initialization cells expected");
                    return false;
                }
                for (int i = 0; i <= ArraySubranges[0].ElementCount - 1; i++)
                {
                    ArrayCell_initialization cellInit = array_Initialization.array_Initialization[i];

                    if (!cellType.IsDataTypeOf(cellInit.toValue))
                    {
                        verifier.ShowVerificationError(cellInit.StartPosition, cellInit.EndPosition,
                                                       "TypeMismatch: Type \"" + cellInit.toValue +
                                                       "\" cannot be assigned to type \"" + cellType.Name + "\"");
                        result = false;
                    }
                }
            }
            else
            {
                if (ArraySubranges.Count != array_Initialization.array_Initialization.CellCount)
                {
                    verifier.ShowVerificationError(this.StartPosition, array_Initialization.EndPosition,
                                                   "Wrong Number of initialization cells: \"" +
                                                   ArraySubranges.Count + " initialization cells expected");
                    return false;
                }
                for (int i = 0; i <= ArraySubranges.Count - 1; i++)
                {
                    if (array_Initialization.array_Initialization[i] is ArrayCell_initialization_RecursiveArray)
                        if (ArraySubranges[i].ElementCount !=
                            ((ArrayCell_initialization_RecursiveArray)array_Initialization.array_Initialization[i]).
                                Value.CellCount)
                        {
                            verifier.ShowVerificationError(this.StartPosition, array_Initialization.EndPosition,
                                                           "Wrong Number of initialization cells: \"" +
                                                           ArraySubranges[i].ElementCount +
                                                           " initialization cells expected");
                            return false;
                        }

                    ArrayCell_initialization cellInit = array_Initialization.array_Initialization[i];
                    if (!cellType.IsDataTypeOf(cellInit.toValue))
                    {
                        verifier.ShowVerificationError(cellInit.StartPosition, cellInit.EndPosition,
                                                       "TypeMismatch: Type \"" + cellInit.toValue +
                                                       "\" cannot be assigned to type \"" + cellType.Name + "\"");
                        result = false;
                    }
                    //	if(!(cellInit.()
                }
            }

            return result;
        }

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            //string label = "L" + lineNumber + ": "+getCheckingBreakpointCode(lineNumber);
            //lineNumber++;
            return ArrayTypeName + " " + ArraySubranges.GetCode(identation);
        }
    }
}