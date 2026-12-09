using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms.Design;
using DXS.PCE.ControlLibrary.CommonForms;
using DXS.PCE.DataTypes;
using DXS.PCE.Main.Dialog;

namespace DXS.PCE.FFB.FBD.Control
{
    public class ExpressionEditor : UITypeEditor
    {
        private IWindowsFormsEditorService wfes;

        public override UITypeEditorEditStyle GetEditStyle(
            ITypeDescriptorContext context)
        {
            return UITypeEditorEditStyle.Modal;
        }

        public override object EditValue(ITypeDescriptorContext context,
                                         IServiceProvider provider, object value)
        {
            wfes = provider.GetService(
                       typeof (IWindowsFormsEditorService)) as
                   IWindowsFormsEditorService;
            Object valueClone = null;
            if (wfes != null)
            {
                var expression = ((FBDExpression) (context.Instance));
                var ExpGen = new frmExpressionGenerator();
                string expr = expression.Expression;
                DataType returnType;
                bool isReadable = expression.Direction == ExpressionDirection.Input ||expression.Direction == ExpressionDirection.InOut;
                bool isWritable = expression.Direction == ExpressionDirection.Output ||expression.Direction == ExpressionDirection.InOut;
               
                if (ExpGen.ConfigExpression( false,
                                             "Expression",
                                             expression.DesiredDataType, expression.ExpressionVariableManager,isReadable,isWritable, ref expr, out returnType))
                {
                    expression.Expression = expr;
                    expression.ExpressionReturnType = returnType;
                }
                valueClone = expr!= null ? expr.Clone() : "";//To make PropertyGridValue change to fire(It doesnt fire if the value is not changed)
            }
            return valueClone;
        }
    }
}