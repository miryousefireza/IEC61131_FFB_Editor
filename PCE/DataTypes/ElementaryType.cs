using System;
using System.Xml;
using DXS.PCE.Builder;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.HSENetwork;
using System.Runtime.InteropServices;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Enumerated for Elemetary Types
    /// </summary>
    public enum ElementaryTypesEnum
    {
        LREAL,
        REAL,
        LINT,
        DINT,
        INT,
        SINT,
        ULINT,
        UDINT,
        UINT,
        USINT,
        LWORD,
        DWORD,
        WORD,
        BYTE,
        SBYTE,
        BOOL,
        STRING,
        WSTRING,
        DATE,
        TIME,
        DATE_AND_TIME,
        TIME_OF_DAY,
        EnumBase,
        StructBase,
        ArrayBase,
    }

    /// <summary>
    /// Represents elementary types that are defined by default
    /// Other types are based on elementary types
    /// </summary>
    [Serializable]
    public class ElementaryType : BaseType
    {
        private int length;
        private ElementaryTypesEnum typeElementary;

        public ElementaryType()
        {
        }

        public ElementaryType(XmlNode node)
        {
            SetTypeElementry(node.Name);
            if (node.HasChildNodes)
                length = Convert.ToInt32(node.FirstChild.Attributes["length"].Value);
        }

        public ElementaryType(ElementaryTypesEnum type)
        {
            typeElementary = type;
            length = getLength();
        }

        public ElementaryType SuperType { get; set; }

        public ElementaryTypesEnum Type
        {
            get { return typeElementary; }
        }

        public override string TypeName()
        {
            return typeElementary.ToString();
        }

        public override int Length
        {
            get { return length; }
        }

        public override Value InitialValue { get; set; }

        public object getMax()
        {
            switch (Type)
            {
                case ElementaryTypesEnum.LREAL:
                    return double.MaxValue;
                case ElementaryTypesEnum.REAL:
                    return float.MaxValue;
                case ElementaryTypesEnum.ULINT:
                    return ulong.MaxValue;
                case ElementaryTypesEnum.LINT:
                    return long.MaxValue;
                case ElementaryTypesEnum.UDINT:
                    return uint.MaxValue;
                case ElementaryTypesEnum.DINT:
                    return int.MaxValue;
                case ElementaryTypesEnum.UINT:
                    return ushort.MaxValue;
                case ElementaryTypesEnum.INT:
                    return short.MaxValue;
                case ElementaryTypesEnum.USINT:
                    return byte.MaxValue;
                case ElementaryTypesEnum.SINT:
                    return sbyte.MaxValue;

                case ElementaryTypesEnum.LWORD:

                case ElementaryTypesEnum.DWORD:
                    break;

                case ElementaryTypesEnum.WORD:
                    break;

                case ElementaryTypesEnum.BYTE:
                    break;

                case ElementaryTypesEnum.BOOL:
                    break;

                case ElementaryTypesEnum.STRING:
                    break;

                case ElementaryTypesEnum.WSTRING:
                    break;

                case ElementaryTypesEnum.DATE:
                    break;

                case ElementaryTypesEnum.TIME:
                    break;

                case ElementaryTypesEnum.DATE_AND_TIME:
                    break;

                case ElementaryTypesEnum.TIME_OF_DAY:
                    break;
            }
            return null;
        }

        private int getLength()
        {
            int len = 0;
            switch (Type)
            {
                case ElementaryTypesEnum.LREAL:
                    len = 8;
                    break;
                case ElementaryTypesEnum.REAL:
                    len = 4;
                    break;


                case ElementaryTypesEnum.ULINT:
                case ElementaryTypesEnum.LINT:
                    len = 8;
                    break;

                case ElementaryTypesEnum.UDINT:
                case ElementaryTypesEnum.DINT:
                    len = 4;
                    break;

                case ElementaryTypesEnum.UINT:
                case ElementaryTypesEnum.INT:
                    len = 2;
                    break;

                case ElementaryTypesEnum.USINT:
                case ElementaryTypesEnum.SINT:
                    len = 1;
                    break;

                case ElementaryTypesEnum.LWORD:
                    len = 8;
                    break;

                case ElementaryTypesEnum.DWORD:
                    len = 4;
                    break;

                case ElementaryTypesEnum.WORD:
                    len = 2;
                    break;

                case ElementaryTypesEnum.BYTE:
                    len = 1;
                    break;

                case ElementaryTypesEnum.BOOL:
                    len = 1;
                    break;

                case ElementaryTypesEnum.STRING:
                case ElementaryTypesEnum.WSTRING:
                    len = 32;
                    break;

                case ElementaryTypesEnum.DATE:
                    break;

                case ElementaryTypesEnum.TIME:
                    len = 6;
                    break;

                case ElementaryTypesEnum.DATE_AND_TIME:
                    len = 8;
                    break;
            }
            return len;
        }

        public void getRange(out object pMinVal, out object pMaxVal)
        {
            switch (Type)
            {
                case ElementaryTypesEnum.REAL:
                    pMinVal = float.MinValue;
                    pMaxVal = float.MaxValue;
                    return;
                case ElementaryTypesEnum.LREAL:
                    pMinVal = double.MinValue;
                    pMaxVal = double.MaxValue;
                    return;


                case ElementaryTypesEnum.ULINT:
                    pMinVal = ulong.MinValue;
                    pMaxVal = ulong.MaxValue;
                    return;
                case ElementaryTypesEnum.LINT:
                    pMinVal = long.MinValue;
                    pMaxVal = long.MaxValue;
                    return;

                case ElementaryTypesEnum.UDINT:
                    pMinVal = uint.MinValue;
                    pMaxVal = uint.MaxValue;
                    return;
                case ElementaryTypesEnum.DINT:
                    pMinVal = int.MinValue;
                    pMaxVal = int.MaxValue;
                    return;

                case ElementaryTypesEnum.UINT:
                    pMinVal = ushort.MinValue;
                    pMaxVal = ushort.MaxValue;
                    return;
                case ElementaryTypesEnum.INT:
                    pMinVal = short.MinValue;
                    pMaxVal = short.MaxValue;
                    return;

                case ElementaryTypesEnum.USINT:
                    pMinVal = byte.MinValue;
                    pMaxVal = byte.MaxValue;
                    return;
                case ElementaryTypesEnum.SINT:
                    pMinVal = sbyte.MinValue;
                    pMaxVal = sbyte.MaxValue;
                    return;
            }
            pMinVal = null;
            pMaxVal = null;
        }

        private void SetTypeElementry(string name)
        {
            switch (name)
            {
                case "LREAL":
                    typeElementary = ElementaryTypesEnum.LREAL;
                    break;

                case "REAL":
                    typeElementary = ElementaryTypesEnum.REAL;
                    break;

                case "LINT":
                    typeElementary = ElementaryTypesEnum.LINT;
                    break;

                case "DINT":
                    typeElementary = ElementaryTypesEnum.DINT;
                    break;

                case "INT":
                    typeElementary = ElementaryTypesEnum.INT;
                    break;

                case "SINT":
                    typeElementary = ElementaryTypesEnum.SINT;
                    break;

                case "ULINT":
                    typeElementary = ElementaryTypesEnum.ULINT;
                    break;

                case "UDINT":
                    typeElementary = ElementaryTypesEnum.UDINT;
                    break;

                case "UINT":
                    typeElementary = ElementaryTypesEnum.UINT;
                    break;

                case "USINT":
                    typeElementary = ElementaryTypesEnum.USINT;
                    break;

                case "LWORD":
                    typeElementary = ElementaryTypesEnum.LWORD;
                    break;

                case "DWORD":
                    typeElementary = ElementaryTypesEnum.DWORD;
                    break;

                case "WORD":
                    typeElementary = ElementaryTypesEnum.WORD;
                    break;

                case "BYTE":
                    typeElementary = ElementaryTypesEnum.BYTE;
                    break;

                case "BOOL":
                    typeElementary = ElementaryTypesEnum.BOOL;
                    break;

                case "STRING":
                    typeElementary = ElementaryTypesEnum.STRING;
                    break;

                case "WSTRING":
                    typeElementary = ElementaryTypesEnum.WSTRING;
                    break;

                case "DATE":
                    typeElementary = ElementaryTypesEnum.DATE;
                    break;

                case "TIME":
                    typeElementary = ElementaryTypesEnum.TIME;
                    break;

                case "DATE_AND_TIME":
                    typeElementary = ElementaryTypesEnum.DATE_AND_TIME;
                    break;

                case "TIME_OF_DAY":
                    typeElementary = ElementaryTypesEnum.TIME_OF_DAY;
                    break;
            }
            length = getLength();
        }

        public bool IsAncestorOf(GenericType genericType2) // a Type considered to be base of its own
        {
            if (BaseGenericType == null)
                return false;
            if (BaseGenericType.BaseType == genericType2)
                return true;
            DataType dt = BaseGenericType;

            return ((GenericType)dt.BaseType).IsAncestorOf(genericType2);
        }

        /// <summary>
        /// Returns that if this elementaryType is subType of given BaseType
        /// </summary>
        /// <param name="genericType2"></param>
        /// <returns></returns>
        public bool IsSubtypeof(GenericType genericType2) // a Type considered to be base of its own
        {
            if (IsAncestorOf(genericType2))
                return true;

            //if (genericType2.Type == GenericTypesEnum.ANY_REAL &&
            //    (this.Type == ElementaryTypesEnum.BOOL ||
            //    this.Type == ElementaryTypesEnum.BYTE ||
            //    this.Type == ElementaryTypesEnum.WORD ||
            //    this.Type == ElementaryTypesEnum.INT ||
            //    this.Type == ElementaryTypesEnum.SINT ||
            //    this.Type == ElementaryTypesEnum.ULINT ||
            //    this.Type == ElementaryTypesEnum.UDINT ||
            //    this.Type == ElementaryTypesEnum.UINT ||
            //    this.Type == ElementaryTypesEnum.USINT ))
            //    return true;

            if (genericType2.SubDataTypes.IndexOf(TypeManager.Instance.ElementaryBasicTypes[Type]) >= 0)
                return true;
            int maxSubDTLength = 0;
            foreach (DataType dt in genericType2.SubDataTypes)
                if (dt.BaseType is ElementaryType)
                {
                    var et = (ElementaryType)dt.BaseType;
                    maxSubDTLength = Math.Max(maxSubDTLength, et.length);
                }

            return ((GenericType)BaseGenericType.BaseType).IsSubtypeof(genericType2);
        }

        /// Save
        /// </summary>
        /// <param name="node"></param>
        public override void StoreTo(XmlElement node)
        {
            StoreTo(null, node);
        }

        /// Save
        /// </summary>
        /// <param name="doc"></param>
        /// <param name="node"></param>
        public override void StoreTo(XmlDocument doc, XmlElement node)
        {
            XmlElement newNode = doc.CreateElement(Type.ToString());
            if (((Type == ElementaryTypesEnum.STRING) || (Type == ElementaryTypesEnum.WSTRING)) &&
                Length != 0)
                XmlHandler.AddAttribute(doc, newNode, "length", length.ToString());
            node.AppendChild(newNode);
        }

        public override bool IsDataTypeOf(Value value)
        {
            if (!(value is SimpleValue))
                return false;
            var simpleValue = (SimpleValue)value;

            return IsDataTypeOf(simpleValue.ToString());
        }

        public new bool IsDataTypeOf(string pValue)
        {
            try
            {
                if ((typeElementary != ElementaryTypesEnum.TIME &&
                    typeElementary != ElementaryTypesEnum.DATE && 
                    typeElementary != ElementaryTypesEnum.DATE_AND_TIME &&
                     typeElementary != ElementaryTypesEnum.TIME_OF_DAY &&
                     typeElementary != ElementaryTypesEnum.DATE && typeElementary != ElementaryTypesEnum.EnumBase &&
                     typeElementary != ElementaryTypesEnum.StructBase) &&
                    (pValue.ToUpper().Trim() == "0" ||
                     pValue.ToUpper().Trim() == "1" ||
                     pValue.ToUpper().Trim() == "TRUE" ||
                     pValue.ToUpper().Trim() == "FALSE"))
                    return true;


                ExpressionParser expressionParser = BlockDepository.Instance.ExpressionParser;// new ExpressionParser();
                string message;
                Expression expression;
                bool matchType = false;
                switch (Type)
                {
                    case ElementaryTypesEnum.BOOL:
                        return pValue.ToUpper().Trim() == "0" ||
                               pValue.ToUpper().Trim() == "1" ||
                               pValue.ToUpper().Trim() == "TRUE" ||
                               pValue.ToUpper().Trim() == "FALSE";
                    case ElementaryTypesEnum.STRING:
                        return true;
                    case ElementaryTypesEnum.WSTRING:
                        return true;
                    case (ElementaryTypesEnum.DATE):

                        expressionParser.ParseExpression(null, null, pValue, out message, out expression);

                        if (expression != null && expression is DATE)
                        {
                            var date = expression as DATE;
                            matchType = date.Verify();
                        }
                        return matchType;

                    case (ElementaryTypesEnum.TIME):
                        expressionParser.ParseExpression(null, null, pValue, out message, out expression);

                        if (expression != null && expression is Duration)
                        {
                            var time = expression as Duration;
                            matchType = time.Verify();
                        }
                        return matchType;
                    case (ElementaryTypesEnum.TIME_OF_DAY):
                        expressionParser.ParseExpression(null, null, pValue, out message, out expression);

                        if (expression != null && expression is TIME_OF_DAY)
                        {
                            var timeOfDay = expression as TIME_OF_DAY;
                            matchType = timeOfDay.Verify();
                        }
                        return matchType;
                    case (ElementaryTypesEnum.DATE_AND_TIME):
                        expressionParser.ParseExpression(null, null, pValue, out message, out expression);

                        if (expression != null && expression is DATE_AND_TIME)
                        {
                            var dateAndTime = expression as DATE_AND_TIME;
                            matchType = dateAndTime.Verify();
                        }
                        return matchType;
                    case (ElementaryTypesEnum.BYTE):
                        byte.Parse(pValue);
                        return true;
                    case (ElementaryTypesEnum.SINT):
                        sbyte.Parse(pValue);
                        return true;
                    case (ElementaryTypesEnum.INT):
                        short.Parse(pValue);
                        return true;
                    case (ElementaryTypesEnum.DINT):
                        int.Parse(pValue);
                        return true;
                    case (ElementaryTypesEnum.LINT):
                        long.Parse(pValue);
                        return true;
                    case (ElementaryTypesEnum.USINT):
                        byte.Parse(pValue);
                        return true;
                    case (ElementaryTypesEnum.WORD):
                    case (ElementaryTypesEnum.UINT):
                        ushort.Parse(pValue);
                        return true;
                    case (ElementaryTypesEnum.DWORD):
                    case (ElementaryTypesEnum.UDINT):
                        uint.Parse(pValue);
                        return true;
                    case (ElementaryTypesEnum.LWORD):
                    case (ElementaryTypesEnum.ULINT):
                        ulong.Parse(pValue);
                        return true;
                    case (ElementaryTypesEnum.REAL):
                        float.Parse(pValue);
                        return true;
                    case (ElementaryTypesEnum.LREAL):
                        float.Parse(pValue);
                        return true;
                }
                return false;
            }
            catch (Exception)
            {
                /* MainManager.WriteError(e);*/
                return false;
            }
        }

        public override Type DotNetType
        {
            get
            {
                switch (Type)
                {
                    case ElementaryTypesEnum.BOOL:
                        return typeof(bool);

                    case ElementaryTypesEnum.STRING:
                    case ElementaryTypesEnum.WSTRING:
                        return typeof(string);
                    case (ElementaryTypesEnum.DATE):
                        return typeof(DateTime); //TODO: check DateString Validity
                    case (ElementaryTypesEnum.TIME):
                        //TODO: check DateTimeString Validity
                        return typeof(TimeSpan);
                    case (ElementaryTypesEnum.DATE_AND_TIME):
                        //TODO: check DateTimeString Validity
                        return typeof(DateTime);
                    case (ElementaryTypesEnum.BYTE):
                        return typeof(byte);
                    case (ElementaryTypesEnum.SINT):
                        return typeof(sbyte);
                    case (ElementaryTypesEnum.INT):
                        return typeof(short);
                    case (ElementaryTypesEnum.DINT): //signed 16 bit int
                        return typeof(int);
                    case (ElementaryTypesEnum.LINT): //signed 64 bit ing
                        return typeof(long);
                    case (ElementaryTypesEnum.USINT): //signed 16 bit int
                        return typeof(byte);
                    case (ElementaryTypesEnum.UINT):// unsigned 16 bit 
                        return typeof(ushort);
                    case (ElementaryTypesEnum.UDINT): //unsigned 32 bit
                        return typeof(uint);
                    case (ElementaryTypesEnum.ULINT):// unsigned
                        return typeof(ulong);
                    case (ElementaryTypesEnum.REAL): //32 bit float
                        return typeof(float);
                    case (ElementaryTypesEnum.LREAL)://64 bit
                        return typeof(double);
                    case (ElementaryTypesEnum.WORD)://16 bit
                        return typeof(ushort);
                    case (ElementaryTypesEnum.DWORD)://32 bit
                        return typeof(uint);
                }
                return null;
            }
        }


        public override string GetRefrenceCode()
        {
            if (StaticNums.isCSharp)
            {
                switch (Type)
                {
                    case ElementaryTypesEnum.BOOL:
                        {
                            return "bool";
                        }
                    case ElementaryTypesEnum.BYTE:
                        {
                            return "unsigned char";//"char";
                        }
                    case ElementaryTypesEnum.DATE:
                        {
                            return "Date";
                        }
                    case ElementaryTypesEnum.DATE_AND_TIME:
                        {
                            return "TimeValue";
                        }
                    case ElementaryTypesEnum.DINT:
                        {
                            return "long";
                        }
                    case ElementaryTypesEnum.DWORD:
                        {
                            return "double";
                        }
                    case ElementaryTypesEnum.INT:
                        {
                            return "int";
                        }
                    case ElementaryTypesEnum.LINT:
                        {
                            return "long";
                        }
                    case ElementaryTypesEnum.LREAL:
                        {
                            return "float";
                        }
                    case ElementaryTypesEnum.LWORD:
                        {
                            return "ulong";
                        }
                    case ElementaryTypesEnum.REAL:
                        {
                            return "float";
                        }
                    case ElementaryTypesEnum.SINT:
                        {
                            return "short";
                        }
                    case ElementaryTypesEnum.STRING:
                        {
                            return "string";
                        }
                    case ElementaryTypesEnum.TIME:
                        {
                            return "TimeValue";
                        }
                    case ElementaryTypesEnum.TIME_OF_DAY:
                        {
                            return "Date";
                        }
                    case ElementaryTypesEnum.UDINT:
                        {
                            return "ulong";
                        }
                    case ElementaryTypesEnum.UINT:
                        {
                            return "uint";
                        }
                    case ElementaryTypesEnum.ULINT:
                        {
                            return "ulong";
                        }
                    case ElementaryTypesEnum.USINT:
                        {
                            return "ushort";
                        }
                    case ElementaryTypesEnum.WORD:
                        {
                            return "uint";
                        }
                    case ElementaryTypesEnum.WSTRING:
                        {
                            return "string";
                        }
                }
            }
            else
            {
                switch (Type)
                {
                    case ElementaryTypesEnum.BOOL:
                        {
                            return "bool";
                        }
                    case ElementaryTypesEnum.BYTE:
                        {
                            return "unsigned char";// "char";
                        }
                    case ElementaryTypesEnum.DATE:
                        {
                            return "Date1";
                        }
                    case ElementaryTypesEnum.DATE_AND_TIME:
                        {
                            return "DateTime";
                        }
                    case ElementaryTypesEnum.DINT:
                        {
                            return "__int32";
                        }
                    case ElementaryTypesEnum.DWORD:
                        {
                            return "u_int32";
                        }
                    case ElementaryTypesEnum.INT:
                        {
                            return "__int16";
                        }
                    case ElementaryTypesEnum.LINT:
                        {
                            return "__int64";
                        }
                    case ElementaryTypesEnum.LREAL:
                        {
                            return "double"; //ke "long float";
                        }
                    case ElementaryTypesEnum.LWORD:
                        {
                            return "u_int64";
                        }
                    case ElementaryTypesEnum.REAL:
                        {
                            return "float";
                        }
                    case ElementaryTypesEnum.SINT:
                        {
                            return "__int8";
                        }
                    case ElementaryTypesEnum.STRING:
                        {
                            return "string";
                        }
                    case ElementaryTypesEnum.TIME:
                        {
                            return "TimeDifference";
                        }
                    case ElementaryTypesEnum.TIME_OF_DAY:
                        {
                            return "TimeOfDay1";
                        }
                    case ElementaryTypesEnum.UDINT:
                        {
                            return "u_int32";
                        }
                    case ElementaryTypesEnum.UINT:
                        {
                            return "u_int16";
                        }
                    case ElementaryTypesEnum.ULINT:
                        {
                            return "u_int64";
                        }
                    case ElementaryTypesEnum.USINT:
                        {
                            return "u_int8";
                        }
                    case ElementaryTypesEnum.WORD:
                        {
                            return "u_int16";
                        }
                    case ElementaryTypesEnum.WSTRING:
                        {
                            return "string"; //maybe a data structure mustbe defined
                        }
                }
            }
            return null;
        }

        public override int[] GetIndexAndSize() //returns Index and size
        {
            switch (Type)
            {
                case ElementaryTypesEnum.BOOL:
                    {
                        int[] result = { 1, 1 };
                        return result;
                    }
                case ElementaryTypesEnum.BYTE:
                    {
                        int[] result = { 14, 1 };
                        return result;
                    }
                case ElementaryTypesEnum.DATE:
                    {
                        int[] result = { 11, 7 };
                        return result;
                    }
                case ElementaryTypesEnum.DATE_AND_TIME:
                    {
                        int[] result = { 0x15, 8 };
                        //                        int[] result = {11, 7};
                        return result;
                    }
                case ElementaryTypesEnum.DINT:
                    {
                        int[] result = { 4, 4 };
                        return result;
                    }
                case ElementaryTypesEnum.DWORD:
                    {
                        int[] result = { 14, 4 };
                        return result;
                    }
                case ElementaryTypesEnum.INT:
                    {
                        int[] result = { 3, 2 };
                        return result;
                    }
                case ElementaryTypesEnum.LINT:
                    {
                        int[] result = { 4, 4 };
                        return result;
                    }
                case ElementaryTypesEnum.LREAL:
                    {
                        int[] result = { 8, 8 };
                        return result;
                    }
                case ElementaryTypesEnum.LWORD:
                    {
                        int[] result = { 14, 4 };
                        return result;
                    }
                case ElementaryTypesEnum.REAL:
                    {
                        int[] result = { 8, 4 };
                        return result;
                    }
                case ElementaryTypesEnum.SINT:
                    {
                        int[] result = { 2, 1 };
                        return result;
                    }
                case ElementaryTypesEnum.STRING: //visible string
                    {
                        int[] result = { 9, 32 };
                        return result;
                    }
                case ElementaryTypesEnum.TIME:
                    {
                        int[] result = { 13, 6 };
                        //                        int[] result = {21, 8};
                        return result;
                    }
                case ElementaryTypesEnum.TIME_OF_DAY:
                    {
                        int[] result = { 12, 6 };
                        return result;
                    }
                case ElementaryTypesEnum.UDINT:
                    {
                        int[] result = { 7, 4 };
                        return result;
                    }
                case ElementaryTypesEnum.UINT:
                    {
                        int[] result = { 6, 2 };
                        return result;
                    }
                case ElementaryTypesEnum.ULINT:
                    {
                        int[] result = { 7, 4 };
                        return result;
                    }
                case ElementaryTypesEnum.USINT:
                    {
                        int[] result = { 5, 1 };
                        return result;
                    }
                case ElementaryTypesEnum.WORD:
                    {
                        int[] result = { 6, 2 };
                        return result;
                    }
                case ElementaryTypesEnum.WSTRING: // visible string
                    {
                        int[] result = { 9, 32 };
                        return result;
                    }
            }
            return null;
        }

        public override bool Equals(BaseType baseType)
        {
            if (!(baseType is ElementaryType))
            {
                return false;
            }
            var elementaryType = (ElementaryType)baseType;
            return typeElementary == elementaryType.typeElementary;
        }

        public short GetDataCSize(ElementaryType datatype)
        {
            int res;
            if (datatype.Type == ElementaryTypesEnum.BOOL)
                return 2;
            if (datatype.Type == ElementaryTypesEnum.STRING)
                return 12;
            res = Marshal.SizeOf(datatype.DotNetType);
            return (short)res;
        }
        public static ushort GetWordCount(ElementaryType et)
        {
            var elementaryType = et;
            ushort res = 0;

            var sizeByte = elementaryType.GetDataCSize(elementaryType);
            if (sizeByte % 2 != 0)
                res = (ushort)((sizeByte + 1) / 2);
            else
                res = (ushort)((sizeByte) / 2);

            return res;
        }


    }
}
