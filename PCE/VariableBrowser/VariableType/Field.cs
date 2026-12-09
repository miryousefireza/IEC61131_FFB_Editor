using System;
using System.Windows.Forms;
using DXS.PCE.DataTypes;

namespace DXS.PCE.VariableBrowser.VariableType
{
    public class Field : SingleVariable
    {
        private StructValueItem StructValueItem { get; set; }
        public Field(VariableTree variableTree, VariableTreeNode node, object extraObject) : base(variableTree, node, extraObject)
        {
            if (extraObject is StructValueItem)
                StructValueItem = extraObject as StructValueItem;
        }

        protected override string GetVariablePrefix()
        {
            return "Field";
        }

        protected override VariableClass GetVariableClass()
        {
            return VariableClass.Field;
        }

        protected override VarCollection GetVariableCollection()
        {
            if(node != null && node.Parent != null)
                return ((SingleVariable)node.Parent.Tag).Variable.VarCollection;
            return null;
        }

        public override ContextMenuStrip GetContextMenuStrip()
        {
            var contextMenuStrip = new ContextMenuStrip();
            var findMenuItem = new ToolStripMenuItem("Find Usage");
            findMenuItem.Click += variableTree.VariableFindUsage;
            contextMenuStrip.Items.Add(findMenuItem);
            return contextMenuStrip;
        }

        public override object GetPropertyObject()
        {
            return StructValueItem;
        }
    }

    public class FieldTag
    {
        public string FieldData { get; set; }
        public VariableTreeNodeType ParentNodeType { get; set; }
        public Field Field 
        {
            get { return ParentNodeType as Field; } 
        }
    
        public FieldTag(string fieldData, VariableTreeNodeType parentNodeType)
        {
            FieldData = fieldData;
            ParentNodeType = parentNodeType;
        }
    }
}
