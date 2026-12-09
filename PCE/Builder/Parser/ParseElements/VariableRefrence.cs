using System;
using System.Collections.Generic;
using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    [Serializable]
    public abstract class VariableRefrence : Expression
    {
        public VariableRefrence(Verifier pverifier)
            : base(pverifier)
        {
        }

        public abstract string Name { get; }

        public DataType ResultVarType
        {
            get { return getResultType(); }
        }

        public bool Equals(VariableRefrence variableRefrence)
        {
            if(Name.Equals(variableRefrence.Name))
            {
                if(Variable == null || variableRefrence.Variable == null || Variable.TypeName == null)
                    return true;
                if(Variable.TypeName.Equals(variableRefrence.Variable.TypeName))
                    return true;

            }
                
            return false;
        }

        public bool nameEquals(VariableRefrence variableReference)
        {
            return Name.Equals(variableReference.Name);
        }
        //public BlockDepository BlockDepository ;
        public VariableBase Variable
        {
            get
            {
                try
                {
                    if(VariableManager == null)
                        return null;

                    var var = VariableManager.getVariableByName(Name);
                    if (var == null)
                    {
//                        verifier.ShowVerificationError(StartPosition, EndPosition,
//                                                       "Undeclared Variable \"" + this.Name + "\"");
                        return null;
                    }
                    return var;
                }
                catch (Exception e)
                {
                    Main.Migrate.MainManager.WriteError("VariableRefernce", e);
                }
                return null;
            }
        }

        public virtual TComposition getVariableManagerComposition()
        {
            return TComposition.None;
        }

        public virtual DataType getVariableManagerType()
        {
            return null;
        }

        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            generatedCode = new Dictionary<string, string>();


            initializationCode = "";
            return GetCode(identation);
        }

        public abstract string ToST();

    }
}
