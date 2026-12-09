using System.Xml;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Summary description for XmlHandler.
    /// </summary>
    public class XmlHandler
    {
        internal XmlHandler()
        {
        }

        internal static XmlElement AddAttribute(XmlDocument xmlDoc, XmlElement node, string NameAttribute,
                                                string valueAttribute)
        {
            XmlAttribute newAttribute = xmlDoc.CreateAttribute(NameAttribute);
            newAttribute.Value = valueAttribute;
            node.Attributes.Append(newAttribute);

            return node;
        }

        internal static XmlNode FindPOU_XML_Node(XmlDocument xmlDoc, string pouElementName)
        {
            if (xmlDoc.DocumentElement.Name == "project")
            {
                foreach (XmlNode node in xmlDoc.DocumentElement.ChildNodes)
                {
                    if (node.Name == "types")
                    {
                        foreach (XmlNode childNode in node.ChildNodes)
                        {
                            if (childNode.Name == "pous")
                            {
                                foreach (XmlNode pouNode in childNode.ChildNodes)
                                {
                                    if (pouNode.Attributes != null)
                                        if (pouNode.Attributes["name"].Value == pouElementName)
                                            return pouNode;
                                }
                            }
                        }
                    }
                }
            }

            return null;
        }
    }
}