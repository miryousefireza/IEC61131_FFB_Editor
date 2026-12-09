using DXS.PCE.DataTypes;
using DXS.PCE.Versioning;

namespace DXS.PCE.ProjectExplorer.ExcelImportExport.ExcelImportExportData
{
    public class SheetRowParameterValue : ExcelSheetRow
    {
        #region Fields

        private string _blockTag="";
        private string _variableName="";
        private string _fieldName="";
        private string _variableValue = "";
        private string _pouType = "";
        private string _parameterType = "";
        private string _controlStrategyName = "";
        private string _deviceTag = "";

        #endregion

        #region Properties

        public VariableBase VariableBase { get; private set; }
        public Value Value { get; private set; }
        public StructValueItem StructValueItem { get; private set; }
        public ArrayValueItem ArrayValueItem { get; private set; }
        public ExportingParameterType ExportingParameterType { get; private set; }

       
        [ExcelImportExport("2")]
        public string DeviceTag
        {
            get
            {
                if (VariableBase != null && VariableBase.VariableManager != null &&
                    VariableBase.VariableManager.ContainerFBInstance != null &&
                    VariableBase.VariableManager.ContainerFBInstance.RootFB != null)
                    _deviceTag = VariableBase.VariableManager.ContainerFBInstance.RootFB.DeviceName;
                return _deviceTag;
            }
            set { _deviceTag = value; }
        }

        [ExcelImportExport("3")]
        public string BlockTag
        {
            get
            {
                if (VariableBase != null && VariableBase.VariableManager != null &&
                    VariableBase.VariableManager.ContainerFBInstance != null &&
                    VariableBase.VariableManager.ContainerFBInstance.RootFB != null)
                    _blockTag = VariableBase.VariableManager.ContainerFBInstance.RootFB.BlockTag;
                return _blockTag;
            }
            set { _blockTag = value; }
        }

        [ExcelImportExport("4")]
        public string VariableName
        {
            get
            {
                if (VariableBase != null)
                    _variableName = VariableBase.Name;
                return _variableName;
            }
            set { _variableName = value; }
        }

        [ExcelImportExport("5")]
        public string FieldName
        {
            get
            {
                if (StructValueItem != null)
                    _fieldName = StructValueItem.FieldName;              
                return _fieldName;
            }
            set { _fieldName = value; }
        }

        [ExcelImportExport("6")]
        public string VariableValue
        {
            get
            {
                if (ExportingParameterType == ExportingParameterType.Initial)
                {
                    if (StructValueItem != null)
                        _variableValue = VariableBase.getFieldDisplayText(VariableBase.InitialValueObj,
                                                                          StructValueItem.FieldName);
                    else if (ArrayValueItem != null)
                        _variableValue = VariableBase.getDisplayText(ArrayValueItem.Value, false);
                    else if (Value != null)
                        _variableValue = VariableBase.getDisplayText(Value, false);
                }
                else if (ExportingParameterType == ExportingParameterType.Online)
                {
                    if (StructValueItem != null)
                        _variableValue = VariableBase.getFieldDisplayText(VariableBase.MonitoringValueObj,
                                                                          StructValueItem.FieldName);
                    else if (ArrayValueItem != null)
                        _variableValue = VariableBase.getDisplayText(ArrayValueItem.Value, false);            
                    else if (Value != null)
                        _variableValue = VariableBase.getDisplayText(Value, false);
                }
                return _variableValue;
            }
            set { _variableValue = value; }
        }

        //[ExcelImportExport("5")]
        public string ParameterType
        {
            get { return _parameterType; }
            set { _parameterType = value; }
        }

        //[ExcelImportExport("6")]
        //public string PouType
        //{
        //    get
        //    {
        //        if (VariableBase != null)
        //            _pouType = VariableBase.ContainerPouName;
        //        return _pouType;
        //    }
        //    set { _pouType = value; }
        //}

        //[ExcelImportExport("6")]
        //public string ActualType
        //{
        //    get
        //    {
        //        if (VariableBase != null)
        //            _actualType = VariableBase.ActualType.ToString();
        //        return _actualType;
        //    }
        //    set { _actualType = value; }
        //}

        public string GroupingBlockKey
        {
            get
            {
                return BlockTag + "\t" + DeviceTag + "\t" ;
            }
        }

        public string IsStringKey
        {
            get 
            {
                var res = ParameterType + "." + VariableName; 
                if(ArrayValueItem == null)
                    res += "." + FieldName;
                return res.Trim('.').ToLower();
            }
        }

        #endregion

        public SheetRowParameterValue()
        {

        }

        public SheetRowParameterValue(VariableBase variableBase, StructValueItem structValueItem,
                                      ExportingParameterType exportingParameterType, ParameterType parameterType )
        {
            StructValueItem = structValueItem;
            VariableBase = variableBase;
            ExportingParameterType = exportingParameterType;
            ParameterType = parameterType.ToString();
        }

        public SheetRowParameterValue(VariableBase variableBase, ArrayValueItem arrayValueItem,string filedIndex,
                                    ExportingParameterType exportingParameterType, ParameterType parameterType)
        {
            ArrayValueItem = arrayValueItem;
            VariableBase = variableBase;
            ExportingParameterType = exportingParameterType;
            ParameterType = parameterType.ToString();
            _fieldName = filedIndex;
        }

        public SheetRowParameterValue(VariableBase variableBase, Value value,
                                      ExportingParameterType exportingParameterType, ParameterType parameterType)
        {
            Value = value;
            VariableBase = variableBase;
            ExportingParameterType = exportingParameterType;
            ParameterType = parameterType.ToString();
        }

        public override bool IsValidRow(out string errorMessage, int sheetRowIndex)
        {
            var res = base.IsValidRow(out errorMessage, sheetRowIndex);
            if (string.IsNullOrEmpty(BlockTag))
            {
                errorMessage = string.Format("BlockTag is null in row '{0}' in Parameters sheet", sheetRowIndex);
                return false;
            }
            if (string.IsNullOrEmpty(VariableName))
            {
                errorMessage = string.Format("VariableName is null in row '{0}' in Parameters sheet", sheetRowIndex);
                return false;
            }
            //if (string.IsNullOrEmpty(ParameterType))
            //{
            //    errorMessage = string.Format("ParameterType is null in row '{0}' in Parameters sheet", sheetRowIndex);
            //    return false;
            //}
            return res;
        }
       

    }
}
