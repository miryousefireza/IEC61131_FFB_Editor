using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;

namespace DXS.PCE.DataTypes.ParamDisplayTypes
{
    class SimpleItems
    {
        public int Value { get; set; }
        public string Title { get; set; }
        public string Hint { get; set; }

        public SimpleItems(int value,string title,string hint)
        {
            Value = value;
            Title = title;
            Hint = hint;
        }

        public void StoreTo(XmlDocument doc, XmlElement node)
        {
            XmlElement enumDescNode = doc.CreateElement("enumElem");

            XmlHandler.AddAttribute(doc, enumDescNode, "value", Value.ToString());
            XmlHandler.AddAttribute(doc, enumDescNode, "title", Title);
            XmlHandler.AddAttribute(doc, enumDescNode, "hint", Hint);

            node.AppendChild(enumDescNode);
        }
    }
}
