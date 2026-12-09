/*
Sharp Compiler
Copyright (C) 2003  Michael Bebenita

This program is free software; you can redistribute it and/or
modify it under the terms of the GNU General Public License
as published by the Free Software Foundation; either version 2
of the License, or (at your option) any later version.

This program is distributed in the hope that it will be useful,
but WITHOUT ANY WARRANTY; without even the implied warranty of
MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
GNU General Public License for more details.

You should have received a copy of the GNU General Public License
along with this program; if not, write to the Free Software
Foundation, Inc., 59 Temple Place - Suite 330, Boston, MA  02111-1307, USA.
*/
//using DXS.Components.DataTypes.ElementaryValues;
using System;
using System.Collections;
using DXS.Components.DataTypes;
using DXS.PCE.Builder.Parser.calitha.goldparser;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.Builder.Parser.ParseElements.IL;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.FFB.FBD;
using DXS.PCE.Main.Migrate;
using DXS.PCE.VariableManagement;
using Array=DXS.PCE.DataTypes.Array;
using Enum=DXS.PCE.DataTypes.Enum;
using STRING = DXS.PCE.Builder.Parser.ParseElements.ANY_STRING;

namespace DXS.PCE.Builder.Parser
{
    public enum SymbolType
    {
        None,
        Function,
        Structure,
        Variable
    }

    public class Symbol
    {
        public object CodeObject;
        public string Name;
        public object SyntaxObject;
        public SymbolType Type = SymbolType.None;

        public Symbol(string name, SymbolType type, object syntaxObject, object codeObject)
        {
            Name = name;
            Type = type;
            SyntaxObject = syntaxObject;
            CodeObject = codeObject;
        }
    }

    public class SymbolTable
    {
    }

    public class Verifier
    {
        /// <summary>
        /// Current Accumulator Type
        /// It is used in IL Instructions verification to check that whether "Current Instruction Operand Type" is consistent with "Accumulator Type" or not
        /// </summary>
        public DataType CurAccumulatorType;

        /// <summary>
        /// List of current recognized labels
        /// </summary>
        public ArrayList LabelList;

        private Module m_Module;
        internal int TempTypeCount;

        private readonly LALRParser parser;

        public Verifier(LALRParser pParser)
        {
            parser = pParser;
        }

        public VariableManager VariableManager
        {
            get { return parser.VariableManager; }
            set { parser.VariableManager= value; }
        }

        public IParsable ParseSubject
        {
            get { return parser.ParseSubject; }
        }

        public string Initialization_Instansiation { get; set; }

        public string CurrentCode { get; set; }

        /// <summary>
        /// OnVerify error event
        /// </summary>
        public event LALRParser.VerifyErrorHandler VerifyError;

        /// <summary>
        /// Verify method
        /// </summary>
        /// <param name="module"></param>
        /// <returns></returns>
        public bool Verify(Module module)
        {
            m_Module = module;
            return VerifyModule(m_Module);
        }

        /// <summary>
        /// Method to show a verification error to EndUser,
        /// This method is being used by verifier and ParseElements
        /// Each parse element verifys itself and if there is a VerifyError, it notifys error to Verifier
        /// </summary>
        /// <param name="StartPosition"></param>
        /// <param name="EndPosition"></param>
        /// <param name="Text"></param>
        public void ShowVerificationError(Position StartPosition, Position EndPosition, string Text)
        {
            //throw new VerificationException("Line "+StartPosition.LineNo.ToString()+", Column "+StartPosition.ColNo.ToString()+" :"+Text);
            //Console.WriteLine("Line "+StartPosition.LineNo.ToString()+", Column "+StartPosition.ColNo.ToString()+" :"+Text);
            //com.calitha.goldparser.test.AddViewItem(StartPosition,EndPosition,Text);
            var stPos = StartPosition ?? new Position(0, 0, 0);
            var endPos = EndPosition ?? new Position(0, 0, 0);
            if (VerifyError != null)
                VerifyError(stPos.LineNo, stPos.ColNo,
                            endPos.LineNo, endPos.ColNo, Text);
        }

        /// <summary>
        /// Method for verification of an "IL Function Call"
        /// </summary>
        /// <param name="elem"></param>
        /// <param name="pouName"></param>
        /// <param name="il_ParamElements"></param>
        /// <returns></returns>
        public bool VerifyILPOUCall(ParseElement elem, string pouName, IL_ParamElements il_ParamElements)
        {
            PouBase pou = BlockDepository.Instance[pouName];
            if (pou == null)
            {
                ShowVerificationError(elem.StartPosition, elem.EndPosition, "Undeclared POU \"" + pouName + "\"");
            }
            bool result = VerifyILPOUCall(elem, pou, il_ParamElements);
            return result;
        }

        public bool VerifyILPOUCall(ParseElement elem, PouBase pou, IL_ParamElements il_ParamElements)
        {
            bool result = true;
            if (pou == null)
            {
                return false;
            }
            if (!pou.VariableInput)
                if (!(il_ParamElements.Count == pou.ParamCount) &&
                    (!((il_ParamElements.Count == 0) && (((pou.ParamCount == 1) && (pou.ParamCount == 1))))))
                    //Accomolator as Parameter
                {
                    //ShowVerificationError(elem.StartPosition,elem.EndPosition,"Wrong parameter count (POU \""+ pou.Name +"\" has \""+pou.ParamCount.ToString()+"\" parameter(s), while \""+il_ParamElements.Count+"\" parameters was passed)");
                    //result = false;
                }
            if ((pou.ParamCount == 1) && (il_ParamElements.Count == 0)) // Accomolator implicitly is used as parameter
            {
                var il_ParamElement_ilOperand = new IL_ParamElement_ilOperand(this);
                string ParamName = pou.InputCount != 0 ? pou.VariableManager.NonEIInputPins[0].Name : pou.InOutPins[0].Name;
                il_ParamElement_ilOperand.il_operand = null;
                il_ParamElement_ilOperand.IsAccomolator_Parameter = true;
                il_ParamElement_ilOperand.ParameterName = ParamName;
                il_ParamElement_ilOperand.StartPosition = elem.StartPosition;
                il_ParamElement_ilOperand.EndPosition = elem.EndPosition;
                var newil_ParamElements = new IL_ParamElements(this) {il_ParamElement_ilOperand};

                return VerifyILPOUCall(elem, pou.Name, newil_ParamElements);
            }
            int paramIndex = 0;
            foreach (IL_ParamElement il_ParamElement in il_ParamElements)
            {
                if (! VerifyILParamElement(pou, CurAccumulatorType, paramIndex, il_ParamElement))
                {
                    result = false;
                }
                paramIndex++;
            }
            return result;
        }

        /// <summary>
        /// Method for verification of a "FunctionCall"
        /// </summary>
        /// <param name="BlockDepository"></param>
        /// <param name="elem"></param>
        /// <param name="pouName"></param>
        /// <param name="paramAssignments"></param>
        /// <returns></returns>
        public bool VerifyFunctionCall(BlockDepository BlockDepository, ParseElement elem, string pouName,
                                       ParamAssignments paramAssignments)
        {
            PouBase pou = BlockDepository[pouName];
            if (pou == null)
            {
                ShowVerificationError(elem.StartPosition, elem.EndPosition, "POU not found \"" + pouName + "\"");
                return false;
            }
            return VerifyPouCall(elem, pou, paramAssignments);
        }

        public bool VerifyPouCall(ParseElement elem, PouBase pou, ParamAssignments paramAssignments)
        {
            if (pou == null)
            {
                return false;
            }
            bool paramVerify = true;
            bool ENIAssigned = false;
            if (paramAssignments.Count == 0)
                ENIAssigned = false;
            else if (pou.InputPins.MultiVar == null)
            {
                ENIAssigned = pou.InputPins.Count == paramAssignments.InParamAssignments.Count;
            }
            else//Block is VariableInput
            {
                if (paramAssignments[0].ParameterName == "ENI")
                    ENIAssigned = true;
                else
                {
                    if (!string.IsNullOrEmpty(paramAssignments[0].ParameterName))
                        ENIAssigned = false;
                    else //TODO: identifiy that if ENI passed when block is VariableInput and CallBy Index
                    { }
                }
            }
            var vm = pou.VariableManager.Clone();
            int multiplicity = paramAssignments.InParamAssignments.Count - (ENIAssigned ? 1 : 0);
            if (vm.MultipleVar != null && multiplicity>0)
            {
                vm.MultipleVar.Multiplicity = multiplicity;
                vm.MultipleVar.VarCollection.Expand();
                //if (vm.MultipleVar.VarCollection.MultiVar != null)
                //    vm.AssignRelativeIndex();
            }
            foreach (ParamAssignment paramAssignment in paramAssignments)
            {
                if (paramAssignments.findParamByName() &&
                    paramAssignment is ParamAssignment_InParam)
                    if (paramAssignment.ParameterName == "")
                    {
                        ShowVerificationError(paramAssignment.StartPosition, paramAssignment.EndPosition,
                                              "All pou call \"Input Parameters\" should be either \"Sequential\" or \"ByName\"");

                        return false;
                    }
                if (!VerifyParamAssignment(ENIAssigned, null, pou, paramAssignment, vm))
                {
                    paramVerify = false;
                }
            }
            return paramVerify;
        }

        public bool VerifyParamAssignment(bool ENIPassed,DataType CurAccType, PouBase block, ParamAssignment paramAssignment,VariableManager variableManager)
        {
            try
            {
               
                bool IsCallByName = !string.IsNullOrEmpty(paramAssignment.ParameterName);

                if (paramAssignment is ParamAssignment_OutParam)
                {
                    var paOut = (ParamAssignment_OutParam) paramAssignment;
                    var variableBase = block.getOutputPinByName(paOut.ParameterName);
                    if (variableBase == null)
                    {
                        ShowVerificationError(paOut.StartPosition, paOut.EndPosition,
                                              "Unknown output parameter \"" + paOut.AssignedVariable + "\"");
                        return false;
                    }
                    if (paOut.AssignedVariable != null)
                        if (!paOut.AssignedVariable.Verify())
                        {
                            return false;
                        }
                    if ((paOut.AssignedVariable == null) && (!paOut.IsAccomolator_ParamVal))
                    {
                        throw new Exception("Param Assignment: Expression is Null");
                    }
                    var paramType = TypeManager.Instance.GetDataType(variableBase.TypeName);
                    if (paramType == null)
                    {
                        ShowVerificationError(paOut.StartPosition, paOut.EndPosition,
                                              "Undeclared Type \"" + variableBase.TypeName + "\"");
                        return false;
                    }

                    var PasseedParamType = paramAssignment.IsAccomolator_ParamVal ? CurAccType : TypeManager.Instance.GetDataType(variableBase.TypeName);
                    if (!TypeManager.Instance.IsSubType(PasseedParamType, paramType))
                    {
                        ShowVerificationError(paOut.StartPosition, paOut.EndPosition,
                                              "Parameter type Mismatch: " + variableBase.TypeName + " Expected, But \"" +
                                              PasseedParamType.Name + "\" passed");
                        // return false;
                    }
                }
                else if (paramAssignment is ParamAssignment_InParam)
                {
                    var paInParam = (ParamAssignment_InParam) paramAssignment;
                    if (!paInParam.expression.Verify())
                    {
                        return false;
                    }
                   
                    VariableBase variableBase = null;
               
                    if (!block.VariableInput) //is not multiple var
                    {

                        if (IsCallByName)
                        {
                            if (paInParam.ParameterName != null && !paInParam.ParameterName.Equals(""))
                                variableBase = block.VariableManager.InputVars[paInParam.ParameterName];
                            else
                            {
                                ShowVerificationError(paInParam.StartPosition, paInParam.EndPosition,
                                             "Call " + block.PouType + " " + block.DisplayName + ": input variable " + paInParam.ParameterName + " not found");
                                return false;
                            }
                        }
                        else
                        {
                            int hasENI = ENIPassed ? 1 : 0;
                            if (paInParam.Index >= 0 && paInParam.Index - hasENI < block.VariableManager.NonEIInputPins.Count)
                                variableBase = block.VariableManager.NonEIInputPins[paInParam.Index - hasENI];
                            else
                            {
                                ShowVerificationError(paInParam.StartPosition, paInParam.EndPosition,
                                                                 "Call " + block.PouType + " " + block.DisplayName + ": parameters out of range");
                                return false;

                            }  
                        }
                        
                    } //block.ContainerVariableManager.getVariable(paInParam.index);
                    else //Pou is VariableInput 
                        if (!IsCallByName)//Call by index
                    {
                        if (paInParam.Index >= 0 && paInParam.Index < block.VariableManager.NonEIInputPins.Count)
                            //if it is in range of input parameters                    
                        {
                            //if (paInParam.index>block.Multiplicity-1)
                            //    block.SetIOPinMultipleCount(paInParam.index+1);
                            variableBase = block.VariableManager.NonEIInputPins[paInParam.Index];
                                    //NonEIInputPins[paInParam.index];
                        }
                            //block.VariableManager.getVariable(paInParam.index);
                        else if (paInParam.Index <= block.VariableManager.MultipleVar.MaxCount)
                        {
                           variableBase = block.VariableManager.InputVars[paInParam.Index];
                                //NonEIInputPins[0]; //block.VariableManager.getVariable(0); 
                        }
                    } //callByName for VariableInput Pou
                    else
                    {
                        variableBase = variableManager.FindVariable(paInParam.ParameterName);
                    }

                    if (variableBase == null)
                    {
                        ShowVerificationError(paInParam.StartPosition, paInParam.EndPosition,
                                             "Call " + block.PouType+ " " + block.DisplayName + ": parameters out of range");
                      return false;
                    }
                    DataType paramType = TypeManager.Instance.GetDataType(variableBase.TypeName);
                    if (paramType == null)
                    {
                        ShowVerificationError(paInParam.StartPosition, paInParam.EndPosition,
                                              "Undeclared Type \"" + variableBase.TypeName + "\"");
                        return false;
                    }
                    DataType resType = paInParam.expression.getResultType();
                    if (!TypeManager.Instance.IsSubType(resType, paramType))
                    {
                        
                        ShowVerificationError(paInParam.StartPosition, paInParam.EndPosition,
                                              "Parameter type Mismatch " + "\"" + variableBase.TypeName + "\"" + " Expected , But \"" +
                                              ((resType.BaseType is LiteralVirtualType)? "Not " + variableBase.TypeName + " Literal" : resType.Name) + "\" passed");
                        return false;
                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return true;
        }
        public bool VerifyParamAssignment(bool ENIPassed,PouBase block, ParamAssignment paramAssignment,VariableManager variableManager)
        {
            try
            {
                bool IsCallByName = !string.IsNullOrEmpty(paramAssignment.ParameterName);

                if (paramAssignment is ParamAssignment_OutParam)
                {
                    var paOut = (ParamAssignment_OutParam) paramAssignment;
                    var fbPin = block.getOutputPinByName(paOut.ParameterName);
                    if (fbPin == null)
                    {
                        ShowVerificationError(paOut.StartPosition, paOut.EndPosition,
                                              "Unknown output parameter \"" + paOut.AssignedVariable + "\"");
                        return false;
                    }
                    if (paOut.AssignedVariable != null)
                        if (!paOut.AssignedVariable.Verify())
                        {
                            return false;
                        }
                    if ((paOut.AssignedVariable == null) && (!paOut.IsAccomolator_ParamVal))
                    {
                        throw new Exception("Param Assignment: Expression is Null");
                    }
                    var paramType = TypeManager.Instance.GetDataType(fbPin.TypeName);
                    if (paramType == null)
                    {
                        ShowVerificationError(paOut.StartPosition, paOut.EndPosition,
                                              "Undeclared Type \"" + fbPin.TypeName + "\"");
                        return false;
                    }

                }
                else if (paramAssignment is ParamAssignment_InParam)
                {
                    var paInParam = (ParamAssignment_InParam) paramAssignment;
                    if (!paInParam.expression.Verify())
                    {
                        return false;
                    }
                   
                    
                    VariableBase variableBase = null;
                    //if (paInParam.Index == 0)
                    //{
                    //    if (paInParam.ParameterName != null && !paInParam.ParameterName.Equals(""))
                    //        fcallType = "byName";
                    //    else
                    //        fcallType = "byIndex";
                    //}
                    if (!block.VariableInput) //is not multiple var
                    {

                        if (IsCallByName)
                        {
                            if (paInParam.ParameterName != null && !paInParam.ParameterName.Equals(""))
                                variableBase = block.VariableManager.InputVars[paInParam.ParameterName];
                            else
                            {
                                ShowVerificationError(paInParam.StartPosition, paInParam.EndPosition,
                                             "Call " + block.PouType + " " + block.DisplayName + ": input variable " + paInParam.ParameterName + " not found");
                                return false;
                            }
                        }
                        else
                        {
                            if (paInParam.Index>=0&& paInParam.Index < block.VariableManager.InputCount)
                                variableBase = block.VariableManager.InputVars[paInParam.Index];
                            else
                            {
                                ShowVerificationError(paInParam.StartPosition, paInParam.EndPosition,
                                                                 "Call " + block.PouType + " " + block.DisplayName + ": parameters out of range");
                                return false;

                            }  
                        }
                        
                    } //block.ContainerVariableManager.getVariable(paInParam.index);
                    else //Pou is VariableInput 
                        if (!IsCallByName)//Call by index
                    {
                        if (paInParam.Index >= 0 && paInParam.Index <= block.VariableManager.InputCount - 1)
                            //if it is in range of input parameters                    
                        {
                            //if (paInParam.index>block.Multiplicity-1)
                            //    block.SetIOPinMultipleCount(paInParam.index+1);
                            variableBase = block.VariableManager.InputVars[paInParam.Index];
                                    //NonEIInputPins[paInParam.index];
                        }
                            //block.VariableManager.getVariable(paInParam.index);
                        else if (paInParam.Index <= block.VariableManager.MultipleVar.MaxCount)
                        {
                            variableBase = block.VariableManager.InputVars[paInParam.Index];
                                //NonEIInputPins[0]; //block.VariableManager.getVariable(0); 
                        }
                    } //callByName for VariableInput Pou
                    else
                    {
                        variableBase = variableManager.FindVariable(paInParam.ParameterName);
                    }

                    if (variableBase == null)
                    {
                        ShowVerificationError(paInParam.StartPosition, paInParam.EndPosition,
                                             "Call " + block.PouType+ " " + block.DisplayName + ": parameters out of range");
                      return false;
                    }
                    DataType paramType = TypeManager.Instance.GetDataType(variableBase.TypeName);
                    if (paramType == null)
                    {
                        ShowVerificationError(paInParam.StartPosition, paInParam.EndPosition,
                                              "Undeclared Type \"" + variableBase.TypeName + "\"");
                        return false;
                    }
                    DataType resType = paInParam.expression.getResultType();
                    if (!TypeManager.Instance.IsSubType(resType, paramType))
                    {
                        
                        ShowVerificationError(paInParam.StartPosition, paInParam.EndPosition,
                                              "Parameter type Mismatch " + "\"" + variableBase.TypeName + "\"" + " Expected , But \"" +
                                              ((resType.BaseType is LiteralVirtualType)? "Not " + variableBase.TypeName + " Literal" : resType.Name) + "\" passed");
                        return false;
                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
            return true;
        }

        /// <summary>
        /// Method for verification of a "IL Param Element"
        /// </summary>
        /// <param name="func"></param>
        /// <param name="CurAccomolatorType"></param>
        /// <param name="paramindex"></param>
        /// <param name="il_ParamElement"></param>
        /// <returns></returns>
        public bool VerifyILParamElement(PouBase func, DataType CurAccomolatorType, int paramindex,
                                         IL_ParamElement il_ParamElement)
        {
            if (il_ParamElement is IL_ParamElement_ilOperand)
            {
                //int index = 0; 
                //int w = 0;
                //foreach (IL_ParamElement param in paramelemlist)
                //{
                //    if (param == il_ParamElement)
                //    {
                //        index = w;
                //        break;
                //    }
                //    w++;
                //}
                return
                    VerifyParamAssignment(false, CurAccomolatorType, func, //TODO: ENIPassed should be identified and func.VariableManager should be expanded
                                          ((IL_ParamElement_ilOperand) il_ParamElement).toParamAssignment(paramindex),func.VariableManager);
            }
            if (il_ParamElement is IL_ParamElement_SimpleInstructionList)
            {
                var il_paramElem_SimpleInstr =
                    (IL_ParamElement_SimpleInstructionList) il_ParamElement;
                var fbPin = func.getInputPinByName(il_paramElem_SimpleInstr.ParameterName);
                if (fbPin == null)
                    fbPin = func.getOutputPinByName(il_paramElem_SimpleInstr.ParameterName);
                if (fbPin == null)
                    fbPin = func.getInOutputPinByName(il_paramElem_SimpleInstr.ParameterName);
                if (fbPin == null)
                {
                    ShowVerificationError(il_ParamElement.StartPosition, il_ParamElement.EndPosition,
                                          "Unknown parameter \"" + il_paramElem_SimpleInstr.ParameterName + "\"");
                    return false;
                }
                DataType paramType = TypeManager.Instance.GetDataType(fbPin.TypeName);
                if (paramType == null)
                {
                    ShowVerificationError(il_paramElem_SimpleInstr.StartPosition, il_paramElem_SimpleInstr.EndPosition,
                                          "Undeclared Type \"" + fbPin.TypeName + "\"");
                    return false;
                }
                DataType resType =
                    il_paramElem_SimpleInstr.SimpleInstructionList.getFinalAccumulatorType();
                if (!TypeManager.Instance.IsSubType(resType, paramType))
                {
                    ShowVerificationError(il_paramElem_SimpleInstr.StartPosition, il_paramElem_SimpleInstr.EndPosition,
                                          "Parameter type Mismatch " + fbPin.TypeName + " Expected , But \"" +
                                          resType.Name + "\" passed");
                    ;/// return false;
                }
            }
            return true;
        }

        #region Iteration Statement

        #endregion

        #region Instruction

        #endregion

        # region Expression

        public bool VerifyBooleanExpression(Expression expression)
        {
            if (!expression.Verify())
                return false;
            if (
                !TypeManager.Instance.IsSubType(expression.getResultType(),
                                                TypeManager.Instance.ElementaryBasicTypes[
                                                    ElementaryTypesEnum.BOOL]))
            {
                ShowVerificationError(expression.StartPosition, expression.EndPosition,
                                      "Boolean expression expected");
                return false;
            }
            return true;
        }

        #endregion

        #region POU

        internal bool VerifyModule(Module module)
        {
            LabelList = new ArrayList(0);
            if (module.POU.pouType == PouType.Function)
                if (VariableManager.OutputVars.FindVariable(module.POU.Name) == null)
                {
                    var v = new Variable(VariableManager.OutputVars, module.POU.Name);
                    VariableManager.OutputVars.Add(v);
                    v.TypeName = ((Function) module.POU).ReturnType;
                }
            return module.Verify();
        }

        #endregion

        #region Variable

        //    /// <summary>
        //    /// Method for verification and add "InputVariableList" to variable manager
        //    /// </summary>
        //    /// <param name="BlockDepository"></param>
        //    /// <param name="pIsConstant"></param>
        //    /// <param name="pIsRetentive"></param>
        //    /// <param name="var_List"></param>
        //    /// <returns></returns>
        //    public bool VerifyAndAddInputVarList(	BlockDepository BlockDepository ,
        //        bool pIsConstant,
        //        bool pIsRetentive,
        //        Var_init_decls var_List)
        //    {
        //        return VerifyAndAddVariableList(TVariableClass.Input,pIsConstant,
        //            pIsRetentive,ref var_List);

        //    }
        //    /// <summary>
        //    /// Method for verification and add "OutputVariableList" to variable manager
        //    /// </summary>
        //    /// <param name="BlockDepository"></param>
        //    /// <param name="pIsConstant"></param>
        //    /// <param name="pIsRetentive"></param>
        //    /// <param name="var_List"></param>
        //    /// <returns></returns>
        //    public bool VerifyAndAddOutputVarList(	BlockDepository BlockDepository ,
        //        bool pIsConstant,
        //        bool pIsRetentive,
        //        Var_init_decls var_List){return VerifyAndAddVariableList(TVariableClass.Output,pIsConstant,pIsRetentive,ref var_List);}
        //    /// <summary>
        //    /// Method for verification and add "InoutVariableList" to variable manager
        //    /// </summary>
        //    /// <param name="BlockDepository"></param>
        //    /// <param name="pIsConstant"></param>
        //    /// <param name="pIsRetentive"></param>
        //    /// <param name="var_List"></param>
        //    /// <returns></returns>
        //    public bool VerifyAndAddInOutVarList(	BlockDepository BlockDepository ,
        //        bool pIsConstant,
        //        bool pIsRetentive,
        //        Var_init_decls var_List){return VerifyAndAddVariableList(TVariableClass.InOut,pIsConstant,pIsRetentive,ref var_List);}
        //    /// <summary>
        //    /// Method for verification and add "ExternalVariableList" to variable manager
        //    /// </summary>
        //    /// <param name="BlockDepository"></param>
        //    /// <param name="pIsConstant"></param>
        //    /// <param name="pIsRetentive"></param>
        //    /// <param name="var_List"></param>
        //    /// <returns></returns>
        //    public bool VerifyAndAddExternalVarList(	BlockDepository BlockDepository ,
        //        bool pIsConstant,
        //        bool pIsRetentive,
        //        Var_init_decls var_List){return VerifyAndAddVariableList(TVariableClass.Extern,pIsConstant,pIsRetentive,ref var_List);}
        //    /// <summary>
        //    /// Method for verification and add "LocalVariableList" to variable manager
        //    /// </summary>
        //    /// <param name="BlockDepository"></param>
        //    /// <param name="pIsConstant"></param>
        //    /// <param name="pIsRetentive"></param>
        //    /// <param name="var_List"></param>
        //    /// <returns></returns>
        //    public bool VerifyAndAddLocalVarList(BlockDepository BlockDepository,
        //        bool pIsConstant,
        //        bool pIsRetentive,
        //        Var_init_decls var_List)
        //    {
        //        return VerifyAndAddVariableList(TVariableClass.Local, pIsConstant, pIsRetentive, ref var_List);
        //    }
        //    public bool VerifyAndAddImplicitLocalVarList(BlockDepository BlockDepository,
        //bool pIsConstant,
        //bool pIsRetentive,
        //Var_init_decls var_List)
        //    {
        //        return VerifyAndAddVariableList(TVariableClass.ImplicitLocal, pIsConstant, pIsRetentive, ref var_List);
        //    }
        /// <summary>
        /// Method for verification of a Spec_Init
        /// </summary>
        /// <returns></returns>
        public bool VerifySpecInit()
        {
            return VerifySpecInit(null);
        }

        /// <summary>
        /// Method for verification of a Spec_Init
        /// </summary>
        /// <param name="spec_init"></param>
        /// <returns></returns>
        public bool VerifySpecInit(Spec_init spec_init)
        {
            if (spec_init == null) throw new ArgumentNullException("spec_init");
            switch (spec_init.var_specification.var_specificationType)
            {
                case Var_specificationType.Simple:
                    {
                        var varSpec = (Var_specification_Simple) spec_init.var_specification;
                        if (spec_init.var_Initialization != null)
                            switch (spec_init.var_Initialization.type)
                            {
                                case Var_initilizationType.array_initialization:
                                    {
                                        ShowVerificationError(spec_init.StartPosition, spec_init.EndPosition,
                                                              "Simple initialization expected. (Array Initialization is unacceptable for simple variable)");
                                        return false;
                                    }
                                case Var_initilizationType.structure_initialization:
                                    {
                                        ShowVerificationError(spec_init.StartPosition, spec_init.EndPosition,
                                                              "Simple initialization expected. (Structure Initialization is unacceptable for simple variable)");
                                        return false;
                                    }
                            }
                        DataType type = TypeManager.Instance.GetDataType(varSpec.Type_name);
                        if (type == null && BlockDepository.Instance[varSpec.Type_name] != null)
                            return true;
                        if (type == null)
                        {
                            ShowVerificationError(varSpec.StartPosition, varSpec.EndPosition,
                                                  "Unknown type \"" + varSpec.Type_name + "\"");
                            return false;
                        }
                        if ((type.GetLeafType().BaseType is Enum))
                        {
// Variable Type is "enumerated" (in variable manager)
                            if ((spec_init.var_Initialization != null) &&
                                (spec_init.var_Initialization.type != Var_initilizationType.enumerated_value))
                            {
                                ShowVerificationError(spec_init.var_Initialization.StartPosition,
                                                      spec_init.var_Initialization.EndPosition,
                                                      "Enumerated Value Expected");
                                return false;
                            }
                        }
                        else if (
                            TypeManager.Instance.IsSubType(type,
                                                           TypeManager.Instance.GenericBasicTypes[
                                                               GenericTypesEnum.ANY]))
                            // Variable is a simple constant
                        {
// Variable Type is "Simple" (in variable manager)
                            if (spec_init.var_Initialization != null)
                            {
                                if (spec_init.var_Initialization.type != Var_initilizationType.constant)
                                {
                                    ShowVerificationError(spec_init.var_Initialization.StartPosition,
                                                          spec_init.var_Initialization.EndPosition,
                                                          "Enumerated Value Expected");
                                    return false;
                                }
                            }
                        }
                        break;
                    }
                case Var_specificationType.Subrange:
                    {
                        switch (spec_init.var_Initialization.type)
                        {
                            case Var_initilizationType.array_initialization:
                                {
                                    ShowVerificationError(spec_init.StartPosition, spec_init.EndPosition,
                                                          "Subrange initialization expected. (Array Initialization is unacceptable for simple variable)");
                                    return false;
                                }
                            case Var_initilizationType.structure_initialization:
                                {
                                    ShowVerificationError(spec_init.StartPosition, spec_init.EndPosition,
                                                          "Subrange initialization expected. (Structure Initialization is unacceptable for simple variable)");
                                    return false;
                                }
                        }
                        break;
                    }
                case Var_specificationType.Enumerated:
                    {
                        var varSpec =
                            (Var_specification_enumerated) spec_init.var_specification;
                        if (spec_init.var_Initialization != null)
                            switch (spec_init.var_Initialization.type)
                            {
                                case Var_initilizationType.array_initialization:
                                    {
                                        ShowVerificationError(spec_init.StartPosition, spec_init.EndPosition,
                                                              "Enumerated initialization expected. (Array Initialization is unacceptable for simple variable)");
                                        return false;
                                    }
                                case Var_initilizationType.structure_initialization:
                                    {
                                        ShowVerificationError(spec_init.StartPosition, spec_init.EndPosition,
                                                              "Enumerated initialization expected. (Structure Initialization is unacceptable for simple variable)");
                                        return false;
                                    }
                            }
                        if (TypeManager.Instance.FindEnum(varSpec.enumerated_TypeName) == null)
                        {
                            ShowVerificationError(varSpec.StartPosition, varSpec.EndPosition,
                                                  "Undeclared enumerated value \"" + varSpec.enumerated_TypeName + "\"");
                            return false;
                        }
                        DataType type = TypeManager.Instance.GetDataType(varSpec.enumerated_TypeName);
                        if (type == null)
                        {
                            //	ShowVerificationError(varSpec.StartPosition,varSpec.EndPosition, "Unknown type \""+varSpec.Type_name+"\"");
                            return false;
                        }

                        break;
                    }
                case Var_specificationType.ARRAY:
                    {
                        if (spec_init.var_Initialization != null)
                            switch (spec_init.var_Initialization.type)
                            {
                                case Var_initilizationType.constant:
                                    {
                                        ShowVerificationError(spec_init.StartPosition, spec_init.EndPosition,
                                                              "Array initialization expected");
                                        return false;
                                    }
                                case Var_initilizationType.structure_initialization:
                                    {
                                        goto case Var_initilizationType.constant;
                                    }
                                case Var_initilizationType.enumerated_value:
                                    {
                                        goto case Var_initilizationType.constant;
                                    }
                            }
                        break;
                    }
                case Var_specificationType.STRUCT:
                    {
                        var varSpec = (Var_specification_STRUCT) spec_init.var_specification;
                        var ElemNames = new ArrayList(0);
                        foreach (Structure_element_declaration structElem in varSpec.structure_element_declarations)
                        {
                            if (ElemNames.IndexOf(structElem.Structure_element_name) >= 0)
                            {
                                ShowVerificationError(structElem.spec_init.var_specification.StartPosition,
                                                      structElem.spec_init.var_specification.EndPosition,
                                                      "Field Name already exists \"" + structElem.Structure_element_name +
                                                      "\"");
                                return false;
                            }
                            if (!VerifySpecInit(structElem.spec_init))
                            {
                                return false;
                            }
                        }
                        break;
                    }
                case Var_specificationType.STRING:
                    {
                        //Var_specification_STRING varSpec = (Var_specification_STRING)spec_init.var_specification;
                        if (spec_init.var_Initialization != null)
                            switch (spec_init.var_Initialization.type)
                            {
                                case Var_initilizationType.array_initialization:
                                    {
                                        ShowVerificationError(spec_init.StartPosition, spec_init.EndPosition,
                                                              "String initialization expected.");
                                        return false;
                                    }
                                case Var_initilizationType.structure_initialization:
                                    {
                                        goto case Var_initilizationType.array_initialization;
                                    }
                                case Var_initilizationType.enumerated_value:
                                    {
                                        goto case Var_initilizationType.array_initialization;
                                    }
                            }
                        break;
                    }
                case Var_specificationType.STRING_integer:
                    {
                        //Var_specification_STRING_integer varSpec = (Var_specification_STRING_integer)spec_init.var_specification;
                        if (spec_init.var_Initialization != null)
                            switch (spec_init.var_Initialization.type)
                            {
                                case Var_initilizationType.array_initialization:
                                    {
                                        ShowVerificationError(spec_init.StartPosition, spec_init.EndPosition,
                                                              "String initialization expected.");
                                        return false;
                                    }
                                case Var_initilizationType.structure_initialization:
                                    {
                                        goto case Var_initilizationType.array_initialization;
                                    }
                                case Var_initilizationType.enumerated_value:
                                    {
                                        goto case Var_initilizationType.array_initialization;
                                    }
                            }
                        break;
                    }
                case Var_specificationType.WSTRING:
                    {
                        //Var_specification_WSTRING varSpec = (Var_specification_WSTRING)spec_init.var_specification;
                        if (spec_init.var_Initialization != null)
                            switch (spec_init.var_Initialization.type)
                            {
                                case Var_initilizationType.array_initialization:
                                    {
                                        ShowVerificationError(spec_init.StartPosition, spec_init.EndPosition,
                                                              "WString initialization expected.");
                                        return false;
                                    }
                                case Var_initilizationType.structure_initialization:
                                    {
                                        goto case Var_initilizationType.array_initialization;
                                    }
                                case Var_initilizationType.enumerated_value:
                                    {
                                        goto case Var_initilizationType.array_initialization;
                                    }
                            }
                        break;
                    }
                case Var_specificationType.WSTRING_integer:
                    {
                        //Var_specification_WSTRING_integer varSpec = (Var_specification_WSTRING_integer)spec_init.var_specification;
                        if (spec_init.var_Initialization != null)
                            switch (spec_init.var_Initialization.type)
                            {
                                case Var_initilizationType.array_initialization:
                                    {
                                        ShowVerificationError(spec_init.StartPosition, spec_init.EndPosition,
                                                              "WString initialization expected.");
                                        return false;
                                    }
                                case Var_initilizationType.structure_initialization:
                                    {
                                        goto case Var_initilizationType.array_initialization;
                                    }
                                case Var_initilizationType.enumerated_value:
                                    {
                                        goto case Var_initilizationType.array_initialization;
                                    }
                            }
                        break;
                    }
            }
            if (spec_init.var_Initialization != null)
                return spec_init.var_specification.VerifyInitialization(spec_init.var_Initialization);
            {
            }
            return true;
        }

        public bool VerifyVariabaleSpecInitAndGetVars(VariableClass varClass, ref VarCollection varlist,
                                                      ref Var_init_decl var_init_decl)
        {
            try
            {
                VariableBase variable;
                foreach (VariableRefrence varRefrence in var_init_decl.var_list)
                {
                    Derived varType = null;
                    string varName = varRefrence.Name;
                    if (VariableManager.FindVariable(varName) == null && var_init_decl.spec_init != null)
                    {
                        if (!VerifySpecInit(var_init_decl.spec_init))
                        {
                            return false;
                        }
                        switch (var_init_decl.spec_init.var_specification.var_specificationType)
                        {
                            case Var_specificationType.Simple:
                                {
                                    var varSpec =
                                        (Var_specification_Simple) var_init_decl.spec_init.var_specification;
                                    var dt = TypeManager.Instance.GetDataType(varSpec.Type_name);
                                    PouBase pou =
                                        BlockDepository.Instance.FunctionBlockDepository[varSpec.Type_name];
                                    if (pou != null)
                                    {
                                    }
                                    else
                                        pou = BlockDepository.Instance.FunctionDepository[varSpec.Type_name];
                                    if (dt == null)
                                        dt = pou.Structure;
                                    
                                    varType = new Derived(varSpec.Type_name);
                                    if (dt.IsFbStructure)
                                    {
                                        varClass = VariableClass.FunctionBock;
                                    }
                                    break;
                                }
                            case Var_specificationType.ARRAY:
                                {
                                    var temp_type_array = new Type_init_decl(this);
                                    TempTypeCount++;
                                    temp_type_array.spec_init = var_init_decl.spec_init;
                                    temp_type_array.TypeName = "_Array_Variable_" + var_init_decl.var_list[0].Name + "_" +
                                                               TempTypeCount;
                                    if (!VerifyAndAddType(temp_type_array))
                                        return false;
                                    var_init_decl.spec_init.var_specification = new Var_specification_Simple(this);
                                    ((Var_specification_Simple) var_init_decl.spec_init.var_specification).Type_name =
                                        temp_type_array.TypeName;
                                    varType =
                                        new Derived(temp_type_array.TypeName);
                                    break;

                                    /*Var_specification_ARRAY varSpec = (Var_specification_ARRAY)var_init_decl.spec_init.var_specification;							
                                    plcVariable.VarType = varSpec.ArrayTypeName;
                                    plcVariable.IsMulti = true;
							
                                    foreach (Subrange arraySubRange in varSpec.ArraySubranges)
                                    {
                                        plcVariable.ArraySubRanges.Add(new ArraySubrange(arraySubRange.RangeStart,arraySubRange.RangeEnd)); 
                                    }
								
                                    if (var_init_decl.spec_init.var_Initialization != null)
                                    {
                                        Var_Initialization_Constant varInitConst = (Var_Initialization_Constant )var_init_decl.spec_init.var_Initialization ;
                                        plcVariable.var_Initialization = varInitConst; 

                                    }
                                    break;*/
                                }
                            case Var_specificationType.Enumerated:
                                {
                                    var varSpec =
                                        (Var_specification_enumerated) var_init_decl.spec_init.var_specification;
                                    varType =
                                        new Derived(varSpec.enumerated_TypeName);
                                    if (var_init_decl.spec_init.var_Initialization != null)
                                    {
                                        //plcVariable.var_Initialization = varInitEnum; 
                                    }
                                    break;
                                }
                            case Var_specificationType.STRING:
                                {
                                    //Var_specification_STRING varSpec = (Var_specification_STRING)var_init_decl.spec_init.var_specification;							
                                    varType =
                                        new Derived(ElementaryTypesEnum.STRING.ToString());
                                    break;
                                }
                            case Var_specificationType.STRING_integer:
                                {
                                    var varSpec =
                                        (Var_specification_STRING_integer) var_init_decl.spec_init.var_specification;

                                    varType =
                                        new Derived(ElementaryTypesEnum.STRING.ToString())
                                            {StringLength = varSpec.Length};
                                    break;
                                }
                            case Var_specificationType.STRUCT:
                                {
                                    var temp_type_struct = new Type_init_decl(this);
                                    TempTypeCount++;
                                    temp_type_struct.spec_init = var_init_decl.spec_init;
                                    temp_type_struct.TypeName = "_Struct_Variable_" + var_init_decl.var_list[0].Name +
                                                                "_" + TempTypeCount;
                                    if (!VerifyAndAddType(temp_type_struct))
                                        return false;
                                    var_init_decl.spec_init.var_specification = new Var_specification_Simple(this);
                                    ((Var_specification_Simple) var_init_decl.spec_init.var_specification).Type_name =
                                        temp_type_struct.TypeName;
                                    varType = new Derived(temp_type_struct.TypeName);
                                    break;
                                }
                            case Var_specificationType.Subrange:
                                {
                                    //Var_specification_Subrange varSpec = (Var_specification_Subrange)var_init_decl.spec_init.var_specification;							
                                    break;
                                }
                            case Var_specificationType.WSTRING:
                                {
                                    varType =
                                        new Derived(ElementaryTypesEnum.WSTRING.ToString());
                                    break;
                                }
                            case Var_specificationType.WSTRING_integer:
                                {
                                    //TODO: what happens to wstring length?
                                    varType =
                                        new Derived(ElementaryTypesEnum.WSTRING.ToString());
                                    break;
                                }
                            default:
                                continue;
                        }
                        if (varType != null)
                        {
                            if (varClass == VariableClass.AccessVar)                               
                            {
                                variable = new AccessVariable(VariableManager.AccessVars, varName, varType.Name);
                            }
                            else
                            {
                                FbdDeviceBlock fb = null;
                                if (ParseSubject is BodyFbd)
                                {
                                    var bf = ParseSubject as BodyFbd;
                                    fb = (FbdDeviceBlock) bf.FBD.getBlock(varName);
                                }
                                if (varClass == VariableClass.FunctionBock || varClass == VariableClass.Function)
                                    variable = new FBInstance(varlist, varName, varType.Name, fb);
                                else
                                {
                                    variable = new Variable(varlist, varName, varType.Name);
                                    if(var_init_decl.spec_init.var_Initialization != null)
                                        variable.InitialValueObj = var_init_decl.spec_init.var_Initialization.toValue;
                                }

                            }
                            
                            variable.IsTextualAddedDateType = true;
                           
                            varlist.Add(variable);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
            return true;
        }

        /// <summary>
        /// Method for verification and adding variableList to VariableManager
        /// </summary>
        /// <param name="varType"></param>
        /// <param name="pIsConstant"></param>
        /// <param name="pIsRetentive"></param>
        /// <param name="var_init_decls"></param>
        /// <returns></returns>
        public bool VerifyAndAddVariableList(VariableClass varType,
                                             bool pIsConstant,
                                             //bool pIsPrivate,
                                             //bool pIsMulti,
                                             bool pIsRetentive,
                                             ref Var_init_decls var_init_decls)
        {
            bool verified = var_init_decls.Verify();
            try
            {
                for (int i = 0; i < var_init_decls.Count; i++)
                {
                    Var_init_decl var_init_decl = var_init_decls[i];
                    VariableRefrence pvariable;

                    for (int j = 0; j < var_init_decl.var_list.Count; j++)
                    {
                        bool beRemoved = false;
                        pvariable = var_init_decl.var_list[j];
                        VariableBase v = VariableManager.getVariableByName(pvariable.Name);
                        if (var_init_decls.find(i, pvariable))
                        {
               //ketemp             verified = false;
                            beRemoved = true;
                        }


                        if (CodeGenerator.CodeGenerator.ShouldCancelBuildThread)
                            return false;
                        if (v != null && !(v is FBInstance) && (v.VarClass != VariableClass.ImplicitLocal))
                        {
                            if (v.Equals(pvariable.Variable) && v.VarClass.Equals(varType) && v.Type.Equals(pvariable.Variable.Type) && !v.IsTextualAddedDateType)
                                VariableManager.Delete(v.Name);
                            else
                            {
                                ShowVerificationError(pvariable.StartPosition, pvariable.EndPosition,
                                                  "Variable \"" + pvariable.Name +
                                                  "\" is already declared");
                                beRemoved = true;
                                verified = false;
                            }



                        }

                        if(beRemoved)
                        {
                            var_init_decl.var_list.Remove(j);
                            j--;
                        }


                    }
                   
                }
                //			DXS.Components.DataTypes.VariableBase variable;
                VariableClass varClass = varType;
                VarCollection parent = VariableManager.GetVarCollection(varType);
                foreach (Var_init_decl vid in var_init_decls )
                {
                    varType = varClass;
                    //if (varType == VariableClass.AccessVar)
                    //    varCollection = new VarCollection(VariableManager, VariableClass.AccessVar);
                    //else
                    {
                        PouBase pou = null;
                        if (vid.spec_init.var_specification is Var_specification_Simple)
                            pou = BlockDepository.Instance[
                                ((Var_specification_Simple) vid.spec_init.var_specification).Type_name];
                        else if (vid.spec_init.var_specification is Var_specification_STRING)
                        {
                        }
                        if (vid.spec_init.var_specification is Var_specification_Simple &&
                            pou != null)
                        {
                            if (pou.PouType == PouType.FunctionBlock)
                            {
                                varType = VariableClass.FunctionBock;
                                parent = VariableManager.FBInstances;
                            }
                            else
                            {
                                varType = VariableClass.Function;
                            }
                        }
                    }
                    Var_init_decl varinitdecl = vid;
                    if (!VerifyVariabaleSpecInitAndGetVars(
                             varType,
                             ref parent,
                             ref varinitdecl))
                    {
                        return false;
                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
            return verified;
        }

        /// <summary>
        /// Method for Verification of a "type_init_decl" and adding resulted type to "TypeManager" 
        /// </summary>
        /// <param name="type_init_decl"></param>
        /// <returns></returns>
        public bool VerifyAndAddType(Type_init_decl type_init_decl)
        {
            //type = TypeManager.Instance.Add();					
            if (type_init_decl.spec_init == null)
            {
                throw new Exception("Spec Init null");
            }
            if (!VerifySpecInit(type_init_decl.spec_init))
            {
                return false;
            }

            DataType type = new DataType();
            type.IsTextualAddedDateType = true;
            type.IsUserDefined = true;
            type.Name = type_init_decl.TypeName;
            if (type_init_decl.spec_init.var_Initialization != null)
                type.InitialValue = type_init_decl.spec_init.var_Initialization.toValue;

            switch (type_init_decl.spec_init.var_specification.var_specificationType)
            {
                case Var_specificationType.ARRAY:
                    {
                        var typeSpec =
                            (Var_specification_ARRAY) type_init_decl.spec_init.var_specification;
                        var sr =
                            new RangeSigned(typeSpec.ArraySubranges[0].RangeStart, typeSpec.ArraySubranges[0].RangeEnd);

                        type.BaseType =
                            new Array(sr,
                                      ElementaryTypesEnum.INT.ToString());
                        ((Array) type.BaseType).BaseType =
                            new Derived(typeSpec.ArrayTypeName);
                        var arraytype = ((Array) type.BaseType);
                        for (int i = 0; i <= typeSpec.ArraySubranges.Count - 1; i++)
                        {
                            if (i + 1 > arraytype.Dimension.Count)
                                arraytype.Dimension.Add(
                                    new RangeSigned(typeSpec.ArraySubranges[i].RangeStart,
                                                    typeSpec.ArraySubranges[i].RangeEnd));
                            else
                            {
                                arraytype.Dimension[i].Lower = typeSpec.ArraySubranges[i].RangeStart;
                                arraytype.Dimension[i].Upper = typeSpec.ArraySubranges[i].RangeEnd;
                            }
                        }
//					if (type_init_decl.spec_init.var_Initialization != null)
//					{
//						Var_Initialization_array varInitarray = (Var_Initialization_array )type_init_decl.spec_init.var_Initialization ;
//					}
                        break;
                    }
                case Var_specificationType.Subrange:
                    {
                        //type.GenericType = "INT";
//TODO: remove comment
//					type.BaseType = new Derived(type,);
                        //type.BaseType = new Subrange();
                        break;
                    }
                default:
                    {
                        //type.GenericType = "ANY";
                        //type.Composition = TComposition.IECBasic;
//						type.BaseType = new Derived(type);
                        break;
                    }
//ke			}


//ke					switch (type_init_decl.spec_init.var_specification.var_specificationType)
//ke					{
                case Var_specificationType.Simple:
                    {
                        var typeSpec =
                            (Var_specification_Simple) type_init_decl.spec_init.var_specification;
                        type.BaseType = new Derived(typeSpec.Type_name);
                        break;
                    }
                case Var_specificationType.Enumerated:
                    {
                        type.BaseType =
                            new Enum(TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.INT]);
                        var typeSpec =
                            (Var_specification_enumerated) type_init_decl.spec_init.var_specification;
                        var enumtype = (Enum) type.BaseType;

                        enumtype.EnumElements.Clear();
                        for (int j = 0; j <= typeSpec.Count - 1; j++)
                        {
                            enumtype.EnumElements.Add(new EnumElement(typeSpec[j]));
                        }
                        break;
                    }
                case Var_specificationType.STRING:
                    {
                        //Var_specification_STRING typeSpec =
                        //    (Var_specification_STRING) type_init_decl.spec_init.var_specification;
                        //type.BaseType = new Derived(ElementaryTypesEnum.STRING.ToString());
//							if (type_init_decl.spec_init.var_Initialization != null)
//							{
//								Var_Initialization_Constant typeInitStr = (Var_Initialization_Constant)type_init_decl.spec_init.var_Initialization ;
//								type.InitialValue = new LiteralValue(((STRING)typeInitStr.Value).value); 
//							}

                        break;
                    }
                case Var_specificationType.STRING_integer:
                    {
                        var typeSpec =
                            (Var_specification_STRING_integer) type_init_decl.spec_init.var_specification;
                        type.BaseType = new Derived(ElementaryTypesEnum.STRING.ToString());
                        ((Derived) type.BaseType).StringLength = typeSpec.Length;
//TODO:handling string length
                        //							type.StringLen   = typeSpec.Length;

//							if (type_init_decl.spec_init.var_Initialization != null)
//							{
//								Var_Initialization_Constant typeInitStr = (Var_Initialization_Constant)type_init_decl.spec_init.var_Initialization ;
//								type.InitialValue = new LiteralValue(((STRING)typeInitStr.Value).value); 
//							}
                        break;
                    }
                case Var_specificationType.WSTRING:
                    {
                        //Var_specification_WSTRING typeSpec =
                        //    (Var_specification_WSTRING) type_init_decl.spec_init.var_specification;
                        //type.BaseType = new Derived(ElementaryTypesEnum.WSTRING.ToString());
//					if (type_init_decl.spec_init.var_Initialization != null)
//					{
//						Var_Initialization_Constant typeInitStr = (Var_Initialization_Constant)type_init_decl.spec_init.var_Initialization ;
//						type.InitialValue = new WSTRINGValue(((STRING)typeInitStr.Value).value); 
//					}

                        break;
                    }
                case Var_specificationType.WSTRING_integer:
                    {
                        var typeSpec =
                            (Var_specification_WSTRING_integer) type_init_decl.spec_init.var_specification;
                        type.BaseType = new Derived(ElementaryTypesEnum.STRING.ToString());

                        ((Derived) type.BaseType).StringLength = typeSpec.Length;
                        //TODO:remove comment
                        //							type.StringLen   = typeSpec.Length;
//					if (type_init_decl.spec_init.var_Initialization != null)
//					{
//						Var_Initialization_Constant typeInitStr = (Var_Initialization_Constant)type_init_decl.spec_init.var_Initialization ;
//						type.InitialValue = new WSTRINGValue(((STRING)typeInitStr.Value).value); 
//					}
                        break;
                    }
                case Var_specificationType.STRUCT:
                    {
                        var typeSpec =
                            (Var_specification_STRUCT) type_init_decl.spec_init.var_specification;
                        type.BaseType = new Struct();
                        var structtype = (Struct) type.BaseType;

                        foreach (
                            Structure_element_declaration structure_element_declaration in
                                typeSpec.structure_element_declarations)
                        {
                            string FieldName = structure_element_declaration.Structure_element_name;
                            var field = new Variable(structtype.Fields) {Name = FieldName};

                            if (!VerifySpecInit(structure_element_declaration.spec_init))
                            {
                                return false;
                            }
                            switch (structure_element_declaration.spec_init.var_specification.var_specificationType)
                            {
                                case Var_specificationType.Simple:
                                    {
                                        var fieldTypeSpec =
                                            (Var_specification_Simple)
                                            structure_element_declaration.spec_init.var_specification;
                                        DataType FieldType =
                                            TypeManager.Instance.GetDataType(fieldTypeSpec.Type_name);
                                        field.TypeName = fieldTypeSpec.Type_name;
                                        field.Size = FieldType.Length;
                                        break;
                                    }
                                case Var_specificationType.ARRAY:
                                    {
                                        var arrayfield_type_init_decl = new Type_init_decl(this);
                                        TempTypeCount++;
                                        arrayfield_type_init_decl.spec_init = structure_element_declaration.spec_init;
                                        arrayfield_type_init_decl.TypeName = "_Array_Type_" + type_init_decl.TypeName +
                                                                             "_" + TempTypeCount;
                                        //	Var_specification_ARRAY fieldTypeSpec = (Var_specification_ARRAY)structure_element_declaration.spec_init.var_specification;							
                                        if (!VerifyAndAddType(arrayfield_type_init_decl))
                                            return false;

                                        field.TypeName = arrayfield_type_init_decl.TypeName;
                                        //				type_init_decl.spec_init.var_specification = new Var_specification_Simple() ;
                                        //			((Var_specification_Simple)type_init_decl.spec_init.var_specification).Type_name = arrayfield_type_init_decl.TypeName;
                                        //			RangeSignedCollection rsc = new RangeSignedCollection();
                                        //			foreach(Subrange sr in fieldTypeSpec.ArraySubranges )
                                        //				rsc.Add(new RangeSigned(sr.RangeStart,sr.RangeEnd));
//								field.type.BaseType  = new ARRAY(rsc,TypeManager.Instance.getDataType(fieldTypeSpec.ArrayTypeName).BaseType);
                                        break;
                                    }
                                case Var_specificationType.Enumerated:
                                    {
                                        var enumfield_type_init_decl = new Type_init_decl(this);
                                        TempTypeCount++;
                                        enumfield_type_init_decl.spec_init = structure_element_declaration.spec_init;
                                        enumfield_type_init_decl.TypeName = "_Enum_Type_" + type_init_decl.TypeName +
                                                                            "_" + TempTypeCount;

                                        //TODO: Complete
                                        var fieldTypeSpec =
                                            (Var_specification_enumerated)
                                            structure_element_declaration.spec_init.var_specification;

                                        var ee =
                                            new EnumElementCollection(new EnumElement(fieldTypeSpec[0]));
                                        for (int i = 1; i <= fieldTypeSpec.Count - 1; i++)
                                        {
                                            ee.Add(new EnumElement(fieldTypeSpec[i]));
                                        }

                                        if (!VerifyAndAddType(enumfield_type_init_decl))
                                            return false;
                                        field.TypeName = enumfield_type_init_decl.TypeName;
                                        type_init_decl.spec_init.var_specification = new Var_specification_Simple(this);
                                        ((Var_specification_Simple) type_init_decl.spec_init.var_specification).
                                            Type_name = enumfield_type_init_decl.TypeName;

                                        if (structure_element_declaration.spec_init.var_Initialization != null)
                                        {
                                            var varInitEnum =
                                                (Var_Initialization_EnumeratedValue)
                                                structure_element_declaration.spec_init.var_Initialization;
                                            field.InitialValueObj = new EnumValue(varInitEnum.Value.enumerated_value);
                                        }
                                        break;
                                    }
                                    // TODO: remove comment
                                case Var_specificationType.STRING:
                                    {
                                        //Var_specification_STRING fieldTypeSpec =
                                        //    (Var_specification_STRING)
                                        //    structure_element_declaration.spec_init.var_specification;
                                        field.TypeName = ElementaryTypesEnum.STRING.ToString();
                                        if (type_init_decl.spec_init.var_Initialization != null)
                                        {
                                            var typeInitStr =
                                                (Var_Initialization_Constant)
                                                type_init_decl.spec_init.var_Initialization;
                                            type.InitialValue = new LiteralValue(((STRING) typeInitStr.Value).Value);
                                        }
                                        break;
                                    }
                                case Var_specificationType.STRING_integer:
                                    {
                                        var fieldTypeSpec =
                                            (Var_specification_STRING_integer)
                                            structure_element_declaration.spec_init.var_specification;
                                        field.TypeName = ElementaryTypesEnum.STRING.ToString();
                                        field.Type.StringLength = fieldTypeSpec.Length;
                                        if (type_init_decl.spec_init.var_Initialization != null)
                                        {
                                            var typeInitStr =
                                                (Var_Initialization_Constant)
                                                type_init_decl.spec_init.var_Initialization;
                                            type.InitialValue = new LiteralValue(((STRING) typeInitStr.Value).Value);
                                        }
                                        break;
                                    }
                                case Var_specificationType.STRUCT: // a structure inside a structure
                                    {
                                        //Var_specification_STRUCT fieldTypeSpec =
                                        //    (Var_specification_STRUCT)
                                        //    structure_element_declaration.spec_init.var_specification;
                                        var structfield_type_init_decl = new Type_init_decl(this)
                                                                             {
                                                                                 spec_init =
                                                                                     structure_element_declaration.
                                                                                     spec_init
                                                                             };
                                        TempTypeCount++;
                                        structfield_type_init_decl.spec_init = type_init_decl.spec_init;
                                        structfield_type_init_decl.TypeName = "_Struct_Type_" + type_init_decl.TypeName +
                                                                              "_" + TempTypeCount;

                                        field.TypeName = structfield_type_init_decl.TypeName;
                                        if (!VerifyAndAddType(structfield_type_init_decl))
                                            return false;
                                        //										type_init_decl.spec_init.var_specification = new Var_specification_Simple() ;
                                        //										((Var_specification_Simple)type_init_decl.spec_init.var_specification).Type_name = structfield_type_init_decl.TypeName;
                                        //										\type.ElementType = structfield_type_init_decl.TypeName;
                                        break;
                                    }
                                case Var_specificationType.Subrange:
                                    {
                                        //TODO: remove comment
                                        //										Var_specification_Subrange fieldTypeSpec = (Var_specification_Subrange)structure_element_declaration.spec_init.var_specification;							
                                        break;
                                    }
                                case Var_specificationType.WSTRING:
                                    {
                                        //Var_specification_WSTRING fieldTypeSpec = (Var_specification_WSTRING)structure_element_declaration.spec_init.var_specification;							
                                        //Var_specification_WSTRING_integer fieldTypeSpec =
                                        //    (Var_specification_WSTRING_integer)
                                        //    structure_element_declaration.spec_init.var_specification;
                                        field.TypeName = ElementaryTypesEnum.WSTRING.ToString();
                                        if (type_init_decl.spec_init.var_Initialization != null)
                                        {
                                            var typeInitStr =
                                                (Var_Initialization_Constant)
                                                type_init_decl.spec_init.var_Initialization;
                                            type.InitialValue = new LiteralValue(((STRING) typeInitStr.Value).Value);
                                        }
                                        break;
                                    }
                                case Var_specificationType.WSTRING_integer:
                                    {
                                        //Var_specification_WSTRING fieldTypeSpec = (Var_specification_WSTRING)structure_element_declaration.spec_init.var_specification;							
                                        var fieldTypeSpec =
                                            (Var_specification_WSTRING_integer)
                                            structure_element_declaration.spec_init.var_specification;
                                        field.TypeName = ElementaryTypesEnum.WSTRING.ToString();
                                        field.Type.StringLength = fieldTypeSpec.Length;
                                        if (type_init_decl.spec_init.var_Initialization != null)
                                        {
                                            var typeInitStr =
                                                (Var_Initialization_Constant)
                                                type_init_decl.spec_init.var_Initialization;
                                            type.InitialValue = new LiteralValue(((STRING) typeInitStr.Value).Value);
                                        }
                                        break;
                                    }
                            }
                            structtype.Fields.Add(field);
                        }
                        break;
                    }
//TODO: remove comment
//						case Var_specificationType.Subrange:
//						{
//							//Var_specification_Subrange fieldTypeSpec = (Var_specification_Subrange)type_init_decl.spec_init.var_specification;							
//							break;
//						}
            }


            TypeManager.Instance.Add(type);
            return true;
        }

        #endregion

        #region Statement

        #endregion
    }
}
