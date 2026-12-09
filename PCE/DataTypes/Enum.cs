using System;
using System.Xml;
using DXS.Components.DataTypes;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Summary description for Enum.
    /// </summary>
    [Serializable]
    public class Enum : DerivedType
    {
        private readonly DataType elemdataType;

        private BaseType baseType;
        private EnumElementCollection enumElements;

        /// <summary>
        /// Initial Value
        /// </summary>
        public new EnumValue InitialValue;

        public Enum(DataType elemdataType)
        {
            this.elemdataType = elemdataType;
        }

        public Enum(EnumElementCollection enumElements)
        {
//TOOD:
            //	this.BaseType = TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.INT].BaseType;
            EnumElements = enumElements;
        }

        public Enum(XmlNode node)
        {
            LoadFrom(node);
        }

        public Enum(EnumElement enumElement)
        {
            EnumElements = new EnumElementCollection(enumElement);
        }

        /// <summary>
        /// Elements of Enumerated
        /// </summary>
        public EnumElementCollection EnumElements
        {
            get { return enumElements; }
            set { enumElements = value; }
        }

        /// <summary>
        /// Enumerated BaseType
        /// </summary>
        public BaseType BaseType
        {
            get { return baseType; }
            set { baseType = value; }
        }

        public DataType ElemdataType
        {
            get { return elemdataType; }
        }

        /// <summary>
        /// Set BaseType to given DataType
        /// </summary>
        /// <param name="dataType"></param>
        public void SetTypeEnum(DataType dataType)
        {
            BaseType = new Derived(dataType.Name);
        }

        /// <summary>
        /// Overrided "ToString"
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return "Enum";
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
            XmlElement enumNode = doc.CreateElement("enum");

            XmlElement valuesNode = doc.CreateElement("values");
            foreach (EnumElement element in enumElements)
            {
                XmlElement valueNode = doc.CreateElement("value");
                valueNode = XmlHandler.AddAttribute(doc, valueNode, "name", element.Name);
                valueNode = XmlHandler.AddAttribute(doc, valueNode, "value", element.Value.ToString());
                valuesNode.AppendChild(valueNode);
            }
            enumNode.AppendChild(valuesNode);

            if (BaseType != null)
            {
                XmlElement baseTypeNode = doc.CreateElement("baseType");
                BaseType.StoreTo(doc, baseTypeNode);
                enumNode.AppendChild(baseTypeNode);
            }
            node.AppendChild(enumNode);
        }

        /// <summary>
        /// Load
        /// </summary>
        /// <param name="parent"></param>
        public override void LoadFrom(XmlNode parent)
        {
            foreach (XmlNode node in parent.ChildNodes)
            {
                if (node.Name == "values")
                {
                    //Loading value what element of Enum
                    foreach (XmlNode valueNode in node.ChildNodes)
                    {
                        EnumElement _value = new EnumElement(valueNode.Attributes["name"].Value);
                        if (valueNode.Attributes.Count == 2)
                            _value.Value = Convert.ToInt32(valueNode.Attributes["value"].Value);
                        EnumElements.Add(_value);
                    }
                }
                else if (node.Name == "baseType")
                {
                    BaseType =
                        CreateBaseType(node);
                }
            }
        }

        /// <summary>
        /// Checking similarity with given BaseType
        /// </summary>
        /// <param name="baseType2"></param>
        /// <param name="checkName"></param>
        /// <returns></returns>
        public override bool IsSimilarWith(BaseType baseType2, bool checkName)
        {
            if (baseType2 == TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.EnumBase].BaseType)
                return true;
            if (!(baseType2 is Enum))
                return false;
            Enum var2 = (Enum) baseType2;
            if (!(BaseType.IsSimilarWith(var2.BaseType, true)) |
                (!EnumElements.IsSimilarWith(var2.EnumElements)))
                return false;
            return true;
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

    /// <summary>
    /// Enumerated Value
    /// </summary>
    [Serializable]
    public class EnumValue : SimpleValue
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="pEnumerated_value"></param>
        public EnumValue(string pEnumerated_value)
        {
            FValue = pEnumerated_value;
        }

        private string fValue;
        /// <summary>
        /// Overrided "GetCode"
        /// </summary>
        /// <returns></returns>
        public override string GetCode()
        {
            return FValue!=null ? fValue.ToString():"";
        }

        public override Value Clone()
        {
            return new EnumValue(FValue!=null ? FValue.ToString():"");
        }

        public override string FValue
        {
            get { return ToString(); }
            set {  }
        }
    }
}