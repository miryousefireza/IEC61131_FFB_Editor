using System;
using System.Xml;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Summary description for Pointer.
    /// </summary>
    [Serializable]
    public class Pointer : Extended
    {
        private BaseType baseType;

        public Pointer(DataType dataType)
        {
            SetTypePointer(dataType);
        }

        public Pointer(XmlNode node)
        {
            LoadFrom(node);
        }

        public Pointer(BaseType baseType)
        {
            this.baseType = baseType;
        }

        /// <summary>
        /// Base Type
        /// </summary>
        public BaseType BaseType
        {
            get { return baseType; }
            set { baseType = value; }
        }

        /// <summary>
        /// Set BaseType
        /// </summary>
        /// <param name="dataType"></param>
        public void SetTypePointer(DataType dataType)
        {
            BaseType = new Derived(dataType.Name);
        }

        /// <summary>
        /// Load
        /// </summary>
        /// <param name="parent"></param>
        public override void LoadFrom(XmlNode parent)
        {
            BaseType = CreateBaseType(parent.FirstChild);
        }

        public override Type DotNetType
        {
            get { return typeof(object); }
        }

        /// <summary>
        /// Save
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="node"></param>
        public override void StoreTo(XmlDocument doc, XmlElement node)
        {
            XmlElement pointerNode = doc.CreateElement("pointer");

            XmlElement baseTypeNode = doc.CreateElement("baseType");
            BaseType.StoreTo(doc, baseTypeNode);
            pointerNode.AppendChild(baseTypeNode);

            node.AppendChild(pointerNode);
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
}