using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using DXS.PCE.DataTypes.ParamDisplayTypes;
using DXS.PCE.HSENetwork;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Represents DataType that is used in TypeManager,ContainerVariableManager,...
    /// DataType is a type that is known for system and it is collected in TypeManager
    /// </summary>
    [Serializable]
    public class DataType
    {
        private BaseType baseType;
        private Value initialValue;
        private bool isVisible;
        private string name;

        private ParamDisplayType paramDisplayType;//will not need to be saved because is not e

        public DataType()
        {
        }

        public DataType(string name, BaseType baseType)
        {
            Name = name;
            BaseType = baseType;
        }

        public void Load(XmlNode node)
        {
            Name = node.Attributes["name"].Value;
            CodeGenName = Name;
            var codeGenNameNode = node.Attributes.GetNamedItem("CodeGenerationName");
            if (codeGenNameNode!=null)
            {
                CodeGenName = codeGenNameNode.Value;
            }
            if (node.Attributes.GetNamedItem("IsUserDefined") != null)
            {
                IsUserDefined = node.Attributes["IsUserDefined"].Value.ToLower() == "true" ||
                                   node.Attributes["IsUserDefined"].Value.ToLower() == "1";
            }
            XmlNode visible;
            if ((visible = node.Attributes.GetNamedItem("IsVisible")) != null)
            {
                IsVisible = visible.Value.ToLowerInvariant() == "true";

                var v = IsVisible;
            }

            if (node.Attributes.GetNamedItem("paramDisplayTypeName")!=null)
            {
                paramDisplayType =
                    paramDisplayType =
                    TypeManager.Instance.getParamDisplayTypeByName(
                        node.Attributes.GetNamedItem("paramDisplayTypeName").ToString());
            }
            string typeName = "";
            foreach (XmlNode childNode in node.ChildNodes)
            {
                switch (childNode.Name)
                {
                    case "baseType":
                    case "type":
                        BaseType = BaseType.CreateBaseType(childNode);
                        typeName = GetLeafType().Name;
                        break;

                    case "initialValue":
                        try
                        {
                            InitialValue = Value.CreatedValue(typeName, childNode, this);
                        }
                        catch (Exception e)
                        {
                            Main.Migrate.MainManager.WriteError(e);
                        }
                        if (InitialValue == null)
                        {
                            InitialValue = BaseType.InitialValue;
                        }
                        break;

                    case "documentation":
                        Documentation = new Documentation(childNode.Value);
                        break;
                    case "EnumDisplay":
                    case "SetDisplay":
                    case "RangeDisplay":
                    case "BitEnumDisplay":
                    case "FFTimeDisplay":
                        {
                            ParamDisplayType = ParamDisplayType.LoadParamDisplayType(childNode);
                            break;
                        }
                }
            }
        }

        public bool IsUserDefined { get; set; }

        /// <summary>
        /// Related BaseType
        /// </summary>
        public BaseType BaseType
        {
            get { return baseType; }
            set { baseType = value; }
        }

        /// <summary>
        /// Initial Value of DataType
        /// </summary>
        public Value InitialValue
        {
            get
            {
                if (initialValue != null)
                    return initialValue;
                return baseType.InitialValue;
            }
            set
            {
                initialValue = value;
            }
        }

        public uint MaxLenght { get; set; }

        public Documentation Documentation { get; set; }

        public string Name
        {
            get { return name; }
            set
            {
                name = value;
                if(isVisible)
                    IsVisible = !IsInvisibleName;
            }
        }
        public string CodeGenName
        {
            get
            {
                if (codeGenName =="")
                    codeGenName = Name;
                return codeGenName;
            }
            set
            {
                codeGenName = value;
                if(isVisible)
                    IsVisible = !IsInvisibleName;
            }
        }

     //   public static string BRAND_NAME = "_farineh_";
        public static string BRAND_NAME = "_SD61131_";

        private string codeGenName = "";

        public string DisplayName
        {
            get
            {
                string res = name;
                if (res == null) 
                    return "";
                if (res.Length > 8 && res.Substring(0, 9) == BRAND_NAME)
                    res = res.Remove(0, 9);
                if (res.Length > 1 && res.Substring(0, 2) == "__")
                    res = res.Remove(0, 2);
                return res;
            }
        }

        public bool IsElementary
        {
            get { return (BaseType is ElementaryType); }
        }
        public bool IsGeneric
        {
            get { return (BaseType is GenericType); }
        }

        [Browsable(false)]
        public bool IsFbStructure { get; set; }

        public int Length
        {
            get { return BaseType.Length; }
        }

        public DataTypeCollection Collection
        {
            get
            {
                DataTypeCollection result = new DataTypeCollection();
                result.Add(this);
                return result;
            }
        }

        public bool IsTextualAddedDateType { get; set; }

        public override string ToString()
        {
            return Name;
        }

        public void StoreTo(XmlDocument doc, XmlElement node)
        {
            XmlElement dataTypeNode = doc.CreateElement("dataType");

            XmlHandler.AddAttribute(doc, dataTypeNode, "name", Name);
            XmlHandler.AddAttribute(doc, dataTypeNode, "IsUserDefined", IsUserDefined.ToString());
            XmlHandler.AddAttribute(doc, dataTypeNode, "IsVisible", IsVisible.ToString());

            XmlElement typeBaseNode = doc.CreateElement("baseType");
            BaseType.StoreTo(doc, typeBaseNode);
            dataTypeNode.AppendChild(typeBaseNode);

            dataTypeNode.AppendChild(typeBaseNode);

            if (InitialValue != null)
                InitialValue.StoreTo(doc, dataTypeNode);

            if (Documentation != null)
                Documentation.StoreTo(doc, dataTypeNode);

            node.AppendChild(dataTypeNode);
        }

        public VariableBase getFieldByName(string FieldName)
        {
            DataType dt = GetLeafType();
            if ((dt.BaseType) is Struct)
            {
                var res = ((Struct) dt.baseType).Fields[FieldName];
                if (res == null && ((Struct)dt.baseType).Fields.MultiVar != null && ((Struct)dt.baseType).Fields.MultiVar.IsMultipleOf(FieldName))
                    return ((Struct) dt.baseType).Fields.MultiVar;

                return res;
            }
            return null;
        }

        public TComposition getComposition()
        {
            if (BaseType != null)
                return BaseType.Composition;

            return TComposition.None;
        }

        public DataType GetLeafType()
        {
            DataType leafType = this;
             if (this.Name == "TIME")
                {
                    leafType = TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.UDINT];
                    return leafType;
                }
            
            if (!(BaseType is Derived))
                return this;
            
            return TypeManager.Instance.GetDataType(((Derived) BaseType).Name).GetLeafType();
        }

        public virtual bool IsDataTypeOf(List<Value> pValueList)
        {
            foreach (Value val in pValueList)
                if (!IsDataTypeOf(val))
                    return false;
            return true;
        }

        public virtual bool IsDataTypeOf(Value pValue)
        {
            return BaseType.IsDataTypeOf(pValue);
        }

        public string getRefrenceCode()
        {
            
            if (BaseType is Derived)
                return ((Derived) BaseType).SourceDT.getRefrenceCode();
            if (BaseType is GenericType || BaseType is ElementaryType || BaseType is LiteralVirtualType)
                return BaseType.GetRefrenceCode();
            if (!string.IsNullOrEmpty(CodeGenName))
                return CodeGenName;            
            return Name;
            //if (!(BaseType is GenericType))
            //    return baseType.getRefrenceCode();

            //else
            //    return ((GenericType)BaseType).getRefrenceCode();
        }

        public virtual string GetDeclarationCode()
        {
            string result;
            if (BaseType is Struct || (BaseType is Derived && (BaseType as Derived).SourceDT.BaseType is Struct))
            {
                if (StaticNums.isCSharp)
                    return "public struct " + CodeGenName + " \r\n" + BaseType.GetRefrenceCode();
                else
                    return "struct " + CodeGenName + " \r\n" + BaseType.GetRefrenceCode();
            }
            else
                //ke 851011   return "";
                if (StaticNums.isCSharp)
                    result = "public " + BaseType.GetRefrenceCode() + " " + CodeGenName;
                else
                    result = BaseType.GetRefrenceCode() + " " + CodeGenName;
            return result;
        }

        public bool Equals(DataType dataType)
        {
            bool equal = baseType.Equals(dataType.baseType);
            if (!equal)
            {
                return false;
            }
            return true;
        }

        public bool IsVoidStar
        {
            get
            {
                DataType dt = GetLeafType();
                if (dt != TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY_ELEMENTARY] && TypeManager.Instance.IsSubType(dt, TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY_ELEMENTARY]))
                    return false;
                return dt.BaseType is GenericType;

            }
        }

        [Browsable(false)]
        public bool IsVisible
        {
            get
            {
                var res = (isVisible) ? (name != null || !IsInvisibleName) : isVisible;
                return res;
            } 
            set { isVisible = value;} 
        }

        private bool IsInvisibleName
        {
            get
            {
                //todo: to be removed when presisted in existing projects
                return name != null && (name.Contains("Array_") ||
                                        name.Contains("BitEnum") ||
                                        name.Contains("ArrayBase") ||
                                        name.Contains("EnumBase") ||
                                        (name.Contains("__") && name.ToUpper() != "__Sfc_Activation".ToUpper()) ||
                                        name.Contains("DSARRAY") ||
                                        name.Contains("IndexType") ||
                                        name.StartsWith("Enum")
                                       );

            }
        }

        public ParamDisplayType ParamDisplayType
        {
            get { return paramDisplayType; }
            set { paramDisplayType = value; }
        }

        public DataType Clone()
        {
            var dataType = new DataType(name, baseType);
            dataType.codeGenName = codeGenName;
            dataType.initialValue = initialValue;
            dataType.IsVisible = isVisible;
            if (paramDisplayType != null)
                dataType.paramDisplayType = paramDisplayType.Clone();
            return dataType;
        }
    }
}