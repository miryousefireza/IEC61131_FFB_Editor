using System;
using System.Xml;
using DXS.PCE.DataTypes.ElementaryValues;
using DXS.PCE.Main;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Base class for Value. Its is conformable with PLCOpen
    /// </summary>
    [Serializable]
    public abstract class Value
    {
        /// <summary>
        /// Save
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="node"></param>
        public virtual void StoreTo(XmlDocument doc, XmlElement node)
        {
        }

        public static SimpleValue CreateSimpleValue(string typeName, string Value)
        {
            bool b;
            return CreateSimpleValue(typeName, Value, out b);
        }

        public static SimpleValue CreateSimpleValue(string typeName, string Value, out bool Succeeded)
        {
            var dt = TypeManager.Instance.GetDataType(typeName).GetLeafType();
            SimpleValue simpleValue = null; // new LiteralValue("");
            Succeeded = true;
            try
            {
                switch (dt.Name.ToUpper())
                {
                    case "DATE":
                        simpleValue = DateValue.FromString(Value);
                        break;
                    case "TIME":
                        simpleValue = TIMEValue.FromString(Value);
                        break;
                    case "DATE_AND_TIME":
                        simpleValue = DateTimeValue.FromString(Value);
                        break;
                    case "TIME_OF_DAY":
                        simpleValue = TimeOfDayValue.FromString(Value);
                        break;
                    default:
                        simpleValue = new LiteralValue(Value);
                        break;
                }
            }
            catch (Exception e)
            {
                Succeeded = false;
                MainManager.WriteError(e);
            }
            return simpleValue;
        }

        /// </summary>
        /// <param name="parent"></param>
        /// <returns></returns>
        public static Value CreatedValue(string typeName, XmlNode parent, DataType dataType)
        {
            var dt = dataType;
            if (dt == null)
            {
                try
                {
                    var dt1 = TypeManager.Instance.GetDataType(typeName);
                    dt = dt1.GetLeafType();
                }
                catch (Exception e)
                {
                    MainManager.WriteError("GetDataType "+typeName+": ",e);
                }
            }
            foreach (XmlNode node in parent.ChildNodes)
            {
                try
                {
                    //Value simpleValue = Value.CreateSimpleValue(typeName,  node.Attributes["value"].Value.ToString());
                    try
                    {
                        switch (node.Name)
                        {
                            case "simpleValue":
                                Value simpleValue = null;
                                if (node.Attributes["value"] != null)
                                    simpleValue = CreateSimpleValue(typeName, node.Attributes["value"].Value);
                                return simpleValue;
                            case "arrayValue":
                                if (!(dt.BaseType is Array))
                                {
                                    return null;
                                }
                                var array = (Array) dt.BaseType;
                                var arrayValue = new ArrayValue();
                                foreach (XmlNode childNode in node.ChildNodes)
                                {
                                    var valueItem = new ArrayValueItem();
                                    //if (childNode.HasChildNodes)
                                    //    valueItem.RepetitionValue =
                                    //        Convert.ToInt32(childNode.Attributes["repetitionValue"].Value);
                                    try
                                    {
                                        var chNode =  childNode.ChildNodes.Count>0 ?  childNode.ChildNodes[0]:childNode;
                                        valueItem.Value = CreatedValue(array.CellType/*.TypeName()*/,chNode, null);
                                    }
                                    catch (Exception e)
                                    {
                                        MainManager.WriteError(e);
                                    }
                                    arrayValue.ArrayValues.Add(valueItem);
                                }
                                return arrayValue;

                            case "structValue":
                                if (!(dt.BaseType is Struct))
                                    return null;
                                var strct = dt.BaseType as Struct;
                                var structValue = new StructValue(strct);

                                foreach (XmlNode fieldNode in node.ChildNodes)
                                {
                                    var valueItem = new StructValueItem {FieldName = fieldNode.Attributes["member"].Value};
                                    foreach (XmlNode fieldSubNode in fieldNode.ChildNodes)
                                        if (fieldSubNode.Name == "initialValue" && strct.Fields[valueItem.FieldName] != null)
                                        {
                                            string fieldTypeName = strct.Fields[valueItem.FieldName].TypeName;
                                            valueItem.Value = CreatedValue(fieldTypeName, fieldSubNode, null);
                                            if (structValue.StructValues[valueItem.FieldName] == null)
                                                structValue.StructValues.Add(valueItem);
                                            else
                                                structValue.StructValues[valueItem.FieldName].Value = valueItem.Value;
                                        }
                                }
                                return structValue;
                        }
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                    return null; // new SimpleValue();
                }
            }

            return null;
        }

        public abstract void Import(Value source);

        public abstract Value Clone();

        public abstract String GetCode();

        public bool Equals(Value value)
        {
            return false;
        }
    }
}
