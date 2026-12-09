namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class DirectVariableName : VariableName
    {
        public override string Name
        {
            get { return '%' + directVarLocation.ToString() + directVarSize + integers.getText(); }
            set { }
        }

        public DirectVarLocation directVarLocation;
        public DirectVarSize directVarSize;
        private Integers fintegers;

        public Integers integers
        {
            get { return fintegers; }
            set { fintegers = value; }
        }

        public DirectVariableName(Integers pintegers, Verifier pVerifier)
            : base(pVerifier)
        {
            integers = pintegers;
        }

        public DirectVariableName(DirectVariableName source, Verifier pVerifier)
            : base(pVerifier)
        {
            directVarLocation = source.directVarLocation;
            directVarSize = source.directVarSize;
            integers = source.integers;
        }
    }

}