using System;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Summary description for RangeUnSigned.
    /// </summary>
    [Serializable]
    public class RangeUnsigned
    {
        /// <summary>
        /// Initial Value
        /// </summary>
        public int InitialValue;

        private uint lower;
        private uint upper;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="lower"></param>
        /// <param name="upper"></param>
        public RangeUnsigned(uint lower, uint upper)
        {
            this.lower = lower;
            this.upper = upper;
        }

        /// <summary>
        /// Lower Band
        /// </summary>
        public uint Lower
        {
            get { return lower; }
            set { lower = value; }
        }

        /// <summary>
        /// Upper Band
        /// </summary>
        public uint Upper
        {
            get { return upper; }
            set { upper = value; }
        }
    }

    /// <summary>
    /// Represents RangeUnsigned Value
    /// </summary>
    public class RangeUnSignedValue : SimpleValue
    {
        public RangeUnSignedValue(uint pVal)
        {
            Value = pVal;
        }

        private uint fValue;
        public uint Value
        {
            get { return fValue; }
            set { fValue = value; }
        }

        public override Value Clone()
        {
            return new RangeUnSignedValue(this.Value);
        }

        public override string GetCode()
        {
            return ToString();
        }

        public override string FValue
        {
            get { return ToString(); }
            set {  }
        }
    }
}