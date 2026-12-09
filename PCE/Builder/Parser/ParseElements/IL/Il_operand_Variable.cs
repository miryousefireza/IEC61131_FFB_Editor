using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Il_operand_Variable : Il_operand
    {
        public Il_operand_Variable(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public VariableRefrence variableRefrenceValue;

        
        public override bool Verify()
        {
            if (variableRefrenceValue != null)
                return variableRefrenceValue.Verify();
            return false;
        }

        
        public override DataType getResultType()
        {
            return variableRefrenceValue.getResultType();
        }

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();


            bool found = false;
            string result = variableRefrenceValue.GetCode(identation);
            for (int i = 0; i < VariableManager.InputCount; i++)
                if (result == VariableManager.InputVars[i].Name)
                    found = true;
            if (!(found))
                for (int i = 0; i < VariableManager.OutputCount; i++)
                    if (result == VariableManager.OutputVars[i].Name)
                        found = true;

            if (found)
                result += "Local";
            return result;
        }
    }
}