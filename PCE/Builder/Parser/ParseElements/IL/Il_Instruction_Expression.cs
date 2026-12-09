using System.Collections.Generic;
using DXS.PCE.DataTypes;
using DXS.PCE.HSENetwork;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Il_Instruction_Expression : Il_Instruction
    {
        public Il_expr_operator il_expr_operator;
        public Il_operand il_operand;

        /// optional
        public Il_Instructions instructionList;

        /// optional
        public Il_Instruction_Expression(Verifier pverifier)
            : base(pverifier)
        {
        }

        public Il_Instruction_Expression(Verifier pverifier, Il_expr_operator pIl_expr_operator)
            : base(pverifier)
        {
            il_expr_operator = pIl_expr_operator;
        }

        public Il_Instruction_Expression(Verifier pverifier, Il_expr_operator pIl_expr_operator, Il_operand Pil_operand)
            : base(pverifier)
        {
            il_expr_operator = pIl_expr_operator;
            il_operand = Pil_operand;
        }

        /// <summary>
        /// Overrided Verify
        /// </summary>
        /// <returns></returns>
        public override bool Verify()
        {
            bool result = true;
            if (!il_expr_operator.Verify())
            {
                verifier.ShowVerificationError(this.StartPosition, this.EndPosition,
                                               "Invalid Expression Operator \"" +
                                               il_expr_operator.StringValue + "\"");
                result = false;
            }
            if (il_operand != null)
            {
                if (!il_operand.Verify())
                {
                    result = false;
                }
            }
            else if (instructionList.Count == 0)
            {
                switch (il_expr_operator.Value)
                {
                    default:
                        {
                            verifier.ShowVerificationError(StartPosition, EndPosition, "Operand Missing");
                            return false;
                        }
                }
            }
            if (instructionList != null)
                if (!instructionList.Verify())
                    result = false;
            return result;
        }

        public override DataType getOperandType()
        {
            if (il_operand == null)
                return null;
            // TODO:: Complete verification to ensure Null Refrence Exception will not occure
            return il_operand.getResultType();
        }

        //RAZAVI
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            Position tempStart = generatedCodePosition.Clone();

            string result = "";
            string localIdent = ConfigFile.getTabs(identation);
            //AddDebuggingCheck(ref result);


            Mapping mappingElem = new Mapping(this);
            mappingElem.editorLocation = new SourceCodeLocation(this.StartPosition, this.EndPosition);
            mapping.Add(mappingElem);

            if (instructionList == null)
            {
                result += GetSingleInstructionCode(identation);
                generatedCodePosition = getNewPosition(tempStart, result);
                mappingElem.GeneratedCodeLocation = new SourceCodeLocation(tempStart, generatedCodePosition.Clone());
                return result;
            }
            else
            {
                if (StaticNums.isCSharp)
                {
                    result += localIdent + "stack1.Push(Accumulator); \r\n";
                    result += localIdent + "Accumulator = null; \r\n";

                    if (il_operand != null)
                    {
                        result += localIdent + "Accumulator = new " + il_operand.getResultType().getRefrenceCode() +
                                  "(); \r\n";
                        result += localIdent + "Accumulator = (" + il_operand.getResultType().getRefrenceCode() + ")" +
                                  il_operand.GetCode(identation) + "; \r\n";
                        AccType = il_operand.getResultType();
                    }

                    for (int i = 0; i < instructionList.Count; i++)
                    {
                        generatedCodePosition = getNewPosition(tempStart, result);
                        result += instructionList[i].GetCode(mapping, ref generatedCodePosition, identation) + " \r\n";
                    }

                    result += localIdent + "tempAcc = new " + AccType + "(); \r\n";
                    result += localIdent + "tempAcc = (" + AccType + ")Accumulator;\r\n";
                    result += localIdent + "Accumulator = stack1.Peek(); \r\n";
                    result += localIdent + "stack1.Pop(); \r\n";

                    result += GetMultiInstructionCode(identation);

                    result += localIdent + "\r\n//tempAcc = null; \r\n";
                }
                else
                {
                    result += localIdent + "stack1.push(Accumulator); \r\n";
                    result += localIdent + "Accumulator = NULL; \r\n";

                    if (il_operand != null)
                    {
                        result += localIdent + "Accumulator = (" + il_operand.getResultType().getRefrenceCode() +
                                  "*) malloc(sizeof(" + il_operand.getResultType().getRefrenceCode() + ")); \r\n";
                        result += localIdent + "*((" + il_operand.getResultType().getRefrenceCode() +
                                  "*)Accumulator) = " + il_operand.GetCode(identation) + "; \r\n";
                        AccType = il_operand.getResultType();
                    }

                    for (int i = 0; i < instructionList.Count; i++)
                    {
                        generatedCodePosition = getNewPosition(tempStart, result);
                        result += instructionList[i].GetCode(mapping, ref generatedCodePosition, identation) + " \r\n";
                    }

                    result += localIdent + "tempAcc = (" + AccType + "*) malloc(sizeof(" + AccType + ")); \r\n";
                    result += localIdent + "*((" + AccType + "*)tempAcc) = *((" + AccType + "*)Accumulator);\r\n";
                    result += localIdent + "Accumulator = stack1.top(); \r\n";
                    result += localIdent + "stack1.pop(); \r\n";


                    result += GetMultiInstructionCode(identation);

                    result += "\r\n" + localIdent + "free(tempAcc); \r\n";
                }

                generatedCodePosition = getNewPosition(tempStart, result);
                mappingElem.GeneratedCodeLocation = new SourceCodeLocation(tempStart, generatedCodePosition.Clone());

                //  AddDebuggingUnCheck(ref result);
                result = CreateDebugStatement(ref generatedCodePosition, result);
                return result;
            }
        }

        private string GetMultiInstructionCode(int identation)
        {
            string result = "";
            string localIdent = ConfigFile.getTabs(identation);
            if (StaticNums.isCSharp)
            {
                switch (il_expr_operator.Value)
                {
                    case Il_expr_operatorEnum.ADD:
                        result = localIdent + "Accumulator = (" + AccType + ")Accumulator + (" + AccType + ")tempAcc ;";
                        break;
                    case Il_expr_operatorEnum.AND:
                        result = localIdent + "Accumulator = (" + AccType + ")Accumulator & (" + AccType + ")tempAcc ;";
                        break;
                    case Il_expr_operatorEnum.ANDN:
                        result = localIdent + "Accumulator = (" + AccType + ")Accumulator & ~((" + AccType +
                                 ")tempAcc) ;";
                        break;
                    case Il_expr_operatorEnum.ANDSign:
                        result = localIdent + "Accumulator = (" + AccType + ")Accumulator & (" + AccType + ")tempAcc ;";
                        break;
                    case Il_expr_operatorEnum.AndSignN:
                        result = localIdent + "Accumulator = (" + AccType + ")Accumulator & ~((" + AccType +
                                 ")tempAcc) ;";
                        break;
                    case Il_expr_operatorEnum.DIV:
                        result = localIdent + "Accumulator = (" + AccType + ")Accumulator / (" + AccType + ")tempAcc ;";
                        break;
                    case Il_expr_operatorEnum.MOD:
                        result = localIdent + "Accumulator = (" + AccType + ")Accumulator % (" + AccType + ")tempAcc ;";
                        break;
                    case Il_expr_operatorEnum.EQ:
                        result = localIdent + "if ((" + AccType + ")tempAcc == (" + AccType + ")Accumulator) \r\n";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + "Accumulator = (int)1; \r\n";
                        //ConfigFile.DecIndent(1);
                        result += localIdent + "else \r\n;";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + "Accumulator = (int)0; \r\n";
                        //ConfigFile.DecIndent(1);
                        result += localIdent + "}";
                        break;
                    case Il_expr_operatorEnum.GE:
                        result = localIdent + "if ((" + AccType + ")tempAcc >= (" + AccType + ")Accumulator) \r\n";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + "Accumulator= (int)1; \r\n";
                        //ConfigFile.DecIndent(1);
                        result += localIdent + "else \r\n;";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + "Accumulator = (int)0; \r\n";
                        //ConfigFile.DecIndent(1);
                        result += localIdent + "}";
                        break;
                    case Il_expr_operatorEnum.GT:
                        result = localIdent + "if ((" + AccType + ")tempAcc > (" + AccType + ")Accumulator) \r\n";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + "Accumulator = (int)1; \r\n";
                        //ConfigFile.DecIndent(1);
                        result += localIdent + "else \r\n;";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + "Accumulator = (int)0; \r\n";
                        //ConfigFile.DecIndent(1);
                        result += localIdent + "}";
                        break;
                    case Il_expr_operatorEnum.LE:
                        result = localIdent + "if ((" + AccType + ")tempAcc <= (" + AccType + ")Accumulator) \r\n";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + "Accumulator = (int)1; \r\n";
                        //ConfigFile.DecIndent(1);
                        result += localIdent + "else \r\n;";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + "Accumulator = (int)0; \r\n";
                        //ConfigFile.DecIndent(1);
                        result += localIdent + "}";
                        break;
                    case Il_expr_operatorEnum.LT:
                        result = localIdent + "if ((" + AccType + ")tempAcc < (" + AccType + ")Accumulator) \r\n";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + "Accumulator = (int)1; \r\n";
                        //ConfigFile.DecIndent(1);
                        result += localIdent + "else \r\n;";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + "Accumulator = (int)0; \r\n";
                        //ConfigFile.DecIndent(1);
                        result += localIdent + "}";
                        break;
                    case Il_expr_operatorEnum.MUL:
                        result = localIdent + "Accumulator = (" + AccType + ")Accumulator * (" + AccType + ")tempAcc ;";
                        break;
                    case Il_expr_operatorEnum.NE:
                        result = localIdent + "if ((" + AccType + ")tempAcc != (" + AccType + ")Accumulator) \r\n";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + "Accumulator = (int)1; \r\n";
                        //ConfigFile.DecIndent(1);
                        result += localIdent + "else \r\n;";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + "Accumulator = (int)0; \r\n";
                        //ConfigFile.DecIndent(1);
                        result += localIdent + "}";
                        break;
                    case Il_expr_operatorEnum.OR:
                        result = localIdent + "Accumulator = (" + AccType + ")Accumulator | (" + AccType + ")tempAcc ;";
                        break;
                    case Il_expr_operatorEnum.ORN:
                        result = localIdent + "Accumulator = (" + AccType + ")Accumulator | ~((" + AccType +
                                 ")tempAcc) ;";
                        break;
                    case Il_expr_operatorEnum.SUB:
                        result = localIdent + "Accumulator = (" + AccType + ")Accumulator - (" + AccType + ")tempAcc ;";
                        break;
                    case Il_expr_operatorEnum.XOR:
                        result = localIdent + "Accumulator = (" + AccType + ")Accumulator ^ (" + AccType + ")tempAcc ;";
                        break;
                    case Il_expr_operatorEnum.XORN:
                        result = localIdent + "Accumulator = (" + AccType + ")Accumulator ^ ~((" + AccType +
                                 ")tempAcc) ;";
                        break;
                }
            }
            else
            {
                switch (il_expr_operator.Value)
                {
                    case Il_expr_operatorEnum.ADD:
                        result = localIdent + "*((" + AccType + "*)Accumulator) += *((" + AccType + "*)tempAcc) ;";
                        break;
                    case Il_expr_operatorEnum.AND:
                        result = localIdent + "*((" + AccType + "*)Accumulator) &= *((" + AccType + "*)tempAcc) ;";
                        break;
                    case Il_expr_operatorEnum.ANDN:
                        result = localIdent + "*((" + AccType + "*)Accumulator) &= ~(*((" + AccType + "*)tempAcc)) ;";
                        break;
                    case Il_expr_operatorEnum.ANDSign:
                        result = localIdent + "*((" + AccType + "*)Accumulator) &= *((" + AccType + "*)tempAcc) ; ";
                        break;
                    case Il_expr_operatorEnum.AndSignN:
                        result = localIdent + "*((" + AccType + "*)Accumulator) &= ~(*((" + AccType + "*)tempAcc)) ;";
                        break;
                    case Il_expr_operatorEnum.DIV:
                        result = localIdent + "*((" + AccType + "*)Accumulator) /= *((" + AccType + "*)tempAcc) ;";
                        break;
                    case Il_expr_operatorEnum.MOD:
                        result = localIdent + "*((" + AccType + "*)Accumulator) %= *((" + AccType + "*)tempAcc) ;";
                        break;
                    case Il_expr_operatorEnum.EQ:
                        result = localIdent + "if (*((" + AccType + "*)tempAcc) == *((" + AccType +
                                 "*)Accumulator)) \r\n";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + "*((int *)Accumulator) = 1; \r\n";
                        //ConfigFile.DecIndent(1);
                        result += localIdent + "else \r\n;";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + "*((int *)Accumulator) = 0; \r\n";
                        //ConfigFile.DecIndent(1);
                        result += localIdent + "}";
                        break;
                    case Il_expr_operatorEnum.GE:
                        result = localIdent + "if (*((" + AccType + "*)tempAcc) >= *((" + AccType +
                                 "*)Accumulator)) \r\n";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + "*((int *)Accumulator)= 1; \r\n";
                        //ConfigFile.DecIndent(1);
                        result += localIdent + "else \r\n;";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + "*((int *)Accumulator) = 0; \r\n";
                        //ConfigFile.DecIndent(1);
                        result += localIdent + "}";
                        break;
                    case Il_expr_operatorEnum.GT:
                        result = localIdent + "if (*((" + AccType + "*)tempAcc) > *((" + AccType +
                                 "*)Accumulator)) \r\n";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + "*((int *)Accumulator) = 1; \r\n";
                        //ConfigFile.DecIndent(1);
                        result += localIdent + "else \r\n;";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + "*((int *)Accumulator) = 0; \r\n";
                        //ConfigFile.DecIndent(1);
                        result += localIdent + "}";
                        break;
                    case Il_expr_operatorEnum.LE:
                        result = localIdent + "if (*((" + AccType + "*)tempAcc) <= *((" + AccType +
                                 "*)Accumulator)) \r\n";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + "*((int *)Accumulator) = 1; \r\n";
                        //ConfigFile.DecIndent(1);
                        result += localIdent + "else \r\n;";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + "*((int *)Accumulator) = 0; \r\n";
                        //ConfigFile.DecIndent(1);
                        result += localIdent + "}";
                        break;
                    case Il_expr_operatorEnum.LT:
                        result = localIdent + "if (*((" + AccType + "*)tempAcc) < *((" + AccType +
                                 "*)Accumulator)) \r\n";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + "*((int *)Accumulator) = 1; \r\n";
                        //ConfigFile.DecIndent(1);
                        result += localIdent + "else \r\n;";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + "*((int *)Accumulator) = 0; \r\n";
                        //ConfigFile.DecIndent(1);
                        result += localIdent + "}";
                        break;
                    case Il_expr_operatorEnum.MUL:
                        result = localIdent + "*((" + AccType + "*)Accumulator) *= *((" + AccType + "*)tempAcc) ;";
                        break;
                    case Il_expr_operatorEnum.NE:
                        result = localIdent + "if (*((" + AccType + "*)tempAcc) != *((" + AccType +
                                 "*)Accumulator)) \r\n";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + "*((int *)Accumulator) = 1; \r\n";
                        //ConfigFile.DecIndent(1);
                        result += localIdent + "else \r\n;";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + "*((int *)Accumulator) = 0; \r\n";
                        //ConfigFile.DecIndent(1);
                        result += localIdent + "}";
                        break;
                    case Il_expr_operatorEnum.OR:
                        result = localIdent + "*((" + AccType + "*)Accumulator) |= *((" + AccType + "*)tempAcc) ;";
                        break;
                    case Il_expr_operatorEnum.ORN:
                        result = localIdent + "*((" + AccType + "*)Accumulator) |= ~(*((" + AccType + "*)tempAcc)) ;";
                        break;
                    case Il_expr_operatorEnum.SUB:
                        result = localIdent + "*((" + AccType + "*)Accumulator) -= *((" + AccType + "*)tempAcc) ;";
                        break;
                    case Il_expr_operatorEnum.XOR:
                        result = localIdent + "*((" + AccType + "*)Accumulator) ^= *((" + AccType + "*)tempAcc) ;";
                        break;
                    case Il_expr_operatorEnum.XORN:
                        result = localIdent + "*((" + AccType + "*)Accumulator) ^= ~(*((" + AccType + "*)tempAcc)) ;";
                        break;
                }
            }
            return result;
        }

        private string GetSingleInstructionCode(int identation)
        {
            string result = "";
            AccType = il_operand.getResultType();
            if (StaticNums.isCSharp)
            {
                switch (il_expr_operator.Value)
                {
                    case Il_expr_operatorEnum.ADD:
                        {
                            result = ConfigFile.getTabs(identation) + "Accumulator = (" +
                                     il_operand.getResultType().getRefrenceCode() + ")Accumulator + " +
                                     il_operand.GetCode(identation) + ";";
                            break;
                        }
                    case Il_expr_operatorEnum.AND:
                        {
                            result = ConfigFile.getTabs(identation) + "Accumulator = (" +
                                     il_operand.getResultType().getRefrenceCode() + ")Accumulator & " +
                                     il_operand.GetCode(identation) + ";";
                            break;
                        }
                    case Il_expr_operatorEnum.ANDN:
                        {
                            result = ConfigFile.getTabs(identation) + "Accumulator = (" +
                                     il_operand.getResultType().getRefrenceCode() + ")Accumulator & ~(" +
                                     il_operand.GetCode(identation) + ");";
                            break;
                        }
                    case Il_expr_operatorEnum.ANDSign:
                        {
                            result = ConfigFile.getTabs(identation) + "Accumulator = (" +
                                     il_operand.getResultType().getRefrenceCode() + ")Accumulator & " +
                                     il_operand.GetCode(identation) + ";";
                            break;
                        }
                    case Il_expr_operatorEnum.AndSignN:
                        {
                            result = ConfigFile.getTabs(identation) + "Accumulator = (" +
                                     il_operand.getResultType().getRefrenceCode() + ")Accumulator & ~(" +
                                     il_operand.GetCode(identation) + ");";
                            break;
                        }
                    case Il_expr_operatorEnum.DIV:
                        {
                            result = ConfigFile.getTabs(identation) + "Accumulator = (" +
                                     il_operand.getResultType().getRefrenceCode() + ")Accumulator / " +
                                     il_operand.GetCode(identation) + ";";
                            break;
                        }
                    case Il_expr_operatorEnum.MOD:
                        {
                            result = ConfigFile.getTabs(identation) + "Accumulator = (" +
                                     il_operand.getResultType().getRefrenceCode() + ")Accumulator % " +
                                     il_operand.GetCode(identation) + ";";
                            break;
                        }
                    case Il_expr_operatorEnum.EQ:
                        {
                            result = ConfigFile.getTabs(identation) + "if ((" +
                                     il_operand.getResultType().getRefrenceCode() + " )Accumulator == " +
                                     il_operand.GetCode(identation) + ") \r\n";
                            //ConfigFile.IncIndent(1);
                            result += ConfigFile.getTabs(identation + 1) + "Accumulator = (int)1; \r\n";
                            //ConfigFile.DecIndent(1);
                            result += ConfigFile.getTabs(identation + 1) + "else \r\n";
                            //ConfigFile.IncIndent(1);
                            result += ConfigFile.getTabs(identation + 1) + "Accumulator = (int)0; \r\n";
                            //ConfigFile.DecIndent(1);
                            result += ConfigFile.getTabs(identation) + "}";
                            break;
                        }
                    case Il_expr_operatorEnum.GE:
                        {
                            result = ConfigFile.getTabs(identation) + "if ((" +
                                     il_operand.getResultType().getRefrenceCode() + " )Accumulator >= (int)" +
                                     il_operand.GetCode(identation) + ") \r\n";
                            //ConfigFile.IncIndent(1);
                            result += ConfigFile.getTabs(identation + 1) + "Accumulator = (int)1; \r\n";
                            //ConfigFile.DecIndent(1);
                            result += ConfigFile.getTabs(identation) + "else \r\n";
                            //ConfigFile.IncIndent(1);
                            result += ConfigFile.getTabs(identation + 1) + "Accumulator = (int)0; \r\n";
                            //ConfigFile.DecIndent(1);
                            result += ConfigFile.getTabs(identation) + "}";
                            break;
                        }
                    case Il_expr_operatorEnum.GT:
                        {
                            result = ConfigFile.getTabs(identation) + "if ((" +
                                     il_operand.getResultType().getRefrenceCode() + " )Accumulator > (int)" +
                                     il_operand.GetCode(identation) + ") \r\n";
                            //ConfigFile.IncIndent(1);
                            result += ConfigFile.getTabs(identation + 1) + "Accumulator = (int)1; \r\n";
                            //ConfigFile.DecIndent(1);
                            result += ConfigFile.getTabs(identation) + "else \r\n";
                            //ConfigFile.IncIndent(1);
                            result += ConfigFile.getTabs(identation + 1) + "Accumulator = (int)0; \r\n";
                            //ConfigFile.DecIndent(1);
                            result += ConfigFile.getTabs(identation) + "}";
                            break;
                        }
                    case Il_expr_operatorEnum.LE:
                        {
                            result = ConfigFile.getTabs(identation) + "if ((" +
                                     il_operand.getResultType().getRefrenceCode() + " )Accumulator <= (int)" +
                                     il_operand.GetCode(identation) + ") \r\n";
                            //ConfigFile.IncIndent(1);
                            result += ConfigFile.getTabs(identation + 1) + "Accumulator = (int)1; \r\n";
                            //ConfigFile.DecIndent(1);
                            result += ConfigFile.getTabs(identation) + "else \r\n";
                            //ConfigFile.IncIndent(1);
                            result += ConfigFile.getTabs(identation + 1) + "Accumulator = (int)0; \r\n";
                            //ConfigFile.DecIndent(1);
                            result += ConfigFile.getTabs(identation) + "}";
                            break;
                        }
                    case Il_expr_operatorEnum.LT:
                        {
                            result = ConfigFile.getTabs(identation) + "if ((" +
                                     il_operand.getResultType().getRefrenceCode() + " )Accumulator < (int)" +
                                     il_operand.GetCode(identation) + ") \r\n";
                            //ConfigFile.IncIndent(1);
                            result += ConfigFile.getTabs(identation + 1) + "Accumulator = (int)1; \r\n";
                            //ConfigFile.DecIndent(1);
                            result += ConfigFile.getTabs(identation) + "else \r\n";
                            //ConfigFile.IncIndent(1);
                            result += ConfigFile.getTabs(identation + 1) + "Accumulator = (int)0; \r\n";
                            //ConfigFile.DecIndent(1);
                            result += ConfigFile.getTabs(identation) + "}";
                            break;
                        }
                    case Il_expr_operatorEnum.MUL:
                        {
                            result = ConfigFile.getTabs(identation) + "Accumulator = (" +
                                     il_operand.getResultType().getRefrenceCode() + ")Accumulator * " +
                                     il_operand.GetCode(identation) + ";";
                            break;
                        }
                    case Il_expr_operatorEnum.NE:
                        {
                            result = ConfigFile.getTabs(identation) + "if ((" +
                                     il_operand.getResultType().getRefrenceCode() + " )Accumulator != (int)" +
                                     il_operand.GetCode(identation) + ") \r\n";
                            //ConfigFile.IncIndent(1);
                            result += ConfigFile.getTabs(identation + 1) + "Accumulator = (int)1; \r\n";
                            //ConfigFile.DecIndent(1);
                            result += ConfigFile.getTabs(identation) + "else \r\n";
                            //ConfigFile.IncIndent(1);
                            result += ConfigFile.getTabs(identation + 1) + "Accumulator = (int)0; \r\n";
                            //ConfigFile.DecIndent(1);
                            result += ConfigFile.getTabs(identation) + "}";
                            break;
                        }
                    case Il_expr_operatorEnum.OR:
                        {
                            result = ConfigFile.getTabs(identation) + "Accumulator = (" +
                                     il_operand.getResultType().getRefrenceCode() + ")Accumulator | " +
                                     il_operand.GetCode(identation) + ";";
                            break;
                        }
                    case Il_expr_operatorEnum.ORN:
                        {
                            result = ConfigFile.getTabs(identation) + "Accumulator = (" +
                                     il_operand.getResultType().getRefrenceCode() + ")Accumulator | ~(" +
                                     il_operand.GetCode(identation) + ");";
                            break;
                        }
                    case Il_expr_operatorEnum.SUB:
                        {
                            result = ConfigFile.getTabs(identation) + "Accumulator = (" +
                                     il_operand.getResultType().getRefrenceCode() + ")Accumulator - " +
                                     il_operand.GetCode(identation) + ";";
                            break;
                        }
                    case Il_expr_operatorEnum.XOR:
                        {
                            result = ConfigFile.getTabs(identation) + "Accumulator = (" +
                                     il_operand.getResultType().getRefrenceCode() + ")Accumulator ^ " +
                                     il_operand.GetCode(identation) + ";";
                            break;
                        }
                    case Il_expr_operatorEnum.XORN:
                        {
                            result = ConfigFile.getTabs(identation) + "Accumulator = (" +
                                     il_operand.getResultType().getRefrenceCode() + ")Accumulator ^ ~(" +
                                     il_operand.GetCode(identation) + ");";
                            break;
                        }
                }
            }
            else
            {
                switch (il_expr_operator.Value)
                {
                    case Il_expr_operatorEnum.ADD:
                        {
                            result = ConfigFile.getTabs(identation) + "*((" +
                                     il_operand.getResultType().getRefrenceCode() + " *)Accumulator) += " +
                                     il_operand.GetCode(identation) + ";";
                            break;
                        }
                    case Il_expr_operatorEnum.AND:
                        {
                            result = ConfigFile.getTabs(identation) + "*((" +
                                     il_operand.getResultType().getRefrenceCode() + " *)Accumulator) &= " +
                                     il_operand.GetCode(identation) + ";";
                            break;
                        }
                    case Il_expr_operatorEnum.ANDN:
                        {
                            result = ConfigFile.getTabs(identation) + "*((" +
                                     il_operand.getResultType().getRefrenceCode() + " *)Accumulator) &= ~(" +
                                     il_operand.GetCode(identation) + ");";
                            break;
                        }
                    case Il_expr_operatorEnum.ANDSign:
                        {
                            result = ConfigFile.getTabs(identation) + "*((" +
                                     il_operand.getResultType().getRefrenceCode() + " *)Accumulator) &= " +
                                     il_operand.GetCode(identation) + ";";
                            break;
                        }
                    case Il_expr_operatorEnum.AndSignN:
                        {
                            result = ConfigFile.getTabs(identation) + "*((" +
                                     il_operand.getResultType().getRefrenceCode() + " *)Accumulator) &= ~(" +
                                     il_operand.GetCode(identation) + ");";
                            break;
                        }
                    case Il_expr_operatorEnum.DIV:
                        {
                            result = ConfigFile.getTabs(identation) + "*((" +
                                     il_operand.getResultType().getRefrenceCode() + " *)Accumulator) /= " +
                                     il_operand.GetCode(identation) + ";";
                            break;
                        }
                    case Il_expr_operatorEnum.MOD:
                        {
                            result = ConfigFile.getTabs(identation) + "*((" +
                                     il_operand.getResultType().getRefrenceCode() + " *)Accumulator) %= " +
                                     il_operand.GetCode(identation) + ";";
                            break;
                        }
                    case Il_expr_operatorEnum.EQ:
                        {
                            result = ConfigFile.getTabs(identation) + "if (*((" +
                                     il_operand.getResultType().getRefrenceCode() + " *)Accumulator) == " +
                                     il_operand.GetCode(identation) + ") \r\n";
                            //ConfigFile.IncIndent(1);
                            result += ConfigFile.getTabs(identation + 1) + "*((int *)Accumulator) = 1; \r\n";
                            //ConfigFile.DecIndent(1);
                            result += ConfigFile.getTabs(identation) + "else \r\n";
                            //ConfigFile.IncIndent(1);
                            result += ConfigFile.getTabs(identation + 1) + "*((int *)Accumulator) = 0; \r\n";
                            //ConfigFile.DecIndent(1);
                            result += ConfigFile.getTabs(identation) + "}";
                            break;
                        }
                    case Il_expr_operatorEnum.GE:
                        {
                            result = ConfigFile.getTabs(identation) + "if (*((" +
                                     il_operand.getResultType().getRefrenceCode() + " *)Accumulator) >= (int)" +
                                     il_operand.GetCode(identation) + ") \r\n";
                            //ConfigFile.IncIndent(1);
                            result += ConfigFile.getTabs(identation + 1) + "*((int *)Accumulator) = 1; \r\n";
                            //ConfigFile.DecIndent(1);
                            result += ConfigFile.getTabs(identation) + "else \r\n";
                            //ConfigFile.IncIndent(1);
                            result += ConfigFile.getTabs(identation + 1) + "*((int *)Accumulator) = 0; \r\n";
                            //ConfigFile.DecIndent(1);
                            result += ConfigFile.getTabs(identation) + "}";
                            break;
                        }
                    case Il_expr_operatorEnum.GT:
                        {
                            result = ConfigFile.getTabs(identation) + "if (*((" +
                                     il_operand.getResultType().getRefrenceCode() + " *)Accumulator) > (int)" +
                                     il_operand.GetCode(identation) + ") \r\n";
                            //ConfigFile.IncIndent(1);
                            result += ConfigFile.getTabs(identation + 1) + "*((int *)Accumulator) = 1; \r\n";
                            //ConfigFile.DecIndent(1);
                            result += ConfigFile.getTabs(identation) + "else \r\n";
                            //ConfigFile.IncIndent(1);
                            result += ConfigFile.getTabs(identation + 1) + "*((int *)Accumulator) = 0; \r\n";
                            //ConfigFile.DecIndent(1);
                            result += ConfigFile.getTabs(identation) + "}";
                            break;
                        }
                    case Il_expr_operatorEnum.LE:
                        {
                            result = ConfigFile.getTabs(identation) + "if (*((" +
                                     il_operand.getResultType().getRefrenceCode() + " *)Accumulator) <= (int)" +
                                     il_operand.GetCode(identation) + ") \r\n";
                            //ConfigFile.IncIndent(1);
                            result += ConfigFile.getTabs(identation + 1) + "*((int *)Accumulator) = 1; \r\n";
                            //ConfigFile.DecIndent(1);
                            result += ConfigFile.getTabs(identation) + "else \r\n";
                            //ConfigFile.IncIndent(1);
                            result += ConfigFile.getTabs(identation + 1) + "*((int *)Accumulator) = 0; \r\n";
                            //ConfigFile.DecIndent(1);
                            result += ConfigFile.getTabs(identation) + "}";
                            break;
                        }
                    case Il_expr_operatorEnum.LT:
                        {
                            result = ConfigFile.getTabs(identation) + "if (*((" +
                                     il_operand.getResultType().getRefrenceCode() + " *)Accumulator) < (int)" +
                                     il_operand.GetCode(identation) + ") \r\n";
                            //ConfigFile.IncIndent(1);
                            result += ConfigFile.getTabs(identation + 1) + "*((int *)Accumulator) = 1; \r\n";
                            //ConfigFile.DecIndent(1);
                            result += ConfigFile.getTabs(identation) + "else \r\n";
                            //ConfigFile.IncIndent(1);
                            result += ConfigFile.getTabs(identation + 1) + "*((int *)Accumulator) = 0; \r\n";
                            //ConfigFile.DecIndent(1);
                            result += ConfigFile.getTabs(identation) + "}";
                            break;
                        }
                    case Il_expr_operatorEnum.MUL:
                        {
                            result = ConfigFile.getTabs(identation) + "*((" +
                                     il_operand.getResultType().getRefrenceCode() + " *)Accumulator) *= " +
                                     il_operand.GetCode(identation) + ";";
                            break;
                        }
                    case Il_expr_operatorEnum.NE:
                        {
                            result = ConfigFile.getTabs(identation) + "if (*((" +
                                     il_operand.getResultType().getRefrenceCode() + " *)Accumulator) != (int)" +
                                     il_operand.GetCode(identation) + ") \r\n";
                            //ConfigFile.IncIndent(1);
                            result += ConfigFile.getTabs(identation + 1) + "*((int *)Accumulator) = 1; \r\n";
                            //ConfigFile.DecIndent(1);
                            result += ConfigFile.getTabs(identation) + "else \r\n";
                            //ConfigFile.IncIndent(1);
                            result += ConfigFile.getTabs(identation + 1) + "*((int *)Accumulator) = 0; \r\n";
                            //ConfigFile.DecIndent(1);
                            result += ConfigFile.getTabs(identation) + "}";
                            break;
                        }
                    case Il_expr_operatorEnum.OR:
                        {
                            result = ConfigFile.getTabs(identation) + "*((" +
                                     il_operand.getResultType().getRefrenceCode() + " *)Accumulator) |= " +
                                     il_operand.GetCode(identation) + ";";
                            break;
                        }
                    case Il_expr_operatorEnum.ORN:
                        {
                            result = ConfigFile.getTabs(identation) + "*((" +
                                     il_operand.getResultType().getRefrenceCode() + " *)Accumulator) |= ~(" +
                                     il_operand.GetCode(identation) + ");";
                            break;
                        }
                    case Il_expr_operatorEnum.SUB:
                        {
                            result = ConfigFile.getTabs(identation) + "*((" +
                                     il_operand.getResultType().getRefrenceCode() + " *)Accumulator) -= " +
                                     il_operand.GetCode(identation) + ";";
                            break;
                        }
                    case Il_expr_operatorEnum.XOR:
                        {
                            result = ConfigFile.getTabs(identation) + "*((" +
                                     il_operand.getResultType().getRefrenceCode() + " *)Accumulator) ^= " +
                                     il_operand.GetCode(identation) + ";";
                            break;
                        }
                    case Il_expr_operatorEnum.XORN:
                        {
                            result = ConfigFile.getTabs(identation) + "*((" +
                                     il_operand.getResultType().getRefrenceCode() + " *)Accumulator) ^= ~(" +
                                     il_operand.GetCode(identation) + ");";
                            break;
                        }
                }
            }

            return result;
        }
    }
}