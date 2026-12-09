using System.Collections.Generic;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public abstract class ParamAssignment : ParseElement
    {
        protected ParamAssignment(Verifier pVerifier)
            : base(pVerifier)
        {
            Index = -1;
        }
       
        public bool IsAccomolator_ParamVal;

        public abstract Expression expression { get; set; }


        /// <summary>
        /// The index of the parameter in passed parameters 
        /// </summary>
        public int Index{ get; set;} // this is the index of Parameter assignment


        public string ParameterName
        {
            get; set;
        }

        /// ([variable_name ':='] expression) | (['NOT'] variable_name '=>' variable)
        /// The assigned expression
        /// </summary>
        /// 
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();

            return "";
        }
    }
}