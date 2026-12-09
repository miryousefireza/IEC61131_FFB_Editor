using System;
using System.Collections.Generic;
using System.Xml;

namespace DXS.PCE.DataTypes
{
    public class ArrayIndice
    {
        private List<int> indices;
        public ArrayIndice()
        {
            indices = new List<int>();
        }

        public List<int> Indices
        { get { return indices; } }
    }
    /// <summary>
    /// Represents an array value
    /// </summary>
    [Serializable]
    public class ArrayValue : Value
    {  //
        private ArrayValueCollection arrayValues = new ArrayValueCollection();

        public ArrayValue()
        {
        }

        public ArrayValue(Array type)
        {
            ArrayValues = new ArrayValueCollection();
            for (int di = 0; di <= type.Dimension.Count - 1; di++)
            {
                for (int i = 0; i <= type.Dimension[di].Upper - type.Dimension[di].Lower; i++)
                {
                    {
                        ArrayValues.Add(new ArrayValueItem(type.BaseType.InitialValue));
                    }
                }}
        }

        public ArrayValueCollection ArrayValues
        {
            get { return arrayValues; }
            set { arrayValues = value; }
        }

        public override void StoreTo(XmlDocument doc, XmlElement node)
        {
            var initNode = doc.CreateElement("initialValue");

            var arrayValueNode = doc.CreateElement("arrayValue");
            foreach (ArrayValueItem item in arrayValues)
            {
                var valueNode = doc.CreateElement("value");
                if (item.Value != null)
                    item.Value.StoreTo(doc, valueNode);
//                XmlHandler.AddAttribute(doc, valueNode, "repetitionValue", item.RepetitionValue.ToString());
                arrayValueNode.AppendChild(valueNode);
            }

            initNode.AppendChild(arrayValueNode);
            node.AppendChild(initNode);
        }

        /// <summary>
        /// Overrided "ToString"
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return "[" + arrayValues + "]";
//            return "Array Value";
        }

        public override Value Clone()
        {
            ArrayValue res = new ArrayValue();
            res.Import(this);
            return res;
        }

        public override void Import(Value source)
        {
            ArrayValue av = source as ArrayValue;
            ArrayValues = av.ArrayValues.Clone();
        }

        public override string GetCode()
        {
            throw new NotImplementedException();
        }
    }
}