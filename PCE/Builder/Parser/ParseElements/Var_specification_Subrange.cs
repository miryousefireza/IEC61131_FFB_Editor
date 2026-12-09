using DXS.PCE.Builder.Parser.ParseElements.Literals;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Var_specification_Subrange : Var_specification
    {
        public Var_specification_Subrange(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public string TypeName;
        public Subrange subRange;

        public override bool VerifyInitialization(Var_initialization var_initialization)
        {
            if (var_initialization == null)
                return true;
            if (!(var_initialization is Var_Initialization_Constant))
                return false;
            Var_Initialization_Constant constVarInit = (Var_Initialization_Constant)var_initialization;
            if (!(constVarInit.Value is INTLiteral))
                return false;
            if (((INTLiteral)(constVarInit.Value)).Value > this.subRange.RangeEnd ||
                (((INTLiteral)(constVarInit.Value)).Value < this.subRange.RangeStart))
                return false;
            return true;
        }
    }
}