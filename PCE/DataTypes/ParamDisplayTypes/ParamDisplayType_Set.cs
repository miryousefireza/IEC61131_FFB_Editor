using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml;

namespace DXS.PCE.DataTypes.ParamDisplayTypes
{
    [Serializable]
    public class ParamDisplayType_Set : ParamDisplayType
    {
        private SetElemCollection setElemDescriptors = new SetElemCollection();

        public ParamDisplayType_Set()
        {
        }

        public ParamDisplayType_Set(XmlNode parentnode)
        {
            LoadFrom(parentnode);
        }

        public SetElemCollection SetElemDescriptors
        {
            get { return setElemDescriptors; }
            set { setElemDescriptors = value; }
        }

        public string setElemsStr
        {
            set
            {
                if (value.Trim() == "")
                    return;
                setElemDescriptors.Clear();
                string str = value;
                string token;
                do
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
                    var enumElemDescriptor = new SetElemDescriptor(uint.Parse(num), title);
                    setElemDescriptors.Add(enumElemDescriptor);
                } while (str.Trim() != "" && token.Trim() != "");
            }
        }

        public override ParamDisplayType Clone()
        {
            var result = new ParamDisplayType_Set();
            foreach (SetElemDescriptor elemDescriptor in SetElemDescriptors)
            {
                result.SetElemDescriptors.Add(elemDescriptor.Clone());
            }
            return result;
        }

        public override void StoreTo(XmlDocument doc, XmlElement node)
        {
            var Node = doc.CreateElement("SetDisplay");
            foreach (SetElemDescriptor item in SetElemDescriptors)
            {
                item.StoreTo(doc, Node);
            }

            node.AppendChild(Node);
        }

        public override void LoadFrom(XmlNode parentnode)
        {
            base.LoadFrom(parentnode);
            SetElemDescriptors.Clear();
            foreach (XmlElement childnode in parentnode)
            {
                var elemDescriptor =
                    new SetElemDescriptor(uint.Parse(childnode.Attributes.GetNamedItem("Value").Value),
                                          childnode.Attributes.GetNamedItem("Title").Value);
                SetElemDescriptors.Add(elemDescriptor);
            }
        }

        public string getDisplayValue(uint pValue)
        {
            string result = "";
            foreach (SetElemDescriptor setElemDescriptor in SetElemDescriptors)
                if ((pValue | setElemDescriptor.Value) == pValue && !result.Contains(setElemDescriptor.Title))
                {
                    if (result == "")
                        result += setElemDescriptor.Title;
                    else
                        result += "," + setElemDescriptor.Title;
                }
            result = "[" + result + "]";
            return result;
        }

        public override string ToString(string value)
        {
            if (value == null || value.Trim().Equals(""))
                return "";

            return getDisplayValue(uint.Parse(value));
        }

        public override string ToString(uint value)
        {
            return getDisplayValue(value);
        }

        public override string FromString(string value)
        {            
            uint result = 0;
            if (uint.TryParse(value, out result))
                return value;
            int startIndex = (value.IndexOf("[") == -1) ? 0 : value.IndexOf("[") + 1;
            int endIndex = (value.IndexOf("]") == -1) ? value.Length : value.IndexOf("]");

            value = value.Substring(startIndex, endIndex - startIndex);
            if (value.Equals(""))
                return result.ToString();

            char[] seperators = {','};
            string[] values = value.Split(seperators);
            ArrayList valList = new ArrayList(values);
            foreach (SetElemDescriptor desc in setElemDescriptors)
            {
                if (valList.Contains(desc.Title))
                {
                    result = result | setElemDescriptors[desc.Title].Value;
                }
                //result = result | setElemDescriptors.IndexOf(desc.Title);
            }
            return result.ToString();
        }
        public uint GetValueFromArray(List<string> titles, List<bool> values)
        {
            var declTitleValues = new Dictionary<string, bool>();
            int w = 0;
            if (titles.Count!=values.Count)
                return 0;
            foreach (string s in titles)
            {
                declTitleValues.Add(s,values[w]);
                w++;
            }
            return GetValueFromArray(declTitleValues);
        }
        public uint GetValueFromArray(Dictionary<string, bool> declTitleValues)
        {
            uint result = 0;
            foreach (SetElemDescriptor desc in setElemDescriptors)
            {                
                var v = declTitleValues[desc.Title];
                if (v)
                result = result | desc.Value;
            }
            return result;
        }
    }
}