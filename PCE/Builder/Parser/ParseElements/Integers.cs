namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Integers : PositionableList
    {
        public Integers(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public string getText()
        {
            string result = "";
            if (Count > 0)
                result = this[0].ToString();
            for (int i = 1; i <= Count - 1; i++)
                result = result + "." + this[i];
            return result;
        }

        public int this[int index]
        {
            set
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    List[index] = value;
            }
            get
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    return (int)(List[index]);
                return 0;
            }
        }

        public void Add(int intVal)
        {
            List.Add(intVal);
        }

        public void Add(Integers integers)
        {
            foreach (int integer in integers)
            {
                List.Add(integer);
            }
        }

        public void Remove(int index)
        {
            List.RemoveAt(index);
        }

        public override bool Verify()
        {
            return true;
        }
    }
}