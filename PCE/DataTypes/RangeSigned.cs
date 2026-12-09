using System;
using System.Collections.Generic;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Represents Signed Subrange
    /// </summary>
    [Serializable]
    public class RangeSigned
    {
        /// <summary>
        /// Initial Value
        /// </summary>
        public RangeSignedValue InitialValue;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="lower"></param>
        /// <param name="upper"></param>
        public RangeSigned(int lower, int upper)
        {
            this.Lower = lower;
            this.Upper = upper;
        }

        /// <summary>
        /// Range Lower Band
        /// </summary>
        public int Lower { get; set; }

        /// <summary>
        /// Range Upper Band
        /// </summary>
        public int Upper { get; set; }

        public int ElementCount
        {
            get { return getElementCount(); }
        }

        /// <summary>
        /// Checking for similarity with given Subrange
        /// </summary>
        /// <param name="range2"></param>
        /// <returns></returns>
        public bool Equals(RangeSigned range2)
        {
            if ((Lower != range2.Lower) ||
                (Upper != range2.Upper))
                return false;
            return true;
        }

        /// <summary>
        /// Returns whether a given integer is in Range or not
        /// </summary>
        /// <param name="pValue"></param>
        /// <returns></returns>
        public bool IsInRange(int pValue)
        {
            return pValue >= Lower && pValue <= Upper;
        }

        private int getElementCount()
        {
            return Upper - Lower + 1;
        }

        public string getCode()
        {
            return "";
        }
        public List<int> Elements
        {
            get
            {
                var res = new List<int>();
                for (int i = Lower; i < Upper; i++)
                {
                    res.Add(i);
                }
                return res;
            }
        }
    }

    public class RangeSignedValue : SimpleValue
    {
        public RangeSignedValue(int pVal)
        {
            Value = pVal;
        }

        private int intvalue;
        public int Value
        {
            get { return intvalue; }
            set { intvalue = value; }
        }

        public override Value Clone()
        {
            var clone = new RangeSignedValue(this.Value);
            return clone;
        }

        public override string GetCode()
        {
            return ToString();
        }

        public override string FValue
        {
            get { return ToString(); }
            set { }
        }
    }
}