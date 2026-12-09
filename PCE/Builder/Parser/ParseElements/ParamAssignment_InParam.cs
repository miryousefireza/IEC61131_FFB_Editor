using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class ParamAssignment_InParam : ParamAssignment
    {
        // ([variable_name ':='] expression) 
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="pVerifier"></param>
        public ParamAssignment_InParam(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public DataType getActualReturnType()
        {
            return expression.getResultType();
        }

        public override DataType getResultType()
        {
            return null;
        }

        public override Expression expression
        {
            get;
            set;
        }

        /// <summary>
        /// <summary>
        /// Overrided "GetCode"
        /// </summary>
        /// <returns></returns>
        //RAZAVI
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();
            string localIdent = ConfigFile.getTabs(identation);

            ////MappingIPs[lineNumber] = this;
            string result = string.Empty;
            //if (!NetworkTreeView.StaticNums.isCSharp)            
            //    result = "L" + lineNumber + ": " + getCheckingBreakpointCode(lineNumber);
            //lineNumber++;
            DataType varDt = getResultType();
            string typeCast = "";

            if (varDt != null)
            {
                /*if (!expression.getResultType().IsVoidStar)
                    typeCast = "(" + varDt.getRefrenceCode() + ")";
                else
                    typeCast = "*(" + varDt.getRefrenceCode() + "*)";
                  */
            }

            result += localIdent + ParameterName + " = " + typeCast + expression.GetCode(identation);
            return result;
        }
    }
}