using DXS.PCE.DataTypes.ErrorElements;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.FFB.ST_IL;
using DXS.PCE.VariableManagement;

namespace DXS.PCE.DataTypes.ErrorElements
{
    public class TextualEditorElement:ProgrammingToolsElement
    {
        public TextualEditorElement(BodyTextual pbody, int startColumnNumber, int startLineNumber, int endColumnNumber, int endLineNumber)
        {
            StartColumnNumber = startColumnNumber;
            StartLineNumber = startLineNumber;
            EndColumnNumber = endColumnNumber;
            EndLineNumber = endLineNumber;
            parentBody = pbody;
        }

        /// <summary>
        /// Gets or sets column number of error location.
        /// </summary>
        public int StartColumnNumber { get; set; }

        /// <summary>
        /// Gets or sets line number of error location. 
        /// </summary>
        public int StartLineNumber { get; set; }

        /// <summary>
        /// Gets or sets column number of error location.
        /// </summary>
        public int EndColumnNumber { get; set; }
        public int EndLineNumber { get; set; }
        public override Body ParentBody
        {
            get { return parentBody; }
        }

        private readonly BodyTextual parentBody;
        public override VariableManager VariableManager
        {
            get { return parentBody.VariableManager; }
        }

        public override void AddError(string errrorDesc)
        {
        }

        public override bool Check()
        {
            return true;
        }

        public override void HitActive(FbdFunctionBlock fbInstance)
        {
            throw new System.NotImplementedException();
        }

        public override void HitInactive()
        {
            throw new System.NotImplementedException();
        }

        public override void RemoveActive_Inacitve()
        {
            throw new System.NotImplementedException();
        }
    }

    /// <summary>
    /// Summary description for TextualErrorElement.
    /// </summary>
    public class TextualErrorElement : EditorErrorElementBase
    {

        /// <summary>
        ///  Initializes a new instance of the TextualErrorElement class
        /// </summary>
        public TextualErrorElement(string errorType, int stcolumnNumber, int stlineNumber, int endcolumnNumber,
                                   int endlineNumber, string description,Body body)
            :
                base(description,body)
        {
            TextualEditorElement = new TextualEditorElement(body as BodyTextual, stcolumnNumber, stlineNumber, endcolumnNumber,endlineNumber);
            TextualEditorElement.StartColumnNumber = stcolumnNumber;
            TextualEditorElement.StartLineNumber = stlineNumber;
            TextualEditorElement.EndColumnNumber = endcolumnNumber;
            TextualEditorElement.EndLineNumber = endlineNumber;
            TextualerrorType = errorType;
        }

        public TextualEditorElement TextualEditorElement
        { get; set; }

        /// <summary>
        /// Gets or sets type of textual error.
        /// </summary>
        public string TextualerrorType { get; set; }


        /// <summary>
        /// Gets or sets line number of error location. 
        /// </summary>

        public override ProgrammingToolsElement Element
        {
            get { return TextualEditorElement; }
            set
            {
                if (value is TextualEditorElement)
                    TextualEditorElement = (TextualEditorElement) value;
            }
        }

        public override string ErrorTypeString
        {
            get { return TextualerrorType; }
        }
    }
}