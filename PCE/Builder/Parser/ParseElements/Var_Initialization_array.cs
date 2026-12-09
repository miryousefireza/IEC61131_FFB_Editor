using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Var_Initialization_array : Var_initialization
    {
        public Var_Initialization_array(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public Array_Initialization array_Initialization;

        
        public override Value toValue
        {
            get { return array_Initialization.toValue; }
        }

        public override bool VerifyDataType(TypeManager pTypeManager, DataType dt)
        {
            dt = dt.GetLeafType();
            if (dt.getComposition() != TComposition.Array)
            {
                verifier.ShowVerificationError(new Position(0, 0, 0), new Position(0, 0, 0),
                                               "Initialiation Type Mismatch (\"" + dt.Name + "\" expected)");
                return false;
            }
            if (array_Initialization.CellCount != ((Array)dt.BaseType).Dimension.Count)
            {
                verifier.ShowVerificationError(new Position(0, 0, 0), new Position(0, 0, 0),
                                               "Wrong number of array elements (\"" + array_Initialization.CellCount +
                                               "\" expected)");
                return false;
            }

            foreach (ArrayCell_initialization arrayCellInit in this.array_Initialization)
                switch (arrayCellInit.type)
                {
                    case Array_initializationCellType.SimpleValue:
                        {
                            //						if (((ArrayCell_initialization_Simple)arrayCellInit).Value.type.!= ((ARRAY)dt.BaseType).BaseType
                            break;
                        }
                    case Array_initializationCellType.RecursiveArrayInitialization:
                        {
                            break;
                        }
                }
            ///				return pTypeManager.IsSubType(arrayCellInit.toValue.type ,dt);
            return true;
        }

        //		private ArrayValue FValue;
        //		public ArrayValue Value
        //		{
        //			get { return FValue;}
        //			set { FValue = value;}
        //		}
        //		public Var_Initialization_array()
        //		{
        //			Value = new ArrayValue();
        //		}
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            return array_Initialization.GetCode(identation);
        }
    }
}