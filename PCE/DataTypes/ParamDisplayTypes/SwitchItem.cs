using System.Xml;
using System;
using System.Collections.Generic;
namespace DXS.PCE.DataTypes.ParamDisplayTypes
{
    internal class SwitchItem
    {
        public int SwitchValue { get; set; }
        public string SwitchDescription { get; set; }
        public string SwitchHint { get; set; }
        public ParamDisplayType DisplayType { get; set; }

        public SwitchItem(int switchValue,string desc,string hint,ParamDisplayType ptype)
        {
            SwitchValue = switchValue;
            SwitchDescription = desc;
            SwitchHint = hint;
            DisplayType = ptype;
        }

        public void StoreTo(XmlDocument doc, XmlElement node)
        {
            XmlElement enumDescNode = doc.CreateElement("SwitchEnum");

            XmlHandler.AddAttribute(doc, enumDescNode, "value", SwitchValue.ToString());
            XmlHandler.AddAttribute(doc, enumDescNode, "description", SwitchDescription);
            XmlHandler.AddAttribute(doc, enumDescNode, "hint", SwitchHint);

            node.AppendChild(enumDescNode);
        }
        
    }

}