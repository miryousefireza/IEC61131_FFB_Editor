using System;
using System.Collections;
using DXS.PCE.DataTypes.ElementaryValues;

//using DXS.Components.DataTypes.ElementaryValues;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// This class is the manager for basic IEC Elementary types,
    /// When typemanager is being initialized, Elementary types should be added to it,
    /// This class is responsible for adding basic elementary types
    /// </summary>
    [Serializable]
    public class IECElementaryBasicTypes : IEnumerable
    {
        private readonly DataTypeCollection iecBaseTypes;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="pTypeManager"></param>
        public IECElementaryBasicTypes(TypeManager pTypeManager)
        {
            TypeManager = pTypeManager;
            iecBaseTypes = new DataTypeCollection();
        }

        /// <summary>
        /// Related TypeManager
        /// </summary>
        public TypeManager TypeManager { get; set; }

        /// <summary>
        /// 
        /// </summary>
        internal DataTypeCollection IECbaseTypes
        {
            get { return iecBaseTypes; }
        }

        /// <summary>
        /// 
        /// </summary>
        internal DataTypeCollection IECbaseTypesSortByLength
        {
            get
            {
                var res = new DataTypeCollection();
                var sd = new ArrayList();
                foreach (DataType type in  iecBaseTypes)
                {
                    sd.Add(type);
                }
                sd.Sort(new DataTypeLengthComparer());
                foreach (DataType type in sd)
                {
                    res.Add(type);
                }
                return res;
            }
        }

        /// <summary>
        /// Indexer
        /// </summary>
        public DataType this[ElementaryTypesEnum elementaryTypesEnum]
        {
            get { return getElementaryType(elementaryTypesEnum); }
        }

        private DataType getElementaryType(ElementaryTypesEnum elementaryTypeEnum)
        {
            foreach (DataType elementaryType in IECbaseTypes)
            {
                if (((ElementaryType) elementaryType.BaseType).Type == elementaryTypeEnum)
                    return elementaryType;
            }
            return null;
        }

        /// <summary>
        /// Clear
        /// </summary>
        public void Clear()
        {
            IECbaseTypes.Clear();
        }

        public bool IsSubType(ElementaryType subElementaryType, ElementaryType supElementaryType)
        {
            if (supElementaryType == subElementaryType)
                return true;
            //if (subElementaryType.Length <= supElementaryType.Length) // ke 860513
            //    return true;
            ElementaryType parent = subElementaryType.SuperType;
            while (parent != null)
            {
                if (parent == supElementaryType)
                    return true;
                parent = parent.SuperType;
            }
            return false;
        }

        /// <summary>
        /// Method that adds IEC elementary types to TypeManager
        /// </summary>
        public void AddIECBaseTypes()
        {
            Clear();

            var LREAL = new DataType
                            {
                                BaseType = new ElementaryType(ElementaryTypesEnum.LREAL)
                                               {
                                                   BaseGenericType = TypeManager.GenericBasicTypes[GenericTypesEnum.ANY],
                                                   InitialValue = new LiteralValue(0)
                                               },
                                IsVisible = true
                            };
            //(GenericType)(TypeManager.GenericBasicTypes[GenericTypesEnum.ANY].BaseType);
            IECbaseTypes.Add(LREAL);

            var REAL = new DataType
                           {
                               BaseType = new ElementaryType(ElementaryTypesEnum.REAL)                               
                           };
            ((ElementaryType) REAL.BaseType).SuperType = (ElementaryType) LREAL.BaseType;
            REAL.BaseType.BaseGenericType = TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_REAL];
            //(GenericType)(TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_REAL].BaseType);
            REAL.BaseType.InitialValue = new LiteralValue(0);
            REAL.IsVisible = true;
            IECbaseTypes.Add(REAL);

            var LINT = new DataType
                           {
                               BaseType = new ElementaryType(ElementaryTypesEnum.LINT)
                           };
            ((ElementaryType) LINT.BaseType).SuperType = null;
            LINT.BaseType.InitialValue = new LiteralValue(0);
            LINT.BaseType.BaseGenericType = TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_INT];
            //(GenericType)(TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_INT].BaseType);
            LINT.IsVisible = true;
            IECbaseTypes.Add(LINT);

            var DINT = new DataType
                           {
                               BaseType = new ElementaryType(ElementaryTypesEnum.DINT)
                           };
            ((ElementaryType) DINT.BaseType).SuperType = (ElementaryType) LINT.BaseType;
            DINT.BaseType.BaseGenericType = TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_INT];
            //(GenericType)(TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_INT].BaseType);
            DINT.BaseType.InitialValue = new LiteralValue(0);
            DINT.IsVisible = true;
            IECbaseTypes.Add(DINT);

            var INT = new DataType
                          {
                              BaseType = new ElementaryType(ElementaryTypesEnum.INT)
                          };
            ((ElementaryType) INT.BaseType).SuperType = (ElementaryType) DINT.BaseType;
            INT.BaseType.InitialValue = new LiteralValue(0);
            INT.BaseType.BaseGenericType = TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_INT];
            //(GenericType)(TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_INT].BaseType);
            INT.IsVisible = true;
            IECbaseTypes.Add(INT);


            var SINT = new DataType
                           {
                               BaseType = new ElementaryType(ElementaryTypesEnum.SINT)
                           };
            ((ElementaryType) SINT.BaseType).SuperType = (ElementaryType) INT.BaseType;
            SINT.BaseType.InitialValue = new LiteralValue(0);
            SINT.BaseType.BaseGenericType = TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_INT];
            //(GenericType)(TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_INT].BaseType);
            SINT.IsVisible = true;
            IECbaseTypes.Add(SINT);

            var ULINT = new DataType
                            {
                                BaseType = new ElementaryType(ElementaryTypesEnum.ULINT)
                                               {
                                                   InitialValue = new LiteralValue(0),
                                                   BaseGenericType =
                                                       TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_INT]
                                               }
                            };
            //(GenericType)(TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_INT].BaseType);
            ULINT.IsVisible = true;
            IECbaseTypes.Add(ULINT);

            var UDINT = new DataType
                            {
                                BaseType = new ElementaryType(ElementaryTypesEnum.UDINT)
                                               {
                                                   BaseGenericType =
                                                       TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_INT],
                                                   InitialValue = new LiteralValue(0)
                                               }
                            };
            //(GenericType)(TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_INT].BaseType);
            UDINT.IsVisible = true;
            IECbaseTypes.Add(UDINT);

            var UINT = new DataType
                           {
                               BaseType = new ElementaryType(ElementaryTypesEnum.UINT)
                                              {
                                                  BaseGenericType =
                                                      TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_INT],
                                                  InitialValue = new LiteralValue(0)
                                              }
                           };
            //(GenericType)(TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_INT].BaseType);
            UINT.IsVisible = true;
            IECbaseTypes.Add(UINT);

            var USINT = new DataType
                            {
                                BaseType = new ElementaryType(ElementaryTypesEnum.USINT)
                                               {
                                                   BaseGenericType =
                                                       TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_INT],
                                                   InitialValue = new LiteralValue(0)
                                               }
                            };
            //(GenericType)(TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_INT].BaseType);
            USINT.IsVisible = true;
            IECbaseTypes.Add(USINT);

            var LWORD = new DataType
                            {
                                BaseType = new ElementaryType(ElementaryTypesEnum.LWORD)
                                               {
                                                   BaseGenericType =
                                                       TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_BIT],
                                                   InitialValue = new LiteralValue(0)
                                               }
                            };
            //(GenericType)(TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_BIT].BaseType);
            LWORD.IsVisible = true;
            IECbaseTypes.Add(LWORD);

            var DWORD = new DataType
                            {
                                BaseType = new ElementaryType(ElementaryTypesEnum.DWORD)
                                               {
                                                   BaseGenericType =
                                                       TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_BIT],
                                                   InitialValue = new LiteralValue(0)
                                               }
                            };
            //(GenericType)(TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_BIT].BaseType);
            IECbaseTypes.Add(DWORD);
            DWORD.IsVisible = true;

            var WORD = new DataType
                           {
                               BaseType = new ElementaryType(ElementaryTypesEnum.WORD)
                                              {
                                                  BaseGenericType =
                                                      TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_BIT],
                                                  InitialValue = new LiteralValue(0)
                                              }
                           };
            //(GenericType)(TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_BIT].BaseType);
            IECbaseTypes.Add(WORD);
            WORD.IsVisible = true;

            var BYTE = new DataType
                           {
                               BaseType = new ElementaryType(ElementaryTypesEnum.BYTE)
                                              {
                                                  BaseGenericType =
                                                      TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_BIT],
                                                  InitialValue = new LiteralValue(0)
                                              }
                           };
            //(GenericType)(TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_BIT].BaseType);
            BYTE.IsVisible = true;
            IECbaseTypes.Add(BYTE);

            var BOOL = new DataType
                           {
                               BaseType = new ElementaryType(ElementaryTypesEnum.BOOL)
                                              {
                                                  BaseGenericType =
                                                      TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_BIT],
                                                  InitialValue = new LiteralValue("False")
                                              }
                           };
            //(GenericType)(TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_BIT].BaseType);
            BOOL.IsVisible = true;
            IECbaseTypes.Add(BOOL);

            var STRING = new DataType
                             {
                                 BaseType = new ElementaryType(ElementaryTypesEnum.STRING)
                                                {
                                                    BaseGenericType =
                                                        TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_STRING],
                                                    InitialValue = new LiteralValue("                                ")
                                                }
                             };
            //(GenericType)(TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_STRING].BaseType);
            STRING.MaxLenght = 255;
            STRING.IsVisible = true;
            IECbaseTypes.Add(STRING);

            var WSTRING = new DataType
                              {
                                  BaseType = new ElementaryType(ElementaryTypesEnum.WSTRING)
                                                 {
                                                     BaseGenericType =
                                                         TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_STRING],
                                                     InitialValue = new LiteralValue("                                ")
                                                 }
                              };
            //(GenericType)(TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_STRING].BaseType);
            WSTRING.IsVisible = true;
            WSTRING.MaxLenght = 255;
            IECbaseTypes.Add(WSTRING);

            var DATE_AND_TIME = new DataType
                                    {
                                        BaseType = new ElementaryType(ElementaryTypesEnum.DATE_AND_TIME)
                                                       {
                                                           BaseGenericType =
                                                               TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_DATE],
                                                           InitialValue =
                                                               new DateTimeValue(new DateValue(2006, 01, 01),
                                                                                 new TimeOfDayValue(0, 0, 0))
                                                       }
                                    };
            //(GenericType)(TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_DATE].BaseType);
            DATE_AND_TIME.IsVisible = true;
            IECbaseTypes.Add(DATE_AND_TIME);

            var DATE = new DataType
                           {
                               BaseType = new ElementaryType(ElementaryTypesEnum.DATE)
                                              {
                                                  BaseGenericType =
                                                      TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_DATE],
                                                  InitialValue = new DateValue(2006, 01, 01)
                                              }
                           };
            //(GenericType)(TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_DATE].BaseType);
            DATE.IsVisible = true;
            IECbaseTypes.Add(DATE);

            var TIME_OF_DAY = new DataType
                                  {
                                      BaseType = new ElementaryType(ElementaryTypesEnum.TIME_OF_DAY)
                                                     {
                                                         BaseGenericType =
                                                             TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_DATE],
                                                         InitialValue = new TimeOfDayValue(0, 0, 0)
                                                     }
                                  }; //similar to Duration
            //(GenericType)(TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_DATE].BaseType);
            TIME_OF_DAY.IsVisible = true;
            IECbaseTypes.Add(TIME_OF_DAY);

            var TIME = new DataType
                           {
                               BaseType = new ElementaryType(ElementaryTypesEnum.TIME)
                                              {
                                                  BaseGenericType =
                                                      TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_MAGNITUDE],
                                                  InitialValue = new TIMEValue(0, 0, 0)
                                              }
                           };
            //(GenericType)(TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_MAGNITUDE].BaseType);
            TIME.IsVisible = true;
            IECbaseTypes.Add(TIME);

            var __Enum = new DataType
                             {
                                 Name = "EnumBase",
                                 BaseType = new ElementaryType(ElementaryTypesEnum.EnumBase)
                                                {
                                                    BaseGenericType =
                                                        TypeManager.GenericBasicTypes[
                                                        GenericTypesEnum.ANY],
                                                    InitialValue = new LiteralValue(0)
                                                }
                             };
            //(GenericType)(TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_BIT].BaseType);
            IECbaseTypes.Add(__Enum);

            var __Struct = new DataType
                               {
                                   Name = "StructBase",
                                   BaseType = new ElementaryType(ElementaryTypesEnum.StructBase)
                                                  {
                                                      BaseGenericType =
                                                          TypeManager.GenericBasicTypes[
                                                          GenericTypesEnum.ANY],
                                                      InitialValue = new LiteralValue(0)
                                                  }
                               };
            //(GenericType)(TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_BIT].BaseType);
            IECbaseTypes.Add(__Struct);

            var __Array = new DataType
                              {
                                  Name = "ArrayBase",
                                  BaseType = new ElementaryType(ElementaryTypesEnum.ArrayBase)
                                                 {
                                                     BaseGenericType =
                                                         TypeManager.GenericBasicTypes[
                                                         GenericTypesEnum.ANY],
                                                     InitialValue = new LiteralValue(0)
                                                 }
                              };
            //(GenericType)(TypeManager.GenericBasicTypes[GenericTypesEnum.ANY_BIT].BaseType);
            IECbaseTypes.Add(__Array);

            foreach (DataType elementaryDataType in IECbaseTypes)
            {
                if (string.IsNullOrEmpty(elementaryDataType.Name))
                    elementaryDataType.Name = ((ElementaryType) (elementaryDataType.BaseType)).Type.ToString();
                TypeManager.DataTypes.Add(elementaryDataType);
            }
        }

        public DataType getDualSignedStatusType(ElementaryType dataType)
        {
            switch (dataType.Type)
            {
                case ElementaryTypesEnum.LREAL:
                    return getElementaryType(ElementaryTypesEnum.REAL);
                case ElementaryTypesEnum.REAL:
                    return getElementaryType(ElementaryTypesEnum.LREAL);

                case ElementaryTypesEnum.ULINT:
                    return getElementaryType(ElementaryTypesEnum.ULINT);
                case ElementaryTypesEnum.LINT:
                    return getElementaryType(ElementaryTypesEnum.LINT);
                case ElementaryTypesEnum.UDINT:
                    return getElementaryType(ElementaryTypesEnum.UDINT);
                case ElementaryTypesEnum.DINT:
                    return getElementaryType(ElementaryTypesEnum.DINT);
                case ElementaryTypesEnum.UINT:
                    return getElementaryType(ElementaryTypesEnum.UINT);
                case ElementaryTypesEnum.INT:
                    return getElementaryType(ElementaryTypesEnum.INT);
                case ElementaryTypesEnum.USINT:
                    return getElementaryType(ElementaryTypesEnum.USINT);
                case ElementaryTypesEnum.SINT:
                    return getElementaryType(ElementaryTypesEnum.UINT);
                default:
                    return getElementaryType(dataType.Type);
            }
        }

        public IEnumerator GetEnumerator()
        {
            return iecBaseTypes.GetEnumerator();
        }
    }

    internal class DataTypeLengthComparer : IComparer
    {
        #region IComparer Members

        public int Compare(object x, object y)
        {
            if (x is DataType && y is DataType)
            {
                var xDT = (DataType) x;
                var yDT = (DataType) y;
                return xDT.Length.CompareTo(yDT.Length);
                //         return xLength<=yLength?-1:1;
            }
            return -1;
        }

        #endregion
    }
}