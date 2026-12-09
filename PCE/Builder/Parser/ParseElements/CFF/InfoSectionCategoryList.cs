namespace DXS.PCE.Builder.Parser.ParseElements.CFF
{
    public class InfoSectionCategoryList : PositionableList
    {
        public InfoSectionCategoryList(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public InfoSectionCategoryList this[int index]
        {
            set
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    List[index] = value;
            }
            get
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    return (InfoSectionCategoryList)(List[index]);
                return null;
            }
        }

        public void Add(InfoSectionCategory infoSection)
        {
            List.Add(infoSection);
        }

        public void Add(InfoSectionCategoryList infoSectionCategoryList)
        {
            foreach (InfoSectionCategory infosection in infoSectionCategoryList)
                Add(infosection);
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