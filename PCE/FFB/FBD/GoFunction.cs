#region Using directives

using System;
using System.Collections.Generic;
using System.Xml;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer;
using DXS.PCE.ProjectExplorer.Searcher;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.VariableManagement;
using Northwoods.Go;
using System.Drawing;

//using DXS.PLCOpen;

#endregion

namespace DXS.PCE.FFB.FBD
{
    [Serializable]
    public class GoFunction : GoFunctionFunctionBlockBase
    {
        protected GoText txtBlockTag;
        public override void Initialize(bool suspendLayout, bool AddPinsFromFunction)
        {
            base.Initialize(suspendLayout, AddPinsFromFunction);
            txtBlockTag = new GoText();
        }
        public GoFunction(GoFbdEditorBase editor, FbdElement fbdFunction, bool DoInitialize)
            : base(editor)
        {
            FbdElement = fbdFunction;
            if (DoInitialize)
                Initialize(false, false);
        }

        public GoFunction(GoFbdEditorBase editor, FBDFunction pFbdFunction, bool DoInitialize)
            : base(editor)
        {
            FbdElement = pFbdFunction;
            if (DoInitialize)
                Initialize(false, false);
        }

        public GoFunction(GoFbdEditorBase editor, string pFunctionName, bool DoInitialize)
            : base(editor)
        {
            FbdElement = new FBDFunction(editor.Fbd, this, pFunctionName);
            if (DoInitialize)
                Initialize(false, true);
        }

        public FBDFunction FBDFunction
        {
            get { return (FBDFunction) FbdElement; }
        }

        public override void AddComponents()
        {
            base.AddComponents();
            if (FBDFunction.ShowExecOrder)
            {
                if (txtBlockTag == null)
                    txtBlockTag = new GoText();
                txtBlockTag.Text = FBDFunction.ResultVariableName;

                txtBlockTag.Visible = FBDFunction.ShowExecOrder;
                txtBlockTag.Location = new PointF(0, 0);

                Add(txtExecOrder);
           //     Add(txtLevel);
                Add(txtBlockTag);

                if (FbdFrame != null)
                    txtBlockTag.Location = new PointF(/*FbdFrame.Left*/0, fbdFrame.Height);

            }
        }

        protected override void RemoveComponents()
        {
            base.RemoveComponents();
        //    Remove(txtBlockTag);
        }

        public override void RefreshInstanceName()
        {
            //txtBlockTag.Text = string.IsNullOrEmpty(FBDFunction.BlockTag) ? "" : FBDFunction.BlockTag.Trim();
        }

        public string OutputType
        {
            get { return FBDFunction.ActualOutputType; }
        }

        public bool Load(XmlAttributeCollection attributes)
        {
            return true;
        }

        public override GoObject CopyObject(GoCopyDictionary env)
        {
            if (GoFbdEditor == null)
            {
                GoFbdEditor = GoFbdEditorBase.pasteEditor;
                FbdElement.ContainerFbd = GoFbdEditor.Fbd;
            }
            var copy = new GoFunction(GoFbdEditor, TypeName, false) {FbdElement = {ContainerFbd = null}};
            FbdElement.CopyTo(copy);
            copy.FBDFunction.Multiplicity = FBDFunction.Multiplicity;                    
            env.Add(this, copy);
            return copy;
        }

        public override void PersonalUpdateUI()
        {
            PersonalUpdateAppearance();
        }

        public override bool OnDoubleClick(GoInputEventArgs evt, GoView view)
        {
            if (FBDFunction.Function.Body == null)
                return true;
            Main.Page page = FBDFunction.Function.Body.GetPage();
            //FBInstance fbi =
            //    (FBInstance)
            //    GoFbdEditor.MonitoredInstance.InstanceVariableManager.FindVariable(FBDFunctionFunctionBlockBase.BlockTag);
            //if (fbi == null)
            //    fbi = FBDFunctionFunctionBlockBase.ResultVariable;
            //page.Editor.BlockInstance = fbi;
            return true;
        }

        private void UpdateTags() 
        {
            UpdateTags(false);
        }

        private void UpdateTags(bool isUndoRedo)
        {
            try
            {
                string val = "";
                foreach (var pin in FBDFunctionFunctionBlockBase.Pins)
                {
                    try
                    {
                        if (/*pin.Name == "ENI" || */pin.Name == "ENO")
                            continue;
                        //if (pin.Name == "ENO")
                        var var = pin.DisplayValue;
                        if (var == null)
                        {
                            if (!isUndoRedo && pin.Name != "ENI" && pin.Name != "ENO")
                            {
                                MainManager.WriteError(FBDFunction.ResultVariableName + "." + pin.Name + " (" + FBDFunction.ContainerFbd.BodyFBD.PouBase.DisplayName + (pin.ConnectedElements.Count>0 ? ("." + pin.ConnectedElements[0].Name):"" )+ ") :Variable " + pin.Name + " does not exist");
                            }
                            continue;
                        }
                        val = var;
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                    pin.Tag = val;
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public override bool RefreshTags(bool isUndoRedo)
        {
            UpdateTags(isUndoRedo);
            return true;
            //base.RefreshTags(FBDFunction.ActualInstanceVariableManager);
        }

        public override List<SearchedProjectItem> FindUsage()
        {
            XmlTreeNode node;
            if (FBDFunctionFunctionBlockBase != null && (node = FBDFunctionFunctionBlockBase.RelatedTreeNode) != null)
                return ProjectSearcher.Search(SearchArg.Tag, node, "", FBDFunction.Function.DisplayName, "");

            return new List<SearchedProjectItem>();
        }

        public override string GetToolTip(GoView view)
        {
            var res = "";
            if (FBDFunctionFunctionBlockBase.Pou != null && !string.IsNullOrEmpty(FBDFunctionFunctionBlockBase.Pou.ToolTipText))
                res += "\nHint: " + FBDFunctionFunctionBlockBase.Pou.ToolTipText;
            return res;
        }
    }
}