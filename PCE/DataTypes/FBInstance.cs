using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using System.Xml;
using DXS.DAL;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.FFB.ST_IL;
using DXS.PCE.HSENetwork;
using DXS.PCE.Main.Migrate;
using DXS.PCE.UndoRedo;
using DXS.PCE.VariableManagement;
using DXS.PCE.Versioning;
using DevComponents.DotNetBar;

namespace DXS.PCE.DataTypes
{
    /// <summary>
    /// Represents FunctionBlock Instance
    /// </summary>
    [Serializable]
    public class FBInstance : VariableBase, IVariableManagerContainer
    {
        private InstanceVariableManager _instanceVariableManager;
        private FbdDeviceBlock relatedBlock;
        private FullVersion pouVersion;

        private string _manIdDevId;

        public string ManIdDevId
        {
            get
            {
                if (relatedBlock != null)
                    return relatedBlock.ManIdDevId;
                return _manIdDevId;
            }
        }


        public FBInstance(VarCollection parent, FbdFunctionBlock block)
            : base(parent)
        {
            RelatedBlock = block;
        }

        public FBInstance(VarCollection parent, string pName, string dataTypeName, FbdDeviceBlock block)
            : base(parent, pName, dataTypeName)
        {
            RelatedBlock = block;
            try
            {
                VariableManager vm = InstanceVariableManager;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }


        

        public string ResultType { get; set; }

        [ToBeSaved]
        public string GuidOnDal { get; set; }

        public override int RecursiveVarCount
        {
            get { return 1 + (InstanceVariableManager != null ? InstanceVariableManager.RecursiveVariableCount : 0); }
        }

        [Browsable(false)]
        public override int FFBBaseVarCount
        {
            get { return 1 + (InstanceVariableManager != null ? InstanceVariableManager.FFBBaseVariableCount : 0); }
        }

        private string smartObject;
        
        [Browsable(false)]
        public string SmartObject
        {
            get
            {
                if (smartObject!=null)
                return smartObject;
                else
                {
                    return "";
                }
            }
            set
            {
                try
                {
                    smartObject = value.Trim();
                    Modified = true;
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
        }

        private string smartInstanceGuidOnDal;
        public string SmartInstanceGuidOnDal
        {
            get
            {
                return smartInstanceGuidOnDal;
            }
            set
            {
                smartInstanceGuidOnDal = value;
                UseInHMI = true;
            }
        }
        private PouBase pouCache = null;
        public PouBase POU
        {
            get
            {
                if (pouCache == null || (pouCache.DisplayName != TypeName && pouCache.Name != TypeName))
                    UpdatePouCache();
                return pouCache;
            }
        }

        private void UpdatePouCache()
        {
            pouCache = BlockDepository.Instance.GetBlock(ManIdDevId, TypeName);

            //pouCache = BlockDepository.Instance.GetBlock(RelatedBlock != null ? RelatedBlock.ManIdDevId : null,
            //                                             TypeName);
        }

        public override bool ToBeStored
        {
            get
            {
                if (!string.IsNullOrEmpty(SmartObject) || !string.IsNullOrEmpty(GuidOnDal))
                    return true;
                if (InstanceVariableManager!=null)
                foreach (VariableBase variableBase in InstanceVariableManager.LinearVariableList)
                {
                    if (variableBase.ToBeStored)
                        return true;
                }
                return base.ToBeStored;
            }
            set { base.ToBeStored = value; }
        }

        public override TComposition Composition
        {
            get { return TComposition.Structure; }
        }

        public string ActualTypeName
        {
            get
            {
                if (relatedBlock == null || RelatedBlock.NonEIInputPins.Count == 0)
                    return "";
                return RelatedBlock.NonEIInputPins[0].ActualStorage.GetLeafType().Name;
            }
        }

        public int ActualInputCount
        {
            get
            {
                if (RelatedBlock == null)
                    return 0;
                return RelatedBlock.InputPins.Count;
            }
        }

        public FbdDeviceBlock RelatedBlock
        {
            get { return relatedBlock; }
            set { relatedBlock = value; }
        }

        public InstanceVariableManager ExistingInstanceVariableManager
        {
            get
            {
                return _instanceVariableManager;
            }
        }

        public InstanceVariableManager ExistingVariableManager
        {
            get { return _instanceVariableManager; }
        }
        
        public InstanceVariableManager InstanceVariableManager
        {
            get
            {
                InstanceVariableManager _ivmBk = null;
                if (_instanceVariableManager == null && POU != null && !POU.Loading/*&& !POU.Loading*/)
                {
                    try
                    {

                        //if (_instanceVariableManager != null && _instanceVariableManager.NonBuiltinParameterCount!= POU.VariableManager.NonBuiltinParameterCount)
                        //    _ivmBk = _instanceVariableManager;    
                        _instanceVariableManager = POU.VariableManager.Instantiate(this);
                        PouVersion = POU.Version;
                        UpdateFixedVariables();
                        _instanceVariableManager.RemoveManualParameters();

                        //if (relatedBlock != null)
                        //    if (_instanceVariableManager.InputVars.MultiVar != null &&
                        //        _instanceVariableManager.VariableInputCount != relatedBlock.ResultVariable.VariableInputCount)
                        //        _instanceVariableManager.SetVariableInputCount(relatedBlock.VariableInputCount);
                        try
                        {
                            if (_instanceVariableManager.MultipleVar != null && relatedBlock != null &&
                                relatedBlock.RelatedVariable != null)
                            {
                                _instanceVariableManager.MultipleVar.Multiplicity =
                                    relatedBlock.RelatedVariable.InstanceVariableManager.MultipleVar.Multiplicity;

                                _instanceVariableManager.MultipleVar.VarCollection.Collapse();
                                _instanceVariableManager.MultipleVar.VarCollection.Expand();
                                //if (_instanceVariableManager.MultipleVar.VarCollection.MultiVar != null)
                                //    _instanceVariableManager.AssignRelativeIndex();
                            }
                        }
                        catch (Exception e)
                        {
                            MainManager.WriteError(e);
                        }
                        if (_ivmBk!=null) 
                            _instanceVariableManager.ImportValues(_ivmBk);
                        if (this.TypeName.ToLower().StartsWith("modbus"))
                        {
                            var chackNames = new List<string>() { "LINK_ADDRESS", "ITEM_COUNT", "TIME_OUT", "START_ADDRESS", "RTU_ADDRESS", "RETRY_COUNT" };
                            foreach (var variable in _instanceVariableManager.FlatVariables)
                            {
                                var v = variable as VariableBase;
                                if (v != null && chackNames.Contains(v.Name.ToUpper()))
                                {
                                    v.Modified = true; 
                                
                                }
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
                else if (POU != null && _instanceVariableManager!=null&&_instanceVariableManager.NonBuiltinParameterCount != POU.VariableManager.NonBuiltinParameterCount)
                {
        //        _instanceVariableManager.SingleUpdateBlockInstancesDueToPouStructure(POU);    
                }
                if (_instanceVariableManager != null)
                    _instanceVariableManager.VariableManagerContainer = this;
                //if (_instanceVariableManager != null)
                //{
                //    _instanceVariableManager.InputVars.Collapse();
                //    PouBase.VariableManager.InputVars.Collapse();
                //    _instanceVariableManager.OutputVars.Collapse();
                //    PouBase.VariableManager.OutputVars.Collapse();
                //    _instanceVariableManager.UpdateFixedVariables();
                //    PouBase.VariableManager.UpdateFixedVariables();
                //    if (_instanceVariableManager.FBInstances.Count !=PouBase.VariableManager.FBInstances.Count||
                //        _instanceVariableManager.InputVars.Count !=PouBase.VariableManager.InputVars.Count||
                //        _instanceVariableManager.OutputVars.Count !=PouBase.VariableManager.OutputVars.Count||
                //        _instanceVariableManager.LocalVars != PouBase.VariableManager.LocalVars)
                //        UpdateDueToPou(PouBase);
                //}
              return _instanceVariableManager;
            }
            //set { _instanceVariableManager = value; }
        }
        public void UpdateFixedVariables()
        {
            if (_instanceVariableManager == null)
                return;
            _instanceVariableManager.UpdateFixedVariables();
        }

        public FbdFunctionBlock RootFB
        {
            get
            {
                return RootFBInstance != null ? RootFBInstance.RelatedBlock as FbdFunctionBlock: null;
                try
                {
                    if (VariableManager!=null && VariableManager.ContainerFBInstance != null)
                        return VariableManager.ContainerFBInstance.RootFB;

                    return RelatedBlock as FbdFunctionBlock;
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                    return null;

                }
/*ke 870707                if (relatedBlock == null || relatedBlock.ContainerFbd.BodyFBD == null ||
                    relatedBlock.ContainerFbd.BodyFBD.EditorBase == null )
                    return null;
                if (relatedBlock.ContainerFbd.BodyFBD.EditorBase.BlockInstance != null)
                    return relatedBlock.ContainerFbd.BodyFBD.EditorBase.BlockInstance.RootFB;
                if (relatedBlock.ContainerFbd.BodyFBD.PouBase.IsControlStrategy)
                    return relatedBlock as FbdFunctionBlock;
                return null;

           */


                //if (VarCollection == null || !(VarCollection.Parent is FBInstance))
                //{
                //    return null;
                //}
                //FBInstance fbi = (FBInstance) VarCollection.Parent;
                //if (fbi.relatedBlock is FbdFunctionBlock)
                //{
                //    FbdFunctionBlock fb = (FbdFunctionBlock) fbi.relatedBlock;

                //    if (fb.ParentBody.PouBase != null && fb.ParentBody.PouBase.IsControlStrategy)
                //        return fb;
                //}

                //return ((FBInstance) VarCollection.Parent).RootFB;
            }
        }
        
        public FBInstance RootFBInstance
        {
            get
            {
                try
                {
                    if (VariableManager!=null && VariableManager.ContainerFBInstance != null)
                        return VariableManager.ContainerFBInstance.RootFBInstance;

                    return this;
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                    return null;

                }
/*ke 870707                if (relatedBlock == null || relatedBlock.ContainerFbd.BodyFBD == null ||
                    relatedBlock.ContainerFbd.BodyFBD.EditorBase == null )
                    return null;
                if (relatedBlock.ContainerFbd.BodyFBD.EditorBase.BlockInstance != null)
                    return relatedBlock.ContainerFbd.BodyFBD.EditorBase.BlockInstance.RootFB;
                if (relatedBlock.ContainerFbd.BodyFBD.PouBase.IsControlStrategy)
                    return relatedBlock as FbdFunctionBlock;
                return null;

           */


                //if (VarCollection == null || !(VarCollection.Parent is FBInstance))
                //{
                //    return null;
                //}
                //FBInstance fbi = (FBInstance) VarCollection.Parent;
                //if (fbi.relatedBlock is FbdFunctionBlock)
                //{
                //    FbdFunctionBlock fb = (FbdFunctionBlock) fbi.relatedBlock;

                //    if (fb.ParentBody.PouBase != null && fb.ParentBody.PouBase.IsControlStrategy)
                //        return fb;
                //}

                //return ((FBInstance) VarCollection.Parent).RootFB;
            }
        }

        //public string FullFFBBaseNameForSmart
        //{
        //    get
        //    {
        //        try
        //        {
        //            var res = FullFFBBaseNameForSmart;
        //            //if (RelatedBlock!=null&&RelatedBlock.DeployedOnDevice!=null)
        //            //    res = RelatedBlock.BlockTag + "_" + res;
        //            return res;
        //        }
        //        catch (Exception e)
        //        {
        //            MainManager.WriteError(e);
        //            return null;

        //        }
        //        /*ke 870707                if (relatedBlock == null || relatedBlock.ContainerFbd.BodyFBD == null ||
        //                            relatedBlock.ContainerFbd.BodyFBD.EditorBase == null )
        //                            return null;
        //                        if (relatedBlock.ContainerFbd.BodyFBD.EditorBase.BlockInstance != null)
        //                            return relatedBlock.ContainerFbd.BodyFBD.EditorBase.BlockInstance.RootFB;
        //                        if (relatedBlock.ContainerFbd.BodyFBD.PouBase.IsControlStrategy)
        //                            return relatedBlock as FbdFunctionBlock;
        //                        return null;

        //                   */


        //        //if (VarCollection == null || !(VarCollection.Parent is FBInstance))
        //        //{
        //        //    return null;
        //        //}
        //        //FBInstance fbi = (FBInstance) VarCollection.Parent;
        //        //if (fbi.relatedBlock is FbdFunctionBlock)
        //        //{
        //        //    FbdFunctionBlock fb = (FbdFunctionBlock) fbi.relatedBlock;

        //        //    if (fb.ParentBody.PouBase != null && fb.ParentBody.PouBase.IsControlStrategy)
        //        //        return fb;
        //        //}

        //        //return ((FBInstance) VarCollection.Parent).RootFB;
        //    }
        //}
        public override string TypeName
        {
            get { return base.TypeName; }
            set
            {
                base.TypeName = value;
                _instanceVariableManager = null;
            }
        }

        #region IVariableManagerContainer Members

        public PouBase PouBase
        {
            get
            {
                if (RelatedBlock == null)
                    return POU; // return null changed to return POU(may be fixed in future)
                return RelatedBlock.Pou;
            }
        }

        public FullVersion PouVersion
        {
            get { return pouVersion; }
            set { pouVersion = value; }
        }

        #endregion

        public DataType getFieldActualType(string fieldName)
        {
            try
            {
                if (RelatedBlock != null)
                {
                    if (RelatedBlock.getPinByName(fieldName) != null)
                        return RelatedBlock.getPinByName(fieldName).ActualStorage;
               //     MainManager.WriteError("Block "+Name +" does not have member \""+fieldName +"\"" );
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            var v = InstanceVariableManager.FindVariable(fieldName);
            if (!(v is Variable ))
                return v.Type.SourceDT;
            var vv = (Variable) v;
            if (!vv.IsFunctionResultVariable)
                return v.Type.SourceDT;
            return vv.Type.SourceDT;//vv.ActualType;
        }

        public override bool IsSimilarWith(VariableBase variabeBase2, bool checkName)
        {
            if (!(variabeBase2 is FBInstance))
                return false;
            var var2 = (FBInstance) variabeBase2;
            if ((POU.Name != var2.POU.Name) ||
                ((Name != var2.Name) && checkName))
                return false;

            return true;
        }

        public override void ImportValue(VariableBase variableBase,bool importMultiplicity= true)
        {
            base.ImportValue(variableBase);
            if (!(variableBase is FBInstance))
                return;
            var sourceFbi = (FBInstance) variableBase;
            GuidOnDal = sourceFbi.GuidOnDal;
            SmartObject = sourceFbi.SmartObject;
            SmartInstanceGuidOnDal = sourceFbi.SmartInstanceGuidOnDal;
            if (InstanceVariableManager != null && sourceFbi.InstanceVariableManager != null)
                InstanceVariableManager.ImportValues(sourceFbi.InstanceVariableManager,importMultiplicity );
        }

        protected override void AddXMLNodeAttributes(XmlDocument doc, XmlElement varNode)
        {
            base.AddXMLNodeAttributes(doc, varNode);
            XmlHandler.AddAttribute(doc, varNode, "smart-object", SmartObject);
            XmlHandler.AddAttribute(doc, varNode, "guid-on-dal", GuidOnDal);
            XmlHandler.AddAttribute(doc, varNode, "smart-instance-guid-on-dal", SmartInstanceGuidOnDal);            
        }

        public override void StoreTo(XmlDocument doc, XmlElement node,bool storeChangedVarsOnly)
        {
            try
            {
                XmlElement varNode = doc.CreateElement("variable");

                varNode = XmlHandler.AddAttribute(doc, varNode, "name", Name);
                varNode = XmlHandler.AddAttribute(doc, varNode, "ManIdDevId", ManIdDevId);

                AddXMLNodeAttributes(doc, varNode);

                AddXMLSubElements(doc, varNode);
                XmlElement typeNode = doc.CreateElement("type");
                Type.StoreTo(doc, typeNode);
                varNode.AppendChild(typeNode);

                //if (InitialValueObj != null)
                //    InitialValueObj.StoreTo(doc, varNode);
                if (InstanceVariableManager != null)
                    InstanceVariableManager.StoreTo(doc, varNode,storeChangedVarsOnly);
                else
                    MainManager.WriteInfo("No InstanceVariableManager for a block of type " + Name);

                //	this.FB.StoreTo(doc , varNode);
                if (Documentation != null)
                    Documentation.StoreTo(doc, varNode);


                node.AppendChild(varNode);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        private short dataAddress = -1;
        public short DataAddress
        {
            get
            {
                return dataAddress;
            }
            set
            {
                dataAddress = value;
            }
        }

        private short relativeDataAddress = -1;
        public short RelativeDataAddress
        {
            get
            {
                return relativeDataAddress;
            }
            set
            {
                relativeDataAddress = value;
            }
        }

        public override void LoadFrom(XmlNode parent)
        {
            try
            {
                Name = parent.Attributes["name"].Value;
                LoadXmlNodeAttributes(parent);
                string smValue;
                string guid;
                if (parent.Attributes.GetNamedItem("smart-object") != null &&
                    (smValue = parent.Attributes.GetNamedItem("smart-object").Value) != null)
                {
                    if (!string.IsNullOrEmpty(smValue))
                        SmartObject = smValue;
                }

                if (parent.Attributes.GetNamedItem("smart-instance-guid-on-dal") != null &&
                    (guid = parent.Attributes.GetNamedItem("smart-instance-guid-on-dal").Value) != null)
                {
                    if (!string.IsNullOrEmpty(guid))
                        SmartInstanceGuidOnDal = guid;
                }
                if (parent.Attributes.GetNamedItem("guid-on-dal") != null &&
                    (guid = parent.Attributes.GetNamedItem("guid-on-dal").Value) != null)
                {
                    if (!string.IsNullOrEmpty(guid))
                        GuidOnDal = guid;
                }

                var manIdDevIdAtt = parent.Attributes.GetNamedItem("ManIdDevId");
                if (manIdDevIdAtt != null)
                    _manIdDevId = manIdDevIdAtt.Value;

                string derivetypedname = "";
                foreach (XmlNode node in parent.ChildNodes)
                {
                    // setting baseType
                    try
                    {
                        if (node.Name == "type")
                        {
                            DataType dt;
                            if (node.FirstChild.Name == "derived")
                            {
                                derivetypedname = node.FirstChild.Attributes["name"].Value;
                                dt = new DataType();
                                dt.Name = TypeManager.Instance.getNewName("fbinstance_dt");
                            }
                            else
                            {
                                MainManager.WriteError("FbinstanceList.Load: file invalid");
                                return;
                            }
                            var bt = BaseType.CreateBaseType(node);
                            if (bt is Derived)
                                TypeName = ((Derived) bt).Name;
                        }
                        else if (node.Name == "Help")
                        {
                            string helpString = node.Attributes["Help"].Value;
                            Help = helpString;
                        }
                            // setting initialvaue
                        else if (node.Name == "interface")
                        {
                            if (POU != null)
                            {
                                VariableManager vm = POU.VariableManager.Clone(this, VariableManagerType.Instance);
                                vm.LoadFrom(node);
                                InstanceVariableManager.ImportValues(vm);
                                PouVersion = POU.Version;
                            }
                        }

                        else if (node.Name == "documentation")
                            Documentation = new Documentation(node.InnerText);
                    }

                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }

            }
            catch(Exception e)
            {
                MainManager.WriteError(e);
            }
        }
      
        public void ApplyRetypeToMultiLevelInstances(string pouName, string pVarName, string pVarType)
        {
            if (POU.Name == pouName)
            {
                VariableBase v = InstanceVariableManager.FindVariable(pVarName);
                if (v != null)
                    v.TypeName = pVarType;
            }
            if (InstanceVariableManager.FBInstances.Count == 0)
                return;
            
            foreach (VariableBase variableBase in InstanceVariableManager.FBInstances)
            if (variableBase is FBInstance)
            {
                FBInstance f = variableBase as FBInstance;
                f.ApplyRetypeToMultiLevelInstances(pouName, pVarName, pVarType);
            }
        }

        public override VariableBase Clone(VarCollection parent)
        {
            var result = new FBInstance(parent, Name, TypeName, RelatedBlock);
            result.Import(this);
            return result;
        }

        public override void Import(VariableBase source)
        {
            try
            {
                base.Import(source);
                if (source is FBInstance)
                {
                    var fbi = source as FBInstance;
                    SmartObject = fbi.SmartObject;
                    SmartInstanceGuidOnDal = fbi.SmartInstanceGuidOnDal;
                    DataAddress = fbi.DataAddress;
                    GuidOnDal = fbi.GuidOnDal;
                    if (fbi.InstanceVariableManager != null)
                        _instanceVariableManager = fbi.InstanceVariableManager.CloneInstance(this,
                                                                                             VariableManagerType.
                                                                                                 Instance);
                    RelatedBlock = fbi.relatedBlock;
                }
                
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public override string getDeclarationCode()
        {
            try
            {
                string result = "";
                var pou = BlockDepository.Instance[Type.Name];
                if (pou == null)
                    pou = BlockDepository.Instance.FunctionBlockDepository[Type.Name];
                if (pou == null)
                    pou = BlockDepository.Instance.FunctionDepository[Type.Name];

                if (pou == null)
                    pou = BlockDepository.Instance[Type.Name];
                if (StaticNums.isCSharp)
                {
                    if ( /*pou.PouType==PouType.FunctionBlock && */!pou.UserDefined)
                        result = Type.GetRefrenceCode() + "  " + Name + " = new " + Type.GetRefrenceCode() + "();\r\n";
                    else
                        result = Type.GetRefrenceCode() + "Class  " + Name + " = new " + Type.GetRefrenceCode() +
                                 "Class();\r\n";
                }
                else
                {
                    if (pou.UserDefined && pou.Body != null &&
                        pou.PouType == PouType.Function && pou.Body is BodyST)
                        result = Type.GetRefrenceCode() + "Function  " + Name + ";\r\n";
                    else if(!pou.IsFunction)
                    {
                        if (pou.IsTemplateStructure)
                            //  result = pou.CodeName +"_"+ TypeManager.Instance.GetDataType(pou.TemplateType).getRefrenceCode() /*+ "<" + TypeManager.Instance.GetDataType(pou.TemplateType).getRefrenceCode() + ">" + "  " */+ "  *"+ Name + ";\r\n";
                            result = pou.CodeName + "_" + TypeManager.Instance.GetDataType(pou.TemplateType).getRefrenceCode() + "  " + Name + ";\r\n";

                        else
                            result = Type.GetRefrenceCode() + "  " + Name +
                                 ";\r\n";
                    }
                }
                return result;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return "";
        }

        public override string getVtypeCode()
        {
            string result = "";

            var pou = BlockDepository.Instance[Type.Name];
            if (pou == null)
                pou = BlockDepository.Instance.FunctionBlockDepository[Type.Name];
            if (pou == null)
                pou = BlockDepository.Instance.FunctionDepository[Type.Name];

            if (pou == null)
                pou = BlockDepository.Instance[Type.Name];
            if (!pou.IsFunction)
            {
                string resultrefrence = Type.GetRefrenceCode();
                if (resultrefrence.Equals("BOOL", StringComparison.OrdinalIgnoreCase))
                {
                    result = "_TI_Boolean";
                }
            }

            return result;
        }

        public override string getVarClassCode()
        {
            string result = "";
            if (VarClass == VariableClass.Input)
                result = "_OU_Input";
            else if (VarClass == VariableClass.Output)
                result = "_OU_Output";
            else if (VarClass == VariableClass.Local)
                result = "_OU_Contained";
            return result;

        }
        public override string getVariableRetentivityType()
        {

            string result = "";
            if (RetentivityType == VariableRetentivityType.NonVolatile)
                result = "_OS_NonVolatile";
            else if (RetentivityType == VariableRetentivityType.Static)
                result = "_OS_Static";
            else /*(VarClass == VariableRetentivityType.Dynamic)*/
                result = "_OS_Dynamic";

            return result;

        }
        public override string getReadOnly()
        {
            string result = "false";
            return result;
        }

        public override string getZ_Param_Code()
        {
            return "";

        }

        public override string getZ_CTOR_Code()
        {
            try
            {
                string result = "";
                var pou = BlockDepository.Instance[Type.Name];
                if (pou == null)
                    pou = BlockDepository.Instance.FunctionBlockDepository[Type.Name];
                if (pou == null)
                    pou = BlockDepository.Instance.FunctionDepository[Type.Name];

                if (pou == null)
                    pou = BlockDepository.Instance[Type.Name];
                if (StaticNums.isCSharp)
                {
                    if ( /*pou.PouType==PouType.FunctionBlock && */!pou.UserDefined)
                        result = Type.GetRefrenceCode() + "  " + Name + " = new " + Type.GetRefrenceCode() + "();\r\n";
                    else
                        result = Type.GetRefrenceCode() + "Class  " + Name + " = new " + Type.GetRefrenceCode() +
                                 "Class();\r\n";
                }
                else
                {
                    if (pou.UserDefined && pou.Body != null &&
                        pou.PouType == PouType.Function && pou.Body is BodyST)
                        result ="";
                    else if (!pou.IsFunction)
                    {
                        if (pou.IsTemplateStructure)
                            //  result = Name+"= ("+ pou.CodeName +"_" + TypeManager.Instance.GetDataType(pou.TemplateType).getRefrenceCode() + "  *)" + "InstantiateFB(loaderAddress, \" "+ pou.CodeName +"_" + TypeManager.Instance.GetDataType(pou.TemplateType).getRefrenceCode() +"\"); \r\n";
                            result = Name + ".Initialize(); \r\n ";

                        // else
                        //     result = Type.GetRefrenceCode() + "  " + Name +   ";\r\n";
                    }
                }
                return result;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return "";
        }

        public void UpdateDueToPou(PouBase pouBase)
        {
            if (_instanceVariableManager==null || pouBase == null)
                return;
            
            var vmInstance = pouBase.VariableManager.Instantiate(this);
            vmInstance.ImportValues(_instanceVariableManager);
            _instanceVariableManager = vmInstance;
        }

        public List<FBInstance> getPouFBInstancesRecursive(string pouName)
        {
            var res = new List<FBInstance>();
            if (string.Equals(TypeName,pouName,StringComparison.CurrentCultureIgnoreCase))
                res.Add(this);
            if (_instanceVariableManager!=null)
            
            foreach (VariableBase variableBase in _instanceVariableManager.FBInstances)
            if (variableBase is FBInstance)
            {
                FBInstance fbInstance = variableBase as FBInstance;
                res.AddRange(fbInstance.getPouFBInstancesRecursive(pouName));
            }
            return res;
        }

        [Browsable(false)]
        public List<string>RecursiveSmartObjects
        {
            get
            {
                var res = new List<string>();
                if (!string.IsNullOrEmpty(this.SmartObject))
                    res.Add(SmartObject+"("+this.FullFFBBaseName+")");
                if (InstanceVariableManager!=null)
                foreach (VariableBase variableBase in InstanceVariableManager.FBInstances)
                if (variableBase is FBInstance)
                {
                    FBInstance fbInstance = variableBase as FBInstance;
                    res.AddRange(fbInstance.RecursiveSmartObjects.ToArray());    
                }
                return res;
            }
        }

        public override void PreDispose()
        {
            base.PreDispose();
            pouCache = null;
            relatedBlock.PreDispose();
            relatedBlock = null;

            
        }
    }
}
