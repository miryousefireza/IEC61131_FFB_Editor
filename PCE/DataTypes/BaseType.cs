using System;
using System.Xml;
using System.Security.Permissions;
using System.Runtime.Serialization;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// this class is conformable with dataType in ver1 PLCOpen
    /// </summary>
    [Serializable]
    public abstract class BaseType
    {
        protected DataType baseGenericType;

        /// <summary>
        /// Base Generic Type
        /// </summary>
        public DataType BaseGenericType
        {
            get { return baseGenericType; }
            set { baseGenericType = value; }
        }

        public abstract Type DotNetType{ get; }

        /// <summary>
        /// Returns the composition of DataType
        /// [Array,Structure,Enumerated,Subrange,Basic]
        /// </summary>
        /// <returns></returns>
        public TComposition Composition
        {
            get
            {
                if (this is Array)
                    return TComposition.Array;
                else if (this is Struct)
                    return TComposition.Structure;
                else if (this is Enum)
                    return TComposition.Enumerated;
                else if (this is SubrangeSigned || this is SubrangeUnsigned)
                    return TComposition.Subrange;
                else if (this is ElementaryType || this is GenericType)
                    return TComposition.Basic;
                else if (this is Derived)
                    return (TypeManager.Instance.GetDataType(((Derived) this).Name)).getComposition();
                return TComposition.None;
            }
        }

        public virtual int Length
        {
            get { return 0; }
        }

        public virtual Value InitialValue
        {
            get { return getInitialValue(); }

            set { }
        }

        public static BaseType CreateBaseType(XmlNode parent)
        {                        
            var node = parent.FirstChild;
            switch (node.Name)
            {
                case "array":
                    return new Array(node);

                case "derived":
                    return new Derived(node);

                case "enum":
                    return new Enum(node);

                case "struct":
                    return new Struct(node);

                case "subrangeSigned":
                    return new SubrangeSigned(node);

                case "subrangeUnSigned":
                    return new SubrangeUnsigned(node);

                case "pointer":
                    return new Pointer(node);

                default: // Elementary Types
                    ElementaryType elementaryTypeObject = new ElementaryType();
                    return elementaryTypeObject;
            }
        }

        public virtual void StoreTo(XmlDocument doc, XmlElement node)
        {
        }

        public virtual void LoadFrom(XmlNode parent)
        {
        }

        /// <summary>
        /// Checks for similarity with another BaseType object
        /// </summary>
        /// <param name="baseType2"></param>
        /// <param name="checkName"></param>
        /// <returns></returns>
        public virtual bool IsSimilarWith(BaseType baseType2, bool checkName)
        {
            return false;
        }

        //private DataType dateType;
        //public DataType DateType
        //{
        //    get
        //    {return dateType;}
        //}
        protected virtual Value getInitialValue()
        {
            return null;
        }

        public bool IsDataTypeOf(string stringValue)
        {
            LiteralValue lv = new LiteralValue(stringValue);
            return IsDataTypeOf(lv);
        }

        public virtual bool IsDataTypeOf(Value value)
        {
            return false;
        }

        public virtual string GetRefrenceCode()
        {
            string s = ToString();
            return s;
        }

        public virtual string getDeclarationCode()
        {
            return "";
        }

        public abstract int[] GetIndexAndSize();

        public abstract void StoreTo(XmlElement node);

        [SecurityPermissionAttribute(SecurityAction.Demand, SerializationFormatter = true)]
        public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            //info.AddValue("i", n1);
            //info.AddValue("j", n2);
            //info.AddValue("k", str);
        }

        public virtual string TypeName()
        {
            throw new NotImplementedException();
        }

        public abstract bool Equals(BaseType baseType);
    }
}