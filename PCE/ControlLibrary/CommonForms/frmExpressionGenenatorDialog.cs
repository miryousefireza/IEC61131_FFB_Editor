using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Windows.Forms.Design;
using DXS.PCE.Builder.CodeGenerator;
using DXS.PCE.Builder.Compiler;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;
using DXS.PCE.VariableManagement;
using Enum=System.Enum;

namespace DXS.PCE.ControlLibrary.CommonForms
{
    /// <summary>
    /// struct to handle the caret (L, C) co-ordinates
    /// L = one-based line number of the line containing the caret
    /// C = one-based column number in the line containing the caret
    /// </summary>
    public struct CharPoint
    {
        public static readonly CharPoint Empty;
        private readonly int c;
        private readonly int l;

        static CharPoint()
        {
            Empty = new CharPoint();
        }

        public CharPoint(int l, int c)
        {
            this.l = l;
            this.c = c;
        }

        public int LineNo
        {
            get { return l; }
        }

        public int ColumnNo
        {
            get { return c; }
        }

        public override string ToString()
        {
            return (String.Format("{{L={0}, C={1}}}", l, c));
        }
    }

    public class frmExpressionGenerator : Form
    {
        private readonly bool isInputExpression;
        private readonly bool isOutputExpression;
        public IWindowsFormsEditorService _wfes;
        private ComboBox cbClass;
        private IContainer components;
        private VariableManager containerVariableManager;
        private List<DataType> desiredTypes;
        private bool editStarted;
        private ExtTextBox eExpression;
        private Expression expressionResult;
        private DataType ExpressionReturnType = TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY];
        private Label label1;
        private ListBox lbFunctions;
        private Label lblColumn;
        private Label lblExpression;
        private Label lblLine;
        private Label lblStatus;
        private ListBox lbVariables;
        private TabControl pcSymbols;
        private TabPage tabPage1;
        private Panel pnlExprButtons;
        public Button bEqual;
        public Button bOpenParanthesis;
        public Button bPlus;
        private Panel pnlTypeFilter;
        public ComboBox cbType;
        public Label lType;
        private CheckBox chkViewAllVariables;
        private TabPage tabPage2;
        private CheckBox chkFunctionVariables ;

        private VariableClass fbInstanceInternalVarsClass;
        private VariableClass FbInstanceInternalVarsClass
        {
            get
            {
                var res = fbInstanceInternalVarsClass;
                if (chkFunctionVariables.Checked)
                    res |= VariableClass.Function;
                return res;
            }
            set
            {
                fbInstanceInternalVarsClass = value;
            }
        }

        public frmExpressionGenerator()
        {
            InitializeComponent();
        }

        public frmExpressionGenerator(bool DropDownEnable)
        {
            if (DropDownEnable)
            {
                InitializeComponent();
                TopLevel = false;
                ControlBox = false;
                FormBorderStyle = FormBorderStyle.None;
                MinimizeBox = false;
                MaximizeBox = false;
                ShowInTaskbar = false;
            }
            else
                InitializeComponent();
        }

        public string ExpressionText
        {
            get { return GetExpressionText(); }
        }

        public BlockDepository BlockDepository
        {
            get
            {
                if (containerVariableManager == null)
                    return null;
                return BlockDepository.Instance;
            }
        }

        public List<DataType> DesiredTypes
        {
            get { return desiredTypes; }
            set { desiredTypes = value; }
        }

        public DataType OutType
        {
            get { return ExpressionReturnType; }
        }

        public VariableManager VariableManager
        {
            get { return containerVariableManager; }
        }

        public Expression ExpressionResult
        {
            get { return expressionResult; }
            set { expressionResult = value; }
        }

        #region Controls

        public Button bAnd;
        public Button bCancel;
        public Button bCloseParanthesis;
        public Button bDivide;
        public Button bExponent;
        public Button bGreater;
        public Button bGreaterEqual;
        public Button bLess;
        public Button bLessEqual;
        public Button bMinus;
        public Button bMod;
        public Button bMultiply;
        public Button bNot;
        public Button bNotEqual;
        public Button bOK;
        public Button bOr;
        public Button bXor;
        public Label lClass;
        public TabControl tcSymbols;
        public TabPage tpFunctions;
        public TabPage tpVariables;

        #endregion

        public void UpdateComponentsEnable(bool bEnable)
        {
            //    cbType.Enabled = bEnable;
            //pcSymbols.Enabled = bEnable;
            pnlTypeFilter.Enabled = bEnable;
            pnlExprButtons.Enabled = bEnable;
        }
        public bool ConfigExpression(
                                    string formCaption, DataType desiredType,
                                     VariableManager containerVM,
                                     bool isReadableExpression,
                                     bool isWritableExpression,
                                     ref string expression, out DataType returnType)
        {
            return ConfigExpression(false, formCaption, desiredType,
                                     containerVM,
                                     isReadableExpression,
                                     isWritableExpression,
                                     ref expression, out returnType)
            ;
        }
        public bool ConfigExpression(bool forControlStrategy, string formCaption, DataType desiredType,
                                     VariableManager containerVM,
                                     bool isReadableExpression,
                                     bool isWritableExpression,
                                     ref string expression, out DataType returnType)
        {
            UpdateComponentsEnable(true);
            List<DataType> desiredTypes;
            desiredTypes = new List<DataType>();
            desiredTypes.Add(desiredType);
            return ConfigExpression(formCaption, desiredTypes,
                                    containerVM,
                                    isReadableExpression,
                                    isWritableExpression,
                                    ref expression, out returnType);
        }

        public bool ConfigExpression(string formCaption, List<DataType> pdesiredTypes,
                                     VariableManager containerVM,
                                     bool isReadableExpression,
                                     bool isWritableExpression,
                                     ref string expression, out DataType returnType)
        {
            var vc = VariableClass.Input | VariableClass.Output | VariableClass.Local | VariableClass.ImplicitLocal;
            return ConfigExpression(formCaption, pdesiredTypes,
                                    vc,
                                    containerVM,
                                    isReadableExpression,
                                    isWritableExpression,
                                    ref expression, out returnType);
        }
        void FillAvailableVariables()
        {
            FillAvailableVariables(DesiredTypes, FbInstanceInternalVarsClass);
        }
        public bool ConfigExpression(string formCaption, List<DataType> pdesiredTypes,
            VariableClass fbInternalVarVC,
                                     VariableManager containerVM,
                                     bool isReadableExpression,
                                     bool isWritableExpression,
                                     ref string expression, out DataType returnType)
        {
            try
            {
                FbInstanceInternalVarsClass = fbInternalVarVC;
                DesiredTypes = pdesiredTypes;
                if (desiredTypes == null)
                    throw new ArgumentNullException("desiredTypes");
                containerVariableManager = containerVM;
                editStarted = false;
                Text = formCaption;
                eExpression.Text = expression;
                lblExpression.Text = "Expression: (Expected Type: " + desiredTypes + ")";
                lbFunctions.Items.Clear();
                foreach (PouBase function in BlockDepository.FunctionDepository.Functions)
                {
                    lbFunctions.Items.Add(function.DisplayName);
                }
                lbFunctions.SelectedIndex = 0;
                FillAvailableVariables();
                if (lbVariables.Items.Count > 0)
                    lbVariables.SelectedIndex = 0;
                if (cbClass.Items.Count > 0)
                    cbClass.SelectedIndex = 0;
                cbClass.Text = cbClass.Items[0].ToString();
                cbType.SelectedIndex = 0;
                lblExpression.Text = "Expression (Expected Type(s): " + desiredTypes[0].DisplayName;
                foreach (DataType dataType in desiredTypes)
                {
                    if (desiredTypes.IndexOf(dataType) == 0)
                        continue;
                    lblExpression.Text += ", " + dataType.DisplayName;
                }
                lblExpression.Text += ") :";

                EventArgs e = null;
                eExpressionChange(expression, e);
                cbClass.Select(0, 0);
                AddVariablesAccordingToSelectedVarClass();
                eExpression.SelectAll();
                editStarted = true;
                ShowDialog();
                if (DialogResult == DialogResult.OK)
                {
                    expression = eExpression.Text.Trim();
                    returnType = ExpressionReturnType;
                    return DialogResult == DialogResult.OK;
                }
                returnType = TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY];
                return DialogResult == DialogResult.OK;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            expression = "";
            returnType = null;
            return false;
        }

        private void FillAvailableVariables(IEnumerable<DataType> pdesiredTypes)
        {
            var vc = VariableClass.Input | VariableClass.Output;
            if (chkFunctionVariables.Checked)
                vc |= VariableClass.Function;
            FillAvailableVariables(pdesiredTypes, vc);
        }
        private void FillAvailableVariables(IEnumerable<DataType> pdesiredTypes, VariableClass fbInstanceInternalVarsClass)
        {
            lbVariables.Items.Clear();
            List<string> sr;
            fbInstanceInternalVarsClass |= VariableClass.Function;
            var variables = GetAvailableVariables(pdesiredTypes, fbInstanceInternalVarsClass);
            lbVariables.Items.AddRange(variables.ToArray());
        }

        private List<string> GetAvailableVariables(IEnumerable<DataType> desiredTypes)
        {
            var vc = VariableClass.Input | VariableClass.Output;
            return GetAvailableVariables(desiredTypes, vc);
        }
        private List<string> GetAvailableVariables(IEnumerable<DataType> desiredTypes, VariableClass fbInstanceInternalVarsClass)
        {
            VariableClass vc;
            var types = new List<string>();
            if (isInputExpression && isOutputExpression)
                vc = Constants.vcAll;
            else vc = !isOutputExpression ? Constants.vcReadable : Constants.vcWritable;

            var desTypes = from dt in desiredTypes select dt.Name;
            types.AddRange(desTypes);
            var res = VariableManager.GetVariabless(vc, types, 1, fbInstanceInternalVarsClass);
            return res;
        }

        private void FormActivate(Object Sender, EventArgs _e1)
        {
        }

        private void lbVariablesDblClick(Object Sender, EventArgs _e1)
        {
            AddToExpressionText();
        }

        private void AddToExpressionText()
        {
            int SavedSelStart;
            SavedSelStart = eExpression.SelectionStart;
            eExpression.SelectedText = lbVariables.Items[lbVariables.SelectedIndex].ToString();
            eExpression.Focus();
            eExpression.SelectionStart = SavedSelStart + lbVariables.Items[lbVariables.SelectedIndex].ToString().Length;
        }

        private void lbFunctionsDblClick(Object Sender, EventArgs _e1)
        {
            eExpression.Text = eExpression.Text + lbFunctions.Items[lbFunctions.SelectedIndex] + '(';
        }

        //private void PutAtTree(TreeNodeCollection ANodes, TToken AToken)
        //{
        //    int i = 0;
        //    TreeNode CurrentNode = null;
        //    string TmpText = null;
        //    if (ANodes == null)
        //    {
        //        TreeView1.Nodes.Clear();
        //    }
        //    TmpText = "Kind=" + GeneralFunctions.KindName(AToken.Kind);
        //    if (AToken.Text != "")
        //    {
        //        TmpText = TmpText + "  Text=" + '\'' + AToken.Text + '\'';
        //    }
        //    if (AToken.StorageType != "")
        //    {
        //        TmpText = TmpText + "  Type=" + AToken.StorageType;
        //    }
        //    CurrentNode = ANodes.Add(TmpText);
        //    for (i = 0; i <= AToken.Elements.Count - 1; i ++)
        //    {
        //        PutAtTree(CurrentNode.Nodes, AToken.getElement(i));
        //    }
        //}

        private void bOKClick(Object Sender, EventArgs _e1)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void cbClassChange(Object Sender, EventArgs _e1)
        {
            if (!editStarted)
                return;
            AddVariablesAccordingToSelectedVarClass();
        }

        private void AddVariablesAccordingToSelectedVarClass()
        {
            lbVariables.Items.Clear();

            VariableClass vc = Constants.vcAll;
            if (cbClass.SelectedIndex > 0)
                vc = (VariableClass)Enum.Parse(typeof(VariableClass), cbClass.Text);
            if (lbVariables.SelectedIndex == 0)
                vc = Constants.vcAll;

            if (chkFunctionVariables.Checked)
                vc |= VariableClass.Function;
            else
                vc -= VariableClass.Function;
            lbVariables.BeginUpdate();
            var ls = new List<string>() { "ANY" };

            var d = new List<string>();
            foreach (var dt in desiredTypes)
                d.Add(dt.Name);
            lbVariables.Items.AddRange(containerVariableManager.GetVariabless(vc, d/*ls*/, 1, FbInstanceInternalVarsClass).ToArray());
            lbVariables.EndUpdate();
            for (int i = 0; i <= VariableManager.Count - 1; i++)
            {
            }
            if (lbVariables.Items.Count > 0)
                lbVariables.SelectedIndex = 0;
        }

        public bool IsTypeOk(Expression e)
        {
            foreach (DataType type in desiredTypes)
            {
                if (IsTypeOk(e, type))
                    return true;
            }
            return false;
        }

        public bool IsTypeOk(Expression e, DataType desiredDataType)
        {
            bool typeOk;
            if (e.getResultType().BaseType is LiteralVirtualType)
            {
                typeOk = desiredDataType.BaseType.IsDataTypeOf(e.ToString());
            }
            else
                typeOk = TypeManager.Instance.IsTypeCompatible(ExpressionReturnType, desiredDataType);
            return typeOk;
        }

        private void eExpressionChange(Object Sender, EventArgs _e1)
        {
            try
            {
                string TmpString = null;
                if (eExpression.SelectionStart > 0)
                {
                    int i;
                    for (i = 1; i <= eExpression.SelectionStart; i++)
                    {
                        TmpString = eExpression.Text.Substring(eExpression.SelectionStart - i + 1 - 1, i);
                        if (!VariableManager.Compiler.Test(TmpString, TKind._identifier))
                        {
                            TmpString.Remove(0, 1);
                            break;
                        }
                    }
                    if (TmpString != "")
                    {
                        if (lbVariables.Items.Count > 0)
                        {
                            if (TmpString != null)
                                if (
                                    lbVariables.Items[lbVariables.SelectedIndex].ToString().ToUpper().IndexOf(
                                        TmpString.ToUpper()) != 1)
                                {
                                    for (i = 0; i <= lbVariables.Items.Count - 1; i++)
                                    {
                                        if (lbVariables.Items[i].ToString().ToUpper().IndexOf(TmpString.ToUpper()) == 1)
                                        {
                                            lbVariables.SelectedIndex = i;
                                            break;
                                        }
                                    }
                                }
                        }
                        if (lbFunctions.Items.Count > 0)
                        {
                            if (TmpString != null)
                                if (
                                    lbFunctions.Items[lbFunctions.SelectedIndex].ToString().ToUpper().IndexOf(
                                        TmpString.ToUpper()) != 1)
                                {
                                    for (i = 0; i <= lbFunctions.Items.Count - 1; i++)
                                    {
                                        if (lbFunctions.Items[i].ToString().ToUpper().IndexOf(TmpString.ToUpper()) == 1)
                                        {
                                            lbFunctions.SelectedIndex = i;
                                            break;
                                        }
                                    }
                                }
                        }
                    }
                }
                Expression e = null;
                string parserMessage;
                /*ke910821 BlockDepository.Instance.ExpressionParser.VariableManager */
                var vm =
containerVariableManager.Clone(); // ke 860628

                CodeGenerator.ShouldCancelBuildThread = false;
                if (!string.IsNullOrEmpty(eExpression.Text) &&
                    BlockDepository.Instance.ExpressionParser.ParseExpression(e, vm, eExpression.Text, out parserMessage, out e))
                {
                    if (!string.Equals(e.GetCode(0).Trim(), eExpression.Text, StringComparison.CurrentCulture) &&
                        string.Equals(e.GetCode(0).Trim(), eExpression.Text, StringComparison.CurrentCultureIgnoreCase))
                    {
                        var err = "Expression Casing is not correct, Correct expression is: \"" + e.GetCode(0).Trim() + "\": Auto-Correct Expression?";

                        var dlgRes = DialogManager.ShowQuestion3Button(err, "AutoCorrect Confirmation", MessageBoxDefaultButton.Button1);
                        if (dlgRes == System.Windows.Forms.DialogResult.Yes ||
                            dlgRes == System.Windows.Forms.DialogResult.OK)
                        {
                            eExpression.Text = e.GetCode(0).Trim();
                        }
                        else
                        {
                            HandleExpressionOK(e);
            //                TmpString = HandleExpressionNotOk(TmpString);
                        }
                    }
                    else
                    HandleExpressionOK(e);
                }
                else
                    TmpString = HandleExpressionNotOk(TmpString);
            }
            catch (Exception e)
            {
                DialogManager.ShowError(e.Message);
                MainManager.WriteError(e);
            }
        }

        private string HandleExpressionNotOk(string TmpString)
        {
            bOK.Enabled = false;
            eExpression.ForeColor = Color.Red;
            if (VariableManager.Compiler.ErrorCode == TErrorCode.NO_ERROR)
            {
                lblStatus.Text = "";
            }
            else
            {
                lblStatus.Text = "  " + VariableManager.Compiler.ErrorMessage;
                lblStatus.Text = lblStatus.Text + " at (";
                TmpString = eExpression.LineNo.ToString() + ':' + eExpression.ColumnNo;
                lblStatus.Text = lblStatus.Text + TmpString + ')';
            }
            return TmpString;
        }

        private void HandleExpressionOK(Expression e)
        {
            if (VariableManager.Compiler.Token != null)
                ExpressionReturnType =
                    TypeManager.Instance.GetDataType(VariableManager.Compiler.Token.StorageType);
            //DataType desiredDataType = desiredTypes;
            if (e != null)
            {
                expressionResult = e;
                if (e.getResultType().BaseType is LiteralVirtualType)
                {
                    //             LiteralValue lv = new LiteralValue(e.ToString());
                }
                ExpressionReturnType = e.getResultType();
            }
            bool typeOk = false;
            if (!string.IsNullOrEmpty(e.Cast) && TypeManager.Instance.GetDataType(e.Cast) == null)
            {
                lblStatus.Text = "Error: Cast Type \"" + e.Cast + "\" invalid ";
            }
            else
            {
                lblStatus.Text = "  Result type: " + OutType;
                VariableManager.Compiler.Token = null;
                if (e != null)
                    typeOk = IsTypeOk(e);
            }
            //else
            //{
            //    typeOk = TypeManager.Instance.IsTypeCompatible(OutType, DesiredTypes);
            //}

            if (typeOk)
            {
                eExpression.ForeColor = Color.Black;
                bOK.Enabled = true;
            }
            else
            {
                eExpression.ForeColor = Color.Red;
                bOK.Enabled = false;
            }
        }


        private void RefreshPositionLabels()
        {
            CharPoint pt = eExpression.GetCaretLCPosition;
            int LineNo = pt.LineNo;
            int ColNo = pt.ColumnNo;

            lblLine.Text = " Row:" + (LineNo);
            //			TmpString = ;
            lblColumn.Text = " Col:" + ColNo;
        }

        private void cbTypeChange(Object Sender, EventArgs _e1)
        {
            if (!editStarted)
                return;

            string strType;
            int i;
            strType = cbType.Text.Trim();
            lbVariables.Items.Clear();
            EventArgs e = null;
            cbClassChange(this, e);
            i = 0;
            while (i < lbVariables.Items.Count)
            {
                VariableBase var = VariableManager.getVariableByName(lbVariables.Items[i].ToString());
                if (var != null && TypeManager.Instance.IsSubType(var.TypeName, strType))
                {
                    i++;
                }
                else
                {
                    lbVariables.Items.RemoveAt(i);
                }
            }
            lbFunctions.Items.Clear();
            var functionProperties = from func in BlockDepository.FunctionDepository.Functions
                                     where (TypeManager.Instance.IsSubType(func.OutputType, strType))
                                     select func.DisplayName;

            lbFunctions.Items.AddRange(functionProperties.ToArray());
            //foreach (PouBase functionProperty in BlockDepository.FunctionDepository.Functions)
            //{
            //    if (TypeManager.Instance.IsSubType(functionProperty.OutputType, strType))
            //    {
            //        lbFunctions.Items.Add(functionProperty.DisplayName);
            //    }
            //}
            if (lbFunctions.Items.Count > 0)
                lbFunctions.SelectedIndex = 0;
            if (lbVariables.Items.Count > 0)
                lbVariables.SelectedIndex = 0;
        }

        private void OperatorButtonClick(Object Sender, EventArgs _e1)
        {
            int SavedSelStart;
            SavedSelStart = eExpression.SelectionStart;
            eExpression.SelectedText = ((Button)(Sender)).Text;
            eExpression.Focus();
            eExpression.SelectionStart = SavedSelStart + ((Button)(Sender)).Text.Length;
        }

        private string GetExpressionText()
        {
            string result;
            result = eExpression.Text;
            while (result.IndexOf('\r') != 0)
            {
                try
                {
                    result = result.Substring(0, result.IndexOf('\r')) + ' ' +
                             result.Substring(result.IndexOf('\r'), result.Length - result.IndexOf('\r') - 1);
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
            while (result.IndexOf('\n') != 0)
            {
                result.Remove(result.IndexOf('\n'), 1);
            }
            return result;
        }

        private void TdlgExpressionGenerator_Closed(object sender, EventArgs e)
        {
            if (_wfes != null)
                _wfes.CloseDropDown();
        }


        private void eExpression_KeyUp(object sender, KeyEventArgs e)
        {
            RefreshPositionLabels();
        }

        private void eExpression_KeyDown(object sender, KeyEventArgs e)
        {
            RefreshPositionLabels();
        }

        private void eExpression_KeyPress(object sender, KeyPressEventArgs e)
        {
            RefreshPositionLabels();
        }

        private void eExpression_MouseDown(object sender, MouseEventArgs e)
        {
            RefreshPositionLabels();
        }

        private void eExpression_MouseUp(object sender, MouseEventArgs e)
        {
            RefreshPositionLabels();
        }


        private void lbVariables_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                AddToExpressionText();
                bOK.Focus();
            }
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmExpressionGenerator));
            this.lblExpression = new System.Windows.Forms.Label();
            this.pcSymbols = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.cbClass = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lbVariables = new System.Windows.Forms.ListBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.lbFunctions = new System.Windows.Forms.ListBox();
            this.tpVariables = new System.Windows.Forms.TabPage();
            this.lClass = new System.Windows.Forms.Label();
            this.tpFunctions = new System.Windows.Forms.TabPage();
            this.bOK = new System.Windows.Forms.Button();
            this.bCancel = new System.Windows.Forms.Button();
            this.bNot = new System.Windows.Forms.Button();
            this.bAnd = new System.Windows.Forms.Button();
            this.bXor = new System.Windows.Forms.Button();
            this.bOr = new System.Windows.Forms.Button();
            this.bLessEqual = new System.Windows.Forms.Button();
            this.bLess = new System.Windows.Forms.Button();
            this.bNotEqual = new System.Windows.Forms.Button();
            this.bMultiply = new System.Windows.Forms.Button();
            this.bExponent = new System.Windows.Forms.Button();
            this.bCloseParanthesis = new System.Windows.Forms.Button();
            this.bGreaterEqual = new System.Windows.Forms.Button();
            this.bGreater = new System.Windows.Forms.Button();
            this.bMinus = new System.Windows.Forms.Button();
            this.bMod = new System.Windows.Forms.Button();
            this.bDivide = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblLine = new System.Windows.Forms.Label();
            this.lblColumn = new System.Windows.Forms.Label();
            this.pnlExprButtons = new System.Windows.Forms.Panel();
            this.bEqual = new System.Windows.Forms.Button();
            this.bOpenParanthesis = new System.Windows.Forms.Button();
            this.bPlus = new System.Windows.Forms.Button();
            this.pnlTypeFilter = new System.Windows.Forms.Panel();
            this.cbType = new System.Windows.Forms.ComboBox();
            this.lType = new System.Windows.Forms.Label();
            this.chkFunctionVariables = new System.Windows.Forms.CheckBox();
            this.chkViewAllVariables = new System.Windows.Forms.CheckBox();
            this.eExpression = new DXS.PCE.ControlLibrary.CommonForms.ExtTextBox();
            this.pcSymbols.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tpVariables.SuspendLayout();
            this.pnlExprButtons.SuspendLayout();
            this.pnlTypeFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblExpression
            // 
            this.lblExpression.Location = new System.Drawing.Point(8, 2);
            this.lblExpression.Name = "lblExpression";
            this.lblExpression.Size = new System.Drawing.Size(320, 13);
            this.lblExpression.TabIndex = 0;
            this.lblExpression.Text = "Expression :";
            // 
            // pcSymbols
            // 
            this.pcSymbols.Controls.Add(this.tabPage1);
            this.pcSymbols.Controls.Add(this.tabPage2);
            this.pcSymbols.Location = new System.Drawing.Point(144, 112);
            this.pcSymbols.Name = "pcSymbols";
            this.pcSymbols.SelectedIndex = 0;
            this.pcSymbols.Size = new System.Drawing.Size(223, 216);
            this.pcSymbols.TabIndex = 6;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.cbClass);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.lbVariables);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Size = new System.Drawing.Size(215, 190);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Variables";
            // 
            // cbClass
            // 
            this.cbClass.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbClass.Items.AddRange(new object[] {
            "<All types>",
            "Input",
            "Output",
            "Local",
            "Function",
            "FunctionBock",
            "ImplicitLocal"});
            this.cbClass.Location = new System.Drawing.Point(49, 164);
            this.cbClass.Name = "cbClass";
            this.cbClass.Size = new System.Drawing.Size(144, 21);
            this.cbClass.TabIndex = 2;
            this.cbClass.SelectedValueChanged += new System.EventHandler(this.cbClassChange);
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(7, 168);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Class: ";
            // 
            // lbVariables
            // 
            this.lbVariables.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbVariables.HorizontalScrollbar = true;
            this.lbVariables.Location = new System.Drawing.Point(0, 0);
            this.lbVariables.Name = "lbVariables";
            this.lbVariables.Size = new System.Drawing.Size(210, 134);
            this.lbVariables.TabIndex = 0;
            this.lbVariables.DoubleClick += new System.EventHandler(this.lbVariablesDblClick);
            this.lbVariables.KeyDown += new System.Windows.Forms.KeyEventHandler(this.lbVariables_KeyDown);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.lbFunctions);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Size = new System.Drawing.Size(215, 190);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Functions";
            // 
            // lbFunctions
            // 
            this.lbFunctions.Location = new System.Drawing.Point(0, 0);
            this.lbFunctions.Name = "lbFunctions";
            this.lbFunctions.Size = new System.Drawing.Size(210, 173);
            this.lbFunctions.TabIndex = 0;
            this.lbFunctions.DoubleClick += new System.EventHandler(this.lbFunctionsDblClick);
            // 
            // tpVariables
            // 
            this.tpVariables.Controls.Add(this.lClass);
            this.tpVariables.Location = new System.Drawing.Point(0, 0);
            this.tpVariables.Name = "tpVariables";
            this.tpVariables.Size = new System.Drawing.Size(200, 100);
            this.tpVariables.TabIndex = 0;
            // 
            // lClass
            // 
            this.lClass.Location = new System.Drawing.Point(4, 153);
            this.lClass.Name = "lClass";
            this.lClass.Size = new System.Drawing.Size(31, 13);
            this.lClass.TabIndex = 0;
            this.lClass.Text = "Class :";
            // 
            // tpFunctions
            // 
            this.tpFunctions.Location = new System.Drawing.Point(0, 0);
            this.tpFunctions.Name = "tpFunctions";
            this.tpFunctions.Size = new System.Drawing.Size(200, 100);
            this.tpFunctions.TabIndex = 0;
            // 
            // bOK
            // 
            this.bOK.BackColor = System.Drawing.SystemColors.Control;
            this.bOK.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.bOK.Enabled = false;
            this.bOK.Location = new System.Drawing.Point(192, 377);
            this.bOK.Name = "bOK";
            this.bOK.Size = new System.Drawing.Size(81, 25);
            this.bOK.TabIndex = 1;
            this.bOK.Text = "OK";
            this.bOK.UseVisualStyleBackColor = false;
            this.bOK.Click += new System.EventHandler(this.bOKClick);
            // 
            // bCancel
            // 
            this.bCancel.BackColor = System.Drawing.SystemColors.Control;
            this.bCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.bCancel.Location = new System.Drawing.Point(279, 377);
            this.bCancel.Name = "bCancel";
            this.bCancel.Size = new System.Drawing.Size(81, 25);
            this.bCancel.TabIndex = 2;
            this.bCancel.Text = "Cancel";
            this.bCancel.UseVisualStyleBackColor = false;
            // 
            // bNot
            // 
            this.bNot.BackColor = System.Drawing.SystemColors.Control;
            this.bNot.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.bNot.Location = new System.Drawing.Point(5, 75);
            this.bNot.Name = "bNot";
            this.bNot.Size = new System.Drawing.Size(39, 28);
            this.bNot.TabIndex = 7;
            this.bNot.Text = "NOT";
            this.bNot.UseVisualStyleBackColor = false;
            this.bNot.Click += new System.EventHandler(this.OperatorButtonClick);
            // 
            // bAnd
            // 
            this.bAnd.BackColor = System.Drawing.SystemColors.Control;
            this.bAnd.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.bAnd.Location = new System.Drawing.Point(5, 111);
            this.bAnd.Name = "bAnd";
            this.bAnd.Size = new System.Drawing.Size(39, 28);
            this.bAnd.TabIndex = 8;
            this.bAnd.Text = "AND";
            this.bAnd.UseVisualStyleBackColor = false;
            this.bAnd.Click += new System.EventHandler(this.OperatorButtonClick);
            // 
            // bXor
            // 
            this.bXor.BackColor = System.Drawing.SystemColors.Control;
            this.bXor.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.bXor.Location = new System.Drawing.Point(5, 147);
            this.bXor.Name = "bXor";
            this.bXor.Size = new System.Drawing.Size(39, 28);
            this.bXor.TabIndex = 9;
            this.bXor.Text = "XOR";
            this.bXor.UseVisualStyleBackColor = false;
            this.bXor.Click += new System.EventHandler(this.OperatorButtonClick);
            // 
            // bOr
            // 
            this.bOr.BackColor = System.Drawing.SystemColors.Control;
            this.bOr.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.bOr.Location = new System.Drawing.Point(5, 183);
            this.bOr.Name = "bOr";
            this.bOr.Size = new System.Drawing.Size(39, 28);
            this.bOr.TabIndex = 10;
            this.bOr.Text = "OR";
            this.bOr.UseVisualStyleBackColor = false;
            this.bOr.Click += new System.EventHandler(this.OperatorButtonClick);
            // 
            // bLessEqual
            // 
            this.bLessEqual.BackColor = System.Drawing.SystemColors.Control;
            this.bLessEqual.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.bLessEqual.Location = new System.Drawing.Point(50, 111);
            this.bLessEqual.Name = "bLessEqual";
            this.bLessEqual.Size = new System.Drawing.Size(39, 28);
            this.bLessEqual.TabIndex = 11;
            this.bLessEqual.Text = "<=";
            this.bLessEqual.UseVisualStyleBackColor = false;
            this.bLessEqual.Click += new System.EventHandler(this.OperatorButtonClick);
            // 
            // bLess
            // 
            this.bLess.BackColor = System.Drawing.SystemColors.Control;
            this.bLess.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.bLess.Location = new System.Drawing.Point(50, 75);
            this.bLess.Name = "bLess";
            this.bLess.Size = new System.Drawing.Size(39, 28);
            this.bLess.TabIndex = 12;
            this.bLess.Text = "<";
            this.bLess.UseVisualStyleBackColor = false;
            this.bLess.Click += new System.EventHandler(this.OperatorButtonClick);
            // 
            // bNotEqual
            // 
            this.bNotEqual.BackColor = System.Drawing.SystemColors.Control;
            this.bNotEqual.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.bNotEqual.Location = new System.Drawing.Point(50, 36);
            this.bNotEqual.Name = "bNotEqual";
            this.bNotEqual.Size = new System.Drawing.Size(39, 28);
            this.bNotEqual.TabIndex = 13;
            this.bNotEqual.Text = "<>";
            this.bNotEqual.UseVisualStyleBackColor = false;
            this.bNotEqual.Click += new System.EventHandler(this.OperatorButtonClick);
            // 
            // bMultiply
            // 
            this.bMultiply.BackColor = System.Drawing.SystemColors.Control;
            this.bMultiply.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.bMultiply.Location = new System.Drawing.Point(95, 75);
            this.bMultiply.Name = "bMultiply";
            this.bMultiply.Size = new System.Drawing.Size(39, 28);
            this.bMultiply.TabIndex = 15;
            this.bMultiply.Text = "*";
            this.bMultiply.UseVisualStyleBackColor = false;
            this.bMultiply.Click += new System.EventHandler(this.OperatorButtonClick);
            // 
            // bExponent
            // 
            this.bExponent.BackColor = System.Drawing.SystemColors.Control;
            this.bExponent.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.bExponent.Location = new System.Drawing.Point(95, 183);
            this.bExponent.Name = "bExponent";
            this.bExponent.Size = new System.Drawing.Size(39, 28);
            this.bExponent.TabIndex = 16;
            this.bExponent.Text = "**";
            this.bExponent.UseVisualStyleBackColor = false;
            this.bExponent.Click += new System.EventHandler(this.OperatorButtonClick);
            // 
            // bCloseParanthesis
            // 
            this.bCloseParanthesis.BackColor = System.Drawing.SystemColors.Control;
            this.bCloseParanthesis.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.bCloseParanthesis.Location = new System.Drawing.Point(5, 36);
            this.bCloseParanthesis.Name = "bCloseParanthesis";
            this.bCloseParanthesis.Size = new System.Drawing.Size(39, 28);
            this.bCloseParanthesis.TabIndex = 17;
            this.bCloseParanthesis.Text = ")";
            this.bCloseParanthesis.UseVisualStyleBackColor = false;
            this.bCloseParanthesis.Click += new System.EventHandler(this.OperatorButtonClick);
            // 
            // bGreaterEqual
            // 
            this.bGreaterEqual.BackColor = System.Drawing.SystemColors.Control;
            this.bGreaterEqual.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.bGreaterEqual.Location = new System.Drawing.Point(50, 183);
            this.bGreaterEqual.Name = "bGreaterEqual";
            this.bGreaterEqual.Size = new System.Drawing.Size(39, 28);
            this.bGreaterEqual.TabIndex = 19;
            this.bGreaterEqual.Text = ">=";
            this.bGreaterEqual.UseVisualStyleBackColor = false;
            this.bGreaterEqual.Click += new System.EventHandler(this.OperatorButtonClick);
            // 
            // bGreater
            // 
            this.bGreater.BackColor = System.Drawing.SystemColors.Control;
            this.bGreater.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.bGreater.Location = new System.Drawing.Point(50, 147);
            this.bGreater.Name = "bGreater";
            this.bGreater.Size = new System.Drawing.Size(39, 28);
            this.bGreater.TabIndex = 20;
            this.bGreater.Text = ">";
            this.bGreater.UseVisualStyleBackColor = false;
            this.bGreater.Click += new System.EventHandler(this.OperatorButtonClick);
            // 
            // bMinus
            // 
            this.bMinus.BackColor = System.Drawing.SystemColors.Control;
            this.bMinus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.bMinus.Location = new System.Drawing.Point(95, 36);
            this.bMinus.Name = "bMinus";
            this.bMinus.Size = new System.Drawing.Size(39, 28);
            this.bMinus.TabIndex = 22;
            this.bMinus.Text = "-";
            this.bMinus.UseVisualStyleBackColor = false;
            this.bMinus.Click += new System.EventHandler(this.OperatorButtonClick);
            // 
            // bMod
            // 
            this.bMod.BackColor = System.Drawing.SystemColors.Control;
            this.bMod.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.bMod.Location = new System.Drawing.Point(95, 147);
            this.bMod.Name = "bMod";
            this.bMod.Size = new System.Drawing.Size(39, 28);
            this.bMod.TabIndex = 23;
            this.bMod.Text = "MOD";
            this.bMod.UseVisualStyleBackColor = false;
            this.bMod.Click += new System.EventHandler(this.OperatorButtonClick);
            // 
            // bDivide
            // 
            this.bDivide.BackColor = System.Drawing.SystemColors.Control;
            this.bDivide.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.bDivide.Location = new System.Drawing.Point(95, 111);
            this.bDivide.Name = "bDivide";
            this.bDivide.Size = new System.Drawing.Size(39, 28);
            this.bDivide.TabIndex = 24;
            this.bDivide.Text = "/";
            this.bDivide.UseVisualStyleBackColor = false;
            this.bDivide.Click += new System.EventHandler(this.OperatorButtonClick);
            // 
            // lblStatus
            // 
            this.lblStatus.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblStatus.Location = new System.Drawing.Point(8, 80);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(354, 26);
            this.lblStatus.TabIndex = 27;
            // 
            // lblLine
            // 
            this.lblLine.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblLine.Location = new System.Drawing.Point(280, 27);
            this.lblLine.Name = "lblLine";
            this.lblLine.Size = new System.Drawing.Size(77, 36);
            this.lblLine.TabIndex = 29;
            this.lblLine.Text = "Line";
            this.lblLine.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblLine.Visible = false;
            // 
            // lblColumn
            // 
            this.lblColumn.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblColumn.Location = new System.Drawing.Point(280, 51);
            this.lblColumn.Name = "lblColumn";
            this.lblColumn.Size = new System.Drawing.Size(77, 20);
            this.lblColumn.TabIndex = 30;
            this.lblColumn.Text = "Column";
            this.lblColumn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblColumn.Visible = false;
            // 
            // pnlExprButtons
            // 
            this.pnlExprButtons.Controls.Add(this.bEqual);
            this.pnlExprButtons.Controls.Add(this.bOpenParanthesis);
            this.pnlExprButtons.Controls.Add(this.bPlus);
            this.pnlExprButtons.Controls.Add(this.bNot);
            this.pnlExprButtons.Controls.Add(this.bAnd);
            this.pnlExprButtons.Controls.Add(this.bXor);
            this.pnlExprButtons.Controls.Add(this.bOr);
            this.pnlExprButtons.Controls.Add(this.bLessEqual);
            this.pnlExprButtons.Controls.Add(this.bLess);
            this.pnlExprButtons.Controls.Add(this.bNotEqual);
            this.pnlExprButtons.Controls.Add(this.bMultiply);
            this.pnlExprButtons.Controls.Add(this.bExponent);
            this.pnlExprButtons.Controls.Add(this.bCloseParanthesis);
            this.pnlExprButtons.Controls.Add(this.bGreaterEqual);
            this.pnlExprButtons.Controls.Add(this.bGreater);
            this.pnlExprButtons.Controls.Add(this.bMinus);
            this.pnlExprButtons.Controls.Add(this.bMod);
            this.pnlExprButtons.Controls.Add(this.bDivide);
            this.pnlExprButtons.Location = new System.Drawing.Point(-1, 112);
            this.pnlExprButtons.Name = "pnlExprButtons";
            this.pnlExprButtons.Size = new System.Drawing.Size(137, 211);
            this.pnlExprButtons.TabIndex = 32;
            // 
            // bEqual
            // 
            this.bEqual.BackColor = System.Drawing.SystemColors.Control;
            this.bEqual.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.bEqual.Location = new System.Drawing.Point(50, 2);
            this.bEqual.Name = "bEqual";
            this.bEqual.Size = new System.Drawing.Size(39, 28);
            this.bEqual.TabIndex = 25;
            this.bEqual.Text = "=";
            this.bEqual.UseVisualStyleBackColor = false;
            // 
            // bOpenParanthesis
            // 
            this.bOpenParanthesis.BackColor = System.Drawing.SystemColors.Control;
            this.bOpenParanthesis.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.bOpenParanthesis.Location = new System.Drawing.Point(5, 2);
            this.bOpenParanthesis.Name = "bOpenParanthesis";
            this.bOpenParanthesis.Size = new System.Drawing.Size(39, 28);
            this.bOpenParanthesis.TabIndex = 26;
            this.bOpenParanthesis.Text = "(";
            this.bOpenParanthesis.UseVisualStyleBackColor = false;
            // 
            // bPlus
            // 
            this.bPlus.BackColor = System.Drawing.SystemColors.Control;
            this.bPlus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.bPlus.Location = new System.Drawing.Point(95, 2);
            this.bPlus.Name = "bPlus";
            this.bPlus.Size = new System.Drawing.Size(39, 28);
            this.bPlus.TabIndex = 27;
            this.bPlus.Text = "+";
            this.bPlus.UseVisualStyleBackColor = false;
            // 
            // pnlTypeFilter
            // 
            this.pnlTypeFilter.Controls.Add(this.cbType);
            this.pnlTypeFilter.Controls.Add(this.lType);
            this.pnlTypeFilter.Controls.Add(this.chkFunctionVariables);
            this.pnlTypeFilter.Controls.Add(this.chkViewAllVariables);
            this.pnlTypeFilter.Location = new System.Drawing.Point(27, 328);
            this.pnlTypeFilter.Name = "pnlTypeFilter";
            this.pnlTypeFilter.Size = new System.Drawing.Size(336, 46);
            this.pnlTypeFilter.TabIndex = 33;
            // 
            // cbType
            // 
            this.cbType.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbType.ItemHeight = 13;
            this.cbType.Items.AddRange(new object[] {
            "ANY",
            "  ANY_NUM",
            "    ANY_INT",
            "    ANY_REAL",
            "  ANY_BIT",
            "  ANY_DATE",
            "    DATE_AND_TIME",
            "      DATE",
            "      TIME_OF_DAY",
            "SINT",
            "INT",
            "DINT",
            "LINT",
            "USINT",
            "UINT",
            "UDINT",
            "ULINT",
            "REAL",
            "LREAL",
            "BOOL",
            "BYTE",
            "WORD",
            "DWORD",
            "LWORD"});
            this.cbType.Location = new System.Drawing.Point(210, 20);
            this.cbType.Name = "cbType";
            this.cbType.Size = new System.Drawing.Size(122, 21);
            this.cbType.TabIndex = 33;
            // 
            // lType
            // 
            this.lType.Location = new System.Drawing.Point(167, 28);
            this.lType.Name = "lType";
            this.lType.Size = new System.Drawing.Size(37, 13);
            this.lType.TabIndex = 32;
            this.lType.Text = "Type :";
            // 
            // chkFunctionVariables
            // 
            this.chkFunctionVariables.AutoSize = true;
            this.chkFunctionVariables.Location = new System.Drawing.Point(3, 3);
            this.chkFunctionVariables.Name = "chkFunctionVariables";
            this.chkFunctionVariables.Size = new System.Drawing.Size(139, 17);
            this.chkFunctionVariables.TabIndex = 34;
            this.chkFunctionVariables.Text = "View Function Variables";
            this.chkFunctionVariables.UseVisualStyleBackColor = true;
            this.chkFunctionVariables.CheckedChanged += new System.EventHandler(this.chkFunctionVariables_CheckedChanged);
            // 
            // chkViewAllVariables
            // 
            this.chkViewAllVariables.AutoSize = true;
            this.chkViewAllVariables.Location = new System.Drawing.Point(223, 3);
            this.chkViewAllVariables.Name = "chkViewAllVariables";
            this.chkViewAllVariables.Size = new System.Drawing.Size(109, 17);
            this.chkViewAllVariables.TabIndex = 34;
            this.chkViewAllVariables.Text = "View All Variables";
            this.chkViewAllVariables.UseVisualStyleBackColor = true;
            // 
            // eExpression
            // 
            this.eExpression.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.eExpression.Location = new System.Drawing.Point(8, 20);
            this.eExpression.Multiline = true;
            this.eExpression.Name = "eExpression";
            this.eExpression.Size = new System.Drawing.Size(350, 57);
            this.eExpression.TabIndex = 28;
            this.eExpression.TextChanged += new System.EventHandler(this.eExpressionChange);
            this.eExpression.KeyDown += new System.Windows.Forms.KeyEventHandler(this.eExpression_KeyDown);
            this.eExpression.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.eExpression_KeyPress);
            this.eExpression.KeyUp += new System.Windows.Forms.KeyEventHandler(this.eExpression_KeyUp);
            this.eExpression.MouseDown += new System.Windows.Forms.MouseEventHandler(this.eExpression_MouseDown);
            this.eExpression.MouseUp += new System.Windows.Forms.MouseEventHandler(this.eExpression_MouseUp);
            // 
            // frmExpressionGenerator
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(367, 406);
            this.Controls.Add(this.eExpression);
            this.Controls.Add(this.pnlTypeFilter);
            this.Controls.Add(this.pnlExprButtons);
            this.Controls.Add(this.lblColumn);
            this.Controls.Add(this.lblLine);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblExpression);
            this.Controls.Add(this.pcSymbols);
            this.Controls.Add(this.bOK);
            this.Controls.Add(this.bCancel);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Location = new System.Drawing.Point(214, 171);
            this.MaximizeBox = false;
            this.Name = "frmExpressionGenerator";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Expression Genrator";
            this.Activated += new System.EventHandler(this.FormActivate);
            this.Closed += new System.EventHandler(this.TdlgExpressionGenerator_Closed);
            this.pcSymbols.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tpVariables.ResumeLayout(false);
            this.pnlExprButtons.ResumeLayout(false);
            this.pnlTypeFilter.ResumeLayout(false);
            this.pnlTypeFilter.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private void chkFunctionVariables_CheckedChanged(object sender, EventArgs e)
        {
            AddVariablesAccordingToSelectedVarClass();
        }
    }
    public class ExtTextBox : TextBox
    {
        private readonly int EM_GETSEL = 0xb0;
        private readonly int EM_LINEFROMCHAR = 0xc9;
        private readonly int EM_LINEINDEX = 0xbb;

        /// <summary>
        /// Gets the caret current (X, Y) position.
        /// </summary>
        /// <value>
        /// Point struct
        /// </value>
        public Point GetCaretXYPosition
        {
            get
            {
                Point pt = Point.Empty;
                // get a Point struct with the caret current (X, Y) position
                GetCaretPos(ref pt);
                // return the Point struct with the caret current (X, Y) position
                return pt;
            }
        }

        /// <summary>
        /// Gets the caret current (L, C) position.
        /// </summary>
        /// <value>
        /// CharPoint struct
        /// </value>
        public CharPoint GetCaretLCPosition
        {
            get
            {
                // save the handle reference for the ExtToolBox
                var hr = new HandleRef(this, Handle);
                // Send the EM_LINEFROMCHAR message with the value of -1 in wParam.
                // The return value is the zero-based line number 
                // of the line containing the caret.
                var l = (int)SendMessage(hr, EM_LINEFROMCHAR, -1, 0);
                // Send the EM_GETSEL message to the ToolBox control.
                // The low-order word of the return value is the character
                // position of the caret relative to the first character in the
                // ToolBox control, i.e. the absolute character index.
                var sel = (int)SendMessage(hr, EM_GETSEL, 0, 0);
                // get the low-order word from sel
                int ai = sel & 0xffff;
                // Send the EM_LINEINDEX message with the value of -1 in wParam.
                // The return value is the number of characters
                // that precede the first character in the line containing the caret.
                var li = (int)SendMessage(hr, EM_LINEINDEX, -1, 0);
                // Subtract the li (line index) from the ai (absolute character index),
                // The result is the column number of the caret position 
                // in the line containing the caret.
                int c = ai - li;
                new CharPoint(l + 1, c + 1);
                // Add 1 to the l and c since these are zero-based.
                // Return a CharPoint with the caret current (L,C) position
                return new CharPoint(l + 1, c + 1);
            }
        }

        public int LineNo
        {
            get { return GetCaretLCPosition.LineNo; }
        }

        public int ColumnNo
        {
            get { return GetCaretLCPosition.ColumnNo; }
        }

        [DllImport("user32")]
        private static extern IntPtr SendMessage(HandleRef hWnd, int msg, int wParam, int lParam);

        [DllImport("user32")]
        private static extern int GetCaretPos(ref Point lpPoint);
    }
}
    
