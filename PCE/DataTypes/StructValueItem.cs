using System;
using System.ComponentModel;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Summary description for StructValueItem.
    /// </summary>
    [Serializable]
    public class StructValueItem
    {
        private string member;
        private Value value;
        private string valueStr;

        public StructValueItem()
        {
        }

        public StructValueItem(Value pValue, string member)
        {
            value = pValue;
            if (pValue != null)
                valueStr = pValue.ToString();
            this.member = member;
        }

        public StructValueItem(string pValueString, string member)
        {
            //this.value = SimpleValue.CreateSimplevariaaValue( value;
            valueStr = pValueString;
            this.member = member;
        }
        [Browsable(false)]
        public Value Value
        {
            get
            {
                if (value == null && valueStr != null)
                    value = new LiteralValue(valueStr);
                return value;
            }
            set
            {
                    valueStr = null;
                    this.value = value;
            }
        }

        [Browsable(false)]
        public string StringValue
        {
            get
            {
                if (value!=null &&string.IsNullOrEmpty(valueStr))
                    return value.ToString();
                return valueStr;
            }
            set { valueStr = value; }
        }

        [DisplayName("InitialValue")]
        public string InitialValueBrowsable
        {
            get { return Value != null ? Value.ToString() : StringValue; }
            set
            {
                Value = new LiteralValue(value);
            }
        }

        [Browsable(false)]
        public string FieldName
        {
            get { return member; }
            set { member = value; }
        }

        public override string ToString()
        {
            if (value == null)
                return StringValue;
            else
                return value.ToString();
        }

        public StructValueItem Clone()
        {
            StructValueItem res = new StructValueItem();
            res.FieldName = FieldName;
            if (Value != null)
                res.Value = Value.Clone();
            res.StringValue = StringValue;
            return res;
        }
    }
}