using System;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public abstract class Il_Instruction : ParseElement
    {
        public string label;
        //RAZAVI 
        public static DataType AccType;

        public virtual DataType getOperandType()
        {
            if (BlockDepository.Instance == null) throw new ArgumentNullException("BlockDepository");
            return null;
        }

        public Il_Instruction(Verifier pVerifier)
            : base(pVerifier)
        {
        }
    }
}