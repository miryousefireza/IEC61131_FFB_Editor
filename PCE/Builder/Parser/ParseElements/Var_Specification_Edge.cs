namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Var_Specification_Edge : Var_specification
    {
        public Var_Specification_Edge(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public EdgeType edgeType;
    }
}