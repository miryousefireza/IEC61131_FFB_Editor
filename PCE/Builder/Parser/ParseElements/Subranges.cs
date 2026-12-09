namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Subranges : PositionableList
    {
        public Subranges(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public Subrange this[int index]
        {
            set
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    List[index] = value;
            }
            get
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    return (Subrange)(List[index]);
                return null;
            }
        }

        public void Add(Subrange subrange)
        {
            List.Add(subrange);
        }

        public void Add(Subranges subranges)
        {
            foreach (Subrange subrange in subranges)
                Add(subrange);
        }

        public void Remove(int index)
        {
            List.RemoveAt(index);
        }

        //public override string GetCode(ref int lineNumber)
        //{
        //    string result = "";
        //    if (Count > 0)
        //        result = this[0].GetCode();
        //    for (int i = 1; i <= Count - 1; i++)
        //        result += "\r\n" + this[i].GetCode();
        //    return result;
        //}

        public override string GetCode(int identation)
        {
            string localIdent = ConfigFile.getTabs(identation);
            string result = "";
            if (Count > 0)
                result = localIdent + this[0].GetCode(identation);
            for (int i = 1; i <= Count - 1; i++)
                result += "\r\n" + localIdent + this[i].GetCode(identation);
            return result;
        }

        public override bool Verify()
        {
            foreach (Subrange p in this)
                if (!p.Verify())
                    return false;
            return true;
        }
    }
}