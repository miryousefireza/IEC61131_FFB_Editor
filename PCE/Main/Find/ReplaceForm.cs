using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using Northwoods.Go;

namespace DXS.PCE.ControlLibrary.CommonForms
{
    public partial class ReplaceForm : Form
    {
        private readonly GoFbdEditorBase containerEditor;
        private DataType returnType;

        public ReplaceForm(GoFbdEditorBase containerEditor)
        {
            InitializeComponent();
            this.containerEditor = containerEditor;
        }

        private void replaceAllBut_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(newTxt.Text))
                return;
            foreach (FbdElement elem in containerEditor.Fbd.Elements)
            {
                if (elem is FBDExpression)
                {
                    var expr = elem as FBDExpression;
                    if (string.Equals(expr.Expression, oldTxt.Text, StringComparison.CurrentCultureIgnoreCase))
                    {
                        expr.Expression = newTxt.Text;
                        expr.ExpressionReturnType = returnType;
                    }
                }
            }
        }

        private void findPreviousBut_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(newTxt.Text))
                return;
            var allExps = GetExpressions(oldTxt.Text);
            int index = allExps.IndexOf(CurrentGoExpression);
            containerEditor.Selection.Clear();
            var preIndex = (index == 0 || index == -1) ? allExps.Count - 1 : index - 1;
            if (preIndex >= 0 && preIndex < allExps.Count)
                containerEditor.Selection.Add(allExps[preIndex]);
        }

        private void findNextBut_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(newTxt.Text))
                return;
            var allExps = GetExpressions(oldTxt.Text);
            int index = allExps.IndexOf(CurrentGoExpression);
            containerEditor.Selection.Clear();
            var preIndex = (index == allExps.Count - 1 || index == -1) ? 0 : index + 1;
            if (preIndex >= 0 && preIndex < allExps.Count)
                containerEditor.Selection.Add(allExps[preIndex]);
        }

        private void replaceBut_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(newTxt.Text))
                return;
            var cur = CurrentGoExpression;
            if (cur != null && string.Equals(cur.Expression, oldTxt.Text, StringComparison.InvariantCultureIgnoreCase))
            {
                cur.Expression = newTxt.Text;
                cur.FBDExpression.ExpressionReturnType = returnType;
            }
        }

        private void newTxt_Enter(object sender, EventArgs e)
        {
            var expression = CurrentGoExpression;
            if (expression == null)
                return;

            var ExpGen = new frmExpressionGenerator();
            string expr = expression.Expression;

            bool isReadable = expression.Direction == ExpressionDirection.Input ||
                              expression.Direction == ExpressionDirection.InOut;
            bool isWritable = expression.Direction == ExpressionDirection.Output ||
                              expression.Direction == ExpressionDirection.InOut;
            if (ExpGen.ConfigExpression("Expression",
                                        expression.FBDExpression.DesiredDataType, containerEditor.Fbd.VariableManager,
                                        isReadable,
                                        isWritable, ref expr, out returnType))
            {
                newTxt.Text = expr;
            }
        }

        private GoExpression CurrentGoExpression
        {
            get
            {
                if (containerEditor == null || containerEditor.Selection.Count != 1)
                    return null;

                foreach (GoObject obj in containerEditor.Selection)
                    if (obj is GoExpression)
                    {
                        var goExpr = obj as GoExpression;
                        return goExpr;
                    }
                return null;
            }
        }

        private List<GoExpression> GetExpressions(string expr)
        {
            var retList = new List<GoExpression>();
            foreach (GoObject obj in containerEditor.Document)
                if (obj is GoExpression
                    && string.Equals(((GoExpression) obj).Expression, expr, StringComparison.InvariantCultureIgnoreCase))
                    retList.Add((GoExpression) obj);

            return retList;
        }


        private void ReplaceForm_Load(object sender, EventArgs e)
        {
            oldTxt.Text = CurrentGoExpression.Expression;
        }
    }
}