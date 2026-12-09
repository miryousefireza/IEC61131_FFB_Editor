using System;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Represents the value of an array cell(can be simple or complex value )
    /// </summary>
    [Serializable]
    public class ArrayValueItem
    {
        private int repetitionValue;
        private Value value;

        public ArrayValueItem()
        {
        }

        public ArrayValueItem(Value value)
        {
            Value = value;
        }

        public Value Value
        {
            get { return value; }
            set { this.value = value; }
        }

        //public int RepetitionValue
        //{
        //    get { return repetitionValue; }
        //    set { repetitionValue = value; }
        //}

        public ArrayValueItem Clone()
        {
            var res = new ArrayValueItem {/*RepetitionValue = RepetitionValue*/};
            if (Value != null)
                res.value = Value.Clone();
            else
                res.value = null;
            return res;
        }

        public override string ToString()
        {
            //if (repetitionValue > 0)
            //    return RepetitionValue + "(" + Value + ")";
            if (Value != null)
                return Value.ToString();
            return "";
        }
    }
}