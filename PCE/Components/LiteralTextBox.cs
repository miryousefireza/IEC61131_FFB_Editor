using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using DXS.PCE.Builder.Compiler;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.VariableManagement;

namespace DXS.PCE.Components
{
    /// <summary>
    /// Summary description for LiteralEdit.
    /// </summary>
    public class LiteralEdit : TextBox
    {
        //ToDo TOday :
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private Container components = null;

        private string FExpectedType;
        private TKind FKind;
        private ArrayList inAcceptableTokenes = new ArrayList();

        private VariableManager variableManager;

        public LiteralEdit()
        {
            InitializeComponent();
        }

        public VariableManager VariableManager
        {
            get { return variableManager; }
            set { variableManager = value; }
        }

        public BlockDepository BlockDepository
        {
            get
            {
                if (variableManager == null)
                    return null;
                return BlockDepository.Instance;
            }
        }

        public CompilerClass Compiler
        {
            get
            {
                if (BlockDepository != null)
                    return VariableManager.Compiler;
                else return null;
            }
        }

        public string ExpectedType
        {
            get { return FExpectedType; }
            set { FExpectedType = value; }
        }

        public ArrayList InAcceptableTokenes
        {
            get { return inAcceptableTokenes; }
            set { inAcceptableTokenes = value; }
        }

        public TKind Kind
        {
            get { return FKind; }
            set { FKind = value; }
        }

        public override string Text
        {
            get { return base.Text; }
            set
            {
                base.Text = value;
                OnTextChanged(new EventArgs());
            }
        }

        public bool LiteralIsValid()
        {
            if (InAcceptableTokenes != null)
                foreach (Object s in InAcceptableTokenes)
                    if (Text == s.ToString())
                        return false;

            if (Compiler != null)
            {
                if (!Compiler.Test(Text, FKind))
                    return false;
                if (Kind == TKind._constant)
                {
                    DataType TokenStorageType =
                        TypeManager.Instance.GetDataType(Compiler.Token.StorageType).GetLeafType();
                    DataType ExpectedDataType =
                        TypeManager.Instance.GetDataType(ExpectedType).GetLeafType();
                    return TypeManager.Instance.IsSubType(TokenStorageType, ExpectedDataType);
                }
                else
                    return true;
            }

            return false;
        }

        protected override void OnTextChanged(EventArgs e)
        {
//			base.
            if (LiteralIsValid())
                ForeColor = Color.Black;
            else
                ForeColor = Color.Red;
        }

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                    components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
        }

        #endregion
    }
}