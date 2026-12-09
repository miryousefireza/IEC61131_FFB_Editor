using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.Versioning;

namespace DXS.PCE.ProjectExplorer.ExcelImportExport.ExcelImportExportData
{
    public class SheetRowFbdFunctionBlock : ExcelSheetRow
    {

        #region Fields

        private int _localId;
        private string _blockTag="";
        private string _type="";
        private string _controlStrategyName="";
        private string _deployedOnDevice="";
        private string _manIdDevId="";
        private uint _dDItemID;
        private float _locationX;
        private float _locationY;
        private int _multiplicity;
        private string _font="";
        private string _color1="";
        private string _color2="";

        #endregion

        #region Properties

        public FbdFunctionBlock FbdFunctionBlock { get; private set; }

        [ExcelImportExport("1")]
        public int LocalId
        {
            get
            {
                if (FbdFunctionBlock != null)
                    _localId = FbdFunctionBlock.LocalId;
                return _localId;
            }
            set { _localId = value; }

        }

        [ExcelImportExport("2")]
        public string BlockTag
        {
            get
            {
                if (FbdFunctionBlock != null)
                    _blockTag = FbdFunctionBlock.BlockTag;
                return _blockTag;
            }
            set { _blockTag = value; }
        }

        [ExcelImportExport("3")]
        public string Type
        {
            get
            {
                if (FbdFunctionBlock != null)
                    _type = FbdFunctionBlock.TypeName;
                return _type;
            }
            set { _type = value; }
        }

       


        [ExcelImportExport("6")]
        public string ManIdDevId
        {
            get
            {
                if (FbdFunctionBlock != null)
                    _manIdDevId = FbdFunctionBlock.ManIdDevId;
                return _manIdDevId;
            }
            set { _manIdDevId = value; }
        }

        [ExcelImportExport("7")]
        public uint DDItemID
        {
            get
            {
                if (FbdFunctionBlock != null)
                    _dDItemID = FbdFunctionBlock.Pou.DDItemID;
                return _dDItemID;
            }
            set { _dDItemID = value; }
        }

        [ExcelImportExport("8")]
        public float LocationX
        {
            get
            {
                if (FbdFunctionBlock != null)
                    _locationX = FbdFunctionBlock.Location.X;
                return _locationX;
            }
            set { _locationX = value; }
        }

        [ExcelImportExport("9")]
        public float LocationY
        {
            get
            {
                if (FbdFunctionBlock != null)
                    _locationY = FbdFunctionBlock.Location.Y;
                return _locationY;
            }
            set { _locationY = value; }
        }

        [ExcelImportExport("10")]
        public int Multiplicity
        {
            get
            {
                if (FbdFunctionBlock != null)
                    _multiplicity = FbdFunctionBlock.Multiplicity;
                return _multiplicity;
            }
            set { _multiplicity = value; }
        }

        float _pinSpacing = 3;
        [ExcelImportExport("11")]
        public float PinSpacing
        {
            get
            {
                _pinSpacing = 0;
                if (FbdFunctionBlock != null)
                    _pinSpacing = FbdFunctionBlock.PinSpacing;
                return _pinSpacing;
            }
            set { _pinSpacing = value; }
        }

        

        #endregion

        public SheetRowFbdFunctionBlock()
        {
        }

        public SheetRowFbdFunctionBlock(FbdFunctionBlock fbdFunctionBlock)
        {
            FbdFunctionBlock = fbdFunctionBlock;
        }


        public override bool IsValidRow(out string errorMessage, int sheetRowIndex)
        {
            var res = base.IsValidRow(out errorMessage, sheetRowIndex);
            if (string.IsNullOrEmpty(BlockTag))
            {
                errorMessage = string.Format("BlockTag is null in row '{0}' in Function Blocks sheet", sheetRowIndex);
                return false;
            }
            if (DDItemID == 0)
            {
                errorMessage = string.Format("DDItemID is 0 in row '{0}' in Function Blocks sheet", sheetRowIndex);
                return false;
            }
            if (string.IsNullOrEmpty(Type))
            {
                errorMessage = string.Format("Type is null in row '{0}' in Function Blocks sheet", sheetRowIndex);
                return false;
            }
            return res;
        }

    }
}
