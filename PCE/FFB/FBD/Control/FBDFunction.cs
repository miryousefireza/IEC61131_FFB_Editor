using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Xml;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;

using DXS.PCE.VariableManagement;
using DXS.PCE.HSENetwork.BrowsableDynamicProps;

namespace DXS.PCE.FFB.FBD.Control
{
    /// <summary>
    /// Summary description for FBDFunction.
    /// </summary>
    [Serializable]
    public class FBDFunction : FbdFunctionFunctionBlockBase
    {
        #region Constructors

        public FBDFunction(Fbd fbd, GoFbdElement pgoFunction, string pFunctionName)
            : base(null, fbd, pgoFunction, pFunctionName)
        {
            PouType = pFunctionName;
            if (OutPut != null)
                OutPut.Name = pFunctionName;
        }

        #endregion

        #region Fields

        private string resultVariableName = "";
        //private string tempVariableNameENO = "";

        #endregion

        #region Properties

        [Browsable(false)]
        public PouBase Function
        {
            get { return BlockDepository.Instance.FunctionDepository[TypeName]; }
        }

        [Browsable(false)]
        public GoFunction GoFunction
        {
            get { return (GoFunction)GoFbdElement; }
        }

        [Browsable(false)]
        [TypeConverter(typeof(FunctionTypeConverter))]
        [Category("Type")]
        public override string PouType
        {
            get
            {
                if (pou == null && pouType != "UNKNOWN")
                {
                    pou = BlockDepository.Instance.FunctionDepository[pouType];
                }
                if (pou != null)
                {
                    pouType = pou.Name;
                }
                return pou != null ? pou.Name : pouType;
            }
            set
            {
                SetType(FunctionBlockDepository.DefaultManIdDevId, value);
                if (GoFbdElement != null && GoFbdElement.Editor != null)
                {
                    GoFbdElement.GoFbdEditor.Refresh();
                }
            }
        }

        [Browsable(true)]
        [Category("InstanceName")]
        public string DisplayInstanceName
        {
            get
            {
                string res = BlockTag;
                if (res.Length > (DataType.BRAND_NAME.Length+1) && res.Substring(0, 1 + DataType.BRAND_NAME.Length) == "_" + DataType.BRAND_NAME)
                {
                    res = res.Remove(0, 10);
                }
                while (res.StartsWith("_"))
                {
                    res = res.Substring(2, res.Length - 1);
                }
                return res;
            }
        }

        [Browsable(false)]
        public FbdOutputPin OutPut
        {
            get
            {
                if (Function == null)
                    return null;

                return getPinByName(DisplayTypeName) as FbdOutputPin;
            }
        }

        [Browsable(false)]
        public GoFunction RelatedGoFunction
        {
            get { return (GoFunction)GoFbdElement; }
        }

        [DisplayName("ResultVariable")]
        [Browsable(true)]
        public string TempVariableNameForPropertyGrid
        {
            get { return resultVariableName; }
        }

        [Browsable(false)]       
        public override string BlockTag
        {
            get { return ResultVariableName; }
            set { ResultVariableName = value; }
        }

        [Browsable(false)]
        public string ResultVariableName
        {
            get { return resultVariableName; }
            set
            {
                var oldRelatedVar = ResultVariable;
                resultVariableName = value;
                if (oldRelatedVar != null)
                    oldRelatedVar.Name = value;
                else if (ContainerFbd != null && value != "")
                    AddFbToVariableManager(ContainerFbd.VariableManager);

                //KAROO 
                //WatchManager.Instance.RefreshWatchName(ResultVariable);
                if (GoFunctionFunctionBlockBase != null)
                    GoFunctionFunctionBlockBase.RefreshInstanceName();
            }
        }

        [Browsable(false)]
        public string TempVariableNameENO
        {
            get {
                return resultVariableName + "ENO";/* tempVariableNameENO;*/ }
            //set { tempVariableNameENO = value; }
        }


        //[Browsable(false)]
        //public bool ShouldUseTempVar
        //{
        //    get { return shouldUseTempVar; }
        //    set { shouldUseTempVar = value; }
        //}

        [Browsable(false)]
        public DataType ActualOutputDataType
        {
            get
            {
                //if (this.TypeName == DataType.BRAND_NAME+"MOVE" && OutPut.ConnectedRHSPins.Count > 0)
                //    return OutPut.ConnectedRHSPins[0].Variable.Type.SourceDT;
                var loopNodes = new List<List<Tuple<FbdOutputPin,FbdInputPin>>>();

                loopNodes = FbdExecutionOrderSortManager.FindLoopsWithPins(this,null);

                //                FbdFunctionFunctionBlockBase.FindLoops(this, loopNodes);
                if (loopNodes.Count > 0)
                {
                    bool hasGenericInput = false;
                    foreach (FbdInputPin inpin in InputPins)
                    {
                        bool shouldIgnorePin = false;
                        foreach (List<Tuple<FbdOutputPin, FbdInputPin>> path in loopNodes)
                        {
                            foreach (Tuple<FbdOutputPin, FbdInputPin> tp in path)
                                if (tp.Item2.BlockRefrencePin == inpin || tp.Item2 == inpin)
                                {
                                    shouldIgnorePin = true;
                                    break;
                                }
                        }
                        if (!shouldIgnorePin)
                        if (inpin.ActualStorage.GetLeafType().BaseType is GenericType)
                        {
                            hasGenericInput = true;
                        }
                    }
                    if(hasGenericInput)
                        return OutPut.TypicalStorageDatatype/*ke ActualStorage*/;
                }

                var elemCollec = new FbdElementCollection();
                var al = new ArrayList();

                try
                {
                    if (ContainerFbd != null && ContainerFbd.IsMultiLevelDependentTo(this, this, ref elemCollec, ref al))
                    {
                        return OutPut.TypicalStorageDatatype/*ke ActualStorage*/;
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                var res = GetOutputType();
                return res;
            }
        }

        [Browsable(false)]
        public DataType TypicalOutputDataType
        {
            get { return TypeManager.Instance.GetDataType(OutPut.TypicalStorage); }
        }

        [Browsable(false)]
        public string ActualOutputType
        {
            get { return ActualOutputDataType.Name; }
        }

        [Browsable(false)]
        public string TypicalOutputType
        {
            get { return TypicalOutputDataType.Name; }
        }

        [Browsable(false)]
        public override GoFunctionFunctionBlockBase RelatedGoFunctionFunctionBlock
        {
            get { return RelatedGoFunction; }
        }

        

        public FbdOutputPin getOutputPin(string pPinName)
        {
            foreach (FbdOutputPin pin in OutputPins)
                if (pin.Name == pPinName)
                    return pin;
            return null;
        }

        public override void SetType(string manIdDefId, string newType, bool changeTag, bool forceUpdatePins = false, bool updatePinsOnly = false)
        {
            if (newType.Equals(pouType))
                return;

            pouType = newType;
            PouBase pouBase = BlockDepository.Instance.FunctionDepository[newType];
            if (pouBase == null)
            {
                return;
            }
            if (pouBase.InputPins.MultiVar != null)
                Multiplicity = pouBase.InputPins.MultiVar.Multiplicity;
            pou = pouBase;

            if (Function == null)
            {
                return;
            }
            if (GoFbdElement != null)
            {
                GoFbdElement.GoFbdEditor.Document.SkipsUndoManager = true;
            }
            RefreshPinsFromFuncDep();
            if (GoFbdElement != null)
            {
                GoFunction.FbdElement = this;
                GoFunction.Refresh();
                GoFbdElement.GoFbdEditor.Document.SkipsUndoManager = false;
            }
            if (newType == "UNKNOWN")
            {
                pou = null;
            }
        }

        [NonSerialized]
        private Variable resultVariable;

        [Browsable(false)]
        public Variable ActualResultVariable
        {
            get
            {
                var ActualVM = VariableManager;
                if (ParentBody.EditorBase != null)
                    ActualVM = ParentBody.EditorBase.BlockInstance.InstanceVariableManager;
                var v = (Variable)ActualVM.FindVariable(ResultVariableName);
                return v;
            }
        }
        
        [Browsable(false)]        
        public Variable ResultVariable
        {
            get
            {

                try
                {
                    if (resultVariable == null && VariableManager != null && !string.IsNullOrEmpty(ResultVariableName))
                    {
                        var v = (Variable)VariableManager.FindVariable(ResultVariableName);
                        if (v != null)
                            ResultVariable = v;
                    }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return resultVariable;
            }
            set
            {
                try
                {
                    resultVariable = value;
                    if (resultVariable != null)
                        try
                        {
                            //if (ResultVariable != null)
                            //   ResultVariable.RelatedBlock = this;
                        }
                        catch (Exception e)
                        {
                            MainManager.WriteError(e);
                        }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
        }

        private int multiplicity;
        
        [DynamicBrowsable("IsMultiple")]
        public override int Multiplicity
        {
            get
            {
                return multiplicity;
            }
            set
            {
                try
                {
                    if (Pou == null || Pou.VariableManager.InputVars.MultiVar == null)
                        return ;
                    var multiVar = Pou.VariableManager.InputVars.MultiVar;
                    if (value > multiVar.MaxCount || value<multiVar.MinCount)
                        return;
                    multiplicity = value;
                    if (Pou == null)
                        return;
                    var varCollection = Pou.VariableManager.InputVars.Clone(null);
                    if (varCollection.MultiVar!=null)
                        varCollection.MultiVar.Multiplicity = value;
                    UpdateGoFunctionMultiplicyUI(varCollection);
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
            }
        }

        internal void UpdateGoFunctionMultiplicyUI(VarCollection varCollection)
        {
            varCollection.Collapse();
            varCollection.Expand();
            UpdateBlockIOPinsDueToVars(varCollection);
        }

        [Browsable(false)]
        public override string Name
        {
            get { return TypeName; }
            set { TypeName = value; }
        }

        [Browsable(false)]
        public override List<VariableBase> getMonitorVars(List<FbdElement> visitedBlocks)
        {
        //    get
            {
                var vars = new List<VariableBase> { ActualResultVariable };
                try
                {
                    if (visitedBlocks.IndexOf(this) < 0)
                        visitedBlocks.Add(this);
                    foreach (var v in InputPins)
                        try {
                            if (v.ConnectedLHSPin != null && v.ConnectedLHSPin.Container != this && v.BlockRefrencePin.ConnectedLHSPin.Container != null && v.BlockRefrencePin.ConnectedLHSPin.Container != this && !visitedBlocks.Contains(v.BlockRefrencePin.ConnectedLHSPin.Container))
                            {
                                if (v.ConnectedLHSPin.BlockRefrencePin.Container == this)
                                    continue;
                                vars.AddRange(v.ConnectedLHSPin.BlockRefrencePin.Container.getMonitorVars(visitedBlocks));
                            }
                        }
                        catch (Exception e)
                        {
                            MainManager.WriteError(e);
                        }
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return vars;
            }
        }

        [Browsable(false)]
        public override bool IsMultiple
        {
            get { return base.IsMultiple; }
        }

        public override string DisplayTitle
        {
            get
            {
                return resultVariableName ;
            }
        }
        #endregion

        #region Methods

        public override void AttachTo(Fbd fbd,AttachType attachType)
        {
            try
            {
                base.AttachTo(fbd, attachType);
           
            
                if (string.IsNullOrEmpty(ResultVariableName) || ContainerFbd.BlockTagExists(ManIdDevId, resultVariableName,this)|| ContainerFbd.BodyFBD.VariableManager.FindVariable(ResultVariableName) != null)
                {
                    var name = "_" + TypeName + "_" + ContainerFbd.BodyFBD.PouBase.getNewTempVarNo();
                    while (ContainerFbd.BodyFBD.VariableManager.FindVariable(name) != null)
                        name = "_" + TypeName + "_" + ContainerFbd.BodyFBD.PouBase.getNewTempVarNo();

                    ResultVariableName = name;
                    //TempVariableNameENO = ResultVariableName + "ENO";
                }
                if (ResultVariable != null)
                {
                    ResultVariable.Attach(ParentFbd.VariableManager.ImplicitLocalVars);
                }
                else AddFbToVariableManager(ParentFbd.VariableManager);
             
                fbd.BodyFBD.PouBase.NameManager.AddElement(this);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void RefreshPinsFromFuncDep()
        {
            InputPins.Clear();
            OutputPins.Clear();
            VarCollection vc = Function.InputPins.Clone(null);
            vc.Collapse();
            vc.Expand();
            foreach (VariableBase pin in vc)
            {
                InputPins.Add(new FbdInputPin(ContainerFbd, this, pin));
            }
            foreach (VariableBase pin in Function.OutputPins)
                OutputPins.Add(new FbdOutputPin(ContainerFbd, this, pin));
        }

        public void ClearTempVarName()
        {
            resultVariableName = "";
        }

        public string GetENOSTName(int currentLineNo, int currentColNo)
        {
            return TempVariableNameENO;
        }

        public override string GetSTName(int currentLineNo, int currentColNo)
        {
            /*ke 851130
            string code = "";
            this.GeneratedSTCodeStartLine = currentLineNo;
            this.GeneratedSTCodeStartColumn = currentLineNo;
            if (shouldUseTempVar)
			{
				if (resultVariableName=="")
					resultVariableName = "_temp_fbdfuncVariable"+ ContainerFBD.getNewTempVarNo().ToString();
				return resultVariableName;
			}
			CodeAdded = true;
            this.ExecutionOrderId = ParentFBD.getExecId();
            code = BlockTag + "(" + getParamSTName(0, 0) + ")";

            StringList sl = new StringList();
            sl.Text = code;
            this.GeneratedSTCodeEndLine = currentLineNo+sl.Count;
            this.GeneratedSTCodeEndColumn = currentLineNo+sl[sl.Count-1].Length;
            return code;
            ke 851130 */
            //if (shouldUseTempVar)
            {
                if (resultVariableName == "")
                    resultVariableName = "_tempVar_" + TypeName + ContainerFbd.BodyFBD.PouBase.getNewTempVarNo();
                return resultVariableName;
            }
            //return ResultVariableName;
        }

        public override string GetSTCode(int currentLineNo, int currentColNo)
        {
            string code = "";
            STCodeStartColumn = currentColNo;
            STCodeStartLine = currentLineNo;
            if (Function.IsFunction)
            {
                //if (shouldUseTempVar)
                {
                    if (resultVariableName == "")
                        resultVariableName = "_temp_fbdfuncVariable" + ContainerFbd.BodyFBD.PouBase.getNewTempVarNo();

                    string strCode = resultVariableName + " := " + TypeName + "(" + GetParamSTName(0) + ");";
                    
                    if (ENI != null && ENI.ConnectedLHSPin != null)
                    {
                        var negateStr = ENI.Negated ? " NOT " : "";
                        strCode = "if " + negateStr + ENI.ConnectedLHSPin.GetSTName(currentLineNo, currentColNo) + " then " + strCode + "end_if;";
                    }
                    code += strCode;
                }
                //else
                //    code += TypeName + "(" + GetParamSTName(0) + ");";
            }
            else
            {


                //if (Pou.VariableInput)
                //    code = BlockTag + ".InputCount := " + NonEIInputPins.Count + ";\r\n";
                //                if (shouldUseTempVar)
                {
                    if (resultVariableName == "")
                        resultVariableName = "_temp_fbdfuncVariable" + ContainerFbd.BodyFBD.PouBase.getNewTempVarNo();

                    string strCode = resultVariableName + " := " + TypeName + "(" + GetParamSTName(0) + ");";
                    if (ENI != null && ENI.ConnectedLHSPin != null)
                        strCode = "if " + ENI.ConnectedLHSPin.GetSTName(currentLineNo, currentColNo) + " then " + strCode + "end_if;";
                    code += strCode;
                    //                    code += "if " + tempVariableNameENO + " then " + strCode + "end_if;";
                }
                //else
                //    code += TypeName + "(" + GetParamSTName(0) + ");";
                CodeAdded = true;

                code += "\r\n" + GetENOSTCode();
            }
            var sl = new StringList {Text = code};

            STCodeEndLine = STCodeStartLine + sl.Count - 1;
            if (STCodeEndLine == STCodeEndLine)
                STCodeEndColumn = currentColNo + code.Length;
            else if (sl.Count > 0)
                STCodeEndColumn = STCodeStartLine + sl[sl.Count - 1].Length;
            else
                STCodeEndColumn = STCodeStartColumn;

            code += "\r\n";
//            ExecutionOrderId = ContainerFbd.getExecId(); kourosh
            return code;
        }

        private string GetENOSTCode()
        {
            const string code = "";
            //if (TempVariableNameENO == "")
            //    TempVariableNameENO = "_temp_fbdfuncVariableENO" + ContainerFbd.BodyFBD.PouBase.getNewTempVarNo();
            //            code += tempVariableNameENO + " := " + BlockTag + ".ENO ;";


            return code;
        }

        private string GetParamSTName(int currentLineNo)
        {
            string result = "";
            string pinCode;
            if (ENI != null && ENI.ConnectedLHSPin != null)
                result = ENI.GetSTCode(currentLineNo, 0);
            else if (Pou.ENI != null)
            {
                result = "ENI := true";
            }
            foreach (FbdInputPin pin in NonEIInputPins)
            {
                pinCode = pin.GetSTCode(currentLineNo, 0);
                if (result != "" && pinCode != "" && pin.Name != "" /*&& ( Function.IsFunction ? pin.Name.ToUpper() != "ENI" : true )*/)
                    pinCode = "," + pinCode;
                if (pin.Name != "" && pinCode != "" /* && (Function.IsFunction ? pin.Name.ToUpper() != "ENI" : true)*/)
                    result += pinCode;
                currentLineNo += pinCode.Length;
            }

            return result;
        }

        private DataType GetOutputType()
        {
            try
            {
                if (OutPut == null)
                    return TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY];
                List<List<Tuple<FbdOutputPin, FbdInputPin>>> res = new List<List<Tuple<FbdOutputPin, FbdInputPin>>>();

//                var loopPaths = new List<Tuple<FbdOutputPin, FbdInputPin>>();
                res = FbdExecutionOrderSortManager.FindLoopsWithPins(this, null);

                if (OutPut.TypicalStorageDatatype.GetLeafType().BaseType is GenericType &&OutPut.Variable !=null && OutPut.Variable.IsGenericParameter)
                {
                    if (NonEIInputPins.Count > 0 && HasInputLink())
                    {
                        bool ignorePin = false;
                        foreach (var pin in NonEIInputPins)
                        {
                            foreach (List<Tuple<FbdOutputPin, FbdInputPin>> loopPath in res)
                                foreach (Tuple<FbdOutputPin, FbdInputPin> tuple in loopPath)
                                    if (tuple.Item2 == pin)
                                    {
                                        ignorePin = true;
                                        break;
                                    }
                            if (ignorePin)
                                continue;
                            if (pin.TypicalStorageDatatype == OutPut.TypicalStorageDatatype)
                                OutPut.ActualTypeDependency.Add(pin.Name);
                        }
                        DataType generalDT = null;
                        foreach (var pin in NonEIInputPins)
                        // if (pin.HasInputLink())
                        {
                            ignorePin = false;
                            foreach (List<Tuple<FbdOutputPin, FbdInputPin>> loopPath in res)
                                foreach (Tuple<FbdOutputPin, FbdInputPin> tuple in loopPath)
                                    if (tuple.Item2.BlockRefrencePin == pin||
                                        tuple.Item2 == pin )
                                    {
                                        ignorePin = true;
                                        break ;
                                    }
                            if (ignorePin)
                                continue;

                            if (!pin.Variable.IsGenericParameter)
                                continue;
                            if (generalDT == null)
                                generalDT = pin.ActualStorage;
                            if (OutPut.ActualTypeDependency.Count != 0)
                            {
                                if (OutPut.ActualTypeDependency.Contains(pin.Name))
                                {
                                    var pinDt = pin.ActualStorage;
                                    generalDT = TypeManager.Instance.getCommonParent(pinDt, generalDT);
                                }
                            }
                            else
                            {
                                var pinDt = pin.ActualStorage;
                                generalDT = TypeManager.Instance.getCommonParent(pinDt, generalDT);
                            }
                        }
                        if (generalDT == null && TypeName == DataType.BRAND_NAME+"MOVE" && OutPut.ConnectedRHSPins.Count > 0)
                            return OutPut.ConnectedRHSPins[0].TypicalStorageDatatype;

                        return generalDT ?? OutPut.TypicalStorageDatatype;
                    }
                }
                else
                    return OutPut.TypicalStorageDatatype;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            if (OutPut != null) return 
                OutPut.TypicalStorageDatatype;
            return TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY];
        }

        internal override void AddPinsDueToFunctionDeclaration()
        {
            InputPins.Clear();
            OutputPins.Clear();
            if (Function != null)
            {
                //for (int i = 0; i < InstanceVariableManager.InputVars.Count; i++)
                var InstanceVariableManager = Pou.VariableManager.Clone();
                if (InstanceVariableManager.MultipleVar != null)
                {
                    InstanceVariableManager.MultipleVar.Multiplicity = Multiplicity;
                    InstanceVariableManager.MultipleVar.VarCollection.Collapse();
                    InstanceVariableManager.MultipleVar.VarCollection.Expand();
                }
                foreach (VariableBase v in InstanceVariableManager.InputVars)
                    AddInputPin(v);
                //				if (FBDFunction.OutPut.Visible)
                //					AddOutputPin(FBDFunction.Function.OutputPin);
                //				else
                AddOutputPin(Function.OutputPin);
                //                for (int i = 0; i < Function.InOutCount; i++)
                //                    AddInOut(Function.InOutPins[i]);
                if (Function.InputEvents!=null)
                for (int i = 0; i < Function.InputEvents.Count; i++)
                    AddInputEvent(Function.InputEvents[i]);
                if (Function.OutputEvents != null)
                    for (int i = 0; i < Function.OutputEvents.Count; i++)
                    AddOutputEvent(Function.OutputEvents[i]);
            }
        }

        public override void AddFbToVariableManager(VariableManager pVariableManager)
        {
            if (string.IsNullOrEmpty(ResultVariableName))
                return;
            if (pVariableManager.FindVariable(ResultVariableName) != null)
            {
                ResultVariable = (Variable)pVariableManager.FindVariable(ResultVariableName);
                ResultVariable.IsFunctionResultVariable = true;
                return;
            }
            var parent = pVariableManager.ImplicitLocalVars;

            var variable = Pou != null ? (Variable)pVariableManager.CreateVariable(parent, ResultVariableName, /*DisplayName*/ActualOutputType) : (Variable)pVariableManager.CreateVariable(parent, resultVariableName, TypeName);
            variable.IsFunctionResultVariable = true;
            variable.RetentivityType = VariableRetentivityType.Dynamic;
            variable.Browsable = false;
            //BlockDepository.PropagateAddVariableToBlocks(POU, pInstanceName);
            parent.Add(variable);
            //if (fbi.InstanceVariableManager.FBInstances.Count>0)
            //fvName = ((FBInstance)fbi.InstanceVariableManager.FBInstances[0]).FullFFBBaseName;
            variable.VarCollection = parent;

            if (!MainManager.Loading&&  Pou != null /*&& Pou.Body == null*/)
            {
                BlockDepository.PropagateAddVariableToBlocks(ContainerFbd.BodyFBD.PouBase.Name, ResultVariableName, null);
            }
            resultVariable = variable;
        }
        
        [Browsable(false)]
        public override FbdDeviceBlock ContainingDeviceBlock
        {
            get
            {
                if (ParentBody.EditorBase != null && ParentBody.EditorBase.BlockInstance != null)
                    return ParentBody.EditorBase.MonitoredInstance;
                return null;
            }
        }

        public override string GetPinVariable(FBDPin pin)
        {
            try
            {
                var vm = VariableManager;
                if (ParentBody != null && ParentBody.EditorBase != null)
                {
                    vm = ParentBody.EditorBase.BlockInstanceVM;
                }
                if (pin == NonEIOutputPins[0])
                {
                    var v = vm.FindVariable(ResultVariableName);
                    return v.DisplayMonitoringValue;
                }
                if (pin == ENO)
                {
                    return vm.FindVariable(TempVariableNameENO).InitialValue;
                }

                if (!(pin is FbdInputPin))
                    return null;
                var inPin = (FbdInputPin)pin;
                var connectedElement = inPin.FirstConnectedFbdOutputPin;
                return connectedElement != null ? connectedElement.DisplayValue : null;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return null;
        }


        public override bool CheckForCopy()
        {
            var res = base.CheckForCopy();
            if (ConnectedLHSPins.Count == 0 || ConnectedRHSPins.Count == 0)
                return false;
            return res;
        }

        public override bool Check()
        {
            try
            {
                var errorMessages = new List<string>();
                var res = base.Check();
                if ( (ConnectedLHSPins.Count == 0 || (ENI != null && ConnectedLHSPins.Count - ENI.ConnectedLHSPins.Count == 0)))
                {
                    errorMessages.Add("Block " + this.ResultVariableName + " Should have at least one effective(Non-ENI) \"Input Link\"");
                    res = false;
                }

                if ( (this.ActualOutputDataType.GetLeafType().IsGeneric))
                {
                    errorMessages.Add("Fiunction " + this.ResultVariableName + ": Should have at least one Non-Generic \"Data Type\" to have non-generic result");
                    res = false;
                }

                if ( (ConnectedRHSPins.Count == 0 || (ENO != null && ConnectedRHSPins.Count - ENO.ConnectedRHSPins.Count == 0)))
                {
                    errorMessages.Add("Block " + this.ResultVariableName + " should have at least one effective(Non-ENO) \"Output Link\"");
                    res = false;
                }


                if (TypeName == DataType.BRAND_NAME + "MOVE")
                {
                    foreach (var pin in OutPut.ConnectedRHSPins)
                    {
                        if (pin.ContainerBlock != null && pin.TypicalStorageDatatype.BaseType is GenericType)
                        {
                            res = false;
                            errorMessages.Add("MOVE function (" + ResultVariableName + ") can not connect to Generic Pin (" + pin.Name + ": " + pin.TypicalStorage + ")");
                        }
                    }
                    if (OutPut.ConnectedRHSPins.Count > 1)
                        for (int w = 1; w <= OutPut.ConnectedRHSPins.Count - 1; w++)
                        {
                            try
                            {
                                if (OutPut.ConnectedRHSPins[w - 1].Variable == null)
                                {
                                    var connectedPinString = "";
                                    if (OutPut.ConnectedRHSPins[w - 1].Container != null)
                                    {
                                        connectedPinString = (OutPut.ConnectedRHSPins[w - 1].Container is FBDExpression) ? ((FBDExpression)OutPut.ConnectedRHSPins[w - 1].Container).Expression : OutPut.ConnectedRHSPins[w - 1].Container.Name + "." + OutPut.ConnectedRHSPins[w - 1].Name;
                                    }

                                    errorMessages.Add("Function " + "\"" + this.ResultVariableName + ":" + connectedPinString + "\" Pin related Variable Invalid");
                                    res = false;
                                }
                                else
                                {
                                    var varRetTypePinA =TypeManager.Instance.GetDataType(OutPut.ConnectedRHSPins[w - 1].TypicalStorage).GetLeafType();
                                    var varRetTypePinB =TypeManager.Instance.GetDataType(OutPut.ConnectedRHSPins[w    ].TypicalStorage).GetLeafType();
                                    if (varRetTypePinA != varRetTypePinB)
                                    {
                                        errorMessages.Add(
                                            "MOVE Function output connot be connected to different types.(" +
                                            OutPut.ConnectedRHSPins[w - 1].Name + ": " +
                                            OutPut.ConnectedRHSPins[w - 1].TypicalStorage + " while " +
                                            OutPut.ConnectedRHSPins[w].Name + ":" +
                                            OutPut.ConnectedRHSPins[w].TypicalStorage + ")");
                                        res = false;
                                    }
                                }
                            }
                            catch (Exception e)
                            {
                                MainManager.WriteError(e);
                            }
                        }
                    if (NonEIInputPins.Count > 0 && NonEIOutputPins.Count > 0 && ConnectedRHSPins.Count > 0)
                    {
                        try
                        {
                            var sourceType = NonEIInputPins[0].ConnectedLHSPin.ActualStorage.Name;
                            var destType = NonEIOutputPins[0].ConnectedRHSPins[0].TypicalStorage;
                            var commonType = TypeManager.Instance.getCommonParent(sourceType, destType);
                            if (commonType.Name == GenericTypesEnum.ANY.ToString() || commonType.Name == GenericTypesEnum.ANY_ELEMENTARY.ToString())
                            {
                                errorMessages.Add(ResultVariableName + ": MOVE Function connot convert incompatible types(" + sourceType + " to " + destType + ")");
                                res = false;
                            }
                        }
                        catch (Exception e)
                        {
                            MainManager.WriteError(e);
                        }
                    }
                }
                if (Pou != null && Pou.IsOutputGenericDataType)
                {
                    DataType firstPinActualDt = null;
                    foreach (var fbdInputPin in NonEIInputPins)
                    {
                        try
                        {
                            if (fbdInputPin.ConnectedLHSPin == null)
                            {
                                res = false;
                                errorMessages.Add(ResultVariableName + ": All \"Generic Function\" input pins should be connected");
                            }
                        }
                        catch (Exception e)
                        {
                            MainManager.WriteError(e);
                        }
                    }
                    foreach (var inputPin in NonEIInputPins)
                    {
                        try
                        {
                            if (inputPin.Variable == null || !inputPin.Variable.IsGenericParameter)
                                continue;
                            if (firstPinActualDt == null)
                                firstPinActualDt = inputPin.ActualStorage;
                            var inpinDT = inputPin.ActualStorage;
                            var firstPinDT = firstPinActualDt;
                            if (inpinDT != null && firstPinDT != null && inpinDT.GetLeafType() != firstPinDT.GetLeafType())
                            {
                                res = false;
                                errorMessages.Add(ResultVariableName + ": All \"Generic Function\" input pins should have same type");
                            }
                        }
                        catch (Exception e)
                        {
                            MainManager.WriteError(e);
                        }
                    }
                }


                if (ConnectedLHSPins.Count == 0 || (ENI != null && ConnectedLHSPins.Count - ENI.ConnectedLHSPins.Count == 0))
                {
                    errorMessages.Add(ResultVariableName + ": Block " + "  should have at least one effective(Non-ENI) \"Input Link\"");
                    res = false;
                }

                if (ConnectedRHSPins.Count == 0 || (ENO != null && ConnectedRHSPins.Count - ENO.ConnectedRHSPins.Count == 0))
                {
                    errorMessages.Add(ResultVariableName + ": Block should have at least one effective(Non-ENO) \"Output Link\"");
                    res = false;
                }
                if (!res)
                {
                    Error = true;
                    if (errorMessages.Count > 0)
                        foreach (var errorMessage in errorMessages)
                        {
                            AddError(new FBDErrorElement(errorMessage, this));
                        }
                }
                return res;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
        }

      
        #endregion

        #region Save & Load

        public override void Save(XmlDocument doc, XmlElement parentNode)
        {
            try
            {
                XmlElement newNode = doc.CreateElement("block");
                AddBasicAttributes(doc,newNode);
                XmlHandler.AddAttribute(doc, newNode, "resultVariableName", ResultVariableName);
                //XmlHandler.AddAttribute(doc, newNode, "enoVariableName",TempVariableNameENO);
                XmlHandler.AddAttribute(doc, newNode, "pouType", Pou.PouType.ToString());
                XmlHandler.AddAttribute(doc, newNode, "multiplicity", Multiplicity.ToString());

                //if (GuidOnDal != null)
                //{
                //    newNode.SetAttribute("guid-on-dal", GuidOnDal);
                //}
                //if (SmartInstanceGuidOnDal != null)
                //{
                //    newNode.SetAttribute("smart-instance-guid-on-dal", SmartInstanceGuidOnDal);
                //}
                SaveAppearance(doc, newNode);

                Fbd.SavePoint(doc, newNode, Location);

                foreach (FbdInputPin pin in InputPins)
                    pin.Save(doc, newNode);
                foreach (FbdOutputPin pin in OutputPins)
                    pin.Save(doc, newNode);
                //                foreach (FBDInOutPin pin in InOutPins)
                //                    pin.Save(doc, newNode);
                parentNode.AppendChild(newNode);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public static FBDFunction Load(Fbd fbd, XmlNode Node)
        {
            string fbName = "";
            FBDFunction function = null;
            if (Node == null)
                return null;
            try
            {
                string FBTypeName = Node.Attributes.GetNamedItem("typeName").Value;
                fbName = FBTypeName;
                function = new FBDFunction(fbd, null, FBTypeName);
                fbName += " (" + function.Description + ")";
                
                function.LoadBasicAttributes(Node);
                
                if (Node.Attributes.GetNamedItem("resultVariableName") != null)
                    function.resultVariableName = Node.Attributes.GetNamedItem("resultVariableName").Value;

                //if (Node.Attributes.GetNamedItem("enoVariableName") != null)
                //    function.TempVariableNameENO = Node.Attributes.GetNamedItem("enoVariableName").Value;
                //else
                //    function.BlockTag = fbd.GetNewBlockTag(function.DisplayName, null);

                //if (Node.Attributes.GetNamedItem("guid-on-dal") != null)
                //    function.GuidOnDal = Node.Attributes.GetNamedItem("guid-on-dal").Value;
                //if (Node.Attributes.GetNamedItem("smart-instance-guid-on-dal") != null)
                //    function.SmartInstanceGuidOnDal = Node.Attributes.GetNamedItem("smart-instance-guid-on-dal").Value;

                function.ClearInputs();
                function.ClearOutputs();

                #region Load Appearance

                if (fbd != null)
                    function.LoadAppearance(fbd, Node);

                #endregion

                var fPosition = new PointF();
                foreach (XmlNode childnode in Node.ChildNodes)
                {
                    try
                    {
                        if ((childnode.NodeType == XmlNodeType.Element))
                        {
                            if ((childnode.Name.ToUpper() == "POSITION"))
                            {
                                fPosition = Fbd.LoadPoint(childnode);
                                function.Location = fPosition;
                            }
                            else if ((childnode.Name.ToUpper() == "INPUTVARIABLES"))
                            {
                                FbdInputPin pin = FbdInputPin.Load(fbd, childnode);
                                pin.Container = function;
                                function.InputPins.Add(pin);
                                ////Variable variable = null;
                                
                                //if (function.VariableManager.MultiVar.IsMultipleOf(pin.Name))
                                //    function.VariableManager.MultiVar.MaxCount
                                //if (function.ResultVariable != null)
                                //    variable =
                                //        (Variable)function.ResultVariable.InstanceVariableManager.InputVars.FindVariable(pin.Name);
                                //if (variable == null)
                                //{
                                //    if (function.ResultVariable != null)
                                //    {
                                //        variable = new Variable(
                                //            function.ResultVariable.InstanceVariableManager.InputVars, pin.Name,
                                //            function.Pou.VariableManager.NonEIInputPins[0].TypeName);
                                //        function.ResultVariable.InstanceVariableManager.InputVars.Add(variable);
                                //    }
                                //}
                            }
                            else if ((childnode.Name.ToUpper() == "OUTPUTVARIABLES"))
                            {
                                FbdOutputPin pin;
                                pin = FbdOutputPin.Load(fbd, childnode);
                                function.OutputPins.Add(pin);
                                pin.Container = function;
                            }
                            else if ((childnode.Name.ToUpper() == "DOCUMENTATION"))
                            {
                                function.Documentation = childnode.Value;
                            }
                            else if ((childnode.Name.ToUpper() == "INTERFACE"))
                            {
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
                function.Location = fPosition;
            }
            catch (Exception e)
            {
                DialogManager.ShowError("Error in loading FunctionBlock \"" + fbName + "\"" + e.Message);
                MainManager.WriteError(e);
            }

            return function;
        }

        #endregion


    }
}
