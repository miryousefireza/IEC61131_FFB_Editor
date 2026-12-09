using System;
using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    [Serializable]
    public abstract class Constant : Expression
    {
        protected Constant(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        
        public virtual DataType Type
        {
            get { return null; }
        }

        
        public abstract Value toValue
        { 
            get;
        }

        public override DataType NonCastResultType
        {
            get { return Type; }
        }

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            generatedCode = new Dictionary<string, string>();


            initializationCode = "";
            return GetCode(identation);
        }

        protected abstract string getSimpleCode();

    }

}