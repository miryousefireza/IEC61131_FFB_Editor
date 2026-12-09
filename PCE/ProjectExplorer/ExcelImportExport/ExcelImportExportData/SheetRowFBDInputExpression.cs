using System;
using System.Drawing;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.Versioning;

namespace DXS.PCE.ProjectExplorer.ExcelImportExport.ExcelImportExportData
{
    public class SheetRowFBDInputExpression : ExcelSheetRow
    {
        #region Fields

        private int _localId;
        private string _expression="";
        private float _locationX;
        private float _locationY;
        //private string _font="";
        //private string _color1="";
        //private string _color2="";
        private string _controlStrategyName="";
        private string _blockControlStrategyName="";
        private string _isConstantExpression = "";

        #endregion

        #region Properties

        public FBDInputExpression FbdInputExpression { get; private set; }

        [ExcelImportExport("1")]
        public int LocalId
        {
            get
            {
                if (FbdInputExpression != null)
                    _localId = FbdInputExpression.LocalId;
                return _localId;
            }
            set { _localId = value; }
        }

        [ExcelImportExport("2")]
        public string Expression
        {
            get
            {
                if (FbdInputExpression != null)
                    _expression = FbdInputExpression.Expression;
                return _expression;
            }
            set { _expression = value; }
        }

        [ExcelImportExport("3")]
        public float LocationX
        {
            get
            {
                if (FbdInputExpression != null)
                    _locationX = FbdInputExpression.Location.X;
                return _locationX;
            }
            set { _locationX = value; }
        }

        [ExcelImportExport("4")]
        public float LocationY
        {
            get
            {
                if (FbdInputExpression != null)
                    _locationY = FbdInputExpression.Location.Y;
                return _locationY;
            }
            set { _locationY = value; }
        }

        
       

        [ExcelImportExport("7")]
        public string IsConstantExpression 
        {
            get
            {
                if (FbdInputExpression != null)
                {
                    if (FbdInputExpression.ResultExpression is Constant)
                        _isConstantExpression = true.ToString();
                    else
                        _isConstantExpression = false.ToString();
                }

                return _isConstantExpression;
            }
            set { _isConstantExpression = value; }
        }

        #endregion

        public SheetRowFBDInputExpression()
        {
        }

        public SheetRowFBDInputExpression(FBDInputExpression fbdInputExpression)
        {
            FbdInputExpression = fbdInputExpression;
           
        }

       

        public override bool IsValidRow(out string errorMessage, int sheetRowIndex)
        {
            var res = base.IsValidRow(out errorMessage, sheetRowIndex);
            return false;

        }

    }
}
