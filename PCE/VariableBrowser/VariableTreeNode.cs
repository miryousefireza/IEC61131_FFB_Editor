using DXS.PCE.ControlLibrary.XmlTreeView;

namespace DXS.PCE.VariableBrowser
{
    public class VariableTreeNode : XmlTreeNode
    {
        private string classTypeName;

        public string ClassTypeName
        {
            get { return classTypeName; }
        }


        public string DataTypeName
        {
            get; set;
        }

        private bool editable;
        public bool Editable
        {
            get { return editable; }
            set { editable = value; }
        }

        public bool Deletable { get; set; }

        public VariableTreeNode(string type, string text, int imageIndex, bool editable, bool deletable)
            : this(type, text, imageIndex, editable, deletable,"")
        {
        }

        public VariableTreeNode(string type, string text, int imageIndex, bool editable, bool deletable,string dataTypeName)
            : base(text, imageIndex, imageIndex)
        {
            this.classTypeName = type;
            Editable = editable;
            Deletable = deletable;
            DataTypeName = dataTypeName;
        }

        public override object Clone()
        {
            return new VariableTreeNode(ClassTypeName, Text, ImageIndex, Editable, Deletable,DataTypeName);
        }
    }
}