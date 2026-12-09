using System;
using System.Xml;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.DataTypes.ParamDisplayTypes
{
    [Serializable]
    public class ParamDisplayType_Subrange : ParamDisplayType
    {
        private object MaxVal;
        private object MinVal;
        private int rangeEnd;
        private int rangeStart;

        public ParamDisplayType_Subrange(object pMinVal, object pMaxVal, int pRangeStart,
                                         int pRangeEnd)
        {
            MinVal = pMinVal;
            MaxVal = pMaxVal;
            RangeStart = pRangeStart;
            RangeEnd = pRangeEnd;
        }

        public ParamDisplayType_Subrange(object pMinVal, object pMaxVal, string pRangeStr)
        {
            MinVal = pMinVal;
            MaxVal = pMaxVal;
            RangeStr = pRangeStr;
        }

        public ParamDisplayType_Subrange(XmlNode node)
        {
            LoadFrom(node);
        }

        public ParamDisplayType_Subrange()
        {
        }

        public int RangeStart
        {
            get { return rangeStart; }
            set { rangeStart = value; }
        }

        public int RangeEnd
        {
            get { return rangeEnd; }
            set { rangeEnd = value; }
        }

        public string RangeStr
        {
            set
            {
                try
                {
                    string firstpart = value.Substring(0, value.IndexOf("to") + 1).Trim();
                    string secpart =
                        value.Substring(value.IndexOf("to") + 3, value.Length - value.IndexOf("to") + 3).Trim();
                    int startval;
                    int endval;
                    if ((firstpart.ToUpper() == "INF" || firstpart.ToUpper() == "-INF") &&
                        MinVal != null && MinVal is int)
                        startval = (int) MinVal;
                    else
                        startval = int.Parse(firstpart);

                    if ((secpart.ToUpper() == "INF" || firstpart.ToUpper() == "+INF") &&
                        MaxVal != null && MaxVal is int)
                        endval = (int) MaxVal;
                    else
                        endval = int.Parse(secpart);

                    RangeStart = startval;
                    RangeEnd = endval;
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
        }

        public override ParamDisplayType Clone()
        {
            return new ParamDisplayType_Subrange(MinVal, MaxVal, RangeStart, RangeEnd);
        }

        public override void StoreTo(XmlDocument doc, XmlElement node)
        {
            XmlElement subrangeNode = doc.CreateElement("SubrangeDisplay");
            XmlHandler.AddAttribute(doc, subrangeNode, "RangeStart", RangeStart.ToString());
            XmlHandler.AddAttribute(doc, subrangeNode, "RangeEnd", RangeEnd.ToString());
            node.AppendChild(subrangeNode);
        }

        public override void LoadFrom(XmlNode node)
        {
            base.LoadFrom(node);
            MinVal = int.Parse(node.Attributes.GetNamedItem("RangeStart").Value);
            MaxVal = int.Parse(node.Attributes.GetNamedItem("RangeEnd").Value);
        }

        public override string ToString(string value)
        {
            return "";
        }

        public override string ToString(uint value)
        {
            return value.ToString();
        }

        public override string FromString(string value)
        {
            throw new System.NotImplementedException();
        }
    }
}