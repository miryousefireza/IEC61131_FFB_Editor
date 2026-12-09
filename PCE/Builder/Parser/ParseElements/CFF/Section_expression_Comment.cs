namespace DXS.PCE.Builder.Parser.ParseElements.CFF
{
    public class Section_expression_Comment : Section_expression
    {
        private string comment;

        public Section_expression_Comment(Verifier verifier)
            : base(verifier)
        {
        }

        public string Comment
        {
            get { return comment; }
            set { comment = value; }
        }
    }
}