namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class CaseValues : PositionableList
    {
        public CaseValues(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public CaseValue this[int index]
        {
            set
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    List[index] = value;
            }
            get
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    return (CaseValue)(List[index]);
                return null;
            }
        }

        public void Add(CaseValue caseValue)
        {
            List.Add(caseValue);
        }

        public void Add(CaseValues caseValues)
        {
            foreach (CaseValue caseValue in caseValues)
                Add(caseValue);
        }

        public void Remove(int index)
        {
            List.RemoveAt(index);
        }

        
        public override bool Verify()
        {
            bool result = true;
            foreach (CaseValue caseValue in this)
            {
                if (!caseValue.Verify())
                    result = false;
            }
            return result;
        }

        public override string GetCode(int identation)
        {
            string result = "";
            string localIdent = ConfigFile.getTabs(identation);

            if (Count > 0)
            {
                result += localIdent + this[0].GetCode(identation) + "\r\n"; //{\r\n";
            }
            for (int i = 1; i <= Count - 1; i++)
            {
                result += "\r\n" + localIdent + this[i].GetCode(identation); // +label;
            }
            return result;
        }
        
    }
}