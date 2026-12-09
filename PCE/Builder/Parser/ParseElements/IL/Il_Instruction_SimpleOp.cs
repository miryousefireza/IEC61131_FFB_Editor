using System.Collections.Generic;
using DXS.PCE.DataTypes;
using DXS.PCE.HSENetwork;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Il_Instruction_SimpleOp : Il_Instruction
    {
        /// ( il_simple_operator [il_operand] )| ( function_name [il_operand_list] )
        public Il_simple_operator il_simple_operator;

        public Il_operand il_operand; //optional

        public Il_Instruction_SimpleOp(Verifier pVerifier, Il_simple_operator Pil_simple_operator)
            : base(pVerifier)
        {
            il_simple_operator = Pil_simple_operator;
        }

        public Il_Instruction_SimpleOp(Verifier pVerifier, Il_simple_operator Pil_simple_operator,
                                       Il_operand Pil_operand)
            : base(pVerifier)
        {
            il_simple_operator = Pil_simple_operator;
            il_operand = Pil_operand;
        }

        /// <summary>
        /// Overrided Verify
        /// </summary>
        /// <returns></returns>
        public override bool Verify()
        {
            bool result = true;
            if (il_simple_operator != null)
            {
                if (!il_simple_operator.Verify())
                {
                    verifier.ShowVerificationError(this.StartPosition, this.EndPosition,
                                                   "Invalid Simple Operator \"" +
                                                   il_simple_operator.StringValue + "\"");
                    result = false;
                }
            }
            if (il_operand != null)
                return il_operand.Verify();
            else
            {
                switch (il_simple_operator.Value)
                {
                    case Il_simple_operatorEnum.NOT:
                        {
                            break;
                        }
                    default:
                        {
                            verifier.ShowVerificationError(StartPosition, EndPosition, "Operand Missing");
                            return false;
                        }
                }
            }
            return result;
        }

        public override DataType getOperandType()
        {
            if (il_operand != null)
                return il_operand.getResultType();
            else
                return TypeManager.Instance.GenericBasicTypes[GenericTypesEnum.ANY];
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

            Mapping mappingElem = new Mapping(this);
            mappingElem.editorLocation = new SourceCodeLocation(this.StartPosition, this.EndPosition);
            mapping.Add(mappingElem);

            if (StaticNums.isCSharp)
            {
                switch (il_simple_operator.Value)
                {
                    case Il_simple_operatorEnum.CD:
                        result += localIdent + "Accumulator = (int)" + il_operand.GetCode(identation) + ".CD ;";
                        break;
                    case Il_simple_operatorEnum.CLK:
                        result += localIdent + "Accumulator = (int)" + il_operand.GetCode(identation) + ".CLK ;";
                        break;
                    case Il_simple_operatorEnum.CU:
                        result += localIdent + "Accumulator = (int)" + il_operand.GetCode(identation) + ".CU ;";
                        break;
                    case Il_simple_operatorEnum.IN:
                        result += localIdent + "Accumulator = (int)" + il_operand.GetCode(identation) + ".IN ;";
                        break;
                    case Il_simple_operatorEnum.LD:
                        //result += "if (Accumulator == null) \r\n";
                        //ConfigFile.IncIndent(1);
                        result += localIdent + "Accumulator = new " + il_operand.getResultType().getRefrenceCode() +
                                  "(); \r\n";
                        //ConfigFile.DecIndent(1);
                        //if (!TypeManager.Instance.HasCommonType(AccType, il_operand.getResultType()))
                        //{
                        //    result += "else \r\n";
                        //    ConfigFile.IncIndent(1);
                        //    result += "Accumulator = new " + il_operand.getResultType().getRefrenceCode() + "(); \r\n";
                        //    ConfigFile.DecIndent(1);
                        //}
                        //result += "Accumulator = (" + il_operand.getResultType().getRefrenceCode() + ")" + il_operand.GetCode() + ";";
                        result += localIdent + "Accumulator = " + il_operand.GetCode(identation) + ";";

                        AccType = il_operand.getResultType();
                        break;
                    case Il_simple_operatorEnum.LDN:
                        //result += "if (Accumulator == null) \r\n";
                        //ConfigFile.IncIndent(1);
                        result += localIdent + "Accumulator = new " + il_operand.getResultType().getRefrenceCode() +
                                  "(); \r\n";
                        //ConfigFile.DecIndent(1);
                        //if (!TypeManager.Instance.HasCommonType(AccType, il_operand.getResultType()))
                        // {
                        //   result += "else \r\n";
                        // ConfigFile.IncIndent(1);
                        // result += "Accumulator = new " + il_operand.getResultType().getRefrenceCode() + "(); \r\n";
                        //ConfigFile.DecIndent(1);
                        //}
                        result += localIdent + "Accumulator = (" + il_operand.getResultType().getRefrenceCode() + ") ~(" +
                                  il_operand.GetCode(identation) + ");";
                        AccType = il_operand.getResultType();
                        break;
                    case Il_simple_operatorEnum.NOT:
                        result = localIdent + "Accumulator = (int) ~(" + il_operand.GetCode(identation) + ");";
                        AccType = il_operand.getResultType();
                        break;
                    case Il_simple_operatorEnum.PT:
                        result += localIdent + "Accumulator = (int)" + il_operand.GetCode(identation) + ".PT ;";
                        break;
                    case Il_simple_operatorEnum.PV:
                        result += localIdent + "Accumulator = (int)" + il_operand.GetCode(identation) + ".PV ;";
                        break;
                    case Il_simple_operatorEnum.R:
                        result += localIdent + "if ((int)Accumulator != 0) {\r\n";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + il_operand.GetCode(identation) + " = 0 ;\r\n";
                        ///ConfigFile.DecIndent(1);
                        result += localIdent + "}";
                        break;
                    case Il_simple_operatorEnum.R1:
                        result += localIdent + "Accumulator = (int)" + il_operand.GetCode(identation) + ".R1 ;";
                        break;
                    case Il_simple_operatorEnum.S:
                        result += localIdent + "if ((int)Accumulator != 0) {\r\n";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + il_operand.GetCode(identation) + " = 1 ;\r\n";
                        //ConfigFile.DecIndent(1);
                        result += localIdent + "}";
                        break;
                    case Il_simple_operatorEnum.S1:
                        result += localIdent + "Accumulator = (int)" + il_operand.GetCode(identation) + ".S1 ;";
                        break;
                    case Il_simple_operatorEnum.ST:
                        TypeManager tm = TypeManager.Instance;
                        DataType operandType = il_operand.getResultType().GetLeafType();

                        if (tm.IsSubType(operandType, tm.GenericBasicTypes[GenericTypesEnum.ANY_NUM]))
                            result += localIdent + il_operand.GetCode(identation) + " = (" +
                                      operandType.getRefrenceCode() + ") Convert.ChangeType(Accumulator,typeof(" +
                                      operandType.getRefrenceCode() + ")) ;";
                        else
                            result += localIdent + il_operand.GetCode(identation) + " = (" +
                                      operandType.getRefrenceCode() + ")Accumulator ;";
                        break;
                    case Il_simple_operatorEnum.STN:
                        result += localIdent + il_operand.GetCode(identation) + " = ~((" +
                                  il_operand.getResultType().getRefrenceCode() + ")Accumulator) ;";
                        break;
                }
            }
            else
            {
                switch (il_simple_operator.Value)
                {
                    case Il_simple_operatorEnum.CD:
                        result += localIdent + "*((int*)Accumulator) = (int)" + il_operand.GetCode(identation) + ".CD ;";
                        break;
                    case Il_simple_operatorEnum.CLK:
                        result += localIdent + "*((int*)Accumulator) = (int)" + il_operand.GetCode(identation) +
                                  ".CLK ;";
                        break;
                    case Il_simple_operatorEnum.CU:
                        result += localIdent + "*((int*)Accumulator) = (int)" + il_operand.GetCode(identation) + ".CU ;";
                        break;
                    case Il_simple_operatorEnum.IN:
                        result += localIdent + "*((int*)Accumulator) = (int)" + il_operand.GetCode(identation) + ".IN ;";
                        break;
                    case Il_simple_operatorEnum.LD:
                        result += localIdent + "if (Accumulator == NULL) \r\n";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + "Accumulator = (" +
                                  il_operand.getResultType().getRefrenceCode() + "*) malloc(sizeof(" +
                                  il_operand.getResultType().getRefrenceCode() + ")); \r\n";
                        //ConfigFile.DecIndent(1);
                        if (!TypeManager.Instance.IsTypeCompatible(AccType, il_operand.getResultType())) // ke 860418
                        {
                            result += localIdent + "else \r\n";
                            //ConfigFile.IncIndent(1);
                            result += ConfigFile.getTabs(identation + 1) + "Accumulator = (" +
                                      il_operand.getResultType().getRefrenceCode() + "*) realloc(Accumulator,sizeof(" +
                                      il_operand.getResultType().getRefrenceCode() + ")); \r\n";
                            //ConfigFile.DecIndent(1);
                        }
                        result += localIdent + "*((" + il_operand.getResultType().getRefrenceCode() +
                                  "*)Accumulator) = " + il_operand.GetCode(identation) + ";";
                        AccType = il_operand.getResultType();
                        break;
                    case Il_simple_operatorEnum.LDN:
                        result += localIdent + "if (Accumulator == NULL) \r\n";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + "Accumulator = (" +
                                  il_operand.getResultType().getRefrenceCode() + "*) malloc(sizeof(" +
                                  il_operand.getResultType().getRefrenceCode() + ")); \r\n";
                        //ConfigFile.DecIndent(1);
                        if (!TypeManager.Instance.IsTypeCompatible(AccType, il_operand.getResultType())) //ke860418
                        {
                            result += localIdent + "else \r\n";
                            //ConfigFile.IncIndent(1);
                            result += ConfigFile.getTabs(identation + 1) + "Accumulator = (" +
                                      il_operand.getResultType().getRefrenceCode() + "*) realloc(Accumulator,sizeof(" +
                                      il_operand.getResultType().getRefrenceCode() + ")); \r\n";
                            //ConfigFile.DecIndent(1);
                        }
                        result += localIdent + "*((" + il_operand.getResultType().getRefrenceCode() +
                                  "*)Accumulator) = ~(" + il_operand.GetCode(identation) + ");";
                        AccType = il_operand.getResultType();
                        break;
                    case Il_simple_operatorEnum.NOT:
                        result = localIdent + "*((int*)Accumulator) = (int) ~(" + il_operand.GetCode(identation) + ");";
                        AccType = il_operand.getResultType();
                        break;
                    case Il_simple_operatorEnum.PT:
                        result += localIdent + "*((int*)Accumulator) = (int)" + il_operand.GetCode(identation) + ".PT ;";
                        break;
                    case Il_simple_operatorEnum.PV:
                        result += localIdent + "*((int*)Accumulator) = (int)" + il_operand.GetCode(identation) + ".PV ;";
                        break;
                    case Il_simple_operatorEnum.R:
                        result += localIdent + "if (*((int*)Accumulator)) {\r\n";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + il_operand.GetCode(identation) + " = 0 ;\r\n";
                        //ConfigFile.DecIndent(1);
                        result += localIdent + "}";
                        break;
                    case Il_simple_operatorEnum.R1:
                        result += localIdent + "*((int*)Accumulator) = (int)" + il_operand.GetCode(identation) + ".R1 ;";
                        break;
                    case Il_simple_operatorEnum.S:
                        result += localIdent + "if (*((int*)Accumulator)) {\r\n";
                        //ConfigFile.IncIndent(1);
                        result += ConfigFile.getTabs(identation + 1) + il_operand.GetCode(identation) + " = 1 ;\r\n";
                        //ConfigFile.DecIndent(1);
                        result += localIdent + "}";
                        break;
                    case Il_simple_operatorEnum.S1:
                        result += localIdent + "*((int*)Accumulator) = (int)" + il_operand.GetCode(identation) + ".S1 ;";
                        break;
                    case Il_simple_operatorEnum.ST:
                        result += localIdent + il_operand.GetCode(identation) + " = *((" +
                                  il_operand.getResultType().getRefrenceCode() + "*)Accumulator) ;";
                        break;
                    case Il_simple_operatorEnum.STN:
                        result += localIdent + il_operand.GetCode(identation) + " = ~(*((" +
                                  il_operand.getResultType().getRefrenceCode() + "*)Accumulator)) ;";
                        break;
                }
            }
            result = CreateDebugStatement(ref generatedCodePosition, result);

            generatedCodePosition = getNewPosition(tempStart, result);
            mappingElem.GeneratedCodeLocation = new SourceCodeLocation(tempStart, generatedCodePosition.Clone());

            return result;
        }
    }
}