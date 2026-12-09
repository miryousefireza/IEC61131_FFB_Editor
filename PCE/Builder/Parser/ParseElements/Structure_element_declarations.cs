namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Structure_element_declarations : PositionableList
    {
        public Structure_element_declarations(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public Structure_element_declaration this[int index]
        {
            set
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    List[index] = value;
            }
            get
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    return (Structure_element_declaration)(List[index]);
                return null;
            }
        }

        public void Add(Structure_element_declaration structure_element_declaration)
        {
            List.Add(structure_element_declaration);
        }

        public void Add(Structure_element_declarations structure_element_declarations)
        {
            foreach (Structure_element_declaration structure_element_declaration in structure_element_declarations)
                Add(structure_element_declaration);
        }

        public void Remove(int index)
        {
            List.RemoveAt(index);
        }

        public Structure_element_declaration getFieldByName(string fieldName)
        {
            foreach (Structure_element_declaration field in this)
                if (field.Structure_element_name.ToUpper() == fieldName.ToUpper())
                    return field;
            return null;
        }

        public override string GetCode(int identation)
        {
            string result = "";
            string localIdent = ConfigFile.getTabs(identation);
            if (this.Count > 0)
                result = localIdent + this[0].GetCode(identation);
            for (int i = 0; i <= Count - 1; i++)
            {
                result += "\r\n" + localIdent + this[i].GetCode(identation);
            }
            return result;
        }

        public override bool Verify()
        {
            foreach (Structure_element_declaration p in this)
                if (!p.Verify())
                    return false;
            return true;
        }
    }
}