using System;
using System.Xml;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Summary description for SubrangeUnsigned.
    /// </summary>
    [Serializable]
    public class SubrangeUnsigned : DerivedType
    {
        private BaseType baseType;
        private RangeUnsigned range;

        public SubrangeUnsigned(DataType dataType)
        {
            SetTypeSubrange(dataType);
        }

        public SubrangeUnsigned(XmlNode node)
        {
            LoadFrom(node);
        }

        public SubrangeUnsigned(RangeUnsigned range, BaseType baseType)
        {
            this.range = range;
            this.baseType = baseType;
        }

        /// <summary>
        /// Range
        /// </summary>
        public RangeUnsigned Range
        {
            get { return range; }
            set { range = value; }
        }

        /// <summary>
        /// BaseType
        /// </summary>
        public BaseType BaseType
        {
            get { return baseType; }
            set { baseType = value; }
        }

        /// <summary>
        /// Set type
        /// </summary>
        /// <param name="dataType"></param>
        public void SetTypeSubrange(DataType dataType)
        {
            BaseType = new Derived(dataType.Name);
        }

        /// <summary>
        /// Load
        /// </summary>
        /// <param name="parent"></param>
        public override void LoadFrom(XmlNode parent)
        {
            foreach (XmlNode node in parent.ChildNodes)
            {
                if (node.Name == "range")
                {
                    Range = new RangeUnsigned(
                        Convert.ToUInt32(node.Attributes["lower"].Value),
                        Convert.ToUInt32(node.Attributes["upper"].Value));
                }
                else if (node.Name == "baseType")
                    BaseType = CreateBaseType(node);
            }
        }

        public override Type DotNetType
        {
            get { return typeof (int); }
        }

        /// <summary>
        /// Save
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="node"></param>
        public override void StoreTo(XmlDocument doc, XmlElement node)
        {
            XmlElement subrangeUnsingedNode = doc.CreateElement("subrangeunsigned");

            XmlElement rangeNode = doc.CreateElement("range");
            XmlHandler.AddAttribute(doc, rangeNode, "lower", Range.Lower.ToString());
            XmlHandler.AddAttribute(doc, rangeNode, "upper", Range.Upper.ToString());
            subrangeUnsingedNode.AppendChild(rangeNode);

            XmlElement baseTypeNode = doc.CreateElement("baseType");
            BaseType.StoreTo(doc, baseTypeNode);
            subrangeUnsingedNode.AppendChild(baseTypeNode);

            node.AppendChild(subrangeUnsingedNode);
        }

        /// <summary>
        /// Initial Value
        /// </summary>
        //	public Value InitialValue;
        public override int[] GetIndexAndSize()
        {
            throw new NotImplementedException();
        }

        public override void StoreTo(XmlElement node)
        {
            throw new NotImplementedException();
        }

        public override bool Equals(BaseType baseType)
        {
            throw new NotImplementedException();
        }
    }

    [Serializable]
    public class SubrangeUnSignedValue : SimpleValue
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public SubrangeUnSignedValue()
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="pVal"></param>
        public SubrangeUnSignedValue(uint pVal)
        {
            Value = pVal;
        }

        /// <summary>
        /// Value
        /// </summary>
        public uint Value
        {
            get { return uint.Parse(FValue); }
            set { FValue = value.ToString(); }
        }

        public override Value Clone()
        {
            return new SubrangeUnSignedValue(Value);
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