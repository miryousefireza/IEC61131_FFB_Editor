using System.Collections;

namespace DXS.PCE.Builder.Parser.ParseElements.CFF
{
    public class CommonCFFFile : ParseElement
    {
        private InfoSectionList infoSectionList;

        public CommonCFFFile(Verifier verifier)
            : base(verifier)
        {
        }

        public InfoSectionList InfoSectionList
        {
            get { return infoSectionList; }
            set { infoSectionList = value; }
        }

        public InfoSectionCategoryList getCategorizedInfoSections()
        {
            InfoSectionCategoryList result = new InfoSectionCategoryList(verifier);
            ArrayList ar = InfoSectionList.getCategories();

            foreach (string category in ar)
            {
                InfoSectionCategory infoSecCat = new InfoSectionCategory(verifier);
                infoSecCat.CategoryName = category;
                infoSecCat.InfoSectionList = InfoSectionList.getInfoSections(category);
                result.Add(infoSecCat);
            }
            return result;
        }

        //public override string GetCode(out string initializationCode, List<Mapping> mapping,
        //                               ref Position generatedCodePosition, int identation)
        //{
        //    initializationCode = "";
        //    return "";
        //}
    }
}