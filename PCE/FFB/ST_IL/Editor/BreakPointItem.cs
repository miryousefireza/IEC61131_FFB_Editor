namespace DXS.PCE.FFB.ST_IL.Editor
{
    public class BreakPointItem
    {
        #region [ Constructor ]

        /// <summary>
        /// Initializes a new instance of the DXS.PCE.FFB.ST_IL.Editor.BreakPointItem class.
        /// </summary>
        /// <param name="lineNumber"></param>
        public BreakPointItem(int lineNumber)
        {
            LineNumber = lineNumber;
        }

        #endregion

        #region [ Variables ]

        private int lineNumber;

        #endregion

        #region [ Properties ]

        /// <summary>
        /// Gets or sets number of breakpoint line.
        /// </summary>
        public int LineNumber
        {
            get { return lineNumber; }
            set { lineNumber = value; }
        }

        #endregion

        #region [ Overridden addBlock ]

        public override bool Equals(object obj)
        {
            if (obj is BreakPointItem)
            {
                if (LineNumber == ((BreakPointItem) obj).LineNumber)
                    return true;
            }

            return false;
        }

        #endregion
    }
}