using System;
using System.Xml;

namespace DXS.PCE.DataTypes
{
    [Serializable]
    public class SetElemDescriptor
    {
        private uint fvalue;
        private string title;

        public SetElemDescriptor(uint pValue, string pTitle)
        {
            Value = pValue;
            Title = pTitle;
        }

        public uint Value
        {
            get { return fvalue; }
            set { fvalue = value; }
        }

        public string Title
        {
            get { return title; }
            set { title = value; }
        }

        public void StoreTo(XmlDocument doc, XmlElement node)
        {
            XmlElement enumDescNode = doc.CreateElement("EnumElem");

            XmlHandler.AddAttribute(doc, enumDescNode, "Value", Value.ToString());
            XmlHandler.AddAttribute(doc, enumDescNode, "Title", Title.ToString());

            node.AppendChild(enumDescNode);
        }

        public SetElemDescriptor Clone()
        {
            SetElemDescriptor clone = new SetElemDescriptor(Value, Title);
            return clone;
        }
    }
}