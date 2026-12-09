namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class C_GeneratedCodeLocation : IGeneratedCodeLocation
    {
        private int instructionBlockNo;

        public int InstructionBlockNo
        {
            get { return instructionBlockNo; }
            set { instructionBlockNo = value; }
        }

        #region IGeneratedCodeLocation Members

        public bool IsInside(ILocation location)
        {
            if (!(location is IGeneratedCodeLocation))
                return false;
            C_GeneratedCodeLocation loc = (C_GeneratedCodeLocation)location;
            return loc.InstructionBlockNo == InstructionBlockNo;
        }

        #endregion
        
    }
}