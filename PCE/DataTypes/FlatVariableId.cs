using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DXS.PCE.DataTypes
{
    class FlatVariableId
    {
        private int id;
        private uint relativeIndex;


        public int Id
        {
            get { return id; }
            
        }

        public uint RelativeIndex
        {
            get { return relativeIndex; }
            
        }

        public FlatVariableId(string source)
        {
            try
            {
                string[] subStrings;
                subStrings = new string[2];
                char[] separator = new char[1];
                separator[0] = ':';
                subStrings = source.Split(separator, StringSplitOptions.None);
                id = int.Parse(subStrings[0]);
                relativeIndex = uint.Parse(subStrings[1]);
            }
            catch (Exception e)
            {
                throw;
            }
            
        }

        public FlatVariableId(int id, uint relativeIndex)
        {
            this.id = id;
            this.relativeIndex = relativeIndex;
        }

        public override string ToString()
        {
            return id.ToString() + ":" + relativeIndex.ToString();
        }

        public void fromString(string source)
        {
            string[] subStrings;
            subStrings = new string[2];
            char[] separator = new char[1];
            separator[0] = ':';
            subStrings = source.Split(separator, StringSplitOptions.None);
            id = int.Parse(subStrings[0]);
            relativeIndex = uint.Parse(subStrings[1]);
        }
    }
}
