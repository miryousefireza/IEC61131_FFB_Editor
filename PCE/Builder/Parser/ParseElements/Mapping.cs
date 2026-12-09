using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Mapping
    {
        public Mapping(ProgrammingToolsElement pProgrammingToolsElement)
        {
            programmingToolsElement = pProgrammingToolsElement;
        }
        private IEditorLocation EditorLocation;

        public IEditorLocation editorLocation
        {
            get { return EditorLocation; }
            set { EditorLocation = value; }
        }

        private IGeneratedCodeLocation generatedCodeLocation;

        public IGeneratedCodeLocation GeneratedCodeLocation
        {
            get { return generatedCodeLocation; }
            set { generatedCodeLocation = value; }
        }

        private ProgrammingToolsElement programmingToolsElement;

        public ProgrammingToolsElement ProgrammingToolsElement
        {
            get { return programmingToolsElement; }
            set { programmingToolsElement = value; }
        }
    }
}