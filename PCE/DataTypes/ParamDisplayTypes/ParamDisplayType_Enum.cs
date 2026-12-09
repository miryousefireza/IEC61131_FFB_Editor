using System;
using System.Collections;
using System.Xml;

namespace DXS.PCE.DataTypes.ParamDisplayTypes
{
    [Serializable]
    public class ParamDisplayType_Enum : ParamDisplayType
    {
        private EnumElemCollection enumElemDescriptors = new EnumElemCollection();

        public ParamDisplayType_Enum()
        {
        }

        public ParamDisplayType_Enum(XmlNode node)
        {
            LoadFrom(node);
        }

        public EnumElemCollection EnumElemDescriptors
        {
            get { return enumElemDescriptors; }
            set { enumElemDescriptors = value; }
        }

        public string enumElemsStr
        {
            set
            {
                if (value.Trim() == "")
                    return;
                enumElemDescriptors.Clear();
                string str = value;
                string token="";
                do
                {
                    try
                    {
                        if (str.IndexOf(",") >= 0)
                            token = str.Substring(0, str.IndexOf(",")).Trim();
                        else token = str;
                        str = str.Remove(0, token.Length);
                        if (str.IndexOf(",") >= 0)
                            str = str.Remove(0, str.IndexOf(",") + 1);
                        if (token.Trim() == "")
                            return;
                        string num = token.Substring(0, token.IndexOf(":")).Trim();
                        string title =
                            token.Substring(token.IndexOf(":") + 1, token.Length - (token.IndexOf(":") + 1)).Trim();
                        var enumElemDescriptor = new EnumElemDescriptor(uint.Parse(num), title,true);
                        enumElemDescriptors.Add(enumElemDescriptor);
                    }
                    catch (Exception e)
                    {
                        Main.Migrate.MainManager.WriteError(e);
                    }
                } while (str.Trim() != "" && token.Trim() != "");
            }
        }

        public string DefualtValue
        {
            get
            { 
                if (enumElemDescriptors != null) 
                    return enumElemDescriptors.DefualtValue;
                return "";
            }
            set
            { 
                if (enumElemDescriptors != null) 
                    enumElemDescriptors.DefualtValue = value; 
            }
        }

        public override ParamDisplayType Clone()
        {
            var result = new ParamDisplayType_Enum();
            foreach (EnumElemDescriptor elemDescriptor in EnumElemDescriptors)
            {
                result.EnumElemDescriptors.Add(elemDescriptor.Clone());
            }
            result.enumElemDescriptors.DefualtValue = DefualtValue;
            return result;
        }

        public override void StoreTo(XmlDocument doc, XmlElement node)
        {
            var Node = doc.CreateElement("EnumDisplay");
            foreach (EnumElemDescriptor item in EnumElemDescriptors)
            {
                item.StoreTo(doc, Node);
            }
            XmlHandler.AddAttribute(doc, node, "DefaultValue", DefualtValue);

            node.AppendChild(Node);
        }

        public static ParamDisplayType_Enum LoadElementFrom(XmlNode parentnode)
        {
            var res = new ParamDisplayType_Enum(parentnode);
            return res;
        }

        public override void LoadFrom(XmlNode parentnode)
        {
            base.LoadFrom(parentnode);
            if (parentnode.Attributes.GetNamedItem("DefaultValue") != null)
                DefualtValue = parentnode.Attributes.GetNamedItem("DefaultValue").Value;

            EnumElemDescriptors.Clear();
            foreach (XmlElement childnode in parentnode.ChildNodes)
            {
                var elemDescriptor = EnumElemDescriptor.LoadFrom(childnode);
                EnumElemDescriptors.Add(elemDescriptor);
            }
        }

        public override string ToString(string value)
        {
            if (value == null || value.Trim().Equals(""))
                return "";

            int intVal = int.Parse(value);
            return enumElemDescriptors[intVal];
        }

        public override string ToString(uint value)
        {
            return enumElemDescriptors[(int)value];
        }

        public override string FromString(string value)
        {
            var vParts = new ArrayList();
            if (value != null && value.IndexOf("[") != -1)
            {
                value = value.Remove(value.IndexOf("["), 1);
                value = value.Remove(value.IndexOf("]"), 1);
                string[] vs = value.Split(',');
                foreach (string v in vs)
                {
                    vParts.Add(v);
                }
            }
            else
                vParts.Add(value);

            uint val = 0;
            bool found = false;
            foreach (EnumElemDescriptor descriptor in enumElemDescriptors)
            {
                if (vParts.Contains(descriptor.Title))
                {
                    val |= descriptor.Value;
                    found = true;
                    break;
                }
            }
            return !found ? "-1": val.ToString();
        }

        //public uint Title2EnumVal(string title)
        //{
        //    foreach (EnumElemDescriptor eeDesc in enumElemDescriptors)
        //        if (eeDesc.Title.ToLower() == title.ToLower())
        //            return eeDesc.Value;
        //    return 0;
        //}
    }
}