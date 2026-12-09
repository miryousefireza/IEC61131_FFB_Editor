using System;
using System.Collections.Generic;
using System.Xml;

namespace DXS.PCE.DataTypes.ParamDisplayTypes
{
    [Serializable]
    internal class BitEnumElement_Switch : ParamDisplayTypeBitEnumElement
    {
        private readonly List<BitEnumElement_SwitchItem> switchItems = new List<BitEnumElement_SwitchItem>();
        //private readonly List<BitEnumElement_SwitchItem> switchBitEnumElemItems=new List<BitEnumElement_SwitchItem>();

        public BitEnumElement_Switch(byte fbit, byte tbit,byte dependentBitsFrom,byte dependentBitsTo) : 
            base(fbit, tbit)
        {
            DependentToBitsFrom = dependentBitsFrom;
            DependentToBitsTo = dependentBitsTo;
            //
            //loadFrom();
        }

        public byte DependentToBitsFrom { get; set; }
        public byte DependentToBitsTo { get; set; }
        public override string getBitsDisplayText(byte byteVal)
        {
            try
            {
                var dependencyValue = getBitsValue(byteVal, DependentToBitsFrom, DependentToBitsTo);
                var switchEnum = getSwitchItem(dependencyValue);
            
                var subItemValue = getBitsValue(byteVal,FromBit, ToBit);
                return switchEnum.EnumDisplay.ToString(subItemValue);
            }
            catch (System.Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
            return "";
        }

        //public uint CaseValue { get; set; }
        public BitEnumElement_SwitchItem getSwitchItem(byte switchItemValue)
        {
            foreach (var switchItem in SwitchItems)
            {
                if (switchItem.DependencyValue == switchItemValue)
                    return switchItem;
            }
            return null;
        }

        private List<BitEnumElement_SwitchItem> SwitchItems
        {
            get { return switchItems; }
        }

        public override void LoadFrom(XmlNode node)
        {
            base.LoadFrom(node);
            //if (node.Attributes.GetNamedItem("CaseValue")!=null)
            //    CaseValue = uint.Parse(node.Attributes.GetNamedItem("CaseValue").Value);
            if (node.Attributes.GetNamedItem("depenencyBitsFrom") != null)
                DependentToBitsFrom = byte.Parse(node.Attributes.GetNamedItem("depenencyBitsFrom").Value);

            if (node.Attributes.GetNamedItem("depenencyBitsTo") != null)
                DependentToBitsTo = byte.Parse(node.Attributes.GetNamedItem("depenencyBitsTo").Value);


            foreach (XmlElement switchItemNode in node.ChildNodes)
            {
                var switchItem = BitEnumElement_SwitchItem.Load(switchItemNode);
                SwitchItems.Add(switchItem);
            }

            //foreach (XmlElement childnode in node)
            //    if (childnode.Name.Equals("SwitchItems"))
            //{
            //    switchItems = ParamDisplayType_Enum.LoadElementFrom(node.ChildNodes[0]);                
            //}
            //if (FromBit == 2)
            //{
            //    XmlHandler.AddAttribute(doc, enumDescNode, "type", "SwitchEnum");
            //    XmlHandler.AddAttribute(doc, enumDescNode, "depenencyBitsFrom", "0");
            //    XmlHandler.AddAttribute(doc, enumDescNode, "depenencyBitsTo", "1");
            //}
            //node.AppendChild(enumDescNode);
            
            //var switchItemsNode = node.FirstChild;//SwitchItems
            //if (switchItemsNode!=null)
            //    switchItems = new ParamDisplayType_Enum(switchItemsNode.FirstChild);
        }

        public static BitEnumElement_Switch LoadElementFrom(XmlDocument document, XmlElement node)
        {
            var res = new BitEnumElement_Switch(0, 0, 0, 0);
            res.LoadFrom(node);
            return res;
        }
        

        //public void loadChildren(XmlNode parentnode)
        //{
        //    foreach (XmlElement childnode in parentnode.ChildNodes)
        //    {
        //        var switchBitEnumElems = new BitEnumElement_SwitchItem(
        //            //int.Parse(parentnode.Attributes.GetNamedItem("value").Value),
        //            int.Parse(childnode.Attributes.GetNamedItem("value").Value),
        //            childnode.Attributes.GetNamedItem("title").Value,
        //            childnode.Attributes.GetNamedItem("hint").Value);
        //        switchBitEnumElemItems.Add(switchBitEnumElems);
        //        //
        //    }
        //}
        public override XmlElement CreateXmlNode(XmlDocument doc, XmlElement node)
        {
            var BitEnumNode = doc.CreateElement("SwitchBitEnumElem");
            node.AppendChild(BitEnumNode);
            return BitEnumNode;
        }

        protected override void Save(XmlDocument doc, XmlElement node)
        {
            base.Save(doc,node);
         //   XmlHandler.AddAttribute(doc, node, "CaseValue", CaseValue.ToString());

            foreach (var switchItem in switchItems)
            {
                switchItem.StoreTo(doc,node);
            }
            //SwitchItems.StoreTo(doc,switchesItemNode);                        
              
        }

        public override ParamDisplayTypeBitEnumElement Clone()
        {
            var bitEnumElementSwitch = new BitEnumElement_Switch(FromBit, ToBit, DependentToBitsFrom, DependentToBitsTo);
            foreach (var item in SwitchItems)
                bitEnumElementSwitch.SwitchItems.Add(item); // todo: shine item.clone?

            return bitEnumElementSwitch;
        }

        //public new void StoreToChildren(XmlDocument doc, XmlElement node)
        //{
        //    var Node = doc.CreateElement("EnumDisplay");
        //    XmlHandler.AddAttribute(doc, Node, "DefaultValue", "True");
        //    node.AppendChild(Node);

        //    Node = doc.CreateElement("EnumElem");
        //    foreach (BitEnumElement_SwitchItem item in switchBitEnumElemItems)
        //    {
        //        item.StoreTo(doc, Node);
        //    }

        //    node.FirstChild.AppendChild(Node);
        //}

    }

    
}