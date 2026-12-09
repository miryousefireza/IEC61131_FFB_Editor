using System;
using System.Xml;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Derived types are types that are a stereotype of another defined types
    /// </summary>
    [Serializable]
    public class Derived : DerivedType
    {
        private Value fInitialValue;
        private string name;
        private string flexibleTypeName;
        private int stringLength;

        public Derived(DataType derivedFrom)
        {
            Name = derivedFrom.Name;
        }

        public Derived(string name)
        {
            this.Name = name;
        }

        public Derived(XmlNode node)
        {
            LoadFrom(node);
        }

        public string Name
        {
            get { return name; }
            set
            {
                name = value;
                UpdateSourceDTCache();
            }
        }

        public string FlexibleTypeName
        {
            get { return flexibleTypeName; }
            set
            {
                flexibleTypeName = value;
                UpdateSourceDTCache();
            }
        }

        /// <summary>
        /// Caution: This Property is valid just when the DerivedType is derived from a String,
        /// Otherwise this property will be unused
        /// </summary>
        public int StringLength
        {
            get { return stringLength; }
            set { stringLength = value; }
        }

        private DataType sourceDTCache = null;

        public DataType SourceDT
        {
            get {
                if (sourceDTCache==null)
                    UpdateSourceDTCache();
                return sourceDTCache;
            }
        }

        private void UpdateSourceDTCache()
        {
            var result = TypeManager.Instance.GetDataType(Name);
            sourceDTCache = result;
        }

        public override Type DotNetType
        {
            get
            {
                if (SourceDT == null)
                    return typeof (object);
                return SourceDT.BaseType.DotNetType;
            }
        }

        public override int Length
        {
            get
            {
                if (StringLength > 0)
                    return StringLength;
                if (ToString() == "OctetStr")
                    return SourceDT.Length/8;

                return SourceDT.Length;
            }
        }

        public override Value InitialValue
        {
            get
            {
                if (fInitialValue != null)
                    return fInitialValue;
                if (SourceDT == null)
                    return base.InitialValue;
                return SourceDT.InitialValue;
            }
            set { fInitialValue = value; }
        }

        /// <summary>
        /// Set this types source to given datatype
        /// </summary>
        /// <param name="dataType"></param>
        public void SetTypeDerived(DataType dataType)
        {
            Name = dataType.Name;
        }

        /// <summary>
        /// Save
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="node"></param>
        public override void StoreTo(XmlDocument doc, XmlElement node)
        {
            XmlElement derivedNode = doc.CreateElement("derived");
            XmlHandler.AddAttribute(doc, derivedNode, "name", Name);
            if (StringLength != 0)
                XmlHandler.AddAttribute(doc, derivedNode, "length", StringLength.ToString());
            node.AppendChild(derivedNode);
        }

        /// <summary>
        /// Load
        /// </summary>
        /// <param name="parent"></param>
        public override void LoadFrom(XmlNode parent)
        {
            Name = parent.Attributes["name"].Value;
            if (parent.Attributes.GetNamedItem("Length") != null &&
                parent.Attributes.GetNamedItem("Length").Value != "")
                StringLength = int.Parse(parent.Attributes.GetNamedItem("Length").Value);
        }

        /// <summary>
        /// Overrided "ToString"
        /// </summary>
        /// <returns></returns>
        public override string ToString()
        {
            return Name;
        }

        public override bool IsDataTypeOf(Value value)
        {
            if (SourceDT == null)
                return false;
            return SourceDT.IsDataTypeOf(value);
        }

        public override string GetRefrenceCode()
        {
            if (SourceDT == null)
                return ToString();
            string s;
            s = SourceDT.getRefrenceCode();
            return s;           
        }

        public override string getDeclarationCode()
        {
            return SourceDT.BaseType.getDeclarationCode();
            //return Name + "=" + this.InitialValue;
        }

        public override int[] GetIndexAndSize()
        {
            return SourceDT.BaseType.GetIndexAndSize();
        }

        public override void StoreTo(XmlElement node)
        {
            throw new NotImplementedException();
        }

        public override bool Equals(BaseType baseType)
        {
            if (!(baseType is Derived))
            {
                return false;
            }
            var derived = (Derived) baseType;
            if (derived.SourceDT == null)
            {
                return false;
            }
            if(SourceDT.ToString() == baseType.ToString())
                return true;
            var bt1 = SourceDT.GetLeafType().BaseType;
            var bt2 = derived.SourceDT.GetLeafType().BaseType;
            var bteq = bt1.Equals(bt2);
            return bteq;
        }

        public override string TypeName()
        {
            return Name;
        }
    }
}