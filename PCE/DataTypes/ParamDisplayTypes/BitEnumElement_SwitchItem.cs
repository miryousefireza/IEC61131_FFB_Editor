using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;

namespace DXS.PCE.DataTypes.ParamDisplayTypes
{
    [Serializable]
    class BitEnumElement_SwitchItem
    {
        public uint DependencyValue { get; set; }
        private ParamDisplayType_Enum enumDisplay = new ParamDisplayType_Enum();
        public ParamDisplayType_Enum EnumDisplay
        {
            get
            {
                return enumDisplay;
            }
            set
            {
                enumDisplay = value;
            }
        }

        public BitEnumElement_SwitchItem()
        {
        }

        public BitEnumElement_SwitchItem(uint bitEnumElemValue)
        {
            DependencyValue = bitEnumElemValue;
        }

        public void StoreTo(XmlDocument doc, XmlElement parentNode)
        {
            var switchItemNode = doc.CreateElement("BitEnum_switchItem");

            XmlHandler.AddAttribute(doc, switchItemNode, "dependencyValue", DependencyValue.ToString());
            EnumDisplay.StoreTo(doc, switchItemNode);

            parentNode.AppendChild(switchItemNode);
        }
        public static BitEnumElement_SwitchItem Load(XmlElement node)
        {
            try
            {
                var val = uint.Parse(node.Attributes.GetNamedItem("dependencyValue").Value);
                var switchBitEnumElemsNode = node.FirstChild;
                var BitEnumElement_switchItem = new BitEnumElement_SwitchItem(val)
                                                    {
                                                        EnumDisplay = new ParamDisplayType_Enum(switchBitEnumElemsNode)
                                                    };
                return BitEnumElement_switchItem;
            }
            catch(Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
            return null;
        }
    }
}
