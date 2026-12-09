namespace DXS.PCE.Builder.Parser.ParseElements.CFF
{
    public class Section_expression : ParseElement
    {
        public Section_expression(Verifier verifier)
            : base(verifier)
        {
        }

        public new virtual string ToString()
        {
            return "";
        }

        //public override string GetCode(out string initializationCode, List<Mapping> mapping,
        //                               ref Position generatedCodePosition, int identation)
        //{
        //    throw new NotImplementedException();
        //}
    }
}