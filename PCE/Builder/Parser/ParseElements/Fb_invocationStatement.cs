using System.Collections.Generic;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.Depository;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Fb_invocationStatement : Subprogram_control_statement
    {
        public Expression_FunctionCall functioncall;

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            this.functioncall.GetCode(out initializationCode, out generatedCode, mapping, ref generatedCodePosition,
                                      identation);
            string result = CreateDebugStatement(ref generatedCodePosition, initializationCode);
            return result;
            //     return functioncall.GetCode(mapping, ref generatedCodePosition);
        }

        public override bool Verify()
        {
            var function_fb = BlockDepository.Instance[functioncall.CalledBlockName];
            if (function_fb == null) // it is an FBInstance
            {
                var v = verifier.VariableManager.FindVariable(functioncall.CalledBlockName);
                var fbInstance = v as FBInstance;
                if (fbInstance == null)
                {
                    verifier.ShowVerificationError(StartPosition, EndPosition,
                                                   "Undeclared POU call \"" + functioncall.CalledBlockName + "\"");
                    return false;
                }
                function_fb = fbInstance.POU;
            }
            if (function_fb == null)
            {
                verifier.ShowVerificationError(StartPosition, EndPosition,
                                               "UnDeclared function \"" + functioncall.CalledBlockName + "\"");
                return false;
            }
            if (!function_fb.VariableInput)
                if (
                    !((functioncall.paramAssignments.Count == function_fb.ParamCount) ||
                      (functioncall.paramAssignments.Count == function_fb.InputCount)) &&
                    !((functioncall.paramAssignments.Count == 0) && (function_fb.ParamCount == 1)))
                {
                    //verifier.ShowVerificationError(StartPosition, EndPosition, "Wrong parameter count (Function \"" + functioncall.FunctionName + "\" has \"" + fb.ParamCount.ToString() + "\" parameter(s), while \"" + functioncall.paramAssignments.Count + "\" parameters was passed)");
                    //return false;
                }
            //			return verifier.VerifyFunctionCall(BlockDepository,this,functioncall.FunctionName,functioncall.paramAssignments);
            bool paramVerify;

            return verifier.VerifyPouCall(this, function_fb, functioncall.paramAssignments);
            //foreach (ParamAssignment paramAssignment in functioncall.paramAssignments)
            //{
            //    if (functioncall.paramAssignments.findParamByName() &&
            //        paramAssignment is ParamAssignment_InParam)
            //        if (((ParamAssignment_InParam)paramAssignment).InParameterName == "")
            //        {
            //            verifier.ShowVerificationError(paramAssignment.StartPosition, paramAssignment.EndPosition,
            //                                           "All Pou call \"Input Parameters\" should be either \"Sequential\" or \"ByName\"");
            //            return false;
            //        }
            //    if (!verifier.VerifyParamAssignment(null, function_fb, paramAssignment))
            //    {
            //        paramVerify = false;
                 
            //    }
            //}
        
            return paramVerify;
        }

        
        public Fb_invocationStatement(Verifier pVerifier)
            : base(pVerifier)
        {
            functioncall = new Expression_FunctionCall(verifier);
        }
    }
}