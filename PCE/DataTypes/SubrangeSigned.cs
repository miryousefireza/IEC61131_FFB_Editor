using System;
using System.Xml;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Summary description for SubrangeSigned.
    /// </summary>
    [Serializable]
    public class SubrangeSigned : DerivedType
    {
        private BaseType baseType;

        /// <summary>
        /// Initial Value
        /// </summary>
        public new SubrangeSignedValue InitialValue;

        private RangeSigned range;

        public SubrangeSigned(DataType dataType)
        {
            SetTypeSubrange(dataType);
        }

        public SubrangeSigned(RangeSigned range, BaseType baseType)
        {
            this.range = range;
            this.baseType = baseType;
        }

        public SubrangeSigned(XmlNode node)
        {
            LoadFrom(node);
        }

        /// <summary>
        /// Range
        /// </summary>
        public RangeSigned Range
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
        /// Set BaseType
        /// </summary>
        public void SetTypeSubrange(DataType datatype)
        {
            BaseType = new Derived(datatype);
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
                    Range = new RangeSigned(
                        Convert.ToInt32(node.Attributes["lower"].Value),
                        Convert.ToInt32(node.Attributes["upper"].Value));
                }
                else if (node.Name == "baseType")
                    BaseType = CreateBaseType(node);
            }
        }

        public override Type DotNetType
        {
            get { return typeof(int); }
        }

        /// <summary>
        /// Save
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="node"></param>
        public override void StoreTo(XmlDocument doc, XmlElement node)
        {
            XmlElement subRangeSingedNode = doc.CreateElement("subrangeSigned");

            XmlElement rangeNode = doc.CreateElement("range");
            XmlHandler.AddAttribute(doc, rangeNode, "lower", Range.Lower.ToString());
            XmlHandler.AddAttribute(doc, rangeNode, "upper", Range.Upper.ToString());
            subRangeSingedNode.AppendChild(rangeNode);

            XmlElement baseTypeNode = doc.CreateElement("baseType");
            BaseType.StoreTo(doc, baseTypeNode);
            subRangeSingedNode.AppendChild(baseTypeNode);

            node.AppendChild(subRangeSingedNode);
        }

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
    public class SubrangeSignedValue : SimpleValue
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="pVal"></param>
        public SubrangeSignedValue(int pVal)
        {
            Value = pVal;
        }


        /// <summary>
        /// Value
        /// </summary>
        public int Value
        {
            get;
            set ; 
        }

        public override Value Clone()
        {
            return new SubrangeSignedValue(Value);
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