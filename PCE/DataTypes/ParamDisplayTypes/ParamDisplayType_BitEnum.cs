using System;
using System.Collections.Generic;
using System.Xml;

namespace DXS.PCE.DataTypes.ParamDisplayTypes
{
    [Serializable]
    public class ParamDisplayType_BitEnum : ParamDisplayType
    {
        private readonly List<ParamDisplayTypeBitEnumElement> bitEnumElements= new List<ParamDisplayTypeBitEnumElement>();

        public ParamDisplayType_BitEnum()
        {
        }
        public ParamDisplayType_BitEnum(XmlNode node)
        {
            LoadFrom(node);
        }

        public List<ParamDisplayTypeBitEnumElement> BitEnumElements
        {
            get { return bitEnumElements; }
        }

        public override ParamDisplayType Clone()
        {
            var clone = new ParamDisplayType_BitEnum();
            foreach (ParamDisplayTypeBitEnumElement element in bitEnumElements)
            {
                var elemClone = element.Clone();
                clone.bitEnumElements.Add(elemClone);
            }
            return clone;
        }

        public override void StoreTo(XmlDocument doc, XmlElement node)
        {
            var Node = doc.CreateElement("BitEnumDisplay");
            foreach (ParamDisplayTypeBitEnumElement item in bitEnumElements)
            {
                item.StoreTo(doc, Node);
            }

            node.AppendChild(Node);
        }

        public override void LoadFrom(XmlNode parentnode)
        {
            base.LoadFrom(parentnode);
            foreach (XmlElement childnode in parentnode)
            {
                if (childnode != null)
                {
                    try
                    {
                        var elem = ParamDisplayTypeBitEnumElement.LoadElementFromNode(childnode);
                        bitEnumElements.Add(elem);
                    }
                    catch (Exception e)
                    {
                        Main.Migrate.MainManager.WriteError(e);
                    }
                    //if (childnode.Name == "SwitchEnum" && 
                    //    childnode.Attributes.GetNamedItem("type")!=null)
                    //{
                    //    var bitElemDescriptor_switch = new BitEnumElement_Switch(
                    //        int.Parse(childnode.Attributes.GetNamedItem("fromBit").Value),
                    //        int.Parse(childnode.Attributes.GetNamedItem("toBit").Value),
                    //        int.Parse(childnode.Attributes.GetNamedItem("depenencyBitsFrom").Value),
                    //        int.Parse(childnode.Attributes.GetNamedItem("depenencyBitsTo").Value));
                    //    bitEnumElements.Add(bitElemDescriptor_switch);
                    //    //load children
                    //    bitElemDescriptor_switch.loadFrom(childnode);
                    //}
                    //else
                    //{
                    //    var bitElemDescriptor_simple = new BitEnumElement_Simple(
                    //        int.Parse(childnode.Attributes.GetNamedItem("fromBit").Value),
                    //        int.Parse(childnode.Attributes.GetNamedItem("toBit").Value),
                    //        null);
                    //    bitEnumElements.Add(bitElemDescriptor_simple);
                    //    //load children
                    //    bitElemDescriptor_simple.loadFrom(childnode);
                    //}
                    
                }
            }
        }
        public string getDisplayValue(byte pValue)
        {
            string result = "";
            try
            {
                foreach (ParamDisplayTypeBitEnumElement setElemDescriptor in bitEnumElements)
                {
                    var str = setElemDescriptor.getBitsDisplayText(pValue);
                    if (result == "")
                        result += str;
                    else
                        result += "," + str;
                }
                result = pValue+":[" + result + "]";
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
            return result;
        }


        public override string ToString(string value)
        {
            throw new NotImplementedException();
        }

        public override string ToString(uint value)
        {
            throw new NotImplementedException();
        }

        public override string FromString(string value)
        {
            throw new NotImplementedException();
        }
    }
}
