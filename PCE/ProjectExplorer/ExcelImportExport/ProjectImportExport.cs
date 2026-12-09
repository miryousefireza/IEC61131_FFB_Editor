using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.ProgressBarForm;
using DXS.PCE.ProjectExplorer.ExcelImportExport.ExcelImportExportData;
using DXS.PCE.ProjectExplorer.ExcelImportExport.Export;
using ExcelImportExport;

namespace DXS.PCE.ProjectExplorer.ExcelImportExport
{
    public enum ExportingParameterType
    {
        Initial = 0,
        Online
    }

    public enum ExportingParameterSelectedType
    {
        Modified,
        All,
        Selected
    }

    public abstract class ProjectImportExport : ExcelExportBase
    {
        public static bool AutoSavedProject { get; set; }

        protected ExcelWorksheet FunctionSheet;
        protected ExcelWorksheet ExpressionSheet;
        protected ExcelWorksheet LinkSheet;
        protected ExcelWorksheet ParameterSheet;
        protected ExcelWorksheet ChannelSheet;
        protected ExcelWorksheet RackSheet;
        protected ExcelWorksheet ModbusLinks;
        protected ExcelWorksheet H1LinksSheet;
        protected ExcelWorksheet SlotSheet;
        protected ExcelWorksheet DeviceSheet;
        protected ExcelWorksheet ControlStrategiesSheet;
        protected ExcelWorksheet LabelSheet;
        protected ExcelWorksheet ScheduleSheet;


        protected const string FunctionSheetName="Function Blocks";
        protected const string ExpressionSheetName = "Expressions";
        protected const string LinkSheetName = "Links";
        protected const string ParameterSheetName="Parameters";
        protected const string ChannelSheetName="Channels";
        protected const string RackSheetName= "Racks";
        protected const string ModbusLinkName = "ModBusLink";
        protected const string H1LinkName = "H1Link";
        protected const string SlotSheetName = "Slots";
        protected const string DeviceSheetName = "Devices";
        protected const string ControlStrategiesName="ControlStrategies";
        protected const string LabelSheetName = "Labels";
        protected const string SchedulesSheetName = "Schedules";

        private readonly List<ErrorElementBase> _errors = new List<ErrorElementBase>();
        private readonly List<SheetRowDeviceFarinehType> _deviceFarinehTypes = new List<SheetRowDeviceFarinehType>();
        
        private readonly List<SheetRowControlStrategy> _controlStrategies = new List<SheetRowControlStrategy>();
        private readonly List<SheetRowFbdFunctionBlock> _fbdFunctionBlocks = new List<SheetRowFbdFunctionBlock>();
        private readonly List<SheetRowFBDInputExpression> _fbdInputExpressions = new List<SheetRowFBDInputExpression>();
        private readonly List<SheetRowFbdLink> _links = new List<SheetRowFbdLink>();
        private readonly List<SheetRowParameterValue> _parameters = new List<SheetRowParameterValue>();
        private readonly List<SheetRowFbdLabel> _labels = new List<SheetRowFbdLabel>();
        private readonly List<SheetRowScheduleItem> _scheduleItems = new List<SheetRowScheduleItem>();
        private readonly List<SheetRowModbusLink_RTU> _modbusLinks = new List<SheetRowModbusLink_RTU>();
        private readonly List<SheetRowH1_ItemSheetrow> _h1Links = new List<SheetRowH1_ItemSheetrow>();

        private readonly List<string> _csKeys = new List<string>();
        private readonly Dictionary<string, FbdFunctionBlock> _blocksKeys = new Dictionary<string, FbdFunctionBlock>();
        
        /// <summary>
        /// Key1: Device Tag
        /// Key2: Rack Name
        /// value: list of Slots Address
        /// </summary>
        protected Dictionary<string, Dictionary<string, List<string>>> _devicesRacksSlots  = new Dictionary<string, Dictionary<string, List<string>>>();

        protected List<ErrorElementBase> Errors
        {
            get { return _errors; }
        }

        protected List<SheetRowDeviceFarinehType> DeviceFarinehTypes { get { return _deviceFarinehTypes; } }
        
        protected List<SheetRowControlStrategy> ControlStrategies { get { return _controlStrategies; } }
        protected List<SheetRowFbdFunctionBlock> FbdFunctionBlocks { get { return _fbdFunctionBlocks; } }
        protected List<SheetRowFBDInputExpression> FbdInputExpressions { get { return _fbdInputExpressions; } }
        protected List<SheetRowFbdLink> Links { get { return _links; } }
        protected List<SheetRowParameterValue> Parameters { get { return _parameters; } }
        protected List<SheetRowFbdLabel> Labels { get { return _labels; } }
        protected List<SheetRowScheduleItem> ScheduleItems { get { return _scheduleItems; } }
        protected List<SheetRowModbusLink_RTU> SheetRowModbusLinks { get { return _modbusLinks; } }
        protected List<SheetRowH1_ItemSheetrow> H1LinkSheetRows { get { return _h1Links; } }


        protected List<string> CsKeys { get { return _csKeys; } }
        protected Dictionary<string,FFB.FBD.Control.FbdFunctionBlock> BlocksKeys { get { return _blocksKeys; } }
        protected Dictionary<string, Dictionary<string, List<string>>> DevicesRacksSlots { get { return _devicesRacksSlots; } }

        protected int RowsCount
        {
            get 
            {
                var res = 0;
                res += DeviceFarinehTypes.Count;
                res += SheetRowModbusLinks.Count;
                res += ControlStrategies.Count;
                res += FbdFunctionBlocks.Count;
                res += FbdInputExpressions.Count;
                res += Links.Count;
                res += Parameters.Count;
                res += Labels.Count;
                res += ScheduleItems.Count;
                res += H1LinkSheetRows.Count;
                return res;
            }
        }

        protected void ClearAllList()
        {
            Errors.Clear();
            DeviceFarinehTypes.Clear();
            SheetRowModbusLinks.Clear();
            ControlStrategies.Clear();
            FbdFunctionBlocks.Clear();
            FbdInputExpressions.Clear();
            Links.Clear();
            Parameters.Clear();
            CsKeys.Clear();
            BlocksKeys.Clear();
            DevicesRacksSlots.Clear();
            Labels.Clear();
            ScheduleItems.Clear();
            H1LinkSheetRows.Clear();
        }

        protected bool LoadAllSheetRows()
        {
            var res = true;
            if (DeviceSheet != null)
                foreach (Hashtable hashtable in DeviceSheet.Rows)
                {
                    var sheetRow = new SheetRowDeviceFarinehType();
                    sheetRow.SetObjectValues(hashtable, DeviceSheet.columnsAndIndices);
                    _deviceFarinehTypes.Add(sheetRow);
                }

                                 

           

            if (FunctionSheet != null)
                foreach (Hashtable hashtable in FunctionSheet.Rows)
                {
                    var fbdSheetRow = new SheetRowFbdFunctionBlock();
                    fbdSheetRow.SetObjectValues(hashtable, FunctionSheet.columnsAndIndices);
                    _fbdFunctionBlocks.Add(fbdSheetRow);
                }

            if (LinkSheet != null)
                foreach (Hashtable hashtable in LinkSheet.Rows)
                {
                    var sheetRow = new SheetRowFbdLink();
                    sheetRow.SetObjectValues(hashtable, LinkSheet.columnsAndIndices);
                    _links.Add(sheetRow);
                }

            if (ExpressionSheet != null)
            foreach (Hashtable hashtable in ExpressionSheet.Rows)
            {
                var sheetRow = new SheetRowFBDInputExpression();
                sheetRow.SetObjectValues(hashtable, ExpressionSheet.columnsAndIndices);
                _fbdInputExpressions.Add(sheetRow);
            }

            if (ParameterSheet != null)
                foreach (Hashtable hashtable in ParameterSheet.Rows)
                {
                    var sheetRow = new SheetRowParameterValue();
                    sheetRow.SetObjectValues(hashtable, ParameterSheet.columnsAndIndices);
                    _parameters.Add(sheetRow);
                }

            if (LabelSheet != null)
                foreach (Hashtable hashtable in LabelSheet.Rows)
                {
                    var sheetRow = new SheetRowFbdLabel();
                    sheetRow.SetObjectValues(hashtable, LabelSheet.columnsAndIndices);
                    Labels.Add(sheetRow);
                }

           
            if (H1LinksSheet !=null)
            {
                foreach(Hashtable h1linkSheet in H1LinksSheet.Rows)
                {
                    var h1LinkRow = new SheetRowH1_ItemSheetrow();
                    h1LinkRow.SetObjectValues(h1linkSheet, H1LinksSheet.columnsAndIndices);
                    H1LinkSheetRows.Add(h1LinkRow);
                }
            }
            AutoSavedProject = false;
            if (RowsCount > 500)
            {                
                var msgRes =ProjectImportFromExcel.ExcelProgressManager.ShowMessageBox("Due to large number of Importing Blocks, PCE has to autosave during the import parameters, Please ensure that you have backed up your project before \"Import Operation\". Are you sure you want to continue with AutoSave?",
                                                "AutoSave Confirmation", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
                if (msgRes == DialogResult.Yes)                    
                                        AutoSavedProject = true;
                                    else return false;                
            }
            return res;
        }

        private static TwoProgressBarManager GetProgressManager()
        {
            var progress = new TwoProgressBarManager();
            progress.FrmProgressBar.Show(Main.Migrate.MainManager.MainPage);
            progress.FrmProgressBar.Text = "Import/Export Progress";
            //progress.SetMainProgress(progressCount);
            progress.MainValue = 0;
            return progress;
        }

        public static void SetProgressManagerToNull()
        {
            if (_excelProgressManager != null)
                _excelProgressManager.Close();
            _excelProgressManager = null;
        }

        private static TwoProgressBarManager _excelProgressManager;
        public static TwoProgressBarManager ExcelProgressManager
        {
            get
            {
                if (_excelProgressManager == null)
                {
                    _excelProgressManager = new TwoProgressBarManager();
                    _excelProgressManager.GetProgressInstanceAndShowIt("Import/Export Progress");
                     //_excelProgressManager = GetProgressManager();
                }
                return _excelProgressManager;
            }
        }

        static bool topLevelState;
        static bool frmDownloadVisibility;

        internal static void HideDownloadProgressForm()
        {

            if (ExcelProgressManager != null)
                ExcelProgressManager.HideProgressForm();
        }

        internal static void RestoreDownloadProgressForm()
        {
            if (ExcelProgressManager != null)
            {
                ExcelProgressManager.RestoreProgressForm();
            }
        }
    }
}
