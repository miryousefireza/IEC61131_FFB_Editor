using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml;
using Antlr.StringTemplate;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.DataTypes.ElementaryValues;
using DXS.PCE.DataTypes.ParamDisplayTypes;
using DXS.PCE.HSENetwork;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;
using DXS.PCE.VariableManagement;
using DXS.PCE.Main;


namespace DXS.PCE.DataTypes
{
    [Serializable]
    public class TypeManager
    {
        public static readonly string SFC_VARIABLE_TYPE = "__Sfc_Activation"; // "__Step";

        private static string StructFileContent = "";

        public static string StructFileName
        {
            get { return structFileName; }
        }

        private const string structFileName = "TypeStructs.h";

        #region InstanceManager

        private static TypeManager typeManager;

        public static TypeManager Instance
        {
            get
            {
                if (typeManager == null)
                {
                    typeManager = new TypeManager();
                }
                return typeManager;
            }
        }

        #endregion

        #region Fields

        private List<ParamDisplayType> paramDisplayTypes = new List<ParamDisplayType>();
        private DataTypeCollection dataTypes;
        private readonly IECElementaryBasicTypes elementaryBasicTypes;
        private readonly IECGenericBasicTypes genericBasicTypes;
        private readonly bool modified;
        private readonly Dictionary<string, DataType> _dataTypesDictionary = new Dictionary<string, DataType>();

        #endregion

        #region Properties

        public bool MustUpdateDataTypesDictionary { get; set; }

        public  Dictionary<string, DataType> DataTypesDictionary
        {
            get
            {
                if (MustUpdateDataTypesDictionary)
                    UpdateDataTypesDictionary();
                return _dataTypesDictionary;
            }
        }

        public DataTypeCollection DataTypes
        {
            get { return dataTypes; }
        }

        public IECElementaryBasicTypes ElementaryBasicTypes
        {
            get { return elementaryBasicTypes; }
        }

        public IECGenericBasicTypes GenericBasicTypes
        {
            get { return genericBasicTypes; }
        }

        public bool Modified
        {
            get { return modified; }
        }

        public List<ParamDisplayType> ParamDisplayTypes
        {
            get { return paramDisplayTypes; }
            set { paramDisplayTypes = value; }
        }

        public ParamDisplayType getParamDisplayTypeByName(string paramDisplayName)
        {
            foreach (var paramDisplayType in paramDisplayTypes)
            {
                if (string.Equals(paramDisplayType.Name, paramDisplayName, StringComparison.CurrentCultureIgnoreCase))
                    return paramDisplayType;
            }
            return null;
        }

        #endregion

        private TypeManager()
        {
            typeManager = this;
            dataTypes = new DataTypeCollection();
            genericBasicTypes = new IECGenericBasicTypes(this);
            elementaryBasicTypes = new IECElementaryBasicTypes(this);
            LoadTypes();
            modified = false;
        }

        private void UpdateDataTypesDictionary()
        {
            _dataTypesDictionary.Clear();
            foreach (DataType type in DataTypes)
            {
                if(!_dataTypesDictionary.ContainsKey(type.Name.ToUpper()))
                    _dataTypesDictionary.Add(type.Name.ToUpper(), type);
            }
            MustUpdateDataTypesDictionary = false;
        }

        private void LoadTypes()
        {
            try
            {
                var document = new XmlDocument();
                var typesFileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                        "Resources",
                        "Configuration",
                        "Types.xml");
                if (!File.Exists(typesFileName))
                    typesFileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                        "Resources",
                        "Configuration",
                        "Types.xml");
                document.Load(typesFileName);
                AddBaseTypes();
                LoadFrom(document.DocumentElement);
                AddComplementaryTypes();
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        private void AddBaseTypes()
        {
            dataTypes.Clear();
            GenericBasicTypes.AddIECBaseTypes();
            ElementaryBasicTypes.AddIECBaseTypes();
        }

        private void LoadFrom(XmlNode parent)
        {
            ParamDisplayTypes.Clear();
            int w = 0;
            foreach (XmlNode node in parent.ChildNodes)
            {
                var dataType = new DataType();
                try
                {
                    if (node.Attributes.GetNamedItem("name")!=null&& DataTypes.IndexOf(node.Attributes["name"].Value) != -1)
                    {
                        continue;
                    }
                    if (node.Name == "dataType")
                    {
                        dataType.Load(node);
                     if (dataTypes.IndexOf(dataType.Name) >= 0)
                     {
                         MainManager.WriteError("Duplicate type "+dataType.Name);
                     }
                        DataTypes.Add(dataType);
                    }
                    else if (node.Name == "paramDisplayType" && node.ChildNodes.Count>0)
                    {
                        var paramDisplayType = ParamDisplayType.LoadParamDisplayType(node.ChildNodes[0]);
                        ParamDisplayTypes.Add(paramDisplayType);
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                w++;
            }
            //ke			this.SaveToTempFile();
        }

        private void AddComplementaryTypes()
        {
            //__Move_Type
            var dt = GetDataType("__Move_Type");
            if (dt != null)
                dataTypes.Remove(dt);

            var move_type = new DataType
                                {
                                    Name = "__Move_Type",
                                    BaseType = new Derived(ElementaryBasicTypes[ElementaryTypesEnum.BOOL])
                                                   {
                                                       InitialValue =
                                                           new LiteralValue("false")
                                                   },
                                    IsUserDefined = true
                                };
            DataTypes.Add(move_type);

            //__Step
            dt = GetDataType("__Step");
            if (dt != null)
                dataTypes.Remove(dt);

            var __Step = new DataType
                             {
                                 Name = "__Step",
                                 BaseType = new Derived(ElementaryBasicTypes[ElementaryTypesEnum.BOOL])
                                                {InitialValue = new LiteralValue("false")},
                                 IsUserDefined = true
                             };
            DataTypes.Add(__Step);
            //SFC_VARIABLE_TYPE
            dt = GetDataType(SFC_VARIABLE_TYPE);
            if (dt != null)
                dataTypes.Remove(dt);
            var sfcActivationType = new DataType {Name = SFC_VARIABLE_TYPE};
            var strct = new Struct();
            strct.Fields.AddVariable("active", "BOOL");
            strct.Fields.AddVariable("elapsedTime", "TIME");
            strct.Fields.AddVariable("totalActivationTime", "TIME");
            strct.Fields.AddVariable("lastActivatedTime", "DATE_AND_TIME");
            sfcActivationType.BaseType = strct;

            //Derived(ElementaryBasicTypes[ElementaryTypesEnum.BOOL]);
            var sv = new StructValue(strct);
            sv.StructValues["active"].StringValue = "false";

            var tv = new TIMEValue(0);
            sv.StructValues["elapsedTime"].Value = tv;
            sv.StructValues["totalActivationTime"].Value = tv;

            DateTime now = DateTime.Now;
            sv.StructValues["lastActivatedTime"].Value =
                new DateTimeValue(new DateValue(now.Year, now.Month, now.Day),
                                  new TimeOfDayValue(now.Hour, now.Minute, ((float) (now.Millisecond/1000.0))));

            sfcActivationType.IsUserDefined = true;
            //sfcActivationType.BaseType.InitialValue = sv;// new  LiteralValue("false");
            sfcActivationType.InitialValue = sv;
            DataTypes.Add(sfcActivationType);

            var __Action = new DataType
                               {
                                   Name = "__Action",
                                   BaseType = new Derived(ElementaryBasicTypes[ElementaryTypesEnum.BOOL])
                                                  {InitialValue = new LiteralValue("false")},
                                   IsUserDefined = true
                               };
            DataTypes.Add(__Action);
        }

        public XmlElement StoreTo(XmlDocument doc)
        {
            if (DataTypes != null)
            {
                XmlElement dataTypesXml = doc.CreateElement("dataTypes");
                foreach (DataType dataType in DataTypes)
                {
                    if (!(dataType.BaseType is GenericType) && !(dataType.BaseType is ElementaryType))
                        try
                        {
                            dataType.StoreTo(doc, dataTypesXml);
                        }
                        catch (Exception e)
                        {
                            MainManager.WriteError(e);
                        }
                }
                return dataTypesXml;
            }
            return null;
        }

        public void Add(DataType type)
        {
            DataType dt = GetDataType(type.Name);
            if (dt != null)
                Remove(dt);
            dataTypes.Add(type);
        }

        public void Remove(DataType type)
        {
            dataTypes.Remove(type);
        }

        public void Destroy()
        {
            foreach (DataType dt in dataTypes)
            {
                dataTypes.Remove(dt);
            }
            dataTypes = null;
        }

        public void FillCombo(ComboBox.ObjectCollection aComboItems, bool includeGenerics)
        {
            aComboItems.Clear();
            foreach (DataType dt in dataTypes)
            {
                if (dt.Name.IndexOf("__") < 0)
                {
                    aComboItems.Add(dt.Name);
                }
            }
        }

        public bool IsGenericType(string aName)
        {
            for (int w = 0; w <= BaseTypes.IEC_GENERIC_TYPE_COUNT - 1; w++)
                if (BaseTypes.IECGenericDataTypes[w].ToUpper() == aName.ToUpper())
                    return true;
            return false;
        }

        public DataType GetDataType(string name)
        {
            try
            {
                if (name == null || name.Trim() == "")
                    return GenericBasicTypes[GenericTypesEnum.ANY];
                if (DataTypesDictionary.ContainsKey(name.ToUpper()))
                    return DataTypesDictionary[name.ToUpper()];
                //foreach (DataType type in DataTypes)
                //{
                //    try
                //    {
                //        //if (string.Equals(type.Name , name, StringComparison.CurrentCultureIgnoreCase))
                //        if (type.Name.ToUpper() == name.ToUpper())
                //            return type;
                //    }
                //    catch (Exception e)
                //    {
                //        MainManager.WriteError(e);
                //    }
                //}
                //            (this.Project as ProjectFF)._hseNetwork._hseDeviceList
                //foreach (HSEDevice hSEDevice in (Project as ProjectFF)._hseNetwork._hseDeviceList)
                //    if (hSEDevice is FC100)
                if(BlockDepository.Instance.FunctionBlockDepository != null)
                {
                    var res = BlockDepository.Instance.FunctionBlockDepository[name] ??
                                  BlockDepository.Instance.FunctionDepository[name];
                    if (res != null)
                    {
                        return res.Structure;
//                        if(res.DisplayName.Equals(res.CodeName))
//                            return res.Structure;
//
//                        string codeName = res.CodeName;
//                        res = BlockDepository.Instance.FunctionBlockDepository[codeName] ??
//                              BlockDepository.Instance.FunctionDepository[codeName];
//                        if (res != null)
//                            return res.Structure;
                    

                    }
                        
                    //foreach (PouBase fb in BlockDepository.Instance.FunctionBlockDepository.FarinehFunctionBlocks)
                    //{
                    //    if (fb.DisplayName.ToUpper() == name.ToUpper() ||
                    //        fb.Name.ToUpper() == name.ToUpper())
                    //        return fb.Structure;
                    //}
                    //foreach (PouBase fb in BlockDepository.Instance.FunctionDepository.Functions)
                    //{
                    //    if (fb.DisplayName.ToUpper() == name.ToUpper() ||
                    //        fb.Name.ToUpper() == name.ToUpper())
                    //        return fb.Structure;
                    //}
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return null;
        }

        /// <summary>
        /// Returns an enumType which specified by name
        /// </summary>
        /// <param name="EnumeratedTypeValue"></param>
        /// <returns></returns>
        public DataType FindEnumType(string EnumeratedTypeValue)
        {
            for (int i = 0; i <= DataTypes.Count - 1; i++) // Traversing Enumerated Types
                if ((DataTypes[i]).getComposition() == TComposition.Enumerated)
                {
                    var dt = DataTypes[i];
                    var type = (Enum) (dt).BaseType;
                    for (int j = 0; j <= type.EnumElements.Count - 1; j++)
                    {
                        if ((type.EnumElements[j]).Name.ToUpper() == EnumeratedTypeValue.ToUpper())
                            return dt;
                    }
                }
            return null;
        }

        /// <summary>
        /// Returns an enumType which specified by enumerated type and value
        /// </summary>
        /// <param name="EnumType"></param>
        /// <param name="EnumeratedTypeValue"></param>
        /// <returns></returns>
        public DataType FindEnum(string EnumType, string EnumeratedTypeValue)
        {
            for (int i = 0; i <= DataTypes.Count - 1; i++) // Traversing Enumerated Types
                if (((DataTypes[i]).getComposition() == TComposition.Enumerated) &&
                    ((DataTypes[i]).Name.ToUpper() == EnumType.ToUpper()))
                {
                    var dt = DataTypes[i];
                    var type = (Enum) (dt).BaseType;
                    for (int j = 0; j <= type.EnumElements.Count - 1; j++)
                    {
                        if ((type.EnumElements[j]).Name.ToUpper() == EnumeratedTypeValue.ToUpper())
                            return dt;
                    }
                }
            return null;
        }

        /// <summary>
        /// Returns an enumType which specified by enumerated value
        /// </summary>
        /// <param name="EnumeratedTypeValue"></param>
        /// <returns></returns>
        public DataType FindEnum(string EnumeratedTypeValue)
        {
            for (int i = 0; i <= DataTypes.Count - 1; i++) // Traversing Enumerated Types
                if (((DataTypes[i]).getComposition() == TComposition.Enumerated))
                {
                    var dt = DataTypes[i];
                    var type = (Enum) (dt).BaseType;
                    for (int j = 0; j <= type.EnumElements.Count - 1; j++)
                    {
                        if ((type.EnumElements[j]).Name.ToUpper() == EnumeratedTypeValue.ToUpper())
                            return dt;
                    }
                }
            return null;
        }

        //		private TComposition getBaseTypeComposition(BaseType baseType)
        //		{
        //			if (baseType is ARRAY)
        //				return TComposition.Array;
        //			else if (baseType is Struct)
        //				return TComposition.Structure;
        //			else if (baseType is Enum)
        //				return TComposition.Enumerated;
        //			else if (baseType is SubrangeSigned || this is SubrangeUnsigned)
        //				return TComposition.Subrange;
        //			else if (baseType is Derived)
        //				return getBaseTypeComposition(getDataType(((Derived)baseType).Name).BaseType);
        //			return TComposition.None;
        //		}
        //
        //		public TComposition Composition
        //		{
        //			get
        //			{
        //				return getComposition();
        //			}
        //		}
        /// <summary>
        /// Returns that whether a given DataType is SubType of another DataType or not
        /// </summary>
        /// <param name="pTypeName"></param>
        /// <param name="pBaseTypeName"></param>
        /// <returns></returns>
        public bool IsSubType(string pTypeName, string pBaseTypeName)
        {
            try
            {
                if (pTypeName.ToUpper().StartsWith("__MOVE_TYPE"))
                    return true;
                //Hack for 1131 bool problem for DS66
                if ((pTypeName == ElementaryTypesEnum.BYTE.ToString() || (pTypeName == "Unsigned8" || pTypeName.ToUpper() == "USINT")) && (pBaseTypeName.ToLower() == "bool" || pBaseTypeName.ToLower() == "boolean"))
                    return true;
                if ((pTypeName == "DS66" && pBaseTypeName == "DS66_Flexible") || (pTypeName == "DS66_Flexible" && pBaseTypeName == "DS66"))
                    return true;
                var type1 = GetDataType(pTypeName).GetLeafType();
                var type2 = GetDataType(pBaseTypeName).GetLeafType();
                return IsSubType(type1, type2);
            }
            catch
            {
                return false;
            }
        }

        public bool HasCommonType(DataTypeCollection ACCtypeCollection1, DataTypeCollection typeCollection2)
        {
            if (ACCtypeCollection1 == null)
                return true;
            foreach (DataType dataType1 in ACCtypeCollection1)
                if (typeCollection2.IndexOf(dataType1) >= 0)
                    return true;
            return false;
        }

        public bool IsSubType(DataTypeCollection typeCollection1, DataType type2)
        {
            foreach (DataType dataType1 in typeCollection1)
                if (IsSubType(dataType1, type2))
                    return true;
            return false;
        }

        public bool IsSubType(DataTypeCollection typeCollection1, DataTypeCollection typeCollection2)
        {
            foreach (DataType dataType1 in typeCollection1)
                foreach (DataType dataType2 in typeCollection2)
                    if (IsSubType(dataType1, dataType2))
                        return true;
            return false;
        }

        /// <summary>
        /// Returns that whether a given DataType is SubType of another DataType or not
        /// </summary>
        /// <param name="type1"></param>
        /// <param name="type2"></param>
        /// <returns></returns>
        public bool IsSubType(DataType type1, DataType type2)
        {
            if (type1.Name.ToUpper().StartsWith("__MOVE_TYPE"))
                return true;

            type1 = type1.GetLeafType();
            type2 = type2.GetLeafType();

            if (type1 == type2 || type2 == Instance.GenericBasicTypes[GenericTypesEnum.ANY])
                return true;
            if (type1.getComposition() != type2.getComposition() &&
                (!(type1.BaseType is LiteralVirtualType) || (type2.BaseType is LiteralVirtualType)))
                return false;
            //Hack for 1131 bool problem for DS66
            if (((type1.Name =="Unsigned8"||type1.Name.ToUpper() =="USINT" ) && (IsSubType(type2, GenericBasicTypes[GenericTypesEnum.ANY_BIT]))))
                return true;

            if ((type1.Name == "DS66" && type2.Name == "DS66_Flexible") || (type1.Name == "DS66_Flexible" && type2.Name== "DS66"))
                return true;

            if (type1.BaseType is LiteralVirtualType && type2.BaseType is LiteralVirtualType)
            {
                var dt = new DataType();
                var literalType1 = type1.BaseType as LiteralVirtualType;
                if (literalType1 != null) dt.BaseType = new LiteralVirtualType(literalType1.Values[0]);
                ((LiteralVirtualType) dt.BaseType).AppendLiteralType(type1.BaseType as LiteralVirtualType);
                ((LiteralVirtualType) dt.BaseType).AppendLiteralType(type2.BaseType as LiteralVirtualType);
                DialogManager.ShowError("Error: a literal cannot be checked for being subtype of another DataType");
                return false;
            }
            if (type1.BaseType is LiteralVirtualType && !(type2.BaseType is LiteralVirtualType))
            {
                var lt1 = type1.BaseType as LiteralVirtualType;
                if (lt1 != null)
                    foreach (var v in lt1.Values)
                        if (!type2.IsDataTypeOf(v))
                            return false;
                return true;
            }
            if (!(type1.BaseType is LiteralVirtualType) && type2.BaseType is LiteralVirtualType)
            {
                DialogManager.ShowError("Error: a non-literal type cannot be checked for being subtype of a literal DataType");
                return false;
            }
            switch (type1.getComposition())
            {
                case TComposition.Array:
                    {
                        var arrayType1 = (Array) type1.BaseType;
                        var arrayType2 = (Array) type2.BaseType;
                        if (arrayType1.BaseType.IsSimilarWith(arrayType2, false))
                            return true;
                        break;
                    }
                case TComposition.Enumerated:
                    {
                        var enumType1 = (Enum) type1.BaseType;
                        var enumType2 = (Enum) type2.BaseType;
                        return enumType1.BaseType.IsSimilarWith(enumType2, false);
                    }
                case TComposition.Basic:
                    {
                        if (type1.BaseType is GenericType && type2.BaseType is ElementaryType)
                        {
                            var gtype = (GenericType) type1.BaseType;
                            if (gtype.Type == GenericTypesEnum.ANY_INT && IsSubType(type2, type1))
                            {
                                MainManager.WriteInfo(" Warning: Implicit casting from " + type1.Name + " to " +
                                                      type2.Name);
                                return true; // a warning should be shown here
                            }
                            return false;
                        }
                        if (type1.BaseType is GenericType && type2.BaseType is GenericType)
                        {
                            var genericType1 = (GenericType) type1.BaseType;
                            var genericType2 = (GenericType) type2.BaseType;
                            return genericType1.IsSubtypeof(genericType2);
                        }
                        if (type1.BaseType is ElementaryType && type2.BaseType is ElementaryType)
                        {
                            var elemType1 = (ElementaryType) type1.BaseType;
                            var elemType2 = (ElementaryType) type2.BaseType;
                            return elemType1.Type == elemType2.Type;
                        }
                        //ElementaryBasicTypes.IsSubType((ElementaryType)type1.BaseType,
                        //                                       (ElementaryType) type2.BaseType);
                        if (type1.BaseType is ElementaryType && type2.BaseType is GenericType)
                        {
                            var elementaryType1 = (ElementaryType) type1.BaseType;
                            var genericType2 = (GenericType) type2.BaseType;
                            return elementaryType1.IsSubtypeof(genericType2);
                        }
                        return false;
                    }
                case TComposition.Structure:
                    {
                        var structType1 = (Struct) type1.BaseType;
                        var structType2 = (Struct) type2.BaseType;
                        return structType1.IsSimilarWith(structType2, false);
                    }
                case TComposition.Subrange:
                    {
                        break;
                    }
                case TComposition.None:
                    {
                        break;
                    }
            } // switch end
            return true;
        }

        public bool IsSubType(string pValue, string ValueType, string SuperType)
        {
            var dt1 = GetDataType(ValueType);
            var dt2 = GetDataType(SuperType);
            return IsSubType(pValue, dt1, dt2);
        }

        /// <summary>
        /// Returns that whether a given DataType is SubType of another DataType or not
        /// </summary>
        /// <param name="pValue"></param>
        /// <param name="ValueType"></param>
        /// <param name="SuperType"></param>
        /// <returns></returns>
        public bool IsSubType(string pValue, DataType ValueType, DataType SuperType)
        {
            if (IsSubType(ValueType, SuperType))
                return true;
            if (ValueType.GetLeafType().BaseType is ElementaryType &&
                SuperType.GetLeafType().BaseType is ElementaryType)
            {
                if (((ElementaryType) SuperType.GetLeafType().BaseType).IsDataTypeOf(pValue))
                    return true;
            }
            return false;
        }

        //		public bool IsSubType(string AType, string AGenericType)
        //			{
        //			bool result = false;
        //			DataType tmpType = null;
        //			tmpType = getType(AType);
        //			if ((tmpType != null) && (tmpType.getComposition(this) == TComposition.Subrange))
        //			{
        //				//TODO
        ////				AType = tmpType.ElementType;
        //			}
        //			result = (AType != "")&&(AType != null) && ((AType == AGenericType) || (AGenericType == "ANY") || (AGenericType == "ANY_NUM") && (IsSubType(AType, "ANY_INT") || IsSubType(AType, "ANY_REAL")) || (AGenericType == "ANY_INT") && ((AType == "LINT") || (AType == "DINT") || (AType == "INT") || (AType == "SINT") || (AType == "ULINT") || (AType == "UDINT") || (AType == "UINT") || (AType == "USINT")) || (AGenericType == "ANY_REAL") && ((AType == "REAL") || (AType == "LREAL")) || (AGenericType == "ANY_BIT") && ((AType == "LWORD") || (AType == "DWORD") || (AType == "WORD") || (AType == "BYTE") || (AType == "BOOL")) || (AGenericType == "ANY_DATE") && IsSubType(AType, "DT") || (AGenericType == "DT") && ((AType == "DATE") || (AType == "TOD")));
        //			return result;
        //		}
        /// <summary>
        /// Returns that whether a given DataType is compatible with another DataType or not
        /// </summary>
        /// <param name="Type1"></param>
        /// <param name="Type2"></param>
        /// <returns></returns>
        public bool IsTypeCompatible(DataType Type1, DataType Type2)
        {
            bool result = IsSubType(Type1, Type2) || IsSubType(Type2, Type1);
            return result;
        }

        public bool IsTypeCompatible(string Type1, string Type2)
        {
            bool result = IsSubType(Type1, Type2) || IsSubType(Type2, Type1);
            return result;
        }
        public bool IsTypeCompatible(string Type1, List<string> Types2)
        {
            foreach (var dt in Types2)
                if (IsTypeCompatible(Type1, dt))
                    return true;
            return false;
        }


        /// <summary>
        /// Returns the first common parent of two given dataTypes
        /// </summary>
        /// <param name="type1"></param>
        /// <param name="type2"></param>
        /// <returns></returns>
        public DataType getCommonParent(string type1, string type2)
        {
            var datatype1 = GetDataType(type1);
            var datatype2 = GetDataType(type2);
            return getCommonParent(datatype1, datatype2);
        }

        public DataTypeCollection getCommonParent(DataTypeCollection type1, DataTypeCollection type2)
        {
            var parenTypeCollection = new DataTypeCollection();
            foreach (DataType dataType1 in type1)
                foreach (DataType dataType2 in type2)
                {
                    DataType comparent = getCommonParent(dataType1, dataType2);
                    if (parenTypeCollection.IndexOf(comparent) < 0)
                        parenTypeCollection.Add(comparent);
                }
            //do
            //{
            //    if (parenTypeCollection.Count == 1)
            //        continue;
            //    for (int i=parenTypeCollection.Count-2; i>=0;i--)
            //    {
            //        if (getCommonParent(parenTypeCollection[i],parenTypeCollection[i+1])==parenTypeCollection[i+1])
            //            parenTypeCollection.Remove(parenTypeCollection[i+1]);
            //        else
            //            parenTypeCollection.Remove(parenTypeCollection[i]);
            //    }
            //}
            //while (parenTypeCollection.Count>1);
            return parenTypeCollection /*[0]*/;
        }

        /// <summary>
        /// Returns the first common parent of two given dataTypes
        /// </summary>
        /// <param name="type1"></param>
        /// <param name="type2"></param>
        /// <returns></returns>
        public DataType getCommonParent(DataType type1, DataType type2)
        {
            if (type1.BaseType is LiteralVirtualType && type2.BaseType is LiteralVirtualType)
            {
                var lit1 = type1.BaseType as LiteralVirtualType;

                var commpar = new DataType();
                if (lit1 != null)
                    commpar.BaseType = new LiteralVirtualType(lit1.Values);
                ((LiteralVirtualType) commpar.BaseType).AppendLiteralType(type2.BaseType as LiteralVirtualType);
                commpar.Name = "ANY";
                return commpar;
            }
            if (!(type1.BaseType is LiteralVirtualType) && (type2.BaseType is LiteralVirtualType))
            {
                return getCommonParent(type2, type1);
            }
            if (type1.BaseType is LiteralVirtualType && !(type2.BaseType is LiteralVirtualType))
            {
                var lit1 = type1.BaseType as LiteralVirtualType;
                if (lit1 != null)
                    if (type2.IsDataTypeOf(lit1.Values))
                        return type2;
                    else if (type1.IsDataTypeOf(lit1.Values))
                        return type1;
                //MessageBox.Show("????~~~!!!!!!");
            }
            else if (type1 == type2)
                return type1;
            if ((!(type1.BaseType is ElementaryType) &&
                 !(type1.BaseType is GenericType) &&
                 !(type1.BaseType is Derived))
                ||
                ((!(type2.BaseType is ElementaryType) &&
                  !(type2.BaseType is GenericType) &&
                  !(type2.BaseType is Derived))))
                return GenericBasicTypes[GenericTypesEnum.ANY];
            if (type1.BaseType is Derived)
                return getCommonParent(((Derived) type1.BaseType).Name, type2.Name);
            if (type2.BaseType is Derived)
                return getCommonParent(type1.Name, ((Derived) type2.BaseType).Name);

            //if (

            if (IsSubType(type1, type2))
                return type2;
            if (IsSubType(type2, type1))
                return type1;
            var B = type1;
            
            while (!IsSubType(type2, B) &&
                   !(type2 == B))
            {
                if (B.BaseType is GenericType)
                    B = B.BaseType.BaseGenericType;
                else if (B.BaseType is ElementaryType)
                {
                    if (type2.BaseType is ElementaryType && (type2.BaseType.BaseGenericType == type1.BaseType.BaseGenericType))
                    {
                        if (type1.Length >= type2.Length)
                            return type1;
                        return type2;
                    }
                    B = B.BaseType.BaseGenericType;
                }
                else return GenericBasicTypes[GenericTypesEnum.ANY];
            }
            return B;
        }

        //private int fBInstanceTempTypeCount ;
        //public int FBInstanceTempTypeCount
        //{
        //    get { return fBInstanceTempTypeCount;}
        //    set { fBInstanceTempTypeCount = value;}
        //}

        public DataType getNonFBDataType(string typename)
        {
            foreach (DataType type in DataTypes)
            {
                if (type.Name.ToUpper() == typename.ToUpper())
                    return type;
            }
            return null;
        }

        public string getNewName(string precedingName)
        {
            int num = 0;
            string dtName = precedingName + num;
            while (GetDataType(dtName) != null)
            {
                num++;
                dtName = precedingName + num;
            }
            return dtName;
        }

        public virtual Dictionary<string, string> getDefinitionCode()
            // this method should be overriden for Action's ContainerVariableManager
        {
            var result = new Dictionary<string, string>();
            int dataLength = 0;
            if (StaticNums.isCSharp)
            {
                string temp = "";
                //temp = "public class " + PouName + "\r\n";
                //temp += "{\r\n";
                //result += "public:\r\n";
                temp += "//============= DataTypes =====================\r\n";
                foreach (DataType dt in dataTypes)
                    if (!dt.IsElementary)
                    {
                        if (dt.BaseType is Struct && dt.IsUserDefined)
                        {
                            string elemCode = dt.GetDeclarationCode();
                            if (elemCode.Trim() != "")
                                temp += elemCode + ";\r\n";
                        }
                    }
                    else // if it is elementary and also user defined.
                    {
                    }
                //temp += "}\r\n";
                result.Add("", temp);
            }
            else
            {
                // TODO: if Type is a struct and one-level and user defined
                foreach (DataType dt in dataTypes)
                    if (!dt.IsElementary)
                    {
                        if (dt.BaseType is Struct && dt.IsUserDefined)
                        {
                            var group = new StringTemplateGroup("myGroup", Configs.TemplatesPath);
                            StringTemplate RecordParameterTemplate = group.GetInstanceOf("RecordParameter");

                            string indexes = "";
                            string sizes = "";

                            StructFileContent +=
                                "\r\n #ifdef QNX \n#include <_pack1.h>\r\n#else\n#pragma pack(push, 1)\n#endif\n";
                            StructFileContent += "struct " + dt.Name + "{\r\n";
                            for (int i = 0; i < ((Struct) dt.BaseType).Fields.Count; i++)
                            {
                                VariableBase field = ((Struct) dt.BaseType).Fields[i];
                                int[] indexAndSize =
                                    field.VariableType().GetLeafType().BaseType.GetIndexAndSize();
                                indexes += indexAndSize[0];
                                sizes += indexAndSize[1];
                                dataLength += indexAndSize[1];
                                if (i < (((Struct) dt.BaseType).Fields.Count - 1))
                                {
                                    indexes += ",";
                                    sizes += ",";
                                }
                                string typeName = ((Struct) dt.BaseType).Fields[i].Type.GetRefrenceCode();
                                if (typeName.ToLower() == "bool")
                                    typeName = "Unsigned8";
                                StructFileContent += "\t" + typeName +
                                                     "  " + ((Struct) dt.BaseType).Fields[i].Name + (((Struct) dt.BaseType).Fields[i].Type.SourceDT.GetLeafType().Name.ToLower() == "string" ? "[255]" : "") + ";\r\n";
                            
                            }
                            StructFileContent += "};\r\n";

                            StructFileContent += "#ifdef QNX\n#include <_packpop.h>\n#else\n#pragma pack(pop)\n#endif\n";

                            RecordParameterTemplate.SetAttribute("typesArray", indexes);
                            RecordParameterTemplate.SetAttribute("sizesArray", sizes);
                            RecordParameterTemplate.SetAttribute("NumberOfElements", ((Struct) dt.BaseType).Fields.Count);
                            RecordParameterTemplate.SetAttribute("StructName", dt.Name);

                            StructFileContent += RecordParameterTemplate.ToString();
                        }
                    }
            }

            return result;
        }

        public DictionaryEntry getStructFileContent()
        {
            ClearDelaredStructTypes();
            getDefinitionCode();
            string temp = "#ifndef " + structFileName.Replace(".h", "") + "_H\r\n";
            temp += "#define " + structFileName.Replace(".h", "") + "_H\r\n";
            temp += "\r\n#include \"Parameter_Record.h\"\r\n\r\n";
            temp += StructFileContent;
            temp += "#endif\r\n";
            return new DictionaryEntry(structFileName, temp);
        }

        public void ClearDelaredStructTypes()
        {
            StructFileContent = "";
        }

        public static bool IsFFDT(DataType dt)
        {
            if (dt.Name == null || dt.Name.Length < 3)
                //TODO: Foundation Datatypes can be identified by a category or Flag Property in DataType or all FF Datatypes have __ in their names and Data DisplayName is reffered
                return false;
            return dt.Name.StartsWith("DS");
        }

        public DataType Contains(DataType dataType)
        {
            int w = 0;
            foreach (DataType dt in DataTypes)
            {
                if(dt.Equals(dataType))
                    return dt;

//                if (dt.Equals(dataType))
//                {
//                    return dt;
//                }
                if (dt.Name == dataType.Name)
                {

                    var d = dt;
                    var b = dt.Equals(dataType);
                  //  return d;

                }
            }
            return null;
        }
    }
}
