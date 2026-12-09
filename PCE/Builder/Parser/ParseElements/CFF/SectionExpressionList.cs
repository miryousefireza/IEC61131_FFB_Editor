namespace DXS.PCE.Builder.Parser.ParseElements.CFF
{
    public class SectionExpressionList : PositionableList
    {
        public SectionExpressionList(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public Section_expression this[int index]
        {
            set
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    List[index] = value;
            }
            get
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    return (Section_expression)(List[index]);
                return null;
            }
        }

        public void Add(Section_expression section_expression)
        {
            List.Add(section_expression);
        }

        public void Add(SectionExpressionList section_expressionlist)
        {
            foreach (Section_expression section_expression in section_expressionlist)
                Add(section_expression);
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