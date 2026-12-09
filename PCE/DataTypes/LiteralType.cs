using System;
using System.Collections.Generic;

namespace DXS.PCE.DataTypes
{
    public class LiteralVirtualType : BaseType
    {
        private List<Value> value;

        public LiteralVirtualType(Value val)
        {
            value = new List<Value>();
            value.Add(val);
        }

        public LiteralVirtualType(string pVal)
        {
            value = new List<Value>();
            SimpleValue val = new LiteralValue(pVal);
            value.Add(val);
        }

        public LiteralVirtualType(List<Value> pValues)
        {
            Values = pValues;
        }

        public List<Value> Values
        {
            get { return value; }
            set { this.value = value; }
        }


        public override Type DotNetType
        {
            get { return typeof(object); }
        }

        /// <summary>
        /// Overrided "ToString"
        /// </summary>
        /// <returns></returns>
        public override bool IsSimilarWith(BaseType baseType2, bool checkName)
        {
            foreach (Value val in value)
                if (!baseType2.IsDataTypeOf(val))
                    return false;
            return true;
        }

        //public override Value InitialValue
        //{
        //    get
        //    {
        //        return value[0];
        //    }
        //    set
        //    {
        //    }
        //}

        protected override Value getInitialValue()
        {
            return value[0];
        }

        public void AppendLiteralType(LiteralVirtualType source)
        {
            foreach (Value val in source.Values)
                if (Values.IndexOf(val) < 0)
                    Values.Add(val);
        }

        public override string GetRefrenceCode()
        {
            return "object";
        }
        public DataType getElementaryType()
        {
            DataType res = null;
            foreach (DataType dt in TypeManager.Instance.ElementaryBasicTypes.IECbaseTypesSortByLength)
                if (dt.IsDataTypeOf(value))
                   if (res == null || TypeManager.Instance.IsSubType(dt,res))
                        res = dt;
            return res;
        }

        public override int[] GetIndexAndSize()
        {
            throw new System.NotImplementedException();
        }

        public override void StoreTo(System.Xml.XmlElement node)
        {
            throw new System.NotImplementedException();
        }

        public override bool Equals(BaseType baseType)
        {
            throw new System.NotImplementedException();
        }
    }
}