using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.Versioning;

namespace DXS.PCE.ProjectExplorer.ExcelImportExport.ExcelImportExportData
{
    public class SheetRowFbdLabel: ExcelSheetRow
    {
           #region Fields

        private int _localId;
        private string _label ="";        
        private string _controlStrategyName="";
        private float _locationX;
        private float _locationY;
        private float _fontSize;
        private string _font = "";
        private string _fontColor = "";

        #endregion

        #region Properties

        public FBDLabel FbdLabel { get; private set; }

        [ExcelImportExport("1")]
        public int LocalId
        {
            get
            {
                if (FbdLabel != null)
                    _localId = FbdLabel.LocalId;
                return _localId;
            }
            set { _localId = value; }

        }

        [ExcelImportExport("2")]
        public string Label
        {
            get
            {
                if (FbdLabel != null)
                    _label = FbdLabel.Label;
                return _label;
            }
            set { _label = value; }
        }    

       

        [ExcelImportExport("4")]
        public float LocationX
        {
            get
            {
                if (FbdLabel != null)
                    _locationX = FbdLabel.Location.X;
                return _locationX;
            }
            set { _locationX = value; }
        }

        [ExcelImportExport("5")]
        public float LocationY
        {
            get
            {
                if (FbdLabel != null)
                    _locationY = FbdLabel.Location.Y;
                return _locationY;
            }
            set { _locationY = value; }
        }

        [ExcelImportExport("6")]
        public float FontSize
        {
            get
            {
                if (FbdLabel != null)
                    _fontSize = FbdLabel.FontSize;
                return _fontSize;
            }
            set { _fontSize = value; }
        }
        
        [ExcelImportExport("7")]
        public string Font
        {
            get
            {
                if (FbdLabel != null)
                    _font = FbdLabel.Font.Name;
                return _font;
            }
            set { _font = value; }
        }

        [ExcelImportExport("8")]
        public string FontColor
        {
            get
            {
                if (FbdLabel != null)
                    _fontColor = FbdLabel.FontColor.ToArgb().ToString();
                return _fontColor;
            }
            set { _fontColor = value; }
        }

        #endregion

        public SheetRowFbdLabel()
        {
        }

        public SheetRowFbdLabel(FBDLabel fbdLabel)
        {
            FbdLabel = fbdLabel;
        }


        public override bool IsValidRow(out string errorMessage, int sheetRowIndex)
        {
            var res = base.IsValidRow(out errorMessage, sheetRowIndex);
            //if (string.IsNullOrEmpty(Label))
            //{
            //    errorMessage = string.Format("Label is null in row '{0}' in Labels sheet", sheetRowIndex);
            //    return false;
            //}          
            return res;
        }


    }
}
