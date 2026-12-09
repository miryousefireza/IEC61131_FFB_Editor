using System.Collections.Generic;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Var_init_decls : PositionableList
    {
        public Var_init_decls(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public Var_init_decl this[int index]
        {
            set
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    List[index] = value;
            }
            get
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    return (Var_init_decl)(List[index]);
                return null;
            }
        }
        public List<string> VarNames
        {
            get
            {
                List<string> varNames = new List<string>();
                foreach (Var_init_decl var_init_decl in this)
                    foreach (VariableRefrence pvariable in var_init_decl.var_list)
                        varNames.Add(pvariable.Name);
                return varNames;
            }
        }

        public void Add(Var_init_decl var_init_decl)
        {
            List.Add(var_init_decl);
        }

        public void Add(Var_init_decls var_init_decls)
        {
            foreach (Var_init_decl var_init_decl in var_init_decls)
                this.Add(var_init_decl);
        }

        public void Remove(int index)
        {
            List.RemoveAt(index);
        }

        public bool find(int index, VariableRefrence variableRefrence) // return true if find a variable until given index
        {
            bool finded = false;
            for (int i = 0; i < index; i++)
            {
                if (this[i].exist(variableRefrence))
                    finded = true;
            }
            return finded;
        }

        public override string GetCode(int identation)
        {
            string result = "";
            string localIdent = ConfigFile.getTabs(identation);
            if (Count > 0)
                result = localIdent + this[0].GetCode(identation);
            for (int i = 1; i <= Count - 1; i++)
                result += ";\r\n" + localIdent + this[i].GetCode(identation);
            return result;
        }

        public override bool Verify()
        {
            bool verified = true;
            foreach (Var_init_decl p in this)
                if (!p.Verify())
                    verified = false;
            return verified;
        }
    }
}