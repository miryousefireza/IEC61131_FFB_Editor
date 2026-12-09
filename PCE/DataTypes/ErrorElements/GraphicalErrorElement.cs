using System;

namespace DXS.PCE.DataTypes.ErrorElements
{
    /// <summary>
    /// Summary description for GraphicalErrorElement.
    /// </summary>
    [Serializable]
    public class GraphicalErrorElement : EditorErrorElementBase
    {
        /// <summary>
        ///  Initializes a new instance of the GraphicalErrorElement class
        /// </summary>
        public GraphicalErrorElement(string pErrorDescription,Body body) : base(pErrorDescription,body)
        {
        }

        public override ProgrammingToolsElement Element
        {
            get; set;
        }

        public override string ErrorTypeString
        {
            get { return ""; }
        }
    }
}