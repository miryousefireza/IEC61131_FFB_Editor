using System;
using System.Globalization;

namespace DXS.PCE.Builder.Parser.ParseElements.CFF
{
    public class InfoSection : ParseElement
    {
        private SectionExpressionList expressonList;
        private string label;

        public InfoSection(Verifier pverifier)
            : base(pverifier)
        {
        }

        public string Label
        {
            get { return label; }
            set { label = value; }
        }

        public SectionExpressionList ExpressonList
        {
            get { return expressonList; }
            set { expressonList = value; }
        }

        public static string RemoveBracket(string s)
        {
            string result = s;
            if (result.Substring(0, 1) == "[")
                result = result.Remove(0, 1);
            if (result.Substring(result.Length - 1, 1) == "]")
                result = result.Remove(result.Length - 1, 1);
            return result;
        }

        public string getCategoryName()
        {
            string result = Label.Trim();
            if (result.Substring(0, 1) == "[")
                result = result.Remove(0, 1);
            if (result.Substring(result.Length - 1, 1) == "]")
                result = result.Remove(result.Length - 1, 1);

            //added by folan
            result = result.Trim();
            while (result.IndexOf("  ") > -1)
                result = result.Replace("  ", " ");
            int indexOfHexPart = result.IndexOf("0x");
            if (indexOfHexPart > -1)
            {
                int indexOfHexEnd = result.IndexOf(' ', indexOfHexPart) > 0
                                        ? result.IndexOf(' ', indexOfHexPart)
                                        : result.Length;
                string hexString = result.Substring(indexOfHexPart, indexOfHexEnd - indexOfHexPart);
                result =
                    result.Replace(hexString, UInt32.Parse(hexString.Substring(2), NumberStyles.HexNumber).ToString());
            }
            // end added by folan

            for (int i = result.Length - 1; i >= 0; i--)
            {
                if (!char.IsNumber(result.Substring(i, 1)[0]))
                {
                    result = result.Substring(0, i + 1).Trim();
                    return result;
                }
            }
            return result;
        }

        //public override string GetCode(out string initializationCode, List<Mapping> mapping,
        //                               ref Position generatedCodePosition, int identation)
        //{
        //    throw new NotImplementedException();
        //}
    }
}