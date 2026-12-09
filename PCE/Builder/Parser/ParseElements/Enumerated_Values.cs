namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Enumerated_Values : PositionableList
    {
        
        public Enumerated_Values(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public Enumerated_Value this[int index]
        {
            set
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    List[index] = value;
            }
            get
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    return (Enumerated_Value)(List[index]);
                return null;
            }
        }

        public void Add(Enumerated_Value enumerated_Value)
        {
            List.Add(enumerated_Value);
        }

        public void Remove(int index)
        {
            List.RemoveAt(index);
        }

        public override string GetCode(int identation)
        {
            string result = "";
            if (Count > 0)
            {
                result = this[0].GetCode(identation);
            }
            for (int i = 1; i <= Count - 1; i++)
                result = result + "," + this[i].GetCode(identation);
            return result;
        }

        public override bool Verify()
        {
            return true;
        }
    }
}