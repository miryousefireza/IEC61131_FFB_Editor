namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Il_operands : PositionableList
    {
        public Il_operands(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public Il_operand this[int index]
        {
            set
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    List[index] = value;
            }
            get
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    return (Il_operand)(List[index]);
                return null;
            }
        }

        public void Add(Il_operand il_operand)
        {
            List.Add(il_operand);
        }

        public void Add(Il_operands il_operands)
        {
            foreach (Il_operand il_operand in il_operands)
                Add(il_operand);
        }

        public void Remove(int index)
        {
            List.RemoveAt(index);
        }

        
        public override bool Verify()
        {
            bool result = true;
            foreach (Il_operand il_operand in this)
                if (!il_operand.Verify())
                    result = false;
            return result;
        }
    }
}