using System;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// This class is responsible for adding IEC Generic Types to TypeManager
    /// </summary>
    [Serializable]
    public class IECGenericBasicTypes
    {
        private readonly DataTypeCollection FIECBaseTypes;
        private TypeManager FTypeManager;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="pTypeManager"></param>
        public IECGenericBasicTypes(TypeManager pTypeManager)
        {
            TypeManager = pTypeManager;
            FIECBaseTypes = new DataTypeCollection();
        }

        /// <summary>
        /// Related TypeManager
        /// </summary>
        public TypeManager TypeManager
        {
            get { return FTypeManager; }
            set { FTypeManager = value; }
        }

        internal DataTypeCollection IECbaseTypes
        {
            get { return FIECBaseTypes; }
        }

        /// <summary>
        /// Indexer
        /// </summary>
        public DataType this[GenericTypesEnum genericTypesEnum]
        {
            get { return getGenricType(genericTypesEnum); }
        }

        private DataType getGenricType(GenericTypesEnum genericTypeEnum)
        {
            foreach (DataType genericDataType in IECbaseTypes)
            {
                if (((GenericType) genericDataType.BaseType).Type == genericTypeEnum)
                    return genericDataType;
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

        /// <summary>
        /// Method for adding base GenericTypes to TypeManager
        /// </summary>
        public void AddIECBaseTypes()
        {
            Clear();

            DataType ANY = new DataType();
            ANY.BaseType = new GenericType(GenericTypesEnum.ANY);
            ANY.BaseType.BaseGenericType = null;
            IECbaseTypes.Add(ANY);

            DataType ANY_DERIVED = new DataType();
            ANY_DERIVED.BaseType = new GenericType(GenericTypesEnum.ANY_DERIVED);
            ANY_DERIVED.BaseType.BaseGenericType = ANY; //(GenericType)ANY.BaseType;
            IECbaseTypes.Add(ANY_DERIVED);

            DataType ANY_ELEMENTARY = new DataType();
            ANY_ELEMENTARY.BaseType = new GenericType(GenericTypesEnum.ANY_ELEMENTARY);
            ((GenericType) ANY_ELEMENTARY.BaseType).BaseGenericType = ANY; //(GenericType)ANY.BaseType;
            IECbaseTypes.Add(ANY_ELEMENTARY);

            DataType ANY_MAGNITUDE = new DataType();
            ANY_MAGNITUDE.BaseType = new GenericType(GenericTypesEnum.ANY_MAGNITUDE);
            ((GenericType) ANY_MAGNITUDE.BaseType).BaseGenericType = ANY_ELEMENTARY;
            //(GenericType)ANY_ELEMENTARY.BaseType;
            IECbaseTypes.Add(ANY_MAGNITUDE);

            DataType ANY_NUM = new DataType();
            ANY_NUM.BaseType = new GenericType(GenericTypesEnum.ANY_NUM);
            ((GenericType) ANY_NUM.BaseType).BaseGenericType = ANY_MAGNITUDE; //(GenericType)ANY_MAGNITUDE.BaseType;
            IECbaseTypes.Add(ANY_NUM);

            DataType ANY_REAL = new DataType();
            ANY_REAL.BaseType = new GenericType(GenericTypesEnum.ANY_REAL);
            ((GenericType) ANY_REAL.BaseType).BaseGenericType = ANY_NUM; //(GenericType)ANY_NUM.BaseType;
            IECbaseTypes.Add(ANY_REAL);

            DataType ANY_INT = new DataType();
            ANY_INT.BaseType = new GenericType(GenericTypesEnum.ANY_INT);
            ((GenericType) ANY_INT.BaseType).BaseGenericType = ANY_NUM; //(GenericType)ANY_NUM.BaseType;
            IECbaseTypes.Add(ANY_INT);

            DataType ANY_BIT = new DataType();
            ANY_BIT.BaseType = new GenericType(GenericTypesEnum.ANY_BIT);
            ((GenericType) ANY_BIT.BaseType).BaseGenericType = ANY_ELEMENTARY; //(GenericType)ANY_ELEMENTARY.BaseType;
            IECbaseTypes.Add(ANY_BIT);

            DataType ANY_STRING = new DataType();
            ANY_STRING.BaseType = new GenericType(GenericTypesEnum.ANY_STRING);
            ((GenericType) ANY_STRING.BaseType).BaseGenericType = ANY_ELEMENTARY;
            //(GenericType)ANY_ELEMENTARY.BaseType;
            IECbaseTypes.Add(ANY_STRING);

            DataType ANY_DATE = new DataType();
            ANY_DATE.BaseType = new GenericType(GenericTypesEnum.ANY_DATE);
            ((GenericType) ANY_DATE.BaseType).BaseGenericType = ANY_ELEMENTARY; //(GenericType)ANY_ELEMENTARY.BaseType;
            IECbaseTypes.Add(ANY_DATE);

            foreach (DataType genericDataType in IECbaseTypes)
            {
                genericDataType.Name = ((GenericType) (genericDataType.BaseType)).Type.ToString();
                TypeManager.DataTypes.Add(genericDataType);
            }
        }
    }
}