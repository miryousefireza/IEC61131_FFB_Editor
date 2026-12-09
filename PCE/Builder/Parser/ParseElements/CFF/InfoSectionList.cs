using System.Collections;

namespace DXS.PCE.Builder.Parser.ParseElements.CFF
{
    public class InfoSectionList : PositionableList
    {
        public InfoSectionList(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public InfoSection this[int index]
        {
            set
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    List[index] = value;
            }
            get
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    return (InfoSection)(List[index]);
                return null;
            }
        }

        public void Add(InfoSection infoSection)
        {
            List.Add(infoSection);
        }

        public void Add(InfoSectionList InfoSectionlist)
        {
            foreach (InfoSection infosection in InfoSectionlist)
                Add(infosection);
        }

        public void Remove(int index)
        {
            List.RemoveAt(index);
        }

        public InfoSectionList getInfoSections(string Category)
        {
            InfoSectionList result = new InfoSectionList(verifier);
            foreach (InfoSection infoSection in this)
            {
                if (infoSection.getCategoryName().ToUpper().Trim() == Category.ToUpper().Trim())
                    result.Add(infoSection);
            }
            return result;
        }

        public ArrayList getCategories()
        {
            ArrayList result = new ArrayList();
            foreach (InfoSection infoSection in this)
            {
                if (result.IndexOf(infoSection.getCategoryName()) < 0)
                    result.Add(infoSection.getCategoryName());
            }
            return result;
        }

        public override bool Verify()
        {
            return true;
        }
    }
}