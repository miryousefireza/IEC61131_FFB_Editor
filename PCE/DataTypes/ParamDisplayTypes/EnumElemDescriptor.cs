using System;
using System.Xml;

namespace DXS.PCE.DataTypes.ParamDisplayTypes
{
    [Serializable]
    public class EnumElemDescriptor
    {
        protected EnumElemDescriptor()
        {}
        public EnumElemDescriptor(uint pValue, string pTitle,bool pSelectable)
        {
            Value = pValue;
            Title = pTitle;
            selectable = pSelectable;
        }

        public uint Value { get; set; }

        public string Title { get; set; }

        public string Hint { get; set; }

        private bool selectable = true;
        public bool Selectable { get { return selectable; } set { selectable = value; } }

        public void StoreTo(XmlDocument doc, XmlElement node)
        {
            var enumDescNode = doc.CreateElement("EnumElem");

            XmlHandler.AddAttribute(doc, enumDescNode, "Value", Value.ToString());
            XmlHandler.AddAttribute(doc, enumDescNode, "Title", Title);
            XmlHandler.AddAttribute(doc, enumDescNode, "Hint", Title);
            XmlHandler.AddAttribute(doc, enumDescNode, "Selectable", Selectable.ToString());

            node.AppendChild(enumDescNode);
        }
        public static EnumElemDescriptor LoadFrom(XmlNode elemNode )
        {
            var res = new EnumElemDescriptor();
            //if (elemNode.Name == "EnumElem")
            //{
            //    elemNode = elemNode.FirstChild;
            //}
            try
            {
                if (elemNode.Attributes.GetNamedItem("Value") != null)
                    res.Value = uint.Parse(elemNode.Attributes.GetNamedItem("Value").Value);
                if (elemNode.Attributes.GetNamedItem("Title") != null)
                    res.Title = elemNode.Attributes.GetNamedItem("Title").Value;
                if (elemNode.Attributes.GetNamedItem("Hint") != null)
                {
                    var hintElem = elemNode.Attributes.GetNamedItem("Hint");
                    res.Hint = hintElem.Value;
                }
                if (elemNode.Attributes.GetNamedItem("Selectable") != null)
                {
                    string val = elemNode.Attributes.GetNamedItem("Selectable").Value;
                    res.Selectable = val.ToLower()=="0"||val.ToLower()=="1"||val.ToLower()=="true"|val.ToLower()=="false"? bool.Parse(elemNode.Attributes.GetNamedItem("Selectable").Value):true;
                }
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
            return res;
        }
        public EnumElemDescriptor Clone()
        {
            var clone = new EnumElemDescriptor(Value, Title,selectable);
            return clone;
        }
    }
}