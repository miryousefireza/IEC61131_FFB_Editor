namespace DXS.PCE.Builder.Parser.ParseElements.CFF
{
    public class Value_ExpressionList : PositionableList
    {
        public Value_ExpressionList(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public Value_Expression this[int index]
        {
            set
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    List[index] = value;
            }
            get
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    return (Value_Expression)(List[index]);
                return null;
            }
        }

        public void Add(Value_Expression simple_value_expression)
        {
            List.Add(simple_value_expression);
        }

        public void Add(Value_ExpressionList valueList)
        {
            foreach (Value_Expression val in valueList)
                Add(val);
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