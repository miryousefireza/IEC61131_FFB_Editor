namespace DXS.PCE.Builder.Parser.ParseElements.CFF
{
    public class InfoSectionCategory : ParseElement
    {
        private string categoryName;
        private InfoSectionList infoSectionList;

        public InfoSectionCategory(Verifier pverifier)
            : base(pverifier)
        {
        }

        public string CategoryName
        {
            get { return categoryName; }
            set { categoryName = value; }
        }

        public InfoSectionList InfoSectionList
        {
            get { return infoSectionList; }
            set { infoSectionList = value; }
        }

        //public override string GetCode(out string initializationCode, List<Mapping> mapping,
        //                               ref Position generatedCodePosition, int identation)
        //{
        //    throw new NotImplementedException();
        //}
    }
}