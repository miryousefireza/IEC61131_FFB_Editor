using System;

namespace DXS.PCE.FFB.ST_IL.Editor
{
    public class Lexem
    {
        private Lexem LINK;
        private String word;

        public Lexem(String word)
        {
            this.word = word;
            LINK_ = null;
        }

        public string Word
        {
            get { return word; }
            set { word = value; }
        }

        public Lexem LINK_
        {
            get { return LINK; }
            set { LINK = value; }
        }
    }
}