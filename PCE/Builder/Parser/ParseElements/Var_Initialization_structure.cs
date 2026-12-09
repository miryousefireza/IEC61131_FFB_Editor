using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Var_Initialization_structure : Var_initialization
    {
        public Var_Initialization_structure(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public Structure_initialization structure_initialization;

        public override bool VerifyDataType(TypeManager pTypeManager, DataType dt)
        {
            dt = dt.GetLeafType();
            if (dt.getComposition() != TComposition.Structure)
            {
                verifier.ShowVerificationError(new Position(0, 0, 0), new Position(0, 0, 0),
                                               "Initialiation Type Mismatch (\"" + dt.Name + "\" expected)");
                return false;
            }
            if (this.structure_initialization.Count != ((Struct)dt.BaseType).Fields.Count)
            {
                verifier.ShowVerificationError(new Position(0, 0, 0), new Position(0, 0, 0),
                                               "Wrong number of structure elements (\"" + structure_initialization.Count +
                                               "\" expected)");
                return false;
            }

            for (int i = 0; i <= this.structure_initialization.Count - 1; i++)
            {
                Structure_element_initialization structFieldInit = this.structure_initialization[i];
                if (structFieldInit.FieldName.ToUpper() != ((Struct)dt.BaseType).Fields[i].Name.ToUpper())
                {
                    verifier.ShowVerificationError(new Position(0, 0, 0), new Position(0, 0, 0),
                                                   "Invalid field \"" + structFieldInit.FieldName + "\" ");
                    return false;
                }

                Derived fieldtype = ((Struct)dt.BaseType).Fields[i].Type;
                DataType fieldDataType = TypeManager.Instance.GetDataType(fieldtype.Name);
                if (!fieldDataType.IsDataTypeOf(structFieldInit.Value.toValue))
                {
                    verifier.ShowVerificationError(new Position(0, 0, 0), new Position(0, 0, 0),
                                                   "Invalid field \"" + structFieldInit.FieldName + "\" ");
                    return false;
                }
            }
            ///				return pTypeManager.IsSubType(arrayCellInit.toValue.type ,dt);
            return true;
        }
    }
}