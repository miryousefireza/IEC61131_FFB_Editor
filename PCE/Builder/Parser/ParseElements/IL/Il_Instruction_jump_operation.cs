using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Il_Instruction_jump_operation : Il_Instruction
    {
        /// il_jump_operator label
        public Il_Instruction_jump_operation(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public Il_jump_operator jump_operator; // 'JMP' | 'JMPC' | 'JMPCN'	
        public string jumpLabel;

        
        public override bool Verify()
        {
            if (verifier.LabelList.IndexOf(jumpLabel.ToUpper()) >= 0)
            {
                return true;
            }
            verifier.ShowVerificationError(StartPosition, EndPosition, "Label not found \"" + jumpLabel + "\"");
            return false;
        }

        public override DataType getOperandType()
        {
            return null;
        }

        //RAZAVI
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            Position tempStart = generatedCodePosition.Clone();

            string localIdent = ConfigFile.getTabs(identation);
            string result = string.Empty;
            //AddDebuggingCheck(ref result);

            Mapping mappingElem = new Mapping(this);
            mappingElem.editorLocation = new SourceCodeLocation(this.StartPosition, this.EndPosition);
            mapping.Add(mappingElem);

            switch (jump_operator.Value)
            {
                case Il_jump_operatorEnum.JMP:
                    {
                        result += localIdent + "goto " + jumpLabel + ";";
                        generatedCodePosition = getNewPosition(tempStart, result);
                        mappingElem.GeneratedCodeLocation =
                            new SourceCodeLocation(tempStart, generatedCodePosition.Clone());
                        result = CreateDebugStatement(ref generatedCodePosition, result);
                        return result;
                    }
                case Il_jump_operatorEnum.JMPC:
                    {
                        result += localIdent + "if ((int)(Accumulator)) goto " + jumpLabel + ";";
                        generatedCodePosition = getNewPosition(tempStart, result);
                        mappingElem.GeneratedCodeLocation =
                            new SourceCodeLocation(tempStart, generatedCodePosition.Clone());
                        result = CreateDebugStatement(ref generatedCodePosition, result);
                        return result;
                    }
                case Il_jump_operatorEnum.JMPCN:
                    {
                        result += localIdent + "if !((int)(Accumulator)) goto " + jumpLabel + ";";
                        generatedCodePosition = getNewPosition(tempStart, result);
                        mappingElem.GeneratedCodeLocation =
                            new SourceCodeLocation(tempStart, generatedCodePosition.Clone());
                        result = CreateDebugStatement(ref generatedCodePosition, result);
                        return result;
                    }
            }

            return "";
        }
    }
}