using System.Collections.Generic;
using DXS.PCE.Builder.Parser.ParseElements.IL;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.HSENetwork;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Il_fb_call : Il_Instruction
    {
        /// <c> <il_fb_call> ::= <il_call_operator> identifier </c>
        /// <c> <il_fb_call> ::= <il_call_operator> identifier &#39;(&#39; <Il_fb_arguments> &#39;)&#39; </c>
        public Il_call_operator il_call_operator;

        public string fb_name;
        public IL_ParamElements il_ParamElements; // optional

        public Il_fb_call(Verifier pVerifier)
            : base(pVerifier)
        {
            il_ParamElements = new IL_ParamElements(pVerifier);
        }

        
        public override bool Verify()
        {
            bool result = true;
            if (il_ParamElements != null)
                result &= il_ParamElements.Verify();
            if (il_call_operator != null)
                result &= il_call_operator.Verify();

            FBInstance fbinstance = verifier.VariableManager.FindVariable(this.fb_name) as FBInstance;
            if (fbinstance == null)
            {
                verifier.ShowVerificationError(StartPosition, EndPosition, "Undeclared fbinstance \"" + fb_name + "\"");
                return false;
            }
            PouBase fb = BlockDepository.Instance[fbinstance.TypeName];
            if (fb == null)
            {
                verifier.ShowVerificationError(StartPosition, EndPosition,
                                               "Undeclared FunctionBlock \"" + fbinstance.TypeName + "\"");
                return false;
            }
            result &= verifier.VerifyILPOUCall(this, fb, this.il_ParamElements);
            return result;
        }

        public override DataType getOperandType()
        {
            return null;
        }

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            Position tempStart = generatedCodePosition.Clone();
            string result = string.Empty;
            string OutAssignment = "";
            string localIdent = ConfigFile.getTabs(identation);
            if (!StaticNums.isCSharp && StaticNums.haveBreakpoint)
                result = localIdent + "L" + mapping.Count + ": " + getCheckingBreakpointCode(mapping.Count, identation);

            Mapping mappingElem = new Mapping(this);
            mappingElem.editorLocation = new SourceCodeLocation(this.StartPosition, this.EndPosition);
            mapping.Add(mappingElem);

            if (il_ParamElements.Count > 0)
            {
                FBInstance instance;
                PouBase func;
                instance = (FBInstance)this.VariableManager.FindVariable(fb_name);
                func = BlockDepository.Instance[instance.TypeName];
                if (StaticNums.isCSharp)
                {
                    //result += "stack1.push(Accumulator); \r\n";
                    //result += "Accumulator = null; \r\n";

                    for (int i = 0; i < il_ParamElements.Count; i++)
                    {
                        if (il_ParamElements[i] is IL_ParamElement_ilOperand)
                        {
                            if (il_ParamElements[i].paramType == IL_ParamType.in_param)
                            {
                                if (((IL_ParamElement_ilOperand)il_ParamElements[i]).ParameterName != null)
                                    result += localIdent + fb_name + "." +
                                              ((IL_ParamElement_ilOperand)il_ParamElements[i]).ParameterName + " = " +
                                              ((IL_ParamElement_ilOperand)il_ParamElements[i]).il_operand.GetCode(
                                                  identation) + "; \r\n";
                                else
                                    result += localIdent + fb_name + "." + func.VariableManager.getParamName(i) + " = " +
                                              ((IL_ParamElement_ilOperand)il_ParamElements[i]).il_operand.GetCode(
                                                  identation) + "; \r\n";
                            }
                            else
                            {
                                if (((IL_ParamElement_ilOperand)il_ParamElements[i]).ParameterName != null)
                                    OutAssignment += localIdent +
                                                     ((IL_ParamElement_ilOperand)il_ParamElements[i]).il_operand.
                                                         GetCode(identation) + " = " + fb_name + "." +
                                                     ((IL_ParamElement_ilOperand)il_ParamElements[i]).ParameterName +
                                                     "; \r\n";
                                else
                                    OutAssignment += localIdent +
                                                     ((IL_ParamElement_ilOperand)il_ParamElements[i]).il_operand.
                                                         GetCode(identation) + " = " + fb_name + "." +
                                                     func.VariableManager.getParamName(i) + "; \r\n";
                            }
                        }
                        if (il_ParamElements[i] is IL_ParamElement_SimpleInstructionList)
                        {
                            for (int j = 0;
                                 j <
                                 ((IL_ParamElement_SimpleInstructionList)il_ParamElements[i]).SimpleInstructionList.
                                     Count;
                                 j++)
                            {
                                generatedCodePosition = getNewPosition(tempStart, result);
                                result += localIdent +
                                          ((IL_ParamElement_SimpleInstructionList)il_ParamElements[i]).
                                              SimpleInstructionList[j].GetCode(mapping, ref generatedCodePosition,
                                                                               identation) + "\r\n";
                            }

                            if (il_ParamElements[i].paramType == IL_ParamType.in_param)
                            {
                                if (((IL_ParamElement_SimpleInstructionList)il_ParamElements[i]).ParameterName != null)
                                    result += localIdent + fb_name + "." +
                                              ((IL_ParamElement_SimpleInstructionList)il_ParamElements[i]).
                                                  ParameterName + " = ((" + AccType + ")Accumulator); \r\n";
                                else
                                    result += localIdent + fb_name + "." + func.VariableManager.getParamName(i) +
                                              " = ((" + AccType + ")Accumulator); \r\n";
                            }
                            else
                            {
                                if (((IL_ParamElement_SimpleInstructionList)il_ParamElements[i]).ParameterName != null)
                                    OutAssignment += localIdent + "((" + AccType + ")Accumulator) = " + fb_name + "." +
                                                     ((IL_ParamElement_SimpleInstructionList)il_ParamElements[i]).
                                                         ParameterName + "; \r\n";
                                else
                                    OutAssignment += localIdent + "((" + AccType + ")Accumulator) = " + fb_name + "." +
                                                     func.VariableManager.getParamName(i) + "; \r\n";
                            }
                            //result += "Accumulator = null; \r\n";
                        }
                    }
                    //result += "Accumulator = stack1.top(); \r\n";
                    //result += "stack1.pop(); \r\n";

                    result += localIdent + fb_name + ".Run(); \r\n";
                    result += localIdent + OutAssignment;


                    //result += "Accumulator = Null;\r\n";
                    //result += "Accumulator = new " + func.ReturnType.getRefrenceCode() + "();\r\n";
                    //result += "(" + func.ReturnType.getRefrenceCode() + ")Accumulator = " + fb_name + "." + fb_name + "; \r\n";
                }
                else
                {
                    //result += "stack1.push(Accumulator); \r\n";
                    //result += "Accumulator = NULL; \r\n";

                    for (int i = 0; i < il_ParamElements.Count; i++)
                    {
                        if (il_ParamElements[i] is IL_ParamElement_ilOperand)
                        {
                            if (il_ParamElements[i].paramType == IL_ParamType.in_param)
                            {
                                if (((IL_ParamElement_ilOperand)il_ParamElements[i]).ParameterName != null)
                                    result += localIdent + fb_name + "." +
                                              ((IL_ParamElement_ilOperand)il_ParamElements[i]).ParameterName + " = " +
                                              ((IL_ParamElement_ilOperand)il_ParamElements[i]).il_operand.GetCode(
                                                  identation) + "; \r\n";
                                else
                                    result += localIdent + fb_name + "." + func.VariableManager.getParamName(i) + " = " +
                                              ((IL_ParamElement_ilOperand)il_ParamElements[i]).il_operand.GetCode(
                                                  identation) + "; \r\n";
                            }
                            else
                            {
                                if (((IL_ParamElement_ilOperand)il_ParamElements[i]).ParameterName != null)
                                    OutAssignment += localIdent +
                                                     ((IL_ParamElement_ilOperand)il_ParamElements[i]).il_operand.
                                                         GetCode(identation) + " = " + fb_name + "." +
                                                     ((IL_ParamElement_ilOperand)il_ParamElements[i]).ParameterName +
                                                     "; \r\n";
                                else
                                    OutAssignment += localIdent +
                                                     ((IL_ParamElement_ilOperand)il_ParamElements[i]).il_operand.
                                                         GetCode(identation) + " = " + fb_name + "." +
                                                     func.VariableManager.getParamName(i) + "; \r\n";
                            }
                        }
                        if (il_ParamElements[i] is IL_ParamElement_SimpleInstructionList)
                        {
                            for (int j = 0;
                                 j <
                                 ((IL_ParamElement_SimpleInstructionList)il_ParamElements[i]).SimpleInstructionList.
                                     Count;
                                 j++)
                            {
                                generatedCodePosition = getNewPosition(tempStart, result);
                                result += localIdent +
                                          ((IL_ParamElement_SimpleInstructionList)il_ParamElements[i]).
                                              SimpleInstructionList[j].GetCode(mapping, ref generatedCodePosition,
                                                                               identation) + "\r\n";
                            }


                            if (il_ParamElements[i].paramType == IL_ParamType.in_param)
                            {
                                if (((IL_ParamElement_SimpleInstructionList)il_ParamElements[i]).ParameterName != null)
                                    result += localIdent + fb_name + "." +
                                              ((IL_ParamElement_SimpleInstructionList)il_ParamElements[i]).
                                                  ParameterName + " = *((" + AccType + "*)Accumulator); \r\n";
                                else
                                    result += localIdent + fb_name + "." + func.VariableManager.getParamName(i) +
                                              " = *((" + AccType + "*)Accumulator); \r\n";
                            }
                            else
                            {
                                if (((IL_ParamElement_SimpleInstructionList)il_ParamElements[i]).ParameterName != null)
                                    OutAssignment += localIdent + "*((" + AccType + "*)Accumulator) = " + fb_name + "." +
                                                     ((IL_ParamElement_SimpleInstructionList)il_ParamElements[i]).
                                                         ParameterName + "; \r\n";
                                else
                                    OutAssignment += localIdent + "*((" + AccType + "*)Accumulator) = " + fb_name + "." +
                                                     func.VariableManager.getParamName(i) + "; \r\n";
                            }

                            //result += "Accumulator = NULL; \r\n";
                        }
                    }
                    //result += "Accumulator = stack1.top(); \r\n";
                    //result += "stack1.pop(); \r\n";
                    result += localIdent + fb_name + ".Run(); \r\n";
                    result += localIdent + OutAssignment;
                    //result += "Accumulator = null;\r\n";
                    //result += "Accumulator = (*" + func.ReturnType.getRefrenceCode() + ") malloc (sizeof(" + func.ReturnType.getRefrenceCode() + "));\r\n";
                    //result += "((*" + func.ReturnType.getRefrenceCode() + ")Accumulator) = " + fb_name + "." + fb_name + "; \r\n";
                }
            }

            generatedCodePosition = getNewPosition(tempStart, result);
            mappingElem.GeneratedCodeLocation = new SourceCodeLocation(tempStart, generatedCodePosition.Clone());

            return result;
        }
    }
}