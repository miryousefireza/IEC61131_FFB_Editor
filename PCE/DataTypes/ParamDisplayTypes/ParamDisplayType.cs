using System;
using System.Xml;

namespace DXS.PCE.DataTypes.ParamDisplayTypes
{
    public enum ParameterUnitsModifierType
    {
        None,
        Na,
        PV,
        POU,
        FF,
        TRK,
        XD,
        Sec,
        Percentage,
        OnOff,
        E,
        rat1_32Milliseconds,
        Out,
        PV_SEC,
        Input
    }

    public enum ParameterStorageType
    {
        None,
        S,
        D,
        N,
        M
    }

    public enum ParameterModel
    {
        None = -1,
        Contained = 0,
        AlarmSummary = 1,
        AlertKey = 2,
        BackCalculationInput = 3,
        BackCalculationOutput = 4,
        CascadeInput = 5,
        DDResource = 6,
        Alarm = 7,
        AlertPriority = 8,
        Input = 9,
        AccessPermission = 10,
        PrimaryInput = 11,
        PrimaryOutput = 12,
        Scaling = 13,
        RemoteCascadeIn = 14,
        RemoteCascadeOut = 15,
        RemoteOutputOut = 16,
        RemoteOutputIn = 17,
        ResourceState = 18,
        ShedOption = 19,
        Simulate = 20,
        SetPoint = 21,
        Strategy = 22,
        StaticRevision = 23,
        TagDescription = 24,
        Test = 25,
        EventUpdate = 26,
        Mode = 27,
        Model = 28,
        BlockError = 29,
        Channel = 30,
        ProcessVariable = 31,
        Output = 32,
        BackCalculation = 33,
    }

    /// <summary>
    /// Represents a PLC Variable
    /// </summary>
    public enum ParamDisplayTypeEnum
    {
        None,
        Enum,
        Set,
        Range,
    }

    [Serializable]
    public abstract class ParamDisplayType
    {
        public string Name
        {
            get; set;
        }

        public abstract ParamDisplayType Clone();

        public abstract void StoreTo(XmlDocument doc, XmlElement node);

        public static ParamDisplayType LoadParamDisplayType(XmlNode node)
        {
            ParamDisplayType res;
            switch (node.Name)
            {
                case "EnumDisplay":
                    res = new ParamDisplayType_Enum(node);
                    break;
                case "SetDisplay":
                    res = new ParamDisplayType_Set((node));
                    break;
                case "RangeDisplay":
                    res = new ParamDisplayType_Subrange(node);
                    break;
                case "BitEnumDisplay":
                    res = new ParamDisplayType_BitEnum();
                    break;
                case "FFTimeDisplay":
                    res = new ParamDisplayType_FFTime();
                    break;
                default:
                    return null;
            }
            res.LoadFrom(node);

            return res;
        }

        public virtual void LoadFrom(XmlNode node)
        {
            if (node.Attributes.GetNamedItem("Name")!=null)
            {
                Name = node.Attributes.GetNamedItem("Name").Value;
            }
        }
        
        public abstract string ToString(string value);

        public abstract string ToString(uint value);

        public abstract string FromString(string value);

        public virtual string ExtractValueFromField(VariableBase cur, string fieldName)
        {
            var var = cur as VariableFF;
            if (var == null)
                return null;

            if (var.InitialValueObj is LiteralValue)
            {
                LiteralValue litInitVal = (LiteralValue)var.InitialValueObj;
                return litInitVal.Value;
            }
            else if (var.InitialValueObj is StructValue)
            {
                StructValue strInitVal = var.InitialValueObj as StructValue;
                StructValueItemCollection val = strInitVal.StructValues;
                Struct s = var.Type.SourceDT.BaseType as Struct;
                ParamDisplayType fieldPdt;
                if (s != null)
                {
                    fieldPdt = ((VariableFF)s.Fields[fieldName]).ParamDisplayType;
                    if (fieldPdt != null)
                        return fieldPdt.ToString(val[fieldName].ToString());
                    else
                        return strInitVal.StructValues[fieldName].ToString();
                }
                else
                    return null;
            }
            return null;
        }
    }
}