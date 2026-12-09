using System;
using System.Xml;

namespace DXS.PCE.DataTypes.ParamDisplayTypes
{
    [Serializable]
    public class BitEnumElement_Simple : ParamDisplayTypeBitEnumElement
    {
        private ParamDisplayType_Enum simpleItems = new ParamDisplayType_Enum();

        public BitEnumElement_Simple(byte fbit, byte tbit)
            : base(fbit, tbit)
        {
       //     DisplayType = displayType;
            simpleItems = new ParamDisplayType_Enum();
        }

     //   public ParamDisplayTypeBitEnumElement DisplayType {get;set;}

        public override void LoadFrom(XmlNode node)
        {
            base.LoadFrom(node);
            simpleItems = ParamDisplayType_Enum.LoadElementFrom(node.FirstChild);

        }

        public override string getBitsDisplayText(byte byteVal)
        {
            var Val = getBitsValue(byteVal, FromBit, ToBit);
            return simpleItems.ToString(Val);
        }

        public override XmlElement CreateXmlNode(XmlDocument doc, XmlElement node)
        {
            return doc.CreateElement("SimpleBitEnumElem");
        }

        protected override void Save(XmlDocument doc, XmlElement node)
        {
            var enumElemsNode = CreateXmlNode(doc, node);//doc.CreateElement("EnumElements");
            base.Save(doc, enumElemsNode);
            simpleItems.StoreTo(doc,enumElemsNode);
        }

        public override ParamDisplayTypeBitEnumElement Clone()
        {
            var clone = new BitEnumElement_Simple(FromBit,ToBit/*,DisplayType.Clone()*/);
            return clone;
        }
    }
}