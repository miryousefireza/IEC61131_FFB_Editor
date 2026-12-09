using System.Collections.Generic;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class ParamAssignment_OutParam : ParamAssignment
    {
        /// (['NOT'] variable_name '=>' varia                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                ble
        public ParamAssignment_OutParam(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        /// <summary>
        /// Identifies that if parameter value should be assigned by Not operator or not
        /// </summary>                                                                   
        public bool Negate; // ['NOT']

        public VariableRefrence AssignedVariable { get; set; }

        public override Expression expression
        {
            get { return AssignedVariable; }
            set 
            { 
                if (value is VariableRefrence)
                    AssignedVariable = (VariableRefrence) value;
            }
        }

        /// </summary>
        /// <summary>
        /// Overrided "GetCode"
        /// </summary>
        /// <returns></returns>
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();
            string localIdent = ConfigFile.getTabs(identation);


            //TODO: this method should be updated due to IsAccomolator_ParamVal
            //throw new NotImplementedException("OutParamAssignment code has not yet been implemented, its prequisity is that the LowLevel code structure should be specified");
            //MappingIPs[lineNumber] = this;
            // string result = "L" + lineNumber + ": "+getCheckingBreakpointCode(lineNumber);
            //lineNumber++;
            if (Negate)
                return
                    localIdent + AssignedVariable.GetCode(identation) + " = !(" +/* parentName + "." + outPinName */AssignedVariable.GetCode(0) +
                    ");\r\n";
            return
                localIdent + AssignedVariable.GetCode(identation) + " = " + /*parentName + "." + outPinName +*/AssignedVariable.GetCode(0)+ ";\r\n";
        }
    }
}