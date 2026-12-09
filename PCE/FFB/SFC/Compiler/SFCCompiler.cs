using System;
using System.Collections.Generic;
using DXS.PCE.Builder.Compiler;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.HSENetwork;
using DXS.PCE.Main.Migrate;
using DXS.PCE.VariableManagement;

namespace DXS.PCE.FFB.SFC.Compiler
{
    public class SFCCompiler
    {
        #region Constants

        public const int INDENT_SIZE = 4;

        #endregion

        #region Constructors
        public SFCCompiler(BodySFC bodySFC)
        {
            this.sfcBody = bodySFC;
            actions = new ActionCollection(bodySFC.PouBase);
        }

        #endregion

        #region Fields

        private BodySFC sfcBody = null;

        private string FOutputFileName = "";

        private StepR FStartStep = new StepR();

        private readonly List<TransitionR> JumpTransitions = new List<TransitionR>();

        private readonly List<SFCJump> Jumps = new List<SFCJump>();

        private List<TransitionR> transitions = new List<TransitionR>();

        private readonly List<StepR> steps = new List<StepR>();

        private ActionCollection actions;

        private readonly TransitionCollection FTransitionsList = new TransitionCollection();

        private readonly List<ActionBlockR> actionBlocks = new List<ActionBlockR>();

        private string compiledString = "";

        private int indentCount = 0;

        private string targetPath = "";

        private string libPath = "";

        #endregion Fields;

        #region Properties

        public List<TransitionR> TransitionList
        {
            get { return transitions; }
            set { transitions = value; }
        }

        public ActionCollection ActionList
        {
            get { return actions; }
            set { actions = value; }
        }
        //public ActionList NonBooleanActionList
        //{
        //    get 
        //    {
        //        ActionList res = new ActionList();
        //        foreach(SFCAction ac in this.ActionList)
        //        if (ac.b
        //            return actions; 
        //    }
        //}

        public BodySFC SFCBody
        {
            get { return getSFCBody(); }
            set { sfcBody = value; }
        }

        public string OutputFileName
        {
            get { return FOutputFileName; }
            set { setOutputFileName(value); }
        }

        public string TargetPath
        {
            get { return targetPath; }
            set { setTargetPath(value); }
        }

        public string LibPath
        {
            get { return libPath; }
            set { libPath = value; }
        }

        public VariableManager VariableManager
        {
            //get { return SFCEditor.ContainerVariableManager; }	
            //get { return variableManager; }
            get { return SFCBody.VariableManager; }
        }

        private CompilerClass Compiler
        {
            get { return VariableManager.Compiler; }
        }

        #endregion

        #region Property Methods

        //private TSFCEditor getSFCEditor()
        //{
        //    return FSFCEditor;
        //}
        private BodySFC getSFCBody()
        {
            return sfcBody;
        }

        private void setOutputFileName(string Value)
        {
            FOutputFileName = Value;
        }

        //        private void setErrorMessage(string Value)
        //        {
        //			FErrorMessage = Value;
        //		}

        private void setTargetPath(string Value)
        {
            targetPath = Value;
        }

        #endregion

        #region Check methods

        //public bool Check()
        //{
        //    bool result;
        //    try
        //    {
        //        result = SFCBody.SFC.Check();
        //        SFCBody.DeselectAll();
        //    }
        //    catch (Exception e)
        //    {
        //        Console.Out.WriteLine(e.Message);
        //        result = false;
        //        MessageBox.Show("An error occured while checking SFC!");
        //    }
        //    return result;
        //}

        public bool CheckBranch(SFCBranch ABranch)
        {
            bool result;
            int i;
            result = true;
            for (i = 0; i <= ABranch.Count - 1; i++)
            {
                if (!(ABranch.getSFCElement(i).Check()))
                {
                    result = false;
                    //  break;
                }
            }
            return result;
        }

        //        public bool CheckStep(TSFCStep AStep)
        //        {
        //            bool result = false;
        //			int i = 0;
        //			if (Compiler.Test(AStep.Variable, TKind._identifier))
        //			{
        //				result = true;
        //				for (i = 0; i <= AStep.Count - 1; i++)
        //				{
        //					TSFCElement elem = AStep.SubElements[i];
        //					if (!(elem is TSFCActionBlock)|| !elem.Check())
        //					{
        //						result = false;
        //					//	break;
        //					}
        //				}
        //			}
        //			else
        //			{
        //				FErrorElement = AStep;
        //				ErrorMessage = "Step name not valid!";
        //				result = false;
        //			}
        //			if (!result)
        //			{
        //				AStep.Error = true;
        //				AStep.ErrorDescriptions = ErrorMessage;
        //			}
        //			return result;
        //        }
        //
        //        public bool CheckTransition(TSFCTransition ATransition)
        //        {
        //            bool result = false;
        //		
        //			result = true;
        //			if (!Compiler.Test(ATransition.Condition, TKind._expression))
        //			{
        //				result = false;
        //				FErrorElement = ATransition;
        //				ErrorMessage = "Transition expression not valid!";
        //			}
        //			else
        //			{
        //                if ((Compiler.Token.StorageType != "BOOL"))
        //                {
        //					result = false;
        //					FErrorElement = ATransition;
        //					ErrorMessage = "Transition expression must be boolean type!";
        //				}
        //			}
        //			if (!result)
        //			{
        //				ATransition.Error = true;
        //				ATransition.ErrorDescriptions = ErrorMessage;
        //			}
        //			return result;
        //        }
        //

        public bool CheckBooleanAction(SFCActionBlock ab, string VariableRefrence, out VariableRefrence resExp)
        {
            bool result = true;
            string parseMessage ;
            //Expression e;
            //            BlockDepository.Instance.ExpressionParser.VariableManager.Import(this.VariableManager);
            /*ke900821 BlockDepository.Instance.ExpressionParser.VariableManager */var vm= VariableManager.Clone();
            resExp = null;
            Expression e=null;
            if (!BlockDepository.Instance.ExpressionParser.ParseExpression(sfcBody, vm, VariableRefrence, out parseMessage, out e))
            {
                ab.Error = true;
                ab.AddError("Action block feedback variable is not valid!");
                result = false;
            }
            else
            {
                resExp = e as VariableRefrence;

                if (e is StructureVarRefrence)
                {
                    var svr = e as StructureVarRefrence;
                    resExp = svr;
                    //  svr.ResultVarType
                    if (svr == null || svr.OriginalStorage.Name != "DS66_Flexible")
                    {
                        ab.Error = true;
                        ab.AddError("Action block feedback variable type can not be structure. It should be simple Boolean.");
                        result = false;
                    }
                }
                else if (resExp is VariableRefrence)
                {
                    var v = resExp as VariableRefrence;
                    ab.Error = true;
                    if (!TypeManager.Instance.IsTypeCompatible(v.ResultVarType, TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.BOOL]))
                    {
                        ab.AddError("Action block feedback variable type can not be structure. It should be simple Boolean.");
                        result = false;
                    }
                }

                //if (AVariable == null))
                //{
                //    ab.Error = true;
                //    ab.ErrorDescriptions = "Action block feedback variable is not valid!";
                //}
                else
                {
                    //ke860821 because we have DS66                 if (e.getResultType().getLeafType() != TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.BOOL])
                    //ke860821 because we have DS66 {
                    //ke860821 because we have DS66 ab.Error = true;
                    //ke860821 because we have DS66 ab.ErrorDescriptions = "Action block feedback variable must be boolean type!";
                    //ke860821 because we have DS66 }
                    //ke860821 because we have DS66 else
                    {
                        //if (!(CSet.IsMember(Constants.vcReadable, AVariable.VarClass)))
                        //{
                        //    ab.Error = true;
                        //    ab.ErrorDescriptions = "Action block feedback variable can not be read-only!";
                        //}
                        {
                            ab.Error = false;
                            result = true;
                        }
                    }
                }
            }
            return result;
        }

        #region Old Codes

        //public bool CheckAssignmentAction(TSFCActionBlock ab, TAction AAction)
        //{
        //    bool result = false;
        //    VariableBase tmpPLVariableBase = null;
        //    tmpPLVariableBase = VariableManager.getVariableByName(AAction.AssignVariable);
        //    result = false;
        //    if (!(tmpPLVariableBase != null))
        //    {
        //         ab.ErrorDescriptions = "Action block assignment variable is not valid!";
        //         ab.Error = true;
        //    }
        //    else
        //    {
        //        if (!(CSet.IsMember(Constants.vcWritable,tmpPLVariableBase.VarClass)))
        //        {
        //            ab.ErrorDescriptions = "Action block assignment variable can not be read-only!";
        //        }
        //        else
        //        {
        //            if (!Compiler.Test(AAction.AssignExpression, TKind._expression))
        //            {
        //                ab.ErrorDescriptions = "Action block assignment expression not valid!";
        //                ab.Error = true;
        //            }
        //            else
        //            {
        //                if (!TypeManager.Instance.IsTypeCompatible(Compiler.Token.StorageType, 
        //                    tmpPLVariableBase.VariableType(TypeManager.Instance).Name))
        //                {
        //                    ab.ErrorDescriptions = "Action block assignment expression type mismatch!";
        //                    ab.Error = true;
        //                }
        //                else
        //                {
        //                    result = true;
        //                }
        //            }
        //        }
        //    }
        //    return result;
        //}

        //public bool CheckInputVariables(TSFCActionBlock ab, TAction AAction)
        //{
        //    bool result = false;
        //    int i = 0;
        //    VariableBase tmpVariable = null;
        //    POU tmpFBProperty = null;
        //    result = false;
        //    string fbname = VariableManager.FBInstances.FindVariable(AAction.FBInvocationStatus.FBName).FB.Name;
        //    tmpFBProperty = FunctionBlockDepository.getFB(fbname);
        //    {
        //        if (tmpFBProperty.EnableInputIndex >  -1)
        //        {
        //            tmpVariable = VariableManager.getVariableByName(AAction.FBInvocationStatus.InputVariableNames[tmpFBProperty.EnableInputIndex]);
        //        }
        //        else
        //        {
        //            tmpVariable = VariableManager.getVariableByName(AAction.FBInvocationStatus.InputVariableNames[tmpFBProperty.Multiplicity]);
        //        }
        //        if ((tmpVariable != null) && (tmpVariable.VariableType(TypeManager.Instance).Name != "BOOL"))
        //        {
        //            ab.ErrorDescriptions = "Variable assigned to function block EI pin must be boolean type!";
        //            ab.Error = true;
        //        }
        //        else
        //        {
        //            result = true;
        //            for (i = 0; i <= AAction.FBInvocationStatus.InputVariableNames.Count - 2; i++)
        //            {
        //                tmpVariable = VariableManager.getVariableByName(AAction.FBInvocationStatus.InputVariableNames[i]);
        //                if ((tmpVariable != null) && !TypeManager.Instance.IsSubType(tmpVariable.VariableType(TypeManager.Instance).Name, tmpFBProperty.getInputPinType(i)))
        //                {
        //                    result = false;
        //                    ab.ErrorDescriptions = "Type of variable \"" + AAction.FBInvocationStatus.OutputVariableNames[i] + "\" assigned to function block input pin is not of correct type!";
        //                    ab.Error = true;
        //                    break;
        //                }
        //            }
        //        }
        //        return result;
        //    }
        //}

        //public bool CheckOutputVariables(TSFCActionBlock ab, TAction AAction)
        //{
        //    bool result = false;
        //    int i = 0;
        //    VariableBase tmpVariable = null;
        //    POU tmpFBProperty = null;
        //    result = false;
        //    FBInstance fbinstance = VariableManager.FBInstances.FindVariable(AAction.FBInvocationStatus.FBName);
        //    string fbname = fbinstance.FB.Name;
        //    tmpFBProperty = FunctionBlockDepository.getFB(fbname);


        //    if (tmpFBProperty.EnableOutputIndex >  -1)
        //    {
        //        tmpVariable = VariableManager.getVariableByName(AAction.FBInvocationStatus.OutputVariableNames[tmpFBProperty.EOIndex]);
        //    }
        //    else
        //    {
        //        tmpVariable = VariableManager.getVariableByName(AAction.FBInvocationStatus.OutputVariableNames[tmpFBProperty.OutputCount]);
        //    }
        //    if ((tmpVariable != null) && (tmpVariable.VariableType(TypeManager.Instance).Name != "BOOL"))
        //    {
        //        ab.ErrorDescriptions = "Variable assigned to function block EO pin must be boolean type!";
        //        ab.Error = true;
        //    }
        //    else
        //    {
        //        if ((tmpVariable != null) && !(CSet.IsMember(Constants.vcWritable,tmpVariable.VarClass)))
        //        {
        //            ab.ErrorDescriptions = "Variable assigned to function block EO pin must not be read-only!";
        //            ab.Error = true;
        //        }
        //        else
        //        {
        //            result = true;
        //            for (i = 0; i <= AAction.FBInvocationStatus.OutputVariableNames.Count - 2; i++)
        //            {
        //                tmpVariable = VariableManager.getVariableByName(AAction.FBInvocationStatus.OutputVariableNames[i]);
        //                if ((tmpVariable != null))
        //                {
        //                    if (!(CSet.IsMember(Constants.vcWritable,tmpVariable.VarClass)))
        //                    {
        //                        result = false;
        //                        ab.ErrorDescriptions = "Variable \"" + AAction.FBInvocationStatus.OutputVariableNames[i] + "\" assigned to function block output pin can not be accessed for writing!";
        //                        ab.Error = true;
        //                        break;
        //                    }
        //                    else
        //                    {
        //                        if (!TypeManager.Instance.IsSubType(tmpVariable.VariableType(TypeManager.Instance).Name, tmpFBProperty.getOutputPinType(i)))
        //                        {
        //                            result = false;
        //                            ab.ErrorDescriptions = "Type of variable \"" + AAction.FBInvocationStatus.OutputVariableNames[i] + "\" assigned to function block output pin is not of correct type!";
        //                            ab.Error = true;
        //                            break;
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    return result;
        //}

        //public bool CheckFBInvocationAction(TSFCActionBlock ab, TAction AAction)
        //{
        //    bool result = false;
        //    VariableBase tmpVariable = null;
        //    POU tmpFBProperty = null;
        //    tmpVariable = VariableManager.getVariableByName(AAction.FBInvocationStatus.FBName);
        //    result = false;
        //    if ((tmpVariable == null) || (tmpVariable.VariableType(TypeManager.Instance) == null))
        //    {
        //        ab.ErrorDescriptions = "Invalid function block in action block (" + AAction.FBInvocationStatus.FBName + ")!";
        //        ab.Error = true;
        //    }
        //    else
        //    {
        //        if (!(tmpVariable is FBInstance))
        //        {
        //            ab.ErrorDescriptions = "Invalid function block in action block (" + AAction.FBInvocationStatus.FBName + ")!";
        //            ab.Error = true;
        //        }
        //        tmpFBProperty = ((FBInstance)tmpVariable).FB;
        //        //tmpFBProperty = FunctionBlockDepository.getFB(tmpVariable.VariableType(TypeManager.Instance).Name);
        //        if (tmpFBProperty == null)
        //        {
        //            ab.ErrorDescriptions = "Invalid function block in action block (" + AAction.FBInvocationStatus.FBName + ")!";
        //            ab.Error = true;
        //        }
        //        else
        //        {
        //            result = CheckInputVariables(ab,AAction) && CheckOutputVariables(ab,AAction);
        //        }
        //    }
        //    return result;
        //}

        #endregion

        //        public bool CheckActionBlock(TSFCActionBlock AActionBlock)
        //        {
        //            bool result = false;
        //            TAction tmpAction = null;
        //            if (AActionBlock.IsBooleanAction)
        //            {
        //                result = CheckBooleanAction(VariableManager.getVariableByName(AActionBlock.Variable));
        //            }
        //            else
        //            {
        //                tmpAction = SFCEditor.ActionList.getActionByName(AActionBlock.Variable);
        //                if( tmpAction.ActionType == TActionType.Assignment)
        //                {
        //                    result = CheckAssignmentAction(tmpAction);
        //                }
        //                else if(tmpAction.ActionType == TActionType.FBInvocation)
        //                {
        //                    result = CheckFBInvocationAction(tmpAction);
        //                }
        //                else 
        //                {
        //                    result = false;
        //                    ErrorMessage = "Function block action type not valid!";
        //                }
        //            }
        //            if (!result)
        //            {
        //                FErrorElement = AActionBlock;
        //				AActionBlock.Error = true;
        //				AActionBlock.ErrorDescriptions = ErrorMessage;
        //			}
        //            return result;
        //        }
        //
        public bool StepFound(string AStepName, SFCElement ASFCElement)
        {
            bool result;
            if (ASFCElement is SFCStep)
            {
                result = AStepName.ToUpper() == ASFCElement.Variable.ToUpper();
            }
            else
            {
                result = false;
                int i;
                for (i = 0; i <= ASFCElement.Count - 1; i++)
                {
                    if (StepFound(AStepName, ASFCElement.getSFCElement(i))) 
                    {
                        result = true;
                        break;
                    }
                }
            }
            return result;
        }

        //        public bool CheckSFCElement(TSFCElement ASFCElement, TSFCElementType AElementType)
        //        {
        //            bool result = false;
        //            int i = 0;
        //			switch (AElementType)
        //			{
        //				case  TSFCElementType.SFC:
        //				{
        //					result = CheckSFCElement(ASFCElement.SubElements[0], TSFCElementType.Step) && CheckSFCElement(ASFCElement.SubElements[1], TSFCElementType.Branch) && CheckSFCElement(ASFCElement.SubElements[2], TSFCElementType.Step);
        //					break;
        //				}
        //				case TSFCElementType.Branch    :	goto case TSFCElementType.ANDBranch;
        //				case TSFCElementType.ORBranch  : goto case TSFCElementType.ANDBranch;
        //				case TSFCElementType.ANDBranch : 
        //				{
        //					result = CheckBranch((TSFCBranch)ASFCElement);
        //					break;
        //				}
        //				case TSFCElementType.Step:
        //				{
        //					result = CheckStep((TSFCStep)ASFCElement);
        //					break;
        //				}
        //				case TSFCElementType.Transition:
        //				{
        //					result = CheckTransition(((TSFCTransition)ASFCElement));
        //					break;
        //				}
        //				case TSFCElementType.ActionBlock:
        //				{
        //					result = CheckActionBlock((TSFCActionBlock)ASFCElement);
        //					break;
        //				}
        //				case TSFCElementType.MacroStep:
        //				{
        //					result = true;
        //					break;
        //				}
        //				case TSFCElementType.AND:
        //				{
        //					result = true;
        //					for (i = 0; i <= ASFCElement.Count - 1; i++)
        //					{
        //						if (!CheckSFCElement(ASFCElement.SubElements[i], TSFCElementType.ANDBranch))
        //						{
        //							result = false;
        //			//				break;
        //						}
        //					}
        //					break;
        //				}
        //				case TSFCElementType.OR:
        //				{
        //					result = true;
        //					for (i = 0; i <= ASFCElement.Count - 1; i++)
        //					{
        //						if (!CheckSFCElement(ASFCElement.SubElements[i], TSFCElementType.ORBranch))
        //						{
        //							result = false;
        //			//				break;
        //						}
        //					}
        //					break;
        //				}
        //				case TSFCElementType.Loop:
        //				{
        //					result = CheckSFCElement(ASFCElement.SubElements[0], TSFCElementType.ORBranch) && CheckSFCElement(ASFCElement.SubElements[1], TSFCElementType.Transition) && CheckSFCElement(ASFCElement.SubElements[2], TSFCElementType.Transition);
        //					break;
        //				}
        //				case TSFCElementType.Jump:
        //				{
        //					result = StepFound((((TSFCJump)ASFCElement)).Variable, SFCEditor.SFC);
        //					break;
        //				}
        //				case TSFCElementType.Comment:
        //				{
        //					result = true;
        //					break;
        //				}
        //				default:
        //				{
        //					result = false;
        //					break;
        //				}
        //			}
        //            return result;
        //        }
        //
        //        public bool CheckSFCElement(TSFCElement ASFCElement)
        //        {
        //            bool result = false;
        //            if ((ASFCElement is TSFCORBranch))
        //            {
        //                result = CheckSFCElement(ASFCElement, TSFCElementType.ORBranch);
        //            }
        //            else
        //            {
        //                if ((ASFCElement is TSFCOR))
        //                {
        //                    result = CheckSFCElement(ASFCElement, TSFCElementType.OR);
        //                }
        //                else
        //                {
        //                    if ((ASFCElement is TSFCANDBranch))
        //                    {
        //                        result = CheckSFCElement(ASFCElement, TSFCElementType.ANDBranch);
        //                    }
        //                    else
        //                    {
        //                        if ((ASFCElement is TSFCAND))
        //                        {
        //                            result = CheckSFCElement(ASFCElement, TSFCElementType.AND);
        //                        }
        //                        else
        //                        {
        //                            if ((ASFCElement is TSFCBranch))
        //                            {
        //                                result = CheckSFCElement(ASFCElement, TSFCElementType.ORBranch);
        //                            }
        //                            else
        //                            {
        //                                if ((ASFCElement is TSFCStep))
        //                                {
        //                                    result = CheckSFCElement(ASFCElement, TSFCElementType.Step);
        //                                }
        //                                else
        //                                {
        //                                    if ((ASFCElement is TSFCActionBlock))
        //                                    {
        //                                        result = CheckSFCElement(ASFCElement, TSFCElementType.ActionBlock);
        //                                    }
        //                                    else
        //                                    {
        //                                        if ((ASFCElement is TSFCMacroStep))
        //                                        {
        //                                            result = CheckSFCElement(ASFCElement, TSFCElementType.MacroStep);
        //                                        }
        //                                        else
        //                                        {
        //                                            if ((ASFCElement is TSFCTransition))
        //                                            {
        //                                                result = CheckSFCElement(ASFCElement, TSFCElementType.Transition);
        //                                            }
        //                                            else
        //                                            {
        //                                                if ((ASFCElement is TSFCJump))
        //                                                {
        //                                                    result = CheckSFCElement(ASFCElement, TSFCElementType.Jump);
        //                                                }
        //                                                else
        //                                                {
        //                                                    if ((ASFCElement is TSFCLoop))
        //                                                    {
        //                                                        result = CheckSFCElement(ASFCElement, TSFCElementType.Loop);
        //                                                    }
        //                                                    else
        //                                                    {
        //                                                        if ((ASFCElement is TSFCComment))
        //                                                        {
        //                                                            result = CheckSFCElement(ASFCElement, TSFCElementType.Comment);
        //                                                        }
        //                                                        else
        //                                                        {
        //                                                            result = CheckSFCElement(ASFCElement, TSFCElementType.None);
        //                                                        }
        //                                                    }
        //                                                }
        //                                            }
        //                                        }
        //                                    }
        //                                }
        //                            }
        //                        }
        //                    }
        //                }
        //            }
        //            return result;
        //        }
        //
        //        public bool CheckSFCSequence(TSFCElement ASFCElement, ref TTransitionStatus ATransitionStatus)
        //        {
        //            bool result = false;
        //			TTransitionStatus tmpTS   = TTransitionStatus.Begin ;
        //			TTransitionStatus SavedTS = TTransitionStatus.Begin;
        //			int i = 0;
        //			if ((ASFCElement is TSFC))
        //			{
        //				if (CheckSFCSequence(ASFCElement.SubElements[1],ref tmpTS))
        //				{
        //					if (tmpTS == TTransitionStatus.Both)
        //					{
        //						result = true;
        //					}
        //					else
        //					{
        //						if ((tmpTS == TTransitionStatus.None) || (tmpTS == TTransitionStatus.End))
        //						{
        //							result = false;
        //							if (ASFCElement.SubElements[1].Count == 0)
        //							{
        //								ASFCElement.SubElements[1].Error = true;
        //								ASFCElement.SubElements[1].ErrorDescriptions = "Transition expected!";
        //							}
        //							else
        //							{
        //								ASFCElement.SubElements[1].SubElements[0].Error = true;
        //								ASFCElement.SubElements[1].SubElements[0].ErrorDescriptions = "Transition expected!";
        //							}
        //							}
        //						else
        //						{
        //							if (tmpTS == TTransitionStatus.Begin)
        //							{
        //								result = false;
        //								ASFCElement.SubElements[2].Error = true;
        //								ASFCElement.SubElements[2].ErrorDescriptions = "Transition expected!";
        //							}
        //							else
        //							{
        //								result = false;
        //								ASFCElement.SubElements[1].Error = true;
        //								ASFCElement.SubElements[1].ErrorDescriptions = "SFC can not be empty!";
        //							}
        //						}
        //					}
        //				}
        //				else
        //				{
        //					result = false;
        //				}
        //			}
        //			else
        //			{
        //				if (ASFCElement is TSFCStep)
        //				{
        //					ATransitionStatus = TTransitionStatus.None;
        //					result = true;
        //				}
        //				else
        //				{
        //					if (ASFCElement is TSFCMacroStep)
        //					{
        //						ATransitionStatus = TTransitionStatus.None;
        //						result = true;
        //					}
        //					else
        //					{
        //						if (ASFCElement is TSFCTransition)
        //						{
        //							ATransitionStatus = TTransitionStatus.Both;
        //							result = true;
        //						}
        //						else
        //						{
        //							if (ASFCElement is TSFCJump)
        //							{
        //								ATransitionStatus = TTransitionStatus.Both;
        //								result = true;
        //							}
        //							else
        //							{
        //								if (ASFCElement is TSFCComment)
        //								{
        //									ATransitionStatus = TTransitionStatus.Nil;
        //									result = true;
        //								}
        //								else
        //								{
        //									if (ASFCElement is TSFCLoop)
        //									{
        //										if (CheckSFCSequence(ASFCElement.SubElements[0],ref tmpTS))
        //										{
        //											if (tmpTS == TTransitionStatus.None)
        //											{
        //												result = true;
        //												ATransitionStatus = TTransitionStatus.End;
        //											}
        //											else
        //											{
        //												result = false;
        //												if (ASFCElement.SubElements[0].Count == 0)
        //												{
        //													ASFCElement.SubElements[0].Error = true;
        //												}
        //												else
        //												{
        //													if (tmpTS == TTransitionStatus.Begin)
        //													{
        //														ASFCElement.SubElements[0].SubElements[0].Error = true;
        //													}
        //													else
        //													{
        //														ASFCElement.SubElements[0].getElement(ASFCElement.SubElements[0].Count - 1).Error = true;
        //													}
        //												}
        //												ASFCElement.Error = true;
        //												ASFCElement.ErrorDescriptions = "Step expected!";
        //											}
        //										}
        //										else
        //										{
        //											result = false;
        //										}
        //									}
        //									else
        //									{
        //										if ((ASFCElement is TSFCOR) || (ASFCElement is TSFCAND))
        //										{
        //											result = true;
        //											for (i = 0; i <= ASFCElement.Count - 1; i++)
        //											{
        //												if (!CheckSFCSequence(ASFCElement.SubElements[i],ref ATransitionStatus))
        //												{
        //													result = false;
        //													break;
        //												}
        //											}
        //										}
        //										else
        //										{
        //											if (ASFCElement is TSFCBranch)
        //											{
        //												if (ASFCElement.Count == 0)
        //												{
        //													result = true;
        //													ATransitionStatus = TTransitionStatus.Nil;
        //												}
        //												else
        //												{
        //													SavedTS = TTransitionStatus.Nil;
        //													result = true;
        //													for (i = 0; i <= ASFCElement.Count - 1; i++)
        //													{
        //														if (CheckSFCSequence(ASFCElement.SubElements[i],ref tmpTS))
        //														{
        //															if (tmpTS != TTransitionStatus.Nil)
        //															{
        //																if (SavedTS == TTransitionStatus.Nil)
        //																{
        //																	SavedTS = tmpTS;
        //																}
        //																else
        //																{
        //																	if ((SavedTS == TTransitionStatus.None) && (tmpTS == TTransitionStatus.Begin))
        //																	{
        //																		SavedTS = TTransitionStatus.None;
        //																	}
        //																	else
        //																	{
        //																		if ((SavedTS == TTransitionStatus.None) && (tmpTS == TTransitionStatus.Both))
        //																		{
        //																			SavedTS = TTransitionStatus.End;
        //																		}
        //																		else
        //																		{
        //																			if ((SavedTS == TTransitionStatus.Begin) && (tmpTS == TTransitionStatus.Begin))
        //																			{
        //																				SavedTS = TTransitionStatus.Begin;
        //																			}
        //																			else
        //																			{
        //																				if ((SavedTS == TTransitionStatus.Begin) && (tmpTS == TTransitionStatus.Both))
        //																				{
        //																					SavedTS = TTransitionStatus.Both;
        //																				}
        //																				else
        //																				{
        //																					if ((SavedTS == TTransitionStatus.Both) && (tmpTS == TTransitionStatus.None))
        //																					{
        //																						SavedTS = TTransitionStatus.Begin;
        //																					}
        //																					else
        //																					{
        //																						if ((SavedTS == TTransitionStatus.Both) && (tmpTS == TTransitionStatus.End))
        //																						{
        //																							SavedTS = TTransitionStatus.Both;
        //																						}
        //																						else
        //																						{
        //																							if ((SavedTS == TTransitionStatus.End) && (tmpTS == TTransitionStatus.None))
        //																							{
        //																								SavedTS = TTransitionStatus.None;
        //																							}
        //																							else
        //																							{
        //																								if ((SavedTS == TTransitionStatus.End) && (tmpTS == TTransitionStatus.End))
        //																								{
        //																									SavedTS = TTransitionStatus.End;
        //																								}
        //																								else
        //																								{
        //																									result = false;
        //																									ASFCElement.SubElements[i].Error = true;
        //																									ASFCElement.SubElements[i].ErrorDescriptions = "Step and transition sequence is not correct!";
        //																									break;
        //																								}
        //																							}
        //																						}
        //																					}
        //																				}
        //																			}
        //																		}
        //																	}
        //																}
        //															}
        //															else
        //															{
        //															}
        //														}
        //														else
        //														{
        //															result = false;
        //															break;
        //														}
        //													}
        //													ATransitionStatus = SavedTS;
        //												}
        //											}
        //											else
        //											{
        //												result = false;
        //											}
        //										}
        //									}
        //								}
        //							}
        //						}
        //					}
        //				}
        //			}
        //			if (result)
        //			{
        //				if (ASFCElement is TSFCANDBranch)
        //				{
        //					if ((ATransitionStatus == TTransitionStatus.Nil) || (ATransitionStatus == TTransitionStatus.Begin) || (ATransitionStatus == TTransitionStatus.Both))
        //					{
        //						result = false;
        //						if (ASFCElement.Count == 0)
        //						{
        //							ASFCElement.Error = true;
        //							ASFCElement.ErrorDescriptions = "AND Branch must start with a Step";
        //						}
        //						else
        //						{
        //							ASFCElement.SubElements[0].Error = true;
        //							ASFCElement.SubElements[0].ErrorDescriptions = "AND Branch must start with a Step";
        //						}
        //					}
        //					else
        //					{
        //						if (ATransitionStatus == TTransitionStatus.End)
        //						{
        //							result = false;
        //							if (ASFCElement.SubElements[0].Count == 0)
        //							{
        //								ASFCElement.Error = true;
        //								ASFCElement.ErrorDescriptions = "AND Branch must be finished with a Step";
        //							}
        //							else
        //							{
        //								ASFCElement.getElement(ASFCElement.Count - 1).Error = true;
        //								ASFCElement.getElement(ASFCElement.Count - 1).ErrorDescriptions = "AND Branch must be finished with a Step";
        //							}
        //						}
        //						else
        //						{
        //						}
        //					}
        //				}
        //				else
        //				{
        //					if (ASFCElement is TSFCORBranch)
        //					{
        //						if ((ATransitionStatus == TTransitionStatus.Nil) || (ATransitionStatus == TTransitionStatus.End) || (ATransitionStatus == TTransitionStatus.None))
        //						{
        //							result = false;
        //							if (ASFCElement.Count == 0)
        //							{
        //								ASFCElement.Error = true;
        //								ASFCElement.ErrorDescriptions = "OR Branch must start with a Transition";
        //							}
        //							else
        //							{
        //								ASFCElement.SubElements[0].Error = true;
        //								ASFCElement.SubElements[0].ErrorDescriptions = "OR Branch must start with a Transition";
        //							}
        //						}
        //						else
        //						{
        //							if (ATransitionStatus == TTransitionStatus.Begin)
        //							{
        //								result = false;
        //								if (ASFCElement.Count == 0)
        //								{
        //									ASFCElement.Error = true;
        //									ASFCElement.ErrorDescriptions = "OR Branch must be finished with a Transition";
        //								}
        //								else
        //								{
        //									ASFCElement.getElement(ASFCElement.Count - 1).Error = true;
        //									ASFCElement.getElement(ASFCElement.Count - 1).ErrorDescriptions = "OR Branch must be finished with a Transition";
        //								}
        //							}
        //						}
        //					}
        //				}
        //			}
        //			return result;
        //        }
        //
        public void CompileSFCElement(List<StepR> TopSteps, List<TransitionR> TopTransitions, List<StepR> StopSteps,
                                      List<TransitionR> StopTransitions, SFCElement ASFCElement)
        {
            // TopSteps: The list of Step(s) axactly before ASFCElement.
            // TopTransitions: The list of Transition(s) axactly before ASFCElement.
            // StopSteps: Returns the list of Step(s) that ASFCElement terminates with them.
            // StopTransitions: Returns the list of Transition(s) that ASFCElement terminates with them.
            try
            {
                TransitionR tmpTransition;
                StepR tmpStep;
                List<StepR> GarbageStepList;
                List<TransitionR> GarbageTransitionList;
                List<StepR> tmpStopStepList;
                List<TransitionR> tmpStopTransitionList;
                int i = 0;
                StopSteps.Clear();
                StopTransitions.Clear();
                if (ASFCElement is SFCComment)
                {
                    if ((TopSteps != null))
                    {
                        foreach (StepR topStep in TopSteps)
                        {
                            // just copy the list of Start Steps/Transitions to Stop Steps/Transitions
                            StopSteps.Add(topStep);
                        }
                    }
                    if ((TopTransitions != null))
                    {
                        foreach (TransitionR topTransition in TopTransitions)
                        {
                            StopTransitions.Add(topTransition);
                        }
                    }
                }
                else
                {
                    if (ASFCElement is SFCTransitionBlock)
                    {
                        SFCTransitionBlock sfcTransitionBlock = ASFCElement as SFCTransitionBlock;
                        tmpTransition = new TransitionR();
                        tmpTransition.Condition = sfcTransitionBlock.Condition;
                        tmpTransition.Negate = sfcTransitionBlock.Negate;
                        tmpTransition.Expression = sfcTransitionBlock.Expression;
                        tmpTransition.TransitionID = transitions.Count;
                        tmpTransition.GeneralID = ((SFCTransitionBlock)ASFCElement).LocalId;
                        tmpTransition.TransitionName = sfcTransitionBlock.Name;
                        tmpTransition.IsBooleanTransition = sfcTransitionBlock.IsBooleanTransition;
                        transitions.Add(tmpTransition);
                        StopTransitions.Add(tmpTransition);
                        if ((TopSteps != null))
                        {
                            foreach (StepR topStep in TopSteps)
                            {
                                topStep.setTransition(tmpTransition);
                            }
                        }
                    }
                    else
                    {
                        if (ASFCElement is SFCStep)
                        {
                            tmpStep = new StepR();
                            tmpStep.StepIndex = steps.Count;
                            tmpStep.Name = ASFCElement.Variable;
                            CompileActionBlocks((SFCStep)ASFCElement, tmpStep);
                            steps.Add(tmpStep);
                            StopSteps.Add(tmpStep);
                            if ((TopTransitions != null))
                            {
                                foreach (TransitionR topTransition in TopTransitions)
                                {
                                    topTransition.setDownStep(tmpStep);
                                }
                            }
                        }
                        else
                        {
                            if (ASFCElement is SFCOR)
                            {
                                tmpStopTransitionList = new List<TransitionR>();
                                GarbageStepList = new List<StepR>();
                                foreach (SFCElement subElement in ASFCElement.SubElements)
                                {
                                    tmpStopTransitionList.Clear();
                                    GarbageStepList.Clear();
                                    CompileSFCElement(TopSteps, null, GarbageStepList, tmpStopTransitionList,
                                                      subElement);
                                    foreach (TransitionR stopTransition in tmpStopTransitionList)
                                    {
                                        StopTransitions.Add(stopTransition);
                                    }
                                }
                            }
                            else
                            {
                                if (ASFCElement is SFCAND)
                                {
                                    tmpStopStepList = new List<StepR>();
                                    GarbageTransitionList = new List<TransitionR>();
                                    foreach (SFCElement subElement in ASFCElement)
                                    {
                                        tmpStopStepList.Clear();
                                        GarbageTransitionList.Clear();
                                        CompileSFCElement(null, TopTransitions, tmpStopStepList, GarbageTransitionList,
                                                          subElement);
                                        foreach (StepR stopStep in tmpStopStepList)
                                        {
                                            StopSteps.Add(stopStep);
                                        }
                                    }
                                }
                                else
                                {
                                    if (ASFCElement is SFCLoop)
                                    {
                                        tmpStopStepList = new List<StepR>();
                                        tmpStopTransitionList = new List<TransitionR>();
                                        GarbageStepList = new List<StepR>();
                                        GarbageTransitionList = new List<TransitionR>();
                                        // Loop repeating Transition
                                        CompileSFCElement(null, null, GarbageStepList, tmpStopTransitionList,
                                                          ASFCElement.getSFCElement(ASFCElement.SubElements.Count - 1));
                                        TopTransitions.Add(tmpStopTransitionList[0]);
                                        // Loop ParentBody
                                        CompileSFCElement(null, TopTransitions, tmpStopStepList, GarbageTransitionList,
                                                          ASFCElement.getSFCElement(0));
                                        foreach (StepR stopStep in tmpStopStepList)
                                        {
                                            // Connect the Loop ParentBody to the Loop repeating Transition
                                            tmpStopTransitionList[0].AddUpStep(stopStep);
                                            tmpStopStepList[i].setTransition(tmpStopTransitionList[0]);
                                        }
                                        // Loop ending Transition
                                        CompileSFCElement(tmpStopStepList, null, GarbageStepList, StopTransitions,
                                                          ASFCElement.getSFCElement(ASFCElement.SubElements.Count - 2));
                                    }
                                    else
                                    {
                                        if (ASFCElement is SFCJump)
                                        {
                                            GarbageStepList = new List<StepR>();
                                            tmpStopTransitionList = new List<TransitionR>();
                                            if (((SFCJump)ASFCElement).Reverse)
                                            {
                                                CompileSFCElement(TopSteps, null, GarbageStepList, StopTransitions,
                                                                  ASFCElement.getSFCElement(1));
                                                CompileSFCElement(TopSteps, null, GarbageStepList, tmpStopTransitionList,
                                                                  ASFCElement.getSFCElement(0));
                                            }
                                            else
                                            {
                                                CompileSFCElement(TopSteps, null, GarbageStepList, StopTransitions,
                                                                  ASFCElement.getSFCElement(0));
                                                CompileSFCElement(TopSteps, null, GarbageStepList, tmpStopTransitionList,
                                                                  ASFCElement.getSFCElement(1));
                                            }
                                            foreach (TransitionR stopTransition in tmpStopTransitionList)
                                            {
                                                JumpTransitions.Add(stopTransition);
                                            }
                                            Jumps.Add(ASFCElement as SFCJump);
                                        }
                                        else
                                        {
                                            if (ASFCElement is SFCBranch && ASFCElement.SubElements.Count > 0)
                                            {
                                                CompileSFCElement(TopSteps, TopTransitions, StopSteps, StopTransitions,
                                                                  ASFCElement.getSFCElement(0));
                                                tmpStopStepList = new List<StepR>();
                                                tmpStopTransitionList = new List<TransitionR>();
                                                for (i = 1; i <= ASFCElement.Count - 1; i++)
                                                {
                                                    tmpStopStepList.Clear();
                                                    tmpStopTransitionList.Clear();
                                                    foreach (StepR stopStep in StopSteps)
                                                    {
                                                        tmpStopStepList.Add(stopStep);
                                                    }
                                                    foreach (TransitionR stopTransition in StopTransitions)
                                                    {
                                                        tmpStopTransitionList.Add(stopTransition);
                                                    }
                                                    CompileSFCElement(tmpStopStepList, tmpStopTransitionList, StopSteps,
                                                                      StopTransitions, ASFCElement.getSFCElement(i));
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void CheckJumps(StepR AStep, StringList VisitedSteps)
        {
            if (VisitedSteps.IndexOf(AStep.Name) < 0)
            {
                VisitedSteps.Add(AStep.Name);
                int i = 0;
                while (i < Jumps.Count)
                {
                    if (Jumps[i].Variable == AStep.Name)
                    {
                        JumpTransitions[i].setDownStep(AStep);
                        Jumps.RemoveAt(i);
                        JumpTransitions.RemoveAt(i);
                    }
                    else
                    {
                        i++;
                    }
                }
                if (Jumps.Count > 0)
                {
                    for (i = 0; i <= AStep.getTransitionCount() - 1; i++)
                    {
                        int j;
                        for (j = 0; j <= AStep.getTransition(i).getDownStepCount() - 1; j++)
                        {
                            CheckJumps(AStep.getTransition(i).getDownStep(j), VisitedSteps);
                        }
                    }
                }
            }
        }

        #endregion

        #region Compile Methods

        public bool Compile(ErrorElementCollection list, out Dictionary<string, string> generatedCode)
        {
            bool result;
            generatedCode = new Dictionary<string, string>();

            StepR StopStep;
            TransitionR tmpTransition;
            List<StepR> tmpStartStepList;
            StringList VisitedSteps;
            try
            {
                steps.Clear();
                JumpTransitions.Clear();
                Jumps.Clear();
                transitions.Clear();
                FTransitionsList.Clear();
                actions.Clear();
                actionBlocks.Clear();
                //CompileActions();

                StopStep = new StepR();
                StopStep.StepIndex = steps.Count;
                StopStep.Name = SFCBody.SFC.getSFCElement(2).Variable;
                steps.Add(StopStep);
                //  AddActions();
                //Compiling StopStep's ActionBlocks
                CompileActionBlocks((SFCStep)(SFCBody.SFC.SubElements[2]), StopStep);

                //Adding SFCRestartLoop Transition
                tmpTransition = FStartStep.AddTransition();
                tmpTransition.Condition = "true";
                tmpTransition.TransitionID = transitions.Count;
                tmpTransition.TransitionName = "truetransitionRestart"; ///???
                transitions.Add(tmpTransition);

                StopStep.setTransition(tmpTransition);

                FStartStep = tmpTransition.AddDownStep();
                FStartStep.StepIndex = steps.Count;
                FStartStep.Name = SFCBody.SFC.getSFCElement(0).Variable;
                steps.Add(FStartStep);
                //Compiling StartStep's ActionBlocks
                CompileActionBlocks((SFCStep)SFCBody.SFC.SubElements[0], FStartStep);

                tmpStartStepList = new List<StepR>();
                List<TransitionR> tmpStopTransitionList = new List<TransitionR>();
                tmpStartStepList.Add(FStartStep);
                List<StepR> GarbageStepList = new List<StepR>();
                CompileSFCElement(tmpStartStepList, null, GarbageStepList, tmpStopTransitionList,
                                  SFCBody.SFC.getSFCElement(1));

                foreach (TransitionR stopTransition in tmpStopTransitionList)
                {
                    stopTransition.setDownStep(StopStep);
                }

                VisitedSteps = new StringList();
                VisitedSteps.Sorted = true;
                if (Jumps.Count > 0)
                {
                    CheckJumps(FStartStep, VisitedSteps);
                }
            }
            catch (Exception ex)
            {
                MainManager.WriteError(ex);
                return false;
            }


            try
            {
                CreateCode(out generatedCode);
                result = true;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                result = false;
            }

            return result;
        }

        public void CompileActionBlocks(SFCStep ASFCStep, StepR AStepR)
        {
            try
            {
                ActionBlockR tmpActionBlock;
                DataTypes.SFCAction tmpAction;
                foreach (SFCElement subElement in ASFCStep.SubElements)
                {
                    try
                    {
                        tmpActionBlock = new ActionBlockR();
                        var sfcActionBlock = (SFCActionBlock)subElement;
                        tmpActionBlock.ActionBlockName = sfcActionBlock.Name; //.Variable
                        tmpActionBlock.ActionName = sfcActionBlock.Variable; //.Variable
                        tmpActionBlock.IsBooleanAction = sfcActionBlock.IsBooleanAction;
                        tmpActionBlock.ActionQualifier = sfcActionBlock.ActionQualifier;
                        if (sfcActionBlock.IsvariableTime)
                            tmpActionBlock.ActionTime = sfcActionBlock.VariableRefrence.GetCode(0);// sfcElem.ActionTime;
                        else if (sfcActionBlock.ActionTimeExpr != null)
                            tmpActionBlock.ActionTime = sfcActionBlock.ActionTimeExprDouble.ToString();//.ActionTimeExpr.GetCode();
                        else tmpActionBlock.ActionTime = "";
                        tmpActionBlock.IsVariableTime = sfcActionBlock.IsvariableTime;
                        tmpActionBlock.ActionBlockIndex = actionBlocks.Count;
                        tmpActionBlock.ResultVariable = sfcActionBlock.ResultVariable;
                        // tmpActionBlock.Name = sfcElem.Variable;
                        actionBlocks.Add(tmpActionBlock);
                        AStepR.setActionBlock(tmpActionBlock);
                        if (/*ke860905*//*sfcElem.IsBooleanAction && */actions.IndexOf(tmpActionBlock.ActionBlockName) == -1)
                        {
                            // if action block is a boolean action block then add the boolean variable to the list of actions
                            tmpAction = new DataTypes.SFCAction(SFCBody.PouBase);
                            tmpAction.SetName(tmpActionBlock.ActionName,false); 
                            //tmpAction.IsBooleanAction = true;
                            actions.Add(tmpAction);
                        }
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        #endregion

        #region Create Code

        public string ConvertPOUName(string POUName)
        {
            string result;
            result = POUName.ToLower();
            result = Char.ToUpper(result[0]) + result.Substring(1, result.Length - 1);
            return result;
        }

        public void ClearIndent()
        {
            indentCount = 0;
        }

        public void IncIndent(int i)
        {
            indentCount = INDENT_SIZE * i + indentCount;
        }

        public void DecIndent(int i)
        {
            indentCount = -INDENT_SIZE * i + indentCount;
            if (indentCount < 0)
            {
                indentCount = 0;
            }
        }

        public string Blanks()
        {
            string result;
            int j;
            result = "";
            for (j = 1; j <= indentCount; j++)
            {
                result = result + ' ';
            }
            return result;
        }

        public void GoToNextLine()
        {
            compiledString = compiledString + "\r\n" + Blanks();
        }

        public void AddToLine(string S)
        {
            compiledString = compiledString + S;
        }

        public void AddLine(string S)
        {
            compiledString += S;
            compiledString += "\r\n" + Blanks();
        }

        public string ArrangeNum(string AString)
        {
            string result;
            int tmpValue;

            while (AString.IndexOf("_") >= 0)
            {
                AString.Remove(AString.IndexOf("_"), 1);
            }
            if (AString.IndexOf("16#") >= 0)
            {
                result = "0x" + AString.Substring(3, AString.Length - 3);
            }
            else
            {
                if (AString.IndexOf("8#") >= 0)
                {
                    result = '0' + AString.Substring(2, AString.Length - 2);
                }
                else
                {
                    if (AString.IndexOf("2#") >= 0)
                    {
                        tmpValue = 0;
                        int i;
                        for (i = 3; i <= AString.Length; i++)
                        {
                            if (AString[i - 1] == '1')
                            {
                                tmpValue = tmpValue << 1 + 1;
                            }
                            else
                            {
                                tmpValue = tmpValue << 1;
                            }
                        }
                        result = (tmpValue.ToString("x"));
                    }
                    else
                    {
                        result = AString;
                    }
                }
            }
            return result;
        }

        public string ArrangeString(string AString)
        {
            string result;
            int i;
            bool SpecialChar;
            result = "\"";
            SpecialChar = false;
            for (i = 2; i <= AString.Length - 1; i++)
            {
                if (SpecialChar)
                {
                    switch (AString[i - 1])
                    {
                        case '$':
                            {
                                result = result + '$';
                                break;
                            }
                        case '\'':
                            {
                                result = result + '\'';
                                break;
                            }
                        case 'N':
                            goto case 'n';
                        case 'n':
                            {
                                // 'L', 'l': result := result + '\?';
                                result = result + "\\n";
                                break;
                            }
                        case 'R':
                            goto case 'r';
                        case 'r':
                            {
                                // 'P', 'p': result := result + '\?';
                                result = result + "\\r";
                                break;
                            }
                        case 'T':
                            goto case 't';
                        case 't':
                            {
                                result = result + "\\t";
                                break;
                            }
                        default:
                            {
                                // '0'..'9', 'a'..'z', 'A'..'Z':
                                result = result + AString[i - 1]; // This must never occur
                                break;
                            }
                    } //case end

                    SpecialChar = false;
                }
                else
                {
                    switch (AString[i])
                    {
                        case '$':
                            {
                                SpecialChar = true;
                                break;
                            }
                        case '\"':
                            {
                                result = result + "\\\"";
                                break;
                            }
                        case '\\':
                            {
                                result = result + "\\\\";
                                break;
                            }
                        default:
                            {
                                result = result + AString[i];
                                break;
                            }
                    } //case end
                }
            }
            result = result + '\"';
            return result;
        }

        public string ConvertVariableName(string AName)
        {
            string result;
            result = "";
            for (int i = 1; i <= AName.Length; i++)
            {
                if (AName[i] == '.' || AName[i] == '[')
                {
                    result = result + "__";
                }
                else if (AName[i] == '-')
                {
                    result = result + '_';
                }
                else if (AName[i] == ']')
                {
                }
                else
                {
                    result = result + AName[i];
                }
            }
            return result;
        }

        public string CreateActionsInit()
        {
            string result = "";
            result += "// --------- Intializing Actions ------------\r\n";

            if (StaticNums.isCSharp) //C#
            {
                if (actions.Count > 0)
                {
                    result += "SFCAction tmpAction;\r\n";

                    for (int i = 0; i <= actions.Count - 1; i++)
                    {
                        SFCAction currentAction = actions[i];
                        //GoToNextLine();
                        result += "\r\n// " + currentAction.Name + "\r\n";
                        result += "tmpAction = new SFCAction(this);\r\n";
                        result += "Actions.Add(tmpAction);\r\n";
                    }
                }
            }
            else //C++
            {
                result += "ActionsCount = " + actions.Count + ";\r\n";

                if (actions.Count > 0)
                {
                    result += "Actions = static_cast<SFCAction**>(z_cpp_new_arr(ActionsCount * sizeof(SFCAction*)));\r\n";// "SFCAction* tmpAction;\r\n";
                    result += "if (!Actions) return -1; ;\r\n";

                    for (int i = 0; i <= actions.Count - 1; i++)
                    {
                        DataTypes.SFCAction currentAction = actions[i];
                        
                        string actionArrayCell = string.Format("Actions[{0}]", i);
                        //GoToNextLine();
                        result += "\r\n// " + currentAction.Name + "\r\n";
                        result += actionArrayCell + "=  static_cast<SFCAction*>(z_cpp_new(sizeof(SFCAction)));\r\n";
                        result += "new (" + actionArrayCell + ") SFCAction(this);\r\n";
                      //                        result += "Actions[" + (i) + "] = tmpAction;\r\n";
                      // result += "Actions[" + (i) + "]->VariableName = new char[" + (currentAction.Name.Length + 1) +
                      //            "];\r\n";

                        result += "strcpy( " + actionArrayCell + "->VariableName , \"" + currentAction.Name + "\");\r\n";
                    }
                }
            }
            result += "\r\n";

            return result;
        }
        public string CreateActionsDestructor()
        {
            string result = "";

            for(int w = actions.Count-1;w>=0;w--)
            {
                result += "free(Actions[" + w + "]);\r\n";
                result += "Actions[" + w + "]=NULL;\r\n";
                w--;
            }
            result += "free(Actions);";

            return result;
        }

        public string CreateRunAction()
        {
            //AddLine("private void RunActiveAction(int Index) {");
            //IncIndent(1);
            //AddLine("super.RunActiveAction(Index);");
            //AddLine("switch (Index) {");
            //IncIndent(1);
            //for (int i = 0; i <= FActions.Count - 1; i++)
            //{
            //    SFCAction currentAction = FActions[i];
            //    GoToNextLine();
            //    AddLine("case " + i.ToString() + ":");
            //    AddLine("// " + currentAction.Name);
            //    IncIndent(1);
            //    if (currentAction.IsBooleanAction)
            //    {
            //        AddLine("if (!Actions[Index].Delayed)");
            //        IncIndent(1);
            //        AddLine("if (Actions[Index].ActionQualifier != AQ_R)");
            //        IncIndent(1);
            //        AddLine("Actions[Index].BooleanVariable = true;");
            //        DecIndent(1);
            //        AddLine("else");
            //        IncIndent(1);
            //        AddLine("Actions[Index].BooleanVariable = false;");
            //        DecIndent(2);
            //    }
            //    else
            //    {
            //        if (currentAction.ActionType == TActionType.Assignment)
            //        {
            //            AddLine("if(!Actions[Index].Delayed)");
            //            IncIndent(1);
            //            AddLine(currentAction.AssignVariable + " = " + Compiler.InOrder(currentAction.AssignExpression) + ";");
            //            DecIndent(1);
            //        }
            //        else
            //        {
            //            // ActionType = actFBInvocation
            //            AddLine("if(!Actions[Index].Delayed) {");
            //            IncIndent(1);
            //            AddLine("Actions[Index].FunctionBlock = FunctionBlocks[" + (VariableManager.getFBIndex(TypeManager.Instance, currentAction.FBInvocationStatus.FBName)).ToString() + "];");

            //            POU tmpFB = FunctionBlockDepository.getFB(VariableManager.getVariableByName(currentAction.FBInvocationStatus.FBName).VariableType(TypeManager.Instance).Name);
            //            for (int j = 0; j <= tmpFB.Multiplicity - 1; j++)
            //            {
            //                //AddLine("FunctionBlocks[" + (VariableManager.getFBIndex(TypeManager.Instance,currentAction.FBInvocationStatus.FBName)).ToString() + "]." + tmpFB.getInputPinName(j) + " = " + VariableManager.FBInstances[1].  

            //                //AddLine("Actions[Index].FBInputVariables[" + (j).ToString() + "].Type = T_" + tmpFB.getInputPinType(j) + ';');
            //                //AddLine("Actions[Index].FBInputVariables[" + (j).ToString() + "].Displacement = " + (VariableManager.getDisplacement(currentAction.FBInvocationStatus.InputVariableNames[j])).ToString() + ';');
            //            }
            //            AddLine("Actions[Index].FBOutputVariableCount = " + (tmpFB.OutputCount).ToString() + ';');
            //            if (tmpFB.OutputCount > 0)
            //            {
            //                AddLine("Actions[Index].FBOutputVariables = new TVariable[tmpAction.FBOutputVariableCount];");
            //            }
            //            for (int j = 0; j <= tmpFB.OutputCount - 1; j++)
            //            {
            //                AddLine("Actions[Index].FBOutputVariables[" + (j).ToString() + "].Type = T_" + tmpFB.getOutputPinType(j) + ';');
            //                //AddLine("Actions[Index].FBOutputVariables[" + (j).ToString() + "].Displacement = " + (VariableManager.getDisplacement(currentAction.FBInvocationStatus.getOutputVariableName(j))).ToString() + ';');
            //            }


            //        }
            //    }
            //    AddLine("break;");
            //    DecIndent(1);
            //}
            //DecIndent(1);
            //AddLine("}");
            //DecIndent(1);
            //AddLine("}");

            return "";
        }

        public string CreateActionBlocksInit()
        {
            string result = "";
            result += "// Intializing ActionBlocks\r\n";
            try
            {
                if (StaticNums.isCSharp) //C#
                {
                    if (actionBlocks.Count > 0)
                    {
                        result += "SFCActionBlock tmpActionBlock;\r\n";

                        foreach (ActionBlockR ab in actionBlocks)
                        {
                            try
                            {
                                result += "\r\n// " + ab.ActionBlockName + "\r\n";

                                result += "tmpActionBlock = new SFCActionBlock(this);\r\n";
                                result += "tmpActionBlock.ActionQualifier = ActionQualifier." +
                                          BaseTypes.ActionQualifierToString(ab.ActionQualifier) + ";\r\n";
                                result += "tmpActionBlock.Action = Actions[" +
                                          (actions.IndexOf(ab.ActionBlockName)) + "]; //" + ab.actionBlockName + " \r\n";
                                result += "tmpActionBlock.Action.IsBooleanAction = " +
                                          ab.IsBooleanAction.ToString().ToLower() + ";\r\n";

                                //if (ab.IsBooleanAction &&
                                //    this.VariableManager.FindVariable(ab.actionBlockName).VarClass ==
                                //    VariableClass.Output)
                                //    result += "tmpActionBlock.Action.VariableName = \"" + ab.actionBlockName +
                                //              "Local" + "\";\r\n";
                                //else
                                result += "tmpActionBlock.Action.VariableName = \"" + ab.actionBlockName +
                                          "\";\r\n";
                                if (!ab.IsBooleanAction)
                                {
                                    result += "tmpActionBlock.Action.ActionID = " +
                                              VariableManager.Pou.Actions.IndexOf(ab.ActionName) + ";\r\n";
                                }



                                if (ab.actionTime != "")
                                    result += "tmpActionBlock.ActionTime = " + ab.actionTime + ");\r\n";

                                result += "ActionBlocks.Add(tmpActionBlock);\r\n";
                            }
                            catch (Exception e)
                            {
                                MainManager.WriteError(e);
                            }
                        }
                    }
                }
                else //C++
                {
                    try
                    {
                        result += "actionBlocksCount = " + (actionBlocks.Count) + ";\r\n";

                        if (actionBlocks.Count > 0)
                        {
                            result += " actionBlocks = static_cast<SFCActionBlock**>(z_cpp_new_arr(actionBlocksCount * sizeof(SFCActionBlock*)));\r\n";
                            result += "if(!actionBlocks)   return -1;;\r\n";
                           //   result += "SFCActionBlock* tmpActionBlock;\r\n";
                           int i = 0;
                            foreach (ActionBlockR ab in actionBlocks)
                            {
                                var actionBlockArrayCell = string.Format("actionBlocks[{0}]", i);

                                result += "\r\n// " + ab.ActionBlockName + "\r\n";
                                result += actionBlockArrayCell + " = SFCActionBlockFactory::GetInstance(" +
                                          BaseTypes.ActionQualifierToString(ab.ActionQualifier) + ", " +
                                          "Actions[" + (actions.IndexOf(ab.ActionName)) +
                                          "]);\r\n";
                                result += actionBlockArrayCell + "->sfcBase =this;\r\n";
                                result += actionBlockArrayCell + "->SetVariableName(\"" + ab.actionBlockName + "\");\r\n";
                                result += actionBlockArrayCell + "->SetIsBooleanAction(" +
                                          ab.IsBooleanAction.ToString().ToLower() + ");\r\n";
                                string bindedBoolVarName = ab.ActionName;
                                var var = this.VariableManager.FindVariable(bindedBoolVarName);

                                DataType variableRetType = null;
                                if (var!=null&&var.Type!=null)
                                    variableRetType = var.Type.SourceDT.GetLeafType();
                                if (ab.ResultVariable!=null)
                                {
                                    var = ab.ResultVariable.Variable;
                                    ab.ResultVariable.VariableManager = this.VariableManager;
                                    variableRetType = ab.ResultVariable.getResultType();
                                    if (ab.ResultVariable is StructureVarRefrence)
                                    {
                                        var sv = ab.ResultVariable as StructureVarRefrence;
                                        var recFieldType = sv.recordVariableRefrence.ResultVarType;

                                    }
                                }

                                //if (ab.IsBooleanAction && var != null && var.VarClass == VariableClass.Output)
                                //    bindedBoolVarName = bindedBoolVarName + "Local"; //bindedBoolVarName + "Variable";

                                //                        result += "tmpActionBlock->GetAction()->MonitoringActivationVariable = &" + ab.actionBlockName + ";\r\n";

                                if (ab.IsBooleanAction)
                                {
                                    var varType = variableRetType;//ke910913 var.Type.SourceDT.GetLeafType();
                                    if (varType.Name == "BOOL" || varType.Name == "BOOLEAN")
                                    {
                                        result += actionBlockArrayCell + "->SetBooleanVariable(&" + bindedBoolVarName + ");\r\n";
                                    }
                                    else
                                    {
                                        result += actionBlockArrayCell + "->SetByteVariable(&" + bindedBoolVarName + ");\r\n";
                                    }
                                    result += actionBlockArrayCell + "->SetBooleanVariableName(\"" + bindedBoolVarName +
                                              "\");\r\n";
                                }

                                result += actionBlockArrayCell + "->SetActivationVariable(&" + ab.actionBlockName + ");\r\n";

                                if (!ab.IsBooleanAction)
                                {
                                    result += actionBlockArrayCell + "->GetAction()->ActionID = " +
                                              VariableManager.Pou.Actions.IndexOf(ab.ActionName) + "; //" + ab.ActionName + "\r\n";
                                }

                                string tmpActionTime = Compiler.InOrder(ab.ActionTime);

                                if (!string.IsNullOrEmpty(tmpActionTime))
                                {
                                    result += actionBlockArrayCell + "->SetIsVariableTime(" + ab.IsVariableTime.ToString().ToLower() +
                                              ");\r\n";
                                    //TODO: NOTE: Check the time of ab.ActionTime. It should be float or double and Also
                                    //it should not have '.'. So be careful of it ;)
                                    if (ab.IsVariableTime)
                                    {
                                        result += actionBlockArrayCell + "->SetActionTimeVariable((double*)(&" + ab.ActionTime + "));\r\n";
                                    }
                                    else
                                        result += actionBlockArrayCell + "->SetActionTime(" + ab.ActionTime + ");\r\n";
                                }
                                else
                                {

                                    result += actionBlockArrayCell + "->SetActionTime(0);\r\n";
                                }
//                                result += "actionBlocks[" + (i) + "] = tmpActionBlock;\r\n";
                                i++;
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError("SFC.CreateActionBlocksInit",e);
            }            
            result += "\r\n";
            return result;
        }

        public string CreateActionBlocksDestructor()
        {
            string result = "";
            result += "// Destructing ActionBlocks\r\n";
            for (int w = actionBlocks.Count - 1; w >= 0; w--)
            {
                result += "free(actionBlocks[" + w + "]);\r\n";
                result += "actionBlocks[" + w + "]=NULL;\r\n";

                w--;
            }
            return result;
        }

        public string CreateStepsInit()
        {
            string result = "";
            result += "// ------------ Intializing Steps -------- \r\n";
            if (!StaticNums.isCSharp) //C++
            {
                result += "StepsCount = " + (steps.Count) + ";\r\n";
                if (steps.Count > 0)
                {
                    result += " Steps = static_cast<SFCStep**>(z_cpp_new_arr(StepsCount * sizeof(SFCStep*)));\r\n";
                    result += "if(!Steps)   return -1;\r\n";
                    //result += "SFCStep* tmpStep;\r\n";
                    for (int i = 0; i <= steps.Count - 1; i++)
                    {
                        StepR step = steps[i];
                        result += "// " + step.Name + "\r\n";
                        
                        var StepArrayCell = string.Format("Steps[{0}]", (i));
                        
                        result += StepArrayCell+ " =static_cast<SFCStep*>(z_cpp_new(sizeof(SFCStep)));\r\n";
                        result += "new (" + StepArrayCell + ") SFCStep(this);\r\n";
                        result += StepArrayCell + "->SetActivationVariable(&" + step.Name + ");\r\n";
                        //result += StepArrayCell + "->VariableName = new char[" + (step.Name.Length + 1) + "];\r\n";
                        result += "strcpy(" + StepArrayCell + " ->VariableName , \"" + step.Name + "\");\r\n";

                        result += StepArrayCell + "->actionBlocksCount = " + steps[i].ActionBlockCount + ";\r\n";

                        if (steps[i].ActionBlockCount > 0)
                        {
                            result += StepArrayCell + "->actionBlocks = static_cast<SFCActionBlock**>(z_cpp_new_arr("+ StepArrayCell + "->actionBlocksCount * sizeof(SFCActionBlock*)));\r\n";
                        }

                        for (int j = 0; j <= steps[i].ActionBlockCount - 1; j++)
                        {
                            result += string.Format("((SFCActionBlock**)(" + StepArrayCell + "->actionBlocks))[{0}] = actionBlocks[{1}];\r\n", j, steps[i].getActionBlock(j).ActionBlockIndex);
                        }
                        //result += string.Format("Steps[{0}] = tmpStep;\r\n", (i));
                    }
                }
            }
            else //C#
            {
                if (steps.Count > 0)
                {
                    int i = 0;
                    //result += "SFCStep tmpStep;\r\n";
                    result += "steps = new tmpStep(" + steps.Count + ")\r\n";
                    var StepArrayCell = string.Format("Steps[{0}]", (i));
                    for (i = 0; i <= steps.Count - 1; i++)
                    {
                        result += "// " + steps[i].Name + "\r\n";
                        result += StepArrayCell+"= new SFCStep(this);\r\n";
                        result += StepArrayCell + ".VariableName =\"" + steps[i].Name + "\";\r\n";
                        result += StepArrayCell + ".BooleanVariable = false;\r\n";
                        result += StepArrayCell + ".ElapsedTime = new TimeSpan(0,0,0);\r\n";

                        for (int j = 0; j <= steps[i].ActionBlockCount - 1; j++)
                        {
                            result += StepArrayCell + ".ActionBlocks.Add(ActionBlocks[" +
                                      steps[i].getActionBlock(j).ActionBlockIndex + "]);\r\n";
                        }
//                        result += "Steps.Add("+StepArrayCell+");\r\n";
                    }
                }
            }
            result += "\r\n";

            return result;
        }        
        
        public string CreateStepsDestructor()
        {
            string result = "";
           {
               for (int w = steps.Count - 1; w >= 0; w--)
               {
                   result += "free(Steps[" + w + "]);\r\n";
                   result += "Steps[" + w + "]=NULL;\r\n";
               }
               result += "free(Steps);\r\n";               
           }
            result += "\r\n";

            return result;
        }

        public string CreateTransitionsInit()
        {
            string result = "";
            result += "// ------------ Intializing Transitions -----------\r\n";
            if (!StaticNums.isCSharp) //C++
            {
                result += "TransitionsCount = " + transitions.Count + ";\r\n";
                if (transitions.Count > 0)
                {
                    result += "Transitions = static_cast<SFCTransition**>(z_cpp_new_arr(TransitionsCount * sizeof(SFCTransition*))); \r\n";
                }

                //result += "SFCTransition* tmpTransition;\r\n";
                for (int i = 0; i <= transitions.Count - 1; i++)
                {
                    var transionBlockArrayCell = string.Format("Transitions[{0}]", i);
                    TransitionR t = transitions[i];
                    result += "\r\n// " + t.TransitionName + "(" + t.NegateStr + t.Condition + ")\r\n";
                    result += transionBlockArrayCell+ " = static_cast<SFCTransition*>(z_cpp_new(sizeof(SFCTransition)));\r\n";
                    result += " new (" + transionBlockArrayCell + ") SFCTransition();\r\n";
                    if (t.TransitionName != "truetransitionRestart")
                        result += t.TransitionName + " = false;\r\n";
            //        result += "tmpTransition->LocalID=" + t.TransitionID /*i.ToString()*/+ ";\r\n";
                    result += transionBlockArrayCell + "->ID=" + t.TransitionID /*i.ToString()*/+ ";\r\n";
                    result += transionBlockArrayCell + "->GeneralID=" + t.GeneralID + ";\r\n";
                    
                    var trNameLentgth = t.NegateStr.Length + t.Condition.Length + 1;
                   // result += "Transitions[" + i + "]->Transition = new char[" +
                     //         (trNameLentgth.ToString()) + "];\r\n";
                    //     result += "Transitions[" + i.ToString() + "]->Transition = \"" + t.Condition + "\";\r\n";
                    result += "strcpy( "+transionBlockArrayCell+"->Transition , \"" /*+ t.NegateStr */+ t.Condition + "\");\r\n";

                    //   result += "Transitions[" + i.ToString() + "]->Index = " + i.ToString() + ";\r\n";
                    result += "Transitions[" + i + "]->DownStepsCount = " +
                              (transitions[i].DownStepCount) + ";\r\n";
                    result += "Transitions[" + i + "]->DownSteps = static_cast<SFCStep**>(z_cpp_new_arr(Transitions[" + i + "]->DownStepsCount * sizeof(SFCStep*)));" + "\r\n";
                    for (int j = 0; j <= transitions[i].DownStepCount - 1; j++)
                    {
                        result += "Transitions[" + i + "]->DownSteps[" + j + "] = Steps[" +
                                  transitions[i].getDownStep(j).StepIndex + "];\r\n";
                    }
                }
                for (int i = 0; i <= steps.Count - 1; i++)
                {
                    result += "Steps[" + (i) + "]->FollowingTransitionsCount = " +
                              (steps[i].TransitionCount) + ";//"+steps[i].Name+"\r\n";

                    result += "Steps[" + (i) + "]->FollowingTransitions = static_cast<SFCTransition**>(z_cpp_new_arr(" +
                              "Steps[" + (i) + "]->FollowingTransitions* sizeof(SFCTransition*)));"+
                              "//"+steps[i].Name+"\r\n";
                    for (int j = 0; j <= steps[i].TransitionCount - 1; j++)
                    {
                        var destTrans = steps[i].getTransition(j);
                        result += "((Steps[" + i + "]->FollowingTransitions))[" + j +
                                  "] = Transitions[" + destTrans.TransitionID + "];//" + steps[i].Name + "=>" + destTrans.TransitionName + "\r\n";
                    }
                    result += "\r\n";
                }
            }
            else // C#
            {
                result += "SFCTransition tmpTransition;\r\n";
                List<TransitionR> trans = transitions;
                int i = 0;
                foreach (TransitionR transition in transitions)
                {
                    result += "\r\n// " + transition.NegateStr + transition.Condition + "\r\n";
                    result += "tmpTransition = new SFCTransition (this);\r\n";
                    result += "tmpTransition.ID=" + (i) + ";\r\n";
                    //result += "tmpTransition.LocalID=" + (i) + ";\r\n";
                    result += "Transitions.Add(tmpTransition);\r\n";
                    for (int j = 0; j <= transition.DownStepCount - 1; j++)
                    {
                        result += "tmpTransition.DownSteps.Add(Steps[" +
                                  transition.getDownStep(j).StepIndex + "]);\r\n";
                    }
                    if (!transition.Condition.Equals("true") && !trans[i].Condition.Equals("false"))
                        // result += "//tmpTransition.ConditionResult = " + FTransitions[i].Condition + ";\r\n";
                        //else 
                        result += "tmpTransition.VariableName = \"" + trans[i].NegateStr + trans[i].Condition + "\";\r\n";
                    i++;
                }
                for (i = 0; i <= steps.Count - 1; i++)
                {
                    for (int j = 0; j <= steps[i].TransitionCount - 1; j++)
                    {
                        result += "Steps[" + i + "].FollowingTransitions.Add(Transitions[" +
                                  steps[i].getTransition(j).TransitionID + "]);\r\n";
                    }
                    result += "\r\n";
                }
            }
            return result;
        }
        public string CreateTransitionsDestructor()
        {
            string result = "";
            for (int i = 0; i <= transitions.Count-1; i++)
            {
                result += "free(Transitions["+i+"]);\r\n";
                result += "Transitions["+i+"]=NULL;\r\n";
            }
            result += "free(Transitions);\r\n";            
            return result;
        }

        public string CreateSFCStructureInit()
        {
            string result = "\r\n";
            try
            {
                if (StaticNums.isCSharp)
                    result += "override protected int StructureInit(){\r\n";

                IncIndent(1);
                result += CreateActionsInit();
                result += CreateActionBlocksInit();
                result += CreateStepsInit();
                result += CreateTransitionsInit();
                result += "return 0;\r\n";
                DecIndent(1);
                if (StaticNums.isCSharp)
                    result += "}\r\n";
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return result;
        }

        public string getSFCDestructor()
        {
            string result = "//Destructor\r\n";
            try
            {
                IncIndent(1);
                result += CreateActionsDestructor();
                result += CreateActionBlocksDestructor();
                result += CreateStepsDestructor();
                result += CreateTransitionsDestructor();
                DecIndent(1);
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return result;
        }

        public void CreateFBHeader(string AName, string AType)
        {
            //string FilePath = null;
            //string FileName = null;
            //int Index = 0;
            //Index = LibraryManager.IndexByName(AType);
            //if ((Index != -1))
            //{
            //    FileName = LibraryManager.getUsedPOU(Index).FileName;
            //    FilePath = Path.GetDirectoryName(FileName);
            //    FilePath.Remove(FilePath.Length, 1);
            //    FileName = Path.GetFileName(FileName);
            //    FileName.Remove(FileName.IndexOf('.'), FileName.Length);
            //    AddLine(AType + ' ' + AName + "/*//FB - FOLDER=" + FilePath + " - LIB=" + FileName + "*/;");
            //}
        }

        public void CreateHeader()
        {
            compiledString = "";
            ClearIndent();


            AddLine("/* " + VariableManager.POUName + ".cpp*/");

            //CreateLibInclude();
            AddLine("extern const unsigned char TaskId;");
            AddLine("/*//NAME : " + VariableManager.POUName + " */");

            ////if (VariableManager.POUType == PouType.Program)
            ////{
            ////    AddLine("public class " + VariableManager.POUName + " extends SFCProgram");
            ////}
            ////else if (VariableManager.POUType == PouType.FunctionBlock)
            ////{
            ////    AddLine("public class " + VariableManager.POUName + " extends SFCFunctionBlock");
            ////}
            ////AddToLine("{");
            ////IncIndent(1);
            ////GoToNextLine();

            AddLine(VariableManager.getDefinitionCode());

            GoToNextLine();

            //currentVisibility = "public";

            #region Old Code

            //AddLine("/*//INPUTS*/");
            //for (int i = 0; i <= VariableManager.Count - 1; i++)
            //{
            //    if (VariableManager.getVariable(i).VarClass == TVariableClass.Input)
            //    {
            //        if (VariableManager.getVariable(i).IsMulti)
            //            CreateMultiVariableInit(VariableManager.getVariable(i).Name);
            //        else if (VariableManager.getVariable(i).VariableType.Composition == TypeManagement.TComposition.Array)
            //            CreateArrayVariableInit(VariableManager.getVariable(i).Name);
            //        else if (VariableManager.getVariable(i).VariableType.Composition == TypeManagement.TComposition.Structure)
            //            CreateStructureVariableInit(VariableManager.getVariable(i).Name);
            //        else if (VariableManager.getVariable(i).VariableType.Composition == TypeManagement.TComposition.IECBasic)
            //            CreateSimpleVariableInit(VariableManager.getVariable(i).Name);
            //    }
            //}
            //AddLine("/*//END INPUTS*/");
            //GoToNextLine();
            //AddLine("/*//OUTPUTS*/");
            //for (int i = 0; i <= VariableManager.Count - 1; i++)
            //{
            //    if (VariableManager.getVariable(i).VarClass == TVariableClass.Output)
            //    {
            //        if (VariableManager.getVariable(i).IsMulti)
            //            CreateMultiVariableInit(VariableManager.getVariable(i).Name);
            //        else if (VariableManager.getVariable(i).VariableType.Composition == TypeManagement.TComposition.Array)
            //            CreateArrayVariableInit(VariableManager.getVariable(i).Name);
            //        else if (VariableManager.getVariable(i).VariableType.Composition == TypeManagement.TComposition.Structure)
            //            CreateStructureVariableInit(VariableManager.getVariable(i).Name);
            //        else if (VariableManager.getVariable(i).VariableType.Composition == TypeManagement.TComposition.IECBasic)
            //            CreateSimpleVariableInit(VariableManager.getVariable(i).Name);
            //    }
            //}
            //AddLine("/*//END OUTPUTS*/");
            //GoToNextLine();
            //AddLine("/*//EXTERNAL*/");
            //for (int i = 0; i <= VariableManager.Count - 1; i++)
            //{
            //    if (!VariableManager.getVariable(i).IsMulti && (VariableManager.getVariable(i).VariableType.Composition == TypeManagement.TComposition.IECBasic))
            //    {
            //        if (VariableManager.getVariable(i).VarClass == TVariableClass.Extern)
            //        {
            //            AddLine("public " + VariableManager.getVariable(i).VariableType.Name + ' ' +
            //                    VariableManager.getVariable(i).Name + " = new " +
            //                    VariableManager.getVariable(i).VariableType.Name + "();");
            //        }
            //    }
            //}
            //AddLine("/*//END EXTERNAL*/");
            //GoToNextLine();
            //AddLine("/*//FLAGS EXTERNAL*/");
            //for (int i = 0; i <= VariableManager.Count - 1; i++)
            //{
            //    if (!VariableManager.getVariable(i).IsMulti && (VariableManager.getVariable(i).VariableType.Composition == TypeManagement.TComposition.IECBasic))
            //    {
            //        if (VariableManager.getVariable(i).VarClass == TVariableClass.Extern)
            //        {
            //            AddLine(VariableManager.getVariable(i).VariableType.Name + ' ' + VariableManager.getVariable(i).Name + "_EXTRN;");
            //        }
            //    }
            //}
            //AddLine("/*//END FLAGS EXTERNAL*/");
            //GoToNextLine();
            //currentVisibility = "protected:";
            //AddLine("/*//LOCAL*/");
            //for (int i = 0; i <= VariableManager.Count - 1; i++)
            //{
            //    if ((VariableManager.getVariable(i).VarClass == TVariableClass.Local))
            //    {
            //        if ((VariableManager.getVariable(i).getVariableKind(TypeManager.Instance) != TVariableKind.FunctionBlock))
            //        {
            //            if (VariableManager.getVariable(i).IsMulti)
            //                CreateMultiVariableInit(VariableManager.getVariable(i).Name);
            //            else if (VariableManager.getVariable(i).VariableType.Composition == TypeManagement.TComposition.Array)
            //                CreateArrayVariableInit(VariableManager.getVariable(i).Name);
            //            else if (VariableManager.getVariable(i).VariableType.Composition == TypeManagement.TComposition.Structure)
            //                CreateStructureVariableInit(VariableManager.getVariable(i).Name);
            //            else if (VariableManager.getVariable(i).VariableType.Composition == TypeManagement.TComposition.IECBasic)
            //                CreateSimpleVariableInit(VariableManager.getVariable(i).Name);
            //        }
            //        else
            //        {
            //            CreateFBHeader(VariableManager.getVariable(i).Name, VariableManager.getVariable(i).VarType);
            //        }
            //    }
            //}
            //AddLine("/*//END LOCAL*/");
            //GoToNextLine();
            //currentVisibility = "public";
            //AddLine("/*//ACCESS*/");
            //// for i := 0 to VariableManager.Count - 1 do if VariableManager.getVariable(i).AccessAlias <> '' then AddLine(VariableManager.getVariable(i).VariableType.Name + ' ' + VariableManager.getVariable(i).AccessAlias +'; // ' + VariableManager.getVariable(i).Name + ', '+AccessTypeToString(VariableManager.getVariable(i).AccessType));
            //AddLine("/*//END ACCESS*/");
            //GoToNextLine();

            #endregion

            AddLine("public " + VariableManager.POUName + "(){");
            IncIndent(1);
            GoToNextLine();
            AddToLine("m_nLanguageCode = LANG_SFC;");
            DecIndent(1);
            GoToNextLine();
            AddLine("}");
            GoToNextLine();
            AddLine("}");
        }
        public string GetPreRunCode()
        {
            var res = "";
            var externalVarCode = "";
            
            foreach (ExternalVariable externVar in VariableManager.ExternalVars)
                if (externVar.ReadWriteType == ParamReadWriteType.Read)
            {
                    Fbd.GetExternalVarCode(externVar, ref externalVarCode);
                }
            //if (!string.IsNullOrEmpty(externalVarCode))
            //    externalVarCode = "^asm " + externalVarCode + "asm_end^;\r\n";
            res = externalVarCode;

            var transitionPeriodicRunCode = "";
            foreach (Transition sfcTransition in this.SFCBody.PouBase.Transitions)
            {
                var transRunCode = "";
                transRunCode = "CheckTransitionCondition("+sfcTransition.TransitionId+");\r\n";
                transitionPeriodicRunCode += transRunCode;
            }
            res += transitionPeriodicRunCode;
            return res;
        }
        public string GetPostRunCode()
        {
            var res = "";
            var externalVarCode = "";

            foreach (ExternalVariable externVar in VariableManager.ExternalVars)
                if (externVar.ReadWriteType == ParamReadWriteType.Write)
                {
                    Fbd.GetExternalVarCode(externVar, ref externalVarCode);
                }
            //if (!string.IsNullOrEmpty(externalVarCode))
            //    externalVarCode = "^asm " + externalVarCode + "asm_end^;\r\n";
            res = externalVarCode;
            return res;
        }
        public void CreateCode(out Dictionary<string, string> generatedCode)
        {
            generatedCode = new Dictionary<string, string>();
            //CreateHeader();
            string Code="";
            try
            {
                string contructorCode = "";
                string destructorCode = "";
                if (!StaticNums.isCSharp)
                {
                    contructorCode = "extern DWORD tim_val;\r\n";
                    contructorCode += "extern const unsigned char TaskId;\r\n";
                }
                else
                {
                    contructorCode = "//public long tim_val;\r\n";
                    contructorCode += "//public const unsigned char TaskId;\r\n";
                }

                generatedCode.Add("extern", contructorCode);

                if (!StaticNums.isCSharp)
                {
                    contructorCode = "public " + VariableManager.POUName + "(){\r\n";
                    contructorCode += "\t m_nLanguageCode = LANG_SFC;\r\n";
                } 
                else
                {
                    contructorCode = "public " + VariableManager.POUName + "Class(){\r\n";
                    contructorCode += "\t m_nLanguageCode = Language.SFC;\r\n";
                }

                contructorCode += "}\r\n";
                generatedCode.Add("constructor", contructorCode);
                destructorCode = getSFCDestructor();

                var preRunCode = GetPreRunCode();
                var postRunCode = GetPostRunCode();
                generatedCode.Add("preRunCode", preRunCode);
                generatedCode.Add("postRunCode", postRunCode);
                generatedCode.Add("destructor", destructorCode);
                generatedCode.Add("SnapIn", VariableManager.getSnapInCode());
                generatedCode.Add("SnapOut", VariableManager.getSnapOutCode());
                generatedCode.Add("VariableInit", VariableManager.getVariablesInitCode());
                generatedCode.Add("VariableDeclaration", VariableManager.getDefinitionCode());
                generatedCode.Add("Initialization", "");

                var StructureInitCode = CreateSFCStructureInit();
                generatedCode.Add("StructureInit", StructureInitCode);

                generatedCode.Add("lineNumber", "");
                generatedCode.Add("Header", VariableManager.getIncludeCode());
                //Code += CreateRunAction();
                //Code += CreateCheckTransitionCondition();
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }

        }

        public void CreateFBInit(VariableBase AFBVariable)
        {
            AddLine("FunctionBlocks[CurrentFB] = new " + ConvertPOUName(AFBVariable.VariableType().Name) + "();");
            AddLine("UnitId++;");
            AddLine("FunctionBlocks[CurrentFB].Init(UnitId);");
            AddLine("CurrentFB++;");
        }

        public void CreateVariableInit()
        {
            //GoToNextLine();
            //AddToLine("protected int VariableInit(long UnitId){");
            //IncIndent(1);
            int FBCount = 0;
            for (int i = 0; i <= VariableManager.Count - 1; i++)
            {
                if (VariableManager.GetVariable(i).getVariableKind() == TVariableKind.FunctionBlock)
                {
                    FBCount++;
                }
            }
            if (FBCount > 0)
            {
                AddLine(string.Format("FunctionBlockCount = {0}{1}", FBCount, ';'));
                AddLine("FunctionBlocks = new POUBase[FunctionBlockCount];");
                AddLine("int CurrentFB = 0;");
                for (int i = 0; i <= VariableManager.Count - 1; i++)
                {
                    if (VariableManager.GetVariable(i).getVariableKind() == TVariableKind.FunctionBlock)
                    {
                        CreateFBInit(VariableManager.GetVariable(i));
                    }
                }
            }
            else
            {
                AddLine("FunctionBlockCount = 0;");
            }
            //AddLine("DefineVariables();");
            //AddLine("VariableReset();");
            //AddLine("return 0;");
            //DecIndent(1);
            //GoToNextLine();
            //AddLine("}");
        }

        #endregion
    }
}
