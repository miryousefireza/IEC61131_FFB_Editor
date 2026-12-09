using System.Collections;

namespace DXS.PCE.ControlLibrary.XmlTreeView
{
    public class XmlTreeNodeType
    {
        private readonly string name;
        private readonly Hashtable childTypes = new Hashtable();
        private string icon;
        private string delete;
        private string save;
        private string rename;
        private string className;
        private string onDelete;

        public XmlTreeNodeType(string name)
        {
            this.name = name;
        }

        public string Name
        {
            get { return name; }
        }

        public Hashtable ChildTypes
        {
            get { return childTypes; }
        }

        public string Icon
        {
            set { icon = value; }
            get { return icon; }
        }

        public string Delete
        {
            set { delete = value; }
        }

        public string Save
        {
            set { save = value; }
        }

        public string Rename
        {
            set { rename = value; }
        }

        public string ClassName
        {
            get { return className; }
            set { className = value; }
        }

        public string OnDelete
        {
            set { onDelete = value == "" ? "NotDefined" : value; }
        }

        public bool DeleteAllowed()
        {
            return delete == "enable";
        }

        public bool SaveAllowed()
        {
            return !(save == "disable");
        }

        public bool RenameAllowed()
        {
            return !(rename == "disable");
        }

        public bool PropagateOnDelete()
        {
            return onDelete == "propagate";
        }

        public override string ToString()
        {
            return "XmlTreeNodeType:" + name;
        }
    }
}
