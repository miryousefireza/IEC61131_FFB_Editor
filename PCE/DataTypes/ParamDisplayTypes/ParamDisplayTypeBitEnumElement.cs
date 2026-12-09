using System.Xml;
using System;

namespace DXS.PCE.DataTypes.ParamDisplayTypes
{
    [Serializable]
    public abstract class ParamDisplayTypeBitEnumElement
    {
        public byte FromBit { get; set; }
        public byte ToBit { get; set; }

        protected ParamDisplayTypeBitEnumElement(byte fbit,byte tbit)
        {
            FromBit = fbit;
            ToBit = tbit;
        }

        public abstract XmlElement CreateXmlNode(XmlDocument doc, XmlElement node);

        public void StoreTo(XmlDocument doc, XmlElement node)
        {
            var newnode = CreateXmlNode(doc, node);
            Save(doc,newnode);
        }
        

        protected virtual void Save(XmlDocument doc, XmlElement node)
        {                        
            XmlHandler.AddAttribute(doc, node, "fromBit", FromBit.ToString());
            XmlHandler.AddAttribute(doc, node, "toBit", ToBit.ToString());
        }


        public static ParamDisplayTypeBitEnumElement LoadElementFromNode(XmlNode node)
        {
            ParamDisplayTypeBitEnumElement res = CreateElem(node);
            res.LoadFrom(node);
            return res;
        }

        private static ParamDisplayTypeBitEnumElement CreateElem(XmlNode node)
        {
            switch (node.Name)
            {
                case "SimpleBitEnumElem":
                    return new BitEnumElement_Simple(0,0);
                case "SwitchBitEnumElem":
                    return new BitEnumElement_Switch(0,0,0,0);
                default :
                    return null;
            }
        }

        public virtual void LoadFrom(XmlNode node)
        {
            try
            {
                if (node.Attributes.GetNamedItem("fromBit") != null)
                    FromBit = byte.Parse(node.Attributes.GetNamedItem("fromBit").Value);
                if (node.Attributes.GetNamedItem("toBit") != null)
                    ToBit = byte.Parse(node.Attributes.GetNamedItem("toBit").Value);
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
        }

        public abstract string getBitsDisplayText(byte byteVal);
        
        public byte getBitsValue(byte byteValue)
        {
            return getBitsValue(byteValue,FromBit,ToBit);
        }
        public static byte getBitsValue(byte byteValue,byte frBits,byte toBits)
        {
            byte subValue = 0;
            for (int i = frBits; i >= toBits; i--)
            {
                bool bitVal = (byteValue & (byte) Math.Pow(2, i)) != 0;
                if (bitVal)
                    subValue +=  (byte)(Math.Pow(2, i - toBits)) ;
            }
            return subValue;
        }

        public abstract ParamDisplayTypeBitEnumElement Clone();
    }
}
