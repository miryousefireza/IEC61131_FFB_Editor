using System;
using System.Collections.Generic;
using System.Text;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements.Literals
{
    [Serializable]
    public abstract class ANY_MAGNITUDELiteral : ANYStringValueLiteral
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="pVerifier"></param>
        protected ANY_MAGNITUDELiteral(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        //protected abstract string getSimpleCode();
        public override sealed string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                      List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();
            string castStr = "";
            if (!string.IsNullOrEmpty(Cast))
            {
                var dt = TypeManager.Instance.GetDataType(Cast);
                if (dt != null)
                    castStr = "(" + dt.GetLeafType().getRefrenceCode() + ")";
            }
            return castStr + getSimpleCode();
        }

    }
}
