using System;
using System.Xml;
using DXS.PCE.Main.Migrate;

//using DXS.Components.DataTypes.ElementaryValues;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Structure Value
    /// </summary>
    [Serializable]
    public class StructValue : Value
    {
        private StructValueItemCollection structValues = new StructValueItemCollection();

        /// <summary>
        /// Constructor
        /// </summary>
        private StructValue()
        {
        }

        public StructValue(Struct typeStruct)
        {
            foreach (VariableBase field in typeStruct.Fields)
            {
                try
                {
                    Value fieldInitVal = field.InitialValueObj;
                    if (field.InitialValueObj == null && field.Type.SourceDT != null)
                        fieldInitVal = field.Type.SourceDT.InitialValue;
                    StructValues.Add(new StructValueItem(fieldInitVal, field.Name));
                }
                catch(Exception e )
                {
                    MainManager.WriteError(e);
                }
            }
        }
        /// <summary>
        /// Fields collection
        /// </summary>
        public StructValueItemCollection StructValues
        {
            get { return structValues; }
            set { structValues = value; }
        }

        /// <summary>
        /// Save
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="node"></param>
        public override void StoreTo(XmlDocument doc, XmlElement node)
        {
            var initNode = doc.CreateElement("initialValue");

            var structValueNode = doc.CreateElement("structValue");
            foreach (StructValueItem item in StructValues)
            {
                var valueNode = doc.CreateElement("value");
                if (item.Value != null)
                    item.Value.StoreTo(doc, valueNode);
                XmlHandler.AddAttribute(doc, valueNode, "member", item.FieldName);
                structValueNode.AppendChild(valueNode);
            }
            initNode.AppendChild(structValueNode);
            node.AppendChild(initNode);
        }

        public override Value Clone()
        {
            var res = new StructValue();
            res.structValues = structValues.Clone();
            return res;
        }

        public override string ToString()
        {
            return ""; //return structValues.ToString();
        }

        public override void Import(Value source)
        {
            structValues.Clear();
            var sv = source as StructValue;
            foreach (StructValueItem svi in sv.structValues)
                this.StructValues.Add(svi.Clone());
        }

        public override string GetCode()
        {
            throw new NotImplementedException();
        }
    }
}
