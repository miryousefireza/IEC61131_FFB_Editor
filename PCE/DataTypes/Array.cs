using System;
using System.Xml;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Represents Array Base Type
    /// </summary>
    [Serializable]
    public class Array : DerivedType
    {
        private Derived baseType = new Derived("");

        private RangeSignedCollection dimension = new RangeSignedCollection();
        private ArrayValue fArrayInitialValue;

        public Array(DataType celldataType)
        {
            SetTypeCellArray(celldataType);
        }

        public Array(RangeSigned rangeSigned, string baseType)
        {
            Dimension.Add(rangeSigned);
            CellType = baseType;
        }

        public Array(int lower, int upper, Derived baseType)
        {
            var rangeSigned = new RangeSigned(lower, upper);
            Dimension.Add(rangeSigned);
            BaseType = baseType;
        }

        public Array(RangeSignedCollection range, string cellTypeName)
        {
            Dimension = range;
            CellType = cellTypeName;
        }

        public Array(XmlNode node)
        {
            LoadFrom(node);
        }

        public RangeSignedCollection Dimension
        {
            get { return dimension; }
            set { dimension = value; }
        }

        public Derived BaseType
        {
            get { return baseType; }
            set { baseType = value; }
        }
        public string CellType
        {
            get { return BaseType.Name;  }
            set { BaseType.Name = value; }
        }

        public ArrayValue ArrayInitialization { get; set; }

        public override Type DotNetType
        {
            get { return typeof (Array); }
        }

        public override int Length
        {
            get { return BaseType.Length*Dimension.ElementCount; }
        }

        public override Value InitialValue
        {
            get
            {
                if (fArrayInitialValue != null)
                    return fArrayInitialValue;
                return getInitialValue();
            }
            set
            {
                if (!(value is ArrayValue))
                    return;
                fArrayInitialValue = (ArrayValue) value;
            }
        }

        public void SetTypeCellArray(DataType dataType)
        {
            BaseType = new Derived(dataType.Name);
        }

        public override void LoadFrom(XmlNode parent)
        {
            foreach (XmlNode node in parent.ChildNodes)
            {
                if (node.Attributes.GetNamedItem("cellType")!=null)
                {
                    CellType = node.Attributes.GetNamedItem("cellType").ToString();
                }
                if (node.Name == "dimension")
                {
                    //Comment here
                    var rangeSigned = new RangeSigned(
                        Convert.ToInt32(node.Attributes["lower"].Value),
                        Convert.ToInt32(node.Attributes["upper"].Value));
                    Dimension.Add(rangeSigned);
                }
                else if (node.Name == "baseType")
                {
                    var bType = CreateBaseType(node);
                    if (bType is Derived)
                    {
                        var der = ((Derived)bType).Name;
                        CellType = der;
                    }
                }
            }
        }


        public override void StoreTo(XmlDocument doc, XmlElement node)
        {
            XmlElement arrayNode = doc.CreateElement("array");

            foreach (RangeSigned rangeSigned in dimension)
            {
                XmlElement dimNode = doc.CreateElement("dimension");
                dimNode = XmlHandler.AddAttribute(doc, dimNode, "lower", rangeSigned.Lower.ToString());
                dimNode = XmlHandler.AddAttribute(doc, dimNode, "upper", rangeSigned.Upper.ToString());
                arrayNode.AppendChild(dimNode);
            }

            XmlElement baseTypeNode = doc.CreateElement("baseType");
            BaseType.StoreTo(doc, baseTypeNode);
            arrayNode.AppendChild(baseTypeNode);

            node.AppendChild(arrayNode);
        }

        /// <summary>
        /// Overrided "ToString"
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return "Array";
        }

        public override bool IsSimilarWith(BaseType baseType2, bool checkName)
        {
            if (!(baseType2 is Array))
                return false;
            Array array2 = (Array) baseType2;
            if ((!baseType.IsSimilarWith(array2.baseType, true)) ||
                (!Dimension.IsSimilarWith(array2.Dimension)))
                return false;
            return true;
        }

        protected override Value getInitialValue()
        {
            ArrayValue result;
            result = new ArrayValue(this);
            return result;
        }

        public override string getDeclarationCode()
        {
            return "[" + Dimension.getCode() + "]";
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
            if (!(baseType is Array))
            {
                return false;
            }
            Array array = (Array) baseType;
            if(array.Dimension.Count != Dimension.Count)
                return false;
            for (int i = 0; i < Dimension.Count; i++)
            {
                if (!Dimension[i].Equals(array.Dimension[i]))
                {
                    return false;
                }
            }
            var cellTypeEqual = BaseType.Equals(array.BaseType);
            return cellTypeEqual;
        }
    }
}