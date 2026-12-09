using System;
using System.Collections.Generic;
using DXS.PCE.DataTypes;
using DXS.PCE.HSENetwork;
using DXS.PCE.Main;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Pou_body : ParseElement
    {
        public FunctionBodyType functionBodyType;
        public Il_Instructions Il_Instructions;
        public Statements statements;

        public Pou_body(Verifier pVerifier)
            : base(pVerifier)
        {
            statements = new Statements(pVerifier);
            Il_Instructions = new Il_Instructions(verifier);
        }
        
        public override bool Verify()
        {
            bool result = true;
            try
            {
                if (!statements.Verify())
                    result = false;
                if (!Il_Instructions.Verify())
                    result = false;
                if (!VerifyAccumulator())
                    return false;
                return result;
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
                return false;
            }
        }

        private bool VerifyAccumulator()
        {
            bool result = true;
            verifier.CurAccumulatorType = null;

            foreach (Il_Instruction il_Instruction in this.Il_Instructions)
            {
                DataType il_ins_operandType = il_Instruction.getOperandType();
                if (il_ins_operandType != null)
                    if (il_Instruction is Il_Instruction_SimpleOp)
                    {
                        if (((Il_Instruction_SimpleOp)il_Instruction).il_simple_operator.IsSetAccumulatorOperator())
                        {
                            verifier.CurAccumulatorType = il_Instruction.getOperandType();
                        }
                        else
                        {
                            if (verifier.CurAccumulatorType == null)
                            {
                                verifier.ShowVerificationError(il_Instruction.StartPosition, il_Instruction.EndPosition,
                                                               "Using \"Unassigned\" Accumulator");
                                result = false;
                                continue;
                            }
                            if (true /*il_ins_operandType != null*/)
                                if (!TypeManager.Instance.IsSubType(verifier.CurAccumulatorType, il_ins_operandType))
                                {
                                    verifier.ShowVerificationError(il_Instruction.StartPosition,
                                                                   il_Instruction.EndPosition,
                                                                   string.Format(
                                                                       "Type mismatch: Current Accumulator Type=\"{0}\" Instruction Type=\"{1}\"({2})",
                                                                       verifier.CurAccumulatorType.Name,
                                                                       il_ins_operandType.Name,
                                                                       ((Il_Instruction_SimpleOp)il_Instruction).
                                                                           il_simple_operator.Value));
                                    result = false;
                                }
                        }
                    }
                    else if (il_Instruction is Il_Instruction_Expression)
                    {
                        if (verifier.CurAccumulatorType == null)
                        {
                            verifier.ShowVerificationError(il_Instruction.StartPosition, il_Instruction.EndPosition,
                                                           "Using \"Unassigned\" Accumulator");
                            result = false;
                            continue;
                        }
                        if (true /*il_ins_operandType != null*/)
                            if (!(TypeManager.Instance.IsSubType(verifier.CurAccumulatorType, il_ins_operandType)))
                            {
                                verifier.ShowVerificationError(il_Instruction.StartPosition, il_Instruction.EndPosition,
                                                               string.Format(
                                                                   "Type mismatch: Current Accumulator Type=\"{0}\" Instruction Type=\"{1}\"({2})",
                                                                   verifier.CurAccumulatorType.Name,
                                                                   il_ins_operandType.Name,
                                                                   ((Il_Instruction_Expression)il_Instruction).
                                                                       il_expr_operator.Value));

                                result = false;
                            }
                    }
            }
            return result;
        }

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();
            try
            {
                var snapInCode = VariableManager.getSnapInCode();
                generatedCode.Add("SnapIn", snapInCode);
                var snapOutCode = VariableManager.getSnapOutCode();
                generatedCode.Add("SnapOut", snapOutCode);
                generatedCode.Add("constructor", "");
                var InitBlockManagerCode = "";
                if (VariableManager.Pou.HasExternalParameter)
                {
                    InitBlockManagerCode = "\r\nblockManager =NULL;\r\n";
                }
                string baseInit = "POUBase::Initialize();";
               

                generatedCode.Add("Initialization", "{\r\n"+baseInit + InitBlockManagerCode + "\r\n" + verifier.VariableManager.getVariablesInitCode() + "\r\n}\r\n");
                generatedCode.Add("Finalization", "{" + verifier.VariableManager.getVariablesFinalizeCode() + "\r\n}\r\n");
                generatedCode.Add("VariableInit", "{\r\n}\r\n");
                if (functionBodyType == FunctionBodyType.statement_list)
                {
                    generatedCode.Add("Run", statements.GetCode(mapping, ref generatedCodePosition, identation));
                }
                else
                    generatedCode.Add("Run", Il_Instructions.GetCode(mapping, ref generatedCodePosition, identation));

                string header = VariableManager.getIncludeCode();
                generatedCode.Add("Header", header);
                string varDeclaration = VariableManager.getDefinitionCode(mapping.Count);
                generatedCode.Add("VariableDeclaration", varDeclaration);

                string Z_CTOR = VariableManager.getZ_CTORCode(mapping.Count);
                generatedCode.Add("Z_CTOR", Z_CTOR);

                string Z_PARAM= VariableManager.getParamCode(mapping.Count);
                generatedCode.Add("Z_PARAM", Z_PARAM);

                if (!StaticNums.isCSharp && StaticNums.haveBreakpoint)
                {
                    //                    generatedCode["VariableDeclaration"] = ContainerVariableManager.getDefinitionCode(mapping.Count, ref generatedCodePosition);
                    string jumpCode = "";
                    //if (mapping.Count > 0)
                    //{
                    //    jumpCode = "//========================== jump code for debugging ======================\r\n";
                    //    jumpCode += "\tswitch (CfileIP)\r\n\t{\r\n";
                    //    for (int i = 0; i < mapping.Count; i++)
                    //    {
                    //        jumpCode += "\t\tcase " + i + ":\r\n\t\t\tgoto L" + i + ";\r\n\t\t\tbreak;\r\n";
                    //    }
                    //    jumpCode += "\t}\r\n";
                    //    jumpCode +=
                    //        "//===============================================================================\r\n";
                    //}
                    generatedCode.Add("jump", jumpCode);
                }

                generatedCode.Add("lineNumber", mapping.Count.ToString());
                generatedCode.Add("FunctionInst", verifier.Initialization_Instansiation);
                verifier.Initialization_Instansiation = "";
            }
            catch (Exception e)
            {
                MainManager.WriteError("POU_Body.GetCode()",e);
            }
            return "";
        }
    }
}