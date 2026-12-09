using System.Collections.Generic;
using DXS.PCE.Builder.Parser.ParseElements.IL;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.HSENetwork;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Il_Instruction_function : Il_Instruction
    {
        ///  function_name [il_operand_list]
        public string function_name;

        public Verifier Pverifier
        {
            get { return pverifier; }
        }

        private readonly Verifier pverifier;
        public IL_ParamElements il_ParamElements;

        /// optional
        public Il_Instruction_function(Verifier pVerifier)
            : base(pVerifier)
        {
            il_ParamElements = new IL_ParamElements(pVerifier);
        }

        public Il_Instruction_function(Verifier pVerifier, string funcName)
            : base(pVerifier)
        {
            il_ParamElements = new IL_ParamElements(pVerifier);
            function_name = funcName;
        }

        public Il_Instruction_function(Verifier pverifier, string funcName, IL_ParamElements pil_ParamElements,
                                       Verifier pVerifier)
            : base(pVerifier)
        {
            this.pverifier = pverifier;
            il_ParamElements = pil_ParamElements;
            function_name = funcName;
        }

        /// <summary>
        /// Overrided Verify
        /// </summary>
        /// <returns></returns>
        public override bool Verify()
        {
            bool result = true;
            if (il_ParamElements != null)
                if (!il_ParamElements.Verify())
                    result = false;
            result &= verifier.VerifyILPOUCall(this, function_name, il_ParamElements);
            return result;
        }

        public override DataType getOperandType()
        {
            PouBase func = BlockDepository.Instance[function_name];
            DataType restype = null;
            if (func != null)
                restype = TypeManager.Instance.GetDataType(func.OutputType);
            return restype;
        }

        //RAZAVI
        public static int numOfFunctions = 0;

        //RAZAVI
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            Position tempStart = generatedCodePosition.Clone();

            //numOfFunctions++;
            //string functionName = function_name + numOfFunctions;
            //POUBase pou = new POUBase(function_name, PouType.Function, BlockDepository);
            FBInstance fbinstance =
                new FBInstance(verifier.VariableManager.FBInstances, VariableManager.getNewFBInstanceName(function_name),
                               function_name, null);

            //POUInstance pouInstance = new POUInstance(pou, varManager, PouType.Function, functionName);
            
            string result = "";
            string localIdent = ConfigFile.getTabs(identation);
            string outAssignment = "";
            //            AddDebuggingCheck(ref result);


            Mapping mappingElem = new Mapping(this);
            mappingElem.editorLocation = new SourceCodeLocation(this.StartPosition, this.EndPosition);
            mapping.Add(mappingElem);


            //verifier.Initialization_Instansiation += function_name + " " + functionName + "= new "+function_name+"(); \r\n";
            PouBase func = BlockDepository.Instance[function_name];
            DataType paramType = null;
            if (StaticNums.isCSharp)
            {
                switch (function_name.ToUpper())
                {
                    //Generic standard functions whose input is a list
                    case "MAX":
                    case "MIN":
                    case "LIMIT":
                    case "GT":
                    case "GE":
                    case "EQ":
                    case "LE":
                    case "LT":
                    case "NE":
                        foreach (ParamAssignment pa in il_ParamElements)
                            if (pa is ParamAssignment_InParam)
                            {
                                paramType = (pa as ParamAssignment_InParam).expression.getResultType();
                                break;
                            }
                        string inputListType;
                        if (paramType == null) inputListType = "object";
                        else inputListType = paramType.getRefrenceCode();
                        string templateType = "<" + inputListType + ">";
                        verifier.Initialization_Instansiation += function_name + templateType + " " + fbinstance.Name +
                                                                 "= new " + function_name + templateType + "(); \r\n";
                        break;

                    case "ADD":
                    case "MUL":
                        verifier.Initialization_Instansiation += function_name + " " + fbinstance.Name + "= new " +
                                                                 function_name + "(); \r\n";
                        break;

                    case "AND":
                    case "OR":
                    case "XOR":
                        verifier.Initialization_Instansiation += function_name + " " + fbinstance.Name + "= new " +
                                                                 function_name + "(); \r\n";
                        break;

                    default:
                        if (func.UserDefined)
                            verifier.Initialization_Instansiation += function_name + "Class " + fbinstance.Name +
                                                                     "= new " + function_name + "Class(); \r\n";
                        else
                            verifier.Initialization_Instansiation += function_name + " " + fbinstance.Name + "= new " +
                                                                     function_name + "(); \r\n";
                        break;
                }
            }
            else
            {
                string FuncName = function_name;
                if (func.UserDefined) FuncName += "Function";
                verifier.Initialization_Instansiation += FuncName + " " + fbinstance.Name + ";\r\n";
            }

            if (il_ParamElements.Count > 0)
            {
                //result += "stack1.push(Accumulator); \r\n";
                //if (NetworkTreeView.StaticNums.isCSharp)
                //    result += "Accumulator = null; \r\n";
                //else
                //    result += "Accumulator = NULL; \r\n";
                for (int i = 0; i < il_ParamElements.Count; i++)
                {
                    if (il_ParamElements[i] is IL_ParamElement_ilOperand)
                    {
                        if (il_ParamElements[i].paramType == IL_ParamType.in_param)
                        {
                            if (((IL_ParamElement_ilOperand)il_ParamElements[i]).ParameterName != "")
                                result += localIdent + fbinstance.Name + "." +
                                          ((IL_ParamElement_ilOperand)il_ParamElements[i]).ParameterName + " = " +
                                          ((IL_ParamElement_ilOperand)il_ParamElements[i]).il_operand.GetCode(
                                              identation) + "; \r\n";
                            else
                                result += localIdent + fbinstance.Name + "." + func.VariableManager.getParamName(i) +
                                          " = " +
                                          ((IL_ParamElement_ilOperand)il_ParamElements[i]).il_operand.GetCode(
                                              identation) + "; \r\n";
                        }
                        else
                        {
                            if (((IL_ParamElement_ilOperand)il_ParamElements[i]).ParameterName != "")
                                outAssignment += localIdent +
                                                 ((IL_ParamElement_ilOperand)il_ParamElements[i]).il_operand.GetCode(
                                                     identation) + " = " + fbinstance.Name + "." +
                                                 ((IL_ParamElement_ilOperand)il_ParamElements[i]).ParameterName +
                                                 "; \r\n";
                            else
                                outAssignment += localIdent +
                                                 ((IL_ParamElement_ilOperand)il_ParamElements[i]).il_operand.GetCode(
                                                     identation) + " = " + fbinstance.Name + "." +
                                                 func.VariableManager.getParamName(i) + "; \r\n";
                        }
                    }
                    if (il_ParamElements[i] is IL_ParamElement_SimpleInstructionList)
                    {
                        for (int j = 0;
                             j <
                             ((IL_ParamElement_SimpleInstructionList)il_ParamElements[i]).SimpleInstructionList.Count;
                             j++)
                        {
                            generatedCodePosition = getNewPosition(tempStart, result);
                            result += localIdent +
                                      ((IL_ParamElement_SimpleInstructionList)il_ParamElements[i]).
                                          SimpleInstructionList[j].GetCode(mapping, ref generatedCodePosition,
                                                                           identation) + "\r\n";
                        }
                        if (StaticNums.isCSharp == false)
                        {
                            if (il_ParamElements[i].paramType == IL_ParamType.in_param)
                            {
                                if (((IL_ParamElement_SimpleInstructionList)il_ParamElements[i]).ParameterName != "")
                                    result += localIdent + fbinstance.Name + "." +
                                              ((IL_ParamElement_SimpleInstructionList)il_ParamElements[i]).
                                                  ParameterName + " = *((" + AccType + "*)Accumulator); \r\n";
                                else
                                    result += localIdent + fbinstance.Name + "." + func.VariableManager.getParamName(i) +
                                              " = *((" + AccType + "*)Accumulator); \r\n";
                            }
                            else
                            {
                                if (((IL_ParamElement_SimpleInstructionList)il_ParamElements[i]).ParameterName != "")
                                    outAssignment += localIdent + "*((" + AccType + "*)Accumulator) = " +
                                                     fbinstance.Name + "." +
                                                     ((IL_ParamElement_SimpleInstructionList)il_ParamElements[i]).
                                                         ParameterName + "; \r\n";
                                else
                                    outAssignment += localIdent + "*((" + AccType + "*)Accumulator) = " +
                                                     fbinstance.Name + "." + func.VariableManager.getParamName(i) +
                                                     "; \r\n";
                            }
                        }
                        else
                        {
                            if (il_ParamElements[i].paramType == IL_ParamType.in_param)
                            {
                                if (((IL_ParamElement_SimpleInstructionList)il_ParamElements[i]).ParameterName != "")
                                    result += localIdent + function_name + "." +
                                              ((IL_ParamElement_SimpleInstructionList)il_ParamElements[i]).
                                                  ParameterName + " = (" + AccType + ")Accumulator; \r\n";
                                else
                                    result += localIdent + function_name + "." + func.VariableManager.getParamName(i) +
                                              " = (" + AccType + ")Accumulator; \r\n";
                            }
                            else
                            {
                                if (((IL_ParamElement_SimpleInstructionList)il_ParamElements[i]).ParameterName != "")
                                    outAssignment += localIdent + "Accumulator = " + fbinstance.Name + "." +
                                                     ((IL_ParamElement_SimpleInstructionList)il_ParamElements[i]).
                                                         ParameterName + "; \r\n";
                                else
                                    outAssignment += localIdent + /*"(" + AccType + ")*/ "Accumulator = " +
                                                     fbinstance.Name + "." + func.VariableManager.getParamName(i) +
                                                     "; \r\n";
                            }
                        }

                        //if (NetworkTreeView.StaticNums.isCSharp)
                        //    result += "Accumulator = null; \r\n";
                        //else
                        //    result += "Accumulator = NULL; \r\n";
                    }
                }
                //result += "Accumulator = stack1.top(); \r\n";
                //result += "stack1.pop(); \r\n";
            }

            result += localIdent + fbinstance.Name + ".Run(); \r\n";
            result += outAssignment;
            if (StaticNums.isCSharp == false)
            {
                result += localIdent + "Accumulator = NULL;\r\n";
                result += localIdent + "Accumulator = (" + func.ReturnType.GetRefrenceCode() + "*) malloc (sizeof(" +
                          func.ReturnType.GetRefrenceCode() + "));\r\n";
                result += localIdent + "*((" + func.ReturnType.GetRefrenceCode() + "*)Accumulator) = " + fbinstance.Name +
                          "." + function_name + "; \r\n";
            }
            else
            {
                result += localIdent + "Accumulator = null;\r\n";
                result += localIdent + "Accumulator = new " + func.ReturnType.GetRefrenceCode() + "();\r\n";
                result += localIdent + "Accumulator = " + fbinstance.Name + "." + function_name + "; \r\n";
            }

            //          AddDebuggingUnCheck(ref result);
            result = CreateDebugStatement(ref generatedCodePosition, result);
            generatedCodePosition = getNewPosition(tempStart, result);
            mappingElem.GeneratedCodeLocation = new SourceCodeLocation(tempStart, generatedCodePosition.Clone());

            return result;
        }
    }
}