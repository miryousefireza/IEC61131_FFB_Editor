using System;
using System.Collections.Generic;
using System.Xml;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Represents enumerated for GenericTypes
    /// </summary>
    public enum GenericTypesEnum
    {
        ANY,
        ANY_DERIVED,
        ANY_ELEMENTARY,
        ANY_MAGNITUDE,
        ANY_NUM,
        ANY_REAL,
        ANY_INT,
        ANY_BIT,
        ANY_STRING,
        ANY_DATE,
    }

    /// <summary>
    /// Represents Generic Types the connot be reffered directly in user code
    /// These types categorize Elementary Types
    /// Such as any, any_int,...
    /// </summary>
    [Serializable]
    public class GenericType : BaseType
    {
        private GenericTypesEnum ftype;

        public GenericType(GenericTypesEnum ptype)
        {
            Type = ptype;
        }

        /// <summary>
        /// Type of Generic Type
        /// </summary>
        public GenericTypesEnum Type
        {
            get { return ftype; }
            set { ftype = value; }
        }

        /// <summary>
        /// Returns that whether this Type is a SubTypeOf given Type
        /// </summary>
        /// <param name="genericType2"></param>
        /// <returns></returns>
        public bool IsSubtypeof(GenericType genericType2) // a Type considered to be base of its own
        {
            if (this == genericType2)
                return true;
            if (BaseGenericType == null)
                return false;
            //if (ftype == GenericTypesEnum.ANY_BIT && genericType2.ftype == GenericTypesEnum.ANY_NUM )
            //    return true;
            return ((GenericType) BaseGenericType.BaseType).IsSubtypeof(genericType2);
        }
        public override Type DotNetType
        {
            get
            {
                switch (Type)
                {
                    case GenericTypesEnum.ANY_INT:
                    case GenericTypesEnum.ANY_BIT:
                    case GenericTypesEnum.ANY_NUM:
                        return typeof(long);
                    case GenericTypesEnum.ANY_DATE:
                        return typeof(DateTime);
                    case GenericTypesEnum.ANY_MAGNITUDE:
                    case GenericTypesEnum.ANY_REAL:
                        return typeof(double);
                    case GenericTypesEnum.ANY_STRING:
                        return typeof(string);
                }
                return null;
            }
        }

        public override string GetRefrenceCode()
        {
            switch (Type)
            {
                case GenericTypesEnum.ANY:
                    return "void *";
                case GenericTypesEnum.ANY_NUM:
                    return "double";
                case GenericTypesEnum.ANY_REAL:
                    return "double";
                case GenericTypesEnum.ANY_INT:
                    return "int";
                case GenericTypesEnum.ANY_BIT:
                    return "bool";
                case GenericTypesEnum.ANY_DATE:
                    return "date";
                case GenericTypesEnum.ANY_STRING:
                    return "char*";
                case GenericTypesEnum.ANY_ELEMENTARY:
                    return "int";
                default:
                    return "void *";
            }
        }

        public override bool IsDataTypeOf(Value value)
        {
            foreach (DataType dt in TypeManager.Instance.DataTypes)
                if (dt.BaseType is ElementaryType)
                {
                    if (TypeManager.Instance.IsSubType(dt, TypeManager.Instance.GenericBasicTypes[Type]) &&
                        dt.IsDataTypeOf(value))
                        return true;
                }
            return false;
        }

        public List<DataType> SubDataTypes
        {
            get
            {
                List<DataType> res = new List<DataType>();
                foreach (DataType dt in TypeManager.Instance.ElementaryBasicTypes.IECbaseTypes)
                {
                    ElementaryType elemntaryType = dt.BaseType as ElementaryType;
                    if (elemntaryType.IsAncestorOf(this))
                        res.Add(dt);
                }
                foreach (DataType dt in TypeManager.Instance.GenericBasicTypes.IECbaseTypes)
                {
                    GenericType genericType = dt.BaseType as GenericType;
                    if (genericType.IsAncestorOf(genericType))
                        res.Add(dt);
                }
                return res;
            }
        }

        public bool IsAncestorOf(GenericType genericType2) // a Type considered to be base of its own
        {
            if (BaseGenericType == null)
                return false;
            if (BaseGenericType.BaseType == genericType2)
                return true;
            DataType dt = BaseGenericType;

            return (dt.BaseType as GenericType).IsAncestorOf(genericType2);
        }


        //public override string TypeName()
        //{
        //    return ftype.ToString();
        //}

        public override int[] GetIndexAndSize()
        {
            throw new NotImplementedException();
        }

        public override void StoreTo(XmlElement node)
        {
            throw new NotImplementedException();
        }

        public override bool Equals(BaseType baseType)
        {
            var other = baseType as GenericType;
            if (other == null)
                return false;
            return Type == other.Type;
        }
    }
}