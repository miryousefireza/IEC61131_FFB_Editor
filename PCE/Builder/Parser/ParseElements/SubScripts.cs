namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class SubScripts : PositionableList
    {
        public SubScripts(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public SubScript this[int index]
        {
            set
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    List[index] = value;
            }
            get
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    return (SubScript)(List[index]);
                return null;
            }
        }

        public void Add(SubScript subscript)
        {
            List.Add(subscript);
        }

        public void Add(SubScripts subscripts)
        {
            foreach (SubScript subscript in subscripts)
                Add(subscript);
        }

        public void Remove(int index)
        {
            List.RemoveAt(index);
        }

        //public override string GetCode(ref int lineNumber)
        //{
        //    string result = "";
        //    foreach (SubScript ss in this)
        //    {
        //        if (result == "")
        //            result = ss.GetCode();
        //        else
        //            result += "," + ss.GetCode();
        //    }
        //    return result;
        //}

        public override string GetCode(int identation)
        {
            string result = "";
            foreach (SubScript ss in this)
            {
                if (result == "")
                    result = ss.GetCode(identation);
                else
                    result += "," + ss.GetCode(identation);
            }
            return result;
        }

        public override bool Verify()
        {
            foreach (SubScript p in this)
                if (!p.Verify())
                    return false;
            return true;
        }
        public string ToST()
        {
            var res = "";
            if (Count > 0)
                res = this[0].Data.ToString();
            for (int w = 1; w < InnerList.Count - 2;w++ )
            {
                res += "," + this[w].Data.ToString();
            }
            return res;
        }
    }
}