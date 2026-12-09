using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public abstract class Var_initialization : ParseElement
    {
        
        public Var_initialization(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        
        public virtual Value toValue
        {
            get { return null; }
        }

        public Var_initilizationType type
        {
            get
            {
                if (this is Var_Initialization_array)
                    return Var_initilizationType.array_initialization;
                else if (this is Var_Initialization_Constant)
                    return Var_initilizationType.constant;
                else if (this is Var_Initialization_EnumeratedValue)
                    return Var_initilizationType.enumerated_value;
                else if (this is Var_Initialization_structure)
                    return Var_initilizationType.structure_initialization;
                return Var_initilizationType.None;
            }
        }

        internal static Var_initilizationType Composition2Var_initilizationType(TComposition pComposition)
        {
            switch (pComposition)
            {
                case TComposition.Array:
                    return Var_initilizationType.array_initialization;
                case TComposition.Basic:
                    return Var_initilizationType.constant;
                case TComposition.Enumerated:
                    return Var_initilizationType.enumerated_value;
                case TComposition.Structure:
                    return Var_initilizationType.structure_initialization;
                case TComposition.Subrange:
                    return Var_initilizationType.constant;
            }
            return Var_initilizationType.None;
        }

        internal TComposition Composition
        {
            get
            {
                switch (this.type)
                {
                    case Var_initilizationType.array_initialization:
                        return TComposition.Array;
                    case Var_initilizationType.constant:
                        {
                            if (((Var_Initialization_Constant)this).Value is Subrange)
                                return TComposition.Subrange;
                            else
                                return TComposition.Basic;
                        }
                    case Var_initilizationType.enumerated_value:
                        return TComposition.Enumerated;
                    case Var_initilizationType.structure_initialization:
                        return TComposition.Structure;
                }
                return TComposition.None;
            }
        }

        public virtual bool VerifyDataType(TypeManager pTypeManager, DataType dt)
        {
            return false;
        }
    }
}