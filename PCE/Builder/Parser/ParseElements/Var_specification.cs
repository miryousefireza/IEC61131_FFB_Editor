namespace DXS.PCE.Builder.Parser.ParseElements
{
    public abstract class Var_specification : ParseElement
    {
        public Var_specification(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public Var_specificationType var_specificationType
        {
            get
            {
                if (this is Var_specification_ARRAY)
                    return Var_specificationType.ARRAY;
                else if (this is Var_specification_enumerated)
                    return Var_specificationType.Enumerated;
                else if (this is Var_specification_Simple)
                    return Var_specificationType.Simple;
                else if (this is Var_specification_STRING)
                    return Var_specificationType.STRING;
                else if (this is Var_specification_STRING_integer)
                    return Var_specificationType.STRING_integer;
                else if (this is Var_specification_STRUCT)
                    return Var_specificationType.STRUCT;
                else if (this is Var_specification_Subrange)
                    return Var_specificationType.Subrange;
                else if (this is Var_specification_WSTRING)
                    return Var_specificationType.WSTRING;
                else if (this is Var_specification_WSTRING_integer)
                    return Var_specificationType.WSTRING_integer;
                return Var_specificationType.None;
            }
        }

        public virtual bool VerifyInitialization(Var_initialization var_initialization)
        {
            return false;
        }
    }

}