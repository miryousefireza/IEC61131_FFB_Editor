using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DXS.PCE.Main.Find
{
    public class FindOption
    {
        private readonly string text;

        public string Text
        {
            get { return text; }
        }

        private readonly string[] searchValue;

        public FindOption(string text, string[] searchValue)
        {
            this.text = text;
            this.searchValue = searchValue;
        }

        public string[] SearchValue
        {
            get { return searchValue; }
        }

        public override string ToString()
        {
            return text;
        }
    }
}
