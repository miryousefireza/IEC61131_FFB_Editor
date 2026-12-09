using System;
using System.Xml;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Represents simple value
    /// </summary>
    [Serializable]
    public abstract class SimpleValue : Value
    {
        /// <summary>
        /// Represents Base FValue
        /// </summary>
        //internal object FValue
        //{
        //    get { return fvalue; }
        //    set { fvalue = value; }
        //}
        //public object Value
        //{
        //    get
        //    {
        //        return fvalue;	
        //    }
        //}
        //protected object fvalue;
       // protected string fValue;

        public abstract string FValue
        {
            get; set;
        }

        public override void Import(Value source)
        {
            FValue = ((SimpleValue) source).FValue;
        }

        /// <summary>
        /// Save
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="node"></param>
        public override void StoreTo(XmlDocument doc, XmlElement node)
        {
            var initNode = doc.CreateElement("initialValue");

            var simpleValueNode = doc.CreateElement("simpleValue");
            if (FValue != null)
                XmlHandler.AddAttribute(doc, simpleValueNode, "value", FValue);
            initNode.AppendChild(simpleValueNode);

            node.AppendChild(initNode);
        }

        public override string ToString()
        {
            return FValue ?? "";
        }
    }
}