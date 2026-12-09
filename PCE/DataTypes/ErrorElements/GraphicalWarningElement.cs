namespace DXS.PCE.DataTypes.ErrorElements
{
    /// <summary>
    /// Summary description for GraphicalWarningElement.
    /// </summary>
    public abstract class GraphicalWarningElement : EditorErrorElementBase
    {
        protected GraphicalWarningElement(string pErrorDescription,GraphicalEditorElement e) : base(pErrorDescription,e.ParentBody)
        {
            ErrorElem = e;
        }

        public GraphicalEditorElement ErrorElem { get; set; }
    }
}