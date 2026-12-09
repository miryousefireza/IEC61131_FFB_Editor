using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.Versioning;
using System.Collections.Generic;

namespace DXS.PCE.ProjectExplorer.ExcelImportExport.ExcelImportExportData
{
    public class SheetRowDeviceFarinehType : ExcelSheetRow
    {

        #region Fields

        private string _deviceTag="";
        private string _deviceId="";
        private string _manIdDevType="";
        private bool _lanRedundancyEnabled;
        private string _nodeTypeName="";
        private string _parentNodeName="";
      
        #endregion

        #region Properties

        public DeviceFarinehType DeviceFarinehType { get; set; }

        [ExcelImportExport("1")]
        public string DeviceTag
        {
            get
            {
                if (DeviceFarinehType != null)
                    _deviceTag = DeviceFarinehType.DeviceTag;
                return _deviceTag;
            }
            set { _deviceTag = value; }
        }

        [ExcelImportExport("2")]
        public string DeviceId
        {
            get
            {
                if (DeviceFarinehType != null)
                    _deviceId = DeviceFarinehType.DeviceID;
                return _deviceId;
            }
            set { _deviceId = value; }
        }

        [ExcelImportExport("3")]
        public string ManIdDevType
        {
            get
            {
              
                return _manIdDevType;
            }
            set { _manIdDevType = value; }
        }

        [ExcelImportExport("4")]
        public bool LanRedundancyEnabled
        {
            get
            {
                
                return _lanRedundancyEnabled;
            }
            set { _lanRedundancyEnabled = value; }
        }

        [ExcelImportExport("5")]
        public string NodeTypeName
        {
            get
            {
                if (DeviceFarinehType != null)
                    _nodeTypeName = DeviceFarinehType.Node.Type.Name;
                return _nodeTypeName;
            }
            set { _nodeTypeName = value; }
        }

        [ExcelImportExport("6")]
        public string ParentNodeName
        {
            get
            {
                if (DeviceFarinehType != null)
                    _parentNodeName = GetParentText();
                return _parentNodeName;
            }
            set { _parentNodeName = value; }
        }

        private string GetParentText()
        {
            var parentNode = DeviceFarinehType.ParentFarinehType;
            var res = parentNode.Name;
            while (parentNode != HseNetwork.Instance)
            {
                parentNode = parentNode.ParentFarinehType;
                if(parentNode == null)
                    break;
                res = parentNode.Name + "." + res;
            }
            return res;
        }

        #endregion

        public SheetRowDeviceFarinehType()
        {

        }

        public SheetRowDeviceFarinehType(DeviceFarinehType deviceFarinehType)
        {
            DeviceFarinehType = deviceFarinehType;
        }

        public override bool IsValidRow(out string errorMessage, int sheetRowIndex)
        {
            var res = base.IsValidRow(out errorMessage, sheetRowIndex);
            if(string.IsNullOrEmpty(DeviceTag))
            {
                errorMessage = string.Format("Device tag is null in row '{0}' in devices work sheet", sheetRowIndex);
                return false;
            }
            if(ManIdDevType.Length != 10)
            {
                errorMessage = string.Format("Length of ManIdDevType in row '{0}' must be 10.", sheetRowIndex);
                return false;
            }
            else
            {
                foreach (char c in ManIdDevType)
                {
                    var code = (int) c;
                    if ((code < 48 || code > 57) && (code < 65 || code > 70))
                    {
                        errorMessage = string.Format( "'{0}' char not standard in ManIdDevType in row '{1}' .",c, sheetRowIndex);
                        return false;
                    }
                }
            }
            return res;
        }

    }

    public class SheetRowModbusLink_RTU
    {

     
    }

    public enum ModebusExcelItemType
    {
        Link,
        Rtu,
        RtuAddress
    }


    public enum H1ExcelItemType
    {
        H1Link,
        H1Device,
    }
    
    public class SheetRowH1_ItemSheetrow : ExcelSheetRow
    {
      

        public SheetRowH1_ItemSheetrow()
        {
        }
        public SheetRowDeviceFarinehType H1DeviceFarinehTypeExcelSheet
        {
            get;set;
        }

        [ExcelImportExport("1")]
        public string DeviceTag
        {
            get
            {
                if (H1DeviceFarinehTypeExcelSheet != null)
                    return H1DeviceFarinehTypeExcelSheet.DeviceTag;
                return "";
            }
        }

        [ExcelImportExport("2")]
        public string DeviceId
        {
            get
            {
                if (H1DeviceFarinehTypeExcelSheet != null)
                    return H1DeviceFarinehTypeExcelSheet.DeviceId;
                return "";
            }
        }

        [ExcelImportExport("3")]
        public string ManIdDevType
        {
            get
            {
                if (H1DeviceFarinehTypeExcelSheet != null)
                    return H1DeviceFarinehTypeExcelSheet.ManIdDevType;
                return "";
            }
        }

        [ExcelImportExport("4")]
        public bool LanRedundancyEnabled
        {
            get
            {
              
                return false;
            }
        }

        [ExcelImportExport("5")]
        public string NodeTypeName
        {
            get
            {
                if (H1DeviceFarinehTypeExcelSheet.DeviceFarinehType != null)
                    return H1DeviceFarinehTypeExcelSheet.DeviceFarinehType.Node.Type.Name;
                return "";
            }
        }

        [ExcelImportExport("6")]
        public string ParentNodeName
        {
            get
            {
                if (H1DeviceFarinehTypeExcelSheet.DeviceFarinehType != null)
                    return GetParentText();
                return "";
            }
        }
        private string GetParentText()
        {
            var parentNode = H1DeviceFarinehTypeExcelSheet.DeviceFarinehType.ParentFarinehType;
            var res = parentNode.Name;
            while (parentNode != HseNetwork.Instance)
            {
                parentNode = parentNode.ParentFarinehType;
                if (parentNode == null)
                    break;
                res = parentNode.Name + "." + res;
            }
            return res;
        }
    }
}
