using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using System.Xml;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Naming.Tools;
using DXS.PCE.ProjectExplorer;
using DXS.PCE.ProjectExplorer.Searcher;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.VariableManagement;

namespace DXS.PCE.FFB.FBD.Control
{
    [Serializable]
    public abstract class FBDVariable : FBDNonBlockElelemnt
    {
        [Browsable(true)] private string name;

        protected FBDVariable(Fbd fbd, GoFbdElement pGoVariable, string pTypeName)
            : base(fbd, pGoVariable)
        {
            GoFbdElement = pGoVariable;
            Name = pTypeName;
            if (Variable == null && fbd != null)
            {
                string baseName;
                baseName = ParentBody != null ? ParentBody.PouBase.Name : "";
                MainManager.WriteError("Error Variable \"" + baseName + "::\"" + pTypeName + " Not found");
            }
        }

        [Browsable(false)]
        public GoVariable RelatedGoVariable
        {
            get { return (GoVariable) GoFbdElement; }
        }

        public override void CopyTo(GoFbdElement goElement)
        {
            base.CopyTo(goElement);
            var dest = goElement as GoVariable;
            
       /*     if (dest.RelatedFBDVariable.InputPin != null)
                dest.RelatedFBDVariable.InputPin.InputLink = null;
            if (dest.RelatedFBDVariable.OutputPin != null)
                dest.RelatedFBDVariable.OutputPin.OutputLinks = null;*/
        }


        [Browsable(false)]
        public DataType VariableDataType
        {
            get
            {
                //if (GoFbdElement == null || GoFbdElement.GoFbdEditor==null)
                //    return "ANY";
                //else
                //{
                if (Variable == null)
                {
                    MainManager.WriteError("Variable \"" + Name + "\" Not found");
                    return TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY];
                }
                return Variable.Type.SourceDT;
                //}
            }
        }

        [Browsable(true)]
        public string VariableClass
        {
            get
            {
                if (Variable != null)
                    return Variable.VarClass.ToString();
                return DataTypes.VariableClass.None.ToString();
            }
        }

        [ReadOnly(true)]
        public override string Name
        {
            get { return name; }
            set
            {
                name = value;
                UpdateConnection();
            }
        }

        public abstract void UpdateConnection();

        [Browsable(false)]
        public override Variable ActualVariable
        {
            get
            {
                if (GoFbdElement == null || GoFbdElement.GoFbdEditor.BlockInstance == null ||
                    (Variable) GoFbdElement.GoFbdEditor.BlockInstance.InstanceVariableManager.FindVariable(name) == null)
                    return Variable;
                return (Variable) GoFbdElement.GoFbdEditor.BlockInstance.InstanceVariableManager.FindVariable(name);
            }
        }

        [Browsable(false)]
        public Variable Variable
        {
            get
            {
                try
                {
                    if (ContainerFbd == null || ContainerFbd.VariableManager == null)
                        return null;
                    var v = (Variable) ContainerFbd.VariableManager.FindVariable(Name);
                    if (v==null||string.IsNullOrEmpty(Name) || ContainerFbd == null || ContainerFbd.VariableManager == null)
                        return null;
                    //if (v.VarClass ==  DataTypes.VariableClass.Extern)
                    //{
                    //    var extrnVar = v as ExternalVariable;
                    //    if (extrnVar != null)
                    //    {
                    //        if (extrnVar.Parameter == null)
                    //        {
                    //            var checkErr = "";
                    //            extrnVar.CheckExpression(out checkErr);
                    //        }
                    //        return extrnVar.Parameter;
                    //    }
                    //}
                    return v;
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return null;
            }
        }

        public override string GetSTName(int currentLineNo, int currentColNo)
        {
            return Name;
        }

        public bool IsDependentTo(FbdElementCollection elemCollec)
        {
            if (InputPin == null || InputPin.InputLink == null)
                return false;

            return elemCollec.Contains(InputPin.InputLink.ConnectedLHSBlock);
        }

        public override bool IsDependentTo(FbdElement elem)
        {
            if (InputPin == null || InputPin.InputLink == null)
                return false;
            return elem == InputPin.InputLink.ConnectedLHSBlock;
        }

        [Browsable(false)]
        public string Storage
        {
            get
            {
                if (Variable != null)
                    return Variable.TypeName;
                return "ANY";
            }
        }

        [Browsable(true)]
        [ReadOnly(true)]
        [DisplayName("Actual Type")]
        public string ActualType
        {
            get
            {
                if (InputPin != null)
                    return InputPin.ActualStorage.Name;
                return Storage;
            }
        }

        [Browsable(true)]
        [Versioning.Variable]
        [Editor(typeof (VariableTypeEditor), typeof (UITypeEditor))]
        public string Type
        {
            get { return Variable != null ? Variable.TypeName : "ANY"; }
            set
            {
                //In order to be able to change variable type from an instance of the variable
                if (Variable != null)
                    Variable.TypeName = value;
            }
        }

        public override bool RhsConnectedTo(FbdElement elem)
        {
//            if (OutputLink != null &&
//                OutputLink.ConnectedRHSBlock == elem)
//            {
//                return true;
//            }
            return false;
        }

        [Browsable(false)]
        public virtual DataType ResultType
        {
            get
            {
                if (Variable == null)
                    return TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY];
                return Variable.Type.SourceDT;
            }
        }

        public override bool HasInputLink()
        {
            {
                var res = (this.Variable != null && InputPin != null && InputPin.InputLink != null && InputPin.InputLink != null);
                return res;
            }
        }
        public override bool HasOutputLink()
        {
            {
                var res = (this.Variable != null && OutputPin != null && OutputPin.OutputLinks != null && OutputPin.OutputLinks.Count >0 );
                return res;
            }
        }
        public override bool Check()
        {
            Errors.Clear();
            if (!NameValidityChecker.IsValidStructurally(Name, StructureType.Variable) ||
                NameValidityChecker.IsReservedWordOrExistingPouName(Name, null))
            {
                string errorMessage = "Variable Name for Variable \"" + Name + "\" invalid";
                var err = new FBDErrorElement(errorMessage, this)
                              {
                                  ErrorWarningType = ErrorWarningTypeEnum.Error,
                                  Description = errorMessage
                              };
                Errors.Add(err);
                Error = true;
                return false;
            }

            if (Variable == null)
            {
                string errorMessage = ParentBody.PouBase.SingleName + ": Varible \"" + Name +
                                      "\" was not Found";
                var err =
                    new FBDErrorElement(errorMessage, this)
                        {
                            ErrorWarningType = ErrorWarningTypeEnum.Error,
                            Description = errorMessage
                        };
                Error = true;
                Errors.Add(err);
                return false;
            }
            if (Variable.Name != Name && string.Equals(Variable.Name , Name,StringComparison.InvariantCultureIgnoreCase))
            {
                var s = "Varible \"" + this.ParentBody.BodyName + "." + Name +
                        "\" caseing was incorrect, It was automatically Corrected.";
                MainManager.WriteInfo(s);
                this.Name = Variable.Name;
                DialogManager.ShowInfo(s, "Variable name Casing auto correction");
                var page = ParentBody.GetPage();
                DXS.PCE.Main.Docking.DesktopManager.Instance.OpenEditor(page, "", null);
                page.Editor.UndoManager.PushAction(new UndoRedo.ForceSaveAction(null));
                return false;
            }


            if (Variable != null)
            {
                if (Variable.ActualType.GetLeafType().BaseType is GenericType)
                {
                    var errorMessage = ParentBody.PouBase.SingleName + ": Varible \"" + Name + "\" type invalid (" +
                                       Variable.ActualType.Name + ")";
                    var err =
                        new FBDErrorElement(errorMessage, this)
                            {
                                ErrorWarningType = ErrorWarningTypeEnum.Error,
                                Description = errorMessage
                            };
                    Error = true;
                    Errors.Add(err);
                    return false;
                }
               
            }
            if ((this.OutputPin==null|| this.OutputPin.OutputLinks.Count == 0) && (InputPin==null||InputPin.InputLink == null))
            {
                string ErrorMessage = "\"" + this.ContainerFbd.ParentBody.BodyName + "." + this.Variable.Name + "\":" + " FBD Variable Should have at least One Link";
                AddError(new FBDErrorElement(ErrorMessage, this)
                {
                    ErrorWarningType = ErrorWarningTypeEnum.Error,
                    Description = ErrorMessage
                });

                Error = true;
               
            }
            if (inputPin != null && inputPin.ConnectedLHSPin != null)
            {
                var enteredDT = inputPin.ActualStorage;
                if (enteredDT != null && !TypeManager.Instance.IsSubType(enteredDT.Name, ResultType.Name))
                {
                    string errorMessage = Variable.Name + ": Type \"" + enteredDT.Name +
                                          "\" can not be assigned to Variable of type " + Variable.TypeName;
                    var err =
                        new FBDErrorElement(errorMessage, this)
                            {
                                ErrorWarningType = ErrorWarningTypeEnum.Error,
                                Description = errorMessage
                            };
                    Error = true;
                    Errors.Add(err);
                    return false;
                }
                if (this.Variable.IsExternal)
                {
                    var exterVar = this.Variable as ExternalVariable;
                    if (exterVar!=null&&exterVar.ReadWriteType==ParamReadWriteType.Read)
                    {
                        var origMsg = Variable.Name + ": \"" + exterVar.ReadWriteType.ToString() +
                                      " External Variable\" cannot be written";
                        string errorMessage = origMsg + ", do you want to correct read/write type of \"" + exterVar + "\" to \"Write\" automatically?";
                        var confirm = Builder.CodeGenerator.CodeGenerator.ShowMessageBox(errorMessage, "Correct Read/Write Confirmation", MessageBoxButtons.YesNo);
                        if (confirm == DialogResult.Yes)
                        {
                            exterVar.ReadWriteType = ParamReadWriteType.Write;
                            if(this.ParentBody.EditorBase==null)
                                MainManager.DesktopManager.OpenEditor(this.ParentBody.GetPage(),"",null);
                            this.GoFbdEditorBase.UndoManager.PushAction(new UndoRedo.ForceSaveAction(GoFbdEditorBase));
                        }
                        else
                        {
                            var err =
                                new FBDErrorElement(origMsg, this)
                                    {
                                        ErrorWarningType = ErrorWarningTypeEnum.Error,
                                        Description = origMsg
                                    };
                            Error = true;
                            Errors.Add(err);
                            return false;
                        }
                    }
                }
            }
            try
            {
                if (HasOutputLink())
                {
                    if (this.Variable.IsExternal)
                    {
                        var exterVar = this.Variable as ExternalVariable;
                        if (exterVar != null && exterVar.ReadWriteType == ParamReadWriteType.Write)
                        {
                            var origMsg = Variable.Name + ": \"" + exterVar.ReadWriteType.ToString() +
                                          " External Variable\" cannot be read";
                            string errorMessage = origMsg + ", do you want to correct read/write type of \"" + exterVar + "\" to \"Read\" automatically?";
                            var confirm =Builder.CodeGenerator.CodeGenerator.ShowMessageBox(errorMessage, "Correct Read/Write Confirmation", MessageBoxButtons.YesNo);
                            if (confirm == DialogResult.Yes)
                            {
                                exterVar.ReadWriteType = ParamReadWriteType.Read;
                                if (this.ParentBody.EditorBase == null)
                                    MainManager.DesktopManager.OpenEditor(this.ParentBody.GetPage(), "", null);
                                GoFbdEditorBase.UndoManager.PushAction(new UndoRedo.ForceSaveAction(GoFbdEditorBase));
                            }
                            else
                            {
                                var err =
                                    new FBDErrorElement(origMsg, this)
                                        {
                                            ErrorWarningType = ErrorWarningTypeEnum.Error,
                                            Description = origMsg
                                        };
                                Error = true;
                                Errors.Add(err);
                                return false;
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            try
            {
                if (this.Variable is ExternalVariable)
                {
                    var extVar = Variable as ExternalVariable;
                    if (extVar.Errors.Count > 0)
                    {

                        var er = new FBDErrorElement(extVar.Errors[0].Description, this)
                                     {
                                         ErrorWarningType = ErrorWarningTypeEnum.Error
                                     };
                        Error = true;
                        Errors.Add(er);
                        return false;
                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            try
            {//Check Data Variable Usage
                if (HasInputLink())
                {
                    if (this.Variable.RelatedDataVar != null && this.Variable.RelatedDataVar.ReadWriteType == this.Variable.RelatedDataVar.UnexpectedReadWriteType)
                    {
                        
                        {
                            var origMsg = "Can not Write to \"Read\" DataVariable \""+Variable.Name +"\"";
                            string errorMessage = origMsg + ", do you want to correct read/write type of \"" + this.Variable.RelatedDataVar + "\" to \"Write\" automatically?";
                            var confirm = Builder.CodeGenerator.CodeGenerator.ShowMessageBox(errorMessage, "Correct Read/Write Confirmation", MessageBoxButtons.YesNo);
                            if (confirm == DialogResult.Yes)
                            {
                                this.Variable.RelatedDataVar.ReadWriteType = ParamReadWriteType.Write;
                                if (this.ParentBody.EditorBase == null)
                                    MainManager.DesktopManager.OpenEditor(this.ParentBody.GetPage(), "", null);
                                GoFbdEditorBase.UndoManager.PushAction(new UndoRedo.ForceSaveAction(GoFbdEditorBase));
                            }
                        }
                    }

                }
                if (HasOutputLink())
                {
                    if (this.Variable.RelatedDataVar != null)
                    {
                        var dataVar = this.Variable as DataVariable;
                        if (dataVar != null && dataVar.ReadWriteType == ParamReadWriteType.Write)
                        {
                            var origMsg = Variable.Name + ": \"" + dataVar.ReadWriteType.ToString() +
                                          " Data Variable\" cannot be read";
                            string errorMessage = origMsg + ", do you want to correct read/write type of \"" + dataVar + "\" to \"Read\" automatically?";
                            var confirm = Builder.CodeGenerator.CodeGenerator.ShowMessageBox(errorMessage, "Correct Read/Write Confirmation", MessageBoxButtons.YesNo);
                            if (confirm == DialogResult.Yes)
                            {
                                dataVar.ReadWriteType = ParamReadWriteType.Read;
                                if (this.ParentBody.EditorBase == null)
                                    MainManager.DesktopManager.OpenEditor(this.ParentBody.GetPage(), "", null);
                                GoFbdEditorBase.UndoManager.PushAction(new UndoRedo.ForceSaveAction(GoFbdEditorBase));
                            }
                            else
                            {
                                var err =
                                    new FBDErrorElement(origMsg, this)
                                    {
                                        ErrorWarningType = ErrorWarningTypeEnum.Error,
                                        Description = origMsg
                                    };
                                Error = true;
                                Errors.Add(err);
                                return false;
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return true;
        }

        #region Save & Load

        public override void Save(XmlDocument doc, XmlElement parentNode)
        {
            try
            {
                XmlElement newNode = CreateNodeElement(doc);
                XmlHandler.AddAttribute(doc, newNode, "localId", LocalId.ToString());
                XmlHandler.AddAttribute(doc, newNode, "width", Width.ToString());
                XmlHandler.AddAttribute(doc, newNode, "height", Height.ToString());
                XmlHandler.AddAttribute(doc, newNode, "executionOrderId", ExecutionOrderId.ToString());

                #region Appearance

                SaveAppearance(doc, newNode);

                #endregion

                SaveVariableSpecificParameters(doc, newNode);
                Fbd.SavePoint(doc, newNode, Location);
                SaveVariableSpecificPins(doc, newNode);

                if (newNode != null)
                    parentNode.AppendChild(newNode);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public static FBDVariable Load(Fbd fbd, XmlNode Node)
        {
            FBDVariable var;
            string variableName = Node.Attributes.GetNamedItem("expression").Value;
            string nodeName = Node.Name.ToUpper();

            switch (nodeName.ToUpper())
            {
                case "INVARIABLE":
                var = new FBDInputVariable(fbd, null, variableName);
                    break;
                case "OUTVARIABLE":
                    var = new FBDOutputVariable(fbd, null, variableName);
                    break;
                //case "INOUTVARIABLE":
                //    var = new FBDInputVariable(fbd, null, variableName);
                //    break;
                case "EXTERNALVARIABLE":
                    var = new FBDExternalVariable(fbd, null, variableName);
                    break;
                case "MODBUSVARIABLE":
                case "DATAVARIABLE":
                    var = new FBDDataVariable(fbd, null, variableName);
                    break;
                case "INOUTVARIABLE":
                case "LOCALVARIABLE":
                    var = new FBDLocalVariable(fbd, null, variableName);
                    break;
                default:
                return null;
        }
            var.LocalId = int.Parse(Node.Attributes.GetNamedItem("localId").Value);
            var.Name = Node.Attributes.GetNamedItem("expression").Value;
            if (Node.Attributes.GetNamedItem("width") != null &&
                Node.Attributes.GetNamedItem("width").Value != null)
            {
                // var.Width = int.Parse(Node.Attributes.GetNamedItem("width").Value);
            }
            if (Node.Attributes.GetNamedItem("height") != null &&
                Node.Attributes.GetNamedItem("height").Value != null)
            {
                // var.Height = int.Parse(Node.Attributes.GetNamedItem("height").Value);
            }
            
            if (Node.Attributes.GetNamedItem("executionOrderId") != null &&
                Node.Attributes.GetNamedItem("executionOrderId").Value != null)
            {
                var.ExecutionOrderId =
                    int.Parse(Node.Attributes.GetNamedItem("executionOrderId").Value);
            }
            

            #region Load Appearance

            var.LoadAppearance(fbd, Node);

            #endregion

            var.LoadVariableSpecificParameters(fbd, Node);

            return var;
        }

        protected abstract void LoadVariableSpecificParameters(Fbd fbd, XmlNode node);
        protected abstract XmlElement CreateNodeElement(XmlDocument doc);
        protected abstract void SaveVariableSpecificParameters(XmlDocument doc, XmlElement nodeElement);
        protected abstract void SaveVariableSpecificPins(XmlDocument doc, XmlElement nodeElement);

        #endregion

        public override void AttachTo(Fbd fbd, AttachType attachType)
        {
            base.AttachTo(fbd, attachType);
            fbd.BodyFBD.PouBase.NameManager.AddElement(this);
        }

        public override List<SearchedProjectItem> Find(string txt, string type, string devClass, SearchArg arg,
                                                       XmlTreeNode relatedNode)
        {
            try
            {
                if (Variable == null)
                {
                    return new List<SearchedProjectItem>();
                }
                if (arg == SearchArg.ExecutionOrder)
                {
                    if (ExecutionOrderId == int.Parse(txt))
                    {
                        var result = new List<SearchedProjectItem> { new SearchedVariableItem(this, relatedNode) };
                        return result;
                    }
                }
                if (arg == SearchArg.Variable || arg == SearchArg.All)
                {
                    VariableBase v = Variable;
                    if (v.DisplayName != null && ProjectSearcher.isMatch(v.DisplayName, txt))
                    {
                        if (SearchUtil.varTypeMatched(v, type) &&
                            SearchUtil.varClassMatched(v, BaseTypes.StringToVariableClass(devClass)))
                        {
                            var result = new List<SearchedProjectItem> { new SearchedVariableItem(this, relatedNode) };
                            return result;
                        }
                        return null;
                    }
                    return null;
                }
            }catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return null;
        }

        public override int GetHashCode()
        {
            return name != null ? name.GetHashCode() : 0;
        }

        public override string GetPinVariable(FBDPin pin)
        {
            try
            {
                var vm = ParentFbd.BodyFBD.Editor != null && ParentFbd.BodyFBD.Editor.BlockInstance != null
                             ? ParentFbd.BodyFBD.Editor.BlockInstance.InstanceVariableManager
                             : VariableManager;
                var v = vm.FindVariable(Name);
                if (v != null)
                    return v.DisplayMonitoringValue;
            }
            catch(Exception e)
            {
                MainManager.WriteError(e);
            }
            return null;
        }

        [Browsable(false)]
        public override List<VariableBase> getMonitorVars(List<FbdElement> visitedElements)
        {
            //get
            {
                if (visitedElements.IndexOf(this)<0)
                    visitedElements.Add(this);
                var vars = new List<VariableBase> {ActualVariable};
          //      if (InputPin != null && inputPin.ConnectedLHSPin != null && visitedElements.IndexOf(inputPin.ConnectedLHSPin.Container) < 0)
                {
                    var relatedVar = ((GoFbdEditorBase)(this.ParentFbd.BodyFBD.Editor)).BlockInstance.InstanceVariableManager.FindVariable(Name);
                    vars.AddRange(/*inputPin.ConnectedLHSPin.Container.getMonitorVars(visitedElements)*/new List<VariableBase>() { relatedVar });
                }
                return vars;
            }
        }

        public override DataType GetVariableTypicalStorage(string varName)
        {
            if (Variable == null)
                return base.GetVariableTypicalStorage(varName);
            return Variable.Type.SourceDT;
        }
    }
}
