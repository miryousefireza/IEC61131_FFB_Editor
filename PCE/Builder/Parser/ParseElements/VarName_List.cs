using DXS.PCE.Naming.Tools;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class VarName_List : PositionableList
    {
        public VarName_List(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public VariableRefrence this[int index]
        {
            set
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    List[index] = value;
            }
            get
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    return (VariableRefrence)(List[index]);
                return null;
            }
        }

        public void Add(VariableRefrence variableRefrence)
        {

            List.Add(variableRefrence);
        }

        public void Add(VarName_List varlist)
        {
            foreach (VariableRefrence variable in varlist)
                Add(variable);
        }

        public void Remove(int index)
        {
            List.RemoveAt(index);
        }

        public bool exists(VariableRefrence variableRefrence)
        {
            bool exist = false;
            for (int i = 0; i < List.Count; i++)
            {
                if (variableRefrence.nameEquals((VariableRefrence)List[i]))
                {
                    exist = true;
                    verifier.ShowVerificationError(variableRefrence.StartPosition, variableRefrence.EndPosition, "Variable " + variableRefrence.Name + " is already declared");
                }
            }
            return exist;
        }

        public override string GetCode(int identation)
        {
            string result = "";
            if (Count > 0)
                result = this[0].GetCode(identation);
            for (int i = 1; i <= Count - 1; i++)
            {
                result += "," + this[i].GetCode(identation);
            }
            return result;
        }

        public override bool Verify()
        {
            if(List.Count <= 0)
                return true;

            bool verified = true;
            var vref = ((VariableRefrence) List[0]);
            string additionalInfo ="";
            if (List.Count == 1 && !Naming.Tools.NameValidityChecker.IsValidUnreservedName(vref.Name, null, StructureType.Variable,out additionalInfo))
            {
                verified = false;
                verifier.ShowVerificationError(vref.StartPosition, vref.EndPosition, "Variable " + vref.Name + " is either duplicated or has an invalid name");
            }

            for (int i = 1; i < List.Count; i++ )
            {
                var variableRefrence = (VariableRefrence) List[i];
                for(int j = 0; j < i; j++)
                {
                    var name = ((VariableRefrence) List[j]).Name;
                    if(variableRefrence.Equals((VariableRefrence) List[j])
                        ||
                        !Naming.Tools.NameValidityChecker.IsValidUnreservedName(name, null, StructureType.Variable, out additionalInfo))
                    {
                        verified = false;
                        verifier.ShowVerificationError(variableRefrence.StartPosition, variableRefrence.EndPosition,  "Variable " + variableRefrence.Name + " is either duplicated or has an invalid name");
                    }
                }
            }
            return verified;
        }
    }
}
