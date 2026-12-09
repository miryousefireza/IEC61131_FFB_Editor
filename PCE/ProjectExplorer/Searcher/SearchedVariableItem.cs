using System;
using System.Drawing;
using System.Windows.Forms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Main;
using DXS.PCE.Main.Migrate;
using DXS.PCE.VariableManagement;
using Northwoods.Go;

namespace DXS.PCE.ProjectExplorer.Searcher
{
    internal class SearchedVariableItem : SearchedProjectItem, IEquatable<SearchedVariableItem>
    {
        private readonly FBDNonBlockElelemnt fbdVariable;

        public SearchedVariableItem(FBDNonBlockElelemnt fbdVariable, XmlTreeNode relatedNode)
            : base(relatedNode, new string[] {"Name","Path", "Type", "Class"})
        {
            try
            {
                this.fbdVariable = fbdVariable;
                if (fbdVariable is FBDVariable)
                {
                    VariableBase var = ((FBDVariable) fbdVariable).Variable;
                    string className = BaseTypes.VariableClassToString(var.VarClass);
                    if (className.Equals("Local"))
                    {
                        if (fbdVariable.InputPin != null && fbdVariable.InputPin.ConnectedElements.Count > 0)
                            className = "Output";
                        else if (fbdVariable.OutputPin != null && fbdVariable.OutputPin.ConnectedElements.Count > 0)
                            className = "Input";
                    }
                    values = new string[] { var.Name, relatedNode.getFullPath(), var.TypeName, className };
                }
                else if (fbdVariable is FBDExpression)
                {
                    string className = (fbdVariable is FBDInputExpression) ? "Input" : "Output";
                    string type = (fbdVariable.TypeName == null) ? "" : fbdVariable.TypeName;
                    values =
                        new string[]
                            {((FBDExpression) fbdVariable).Expression, relatedNode.getFullPath(), type, className};
                }
            }
            catch(Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public override FBDNonBlockElelemnt FbdVariable
        {
            get { return fbdVariable; }
        }

        public override void showSelf()
        {
            MainManager.Instance.OpenNodeInEditor(relatedNode);

            Form activeMdi = MainManager.Instance.ActiveMdiChild;
            if ((activeMdi is Page) && ((Page) activeMdi).Editor != null &&
                ((Page) activeMdi).Editor is GoFbdEditorBase)
            {
                var editorBase = (((Page) activeMdi).Editor) as GoFbdEditorBase;
                GoFbdElement goObject = fbdVariable.GoFbdElement;
                editorBase.Selection.Clear();
                if (editorBase.Equals(goObject.GoFbdEditor))
                {
                    try
                    {
                        editorBase.Selection.Add(goObject);
                        editorBase.Focus();
                        editorBase.ScrollRectangleToVisible(new RectangleF(goObject.Location, goObject.Size));
                    }
                    catch (ArgumentException e)
                    {
                    }
                }
            }
        } 

        public bool Equals(SearchedVariableItem searchedVariableItem)
        {
            if (searchedVariableItem == null) return false;
            return Equals(fbdVariable, searchedVariableItem.fbdVariable);
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(this, obj)) return true;
            return Equals(obj as SearchedVariableItem);
        }

        public override int GetHashCode()
        {
            return fbdVariable != null ? fbdVariable.GetHashCode() : 0;
        }
    }
}
