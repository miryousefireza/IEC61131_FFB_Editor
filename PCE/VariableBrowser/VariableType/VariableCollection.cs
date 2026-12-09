using System;
using System.Windows.Forms;

namespace DXS.PCE.VariableBrowser.VariableType
{
    public abstract class VariableCollection : VariableTreeNodeType
    {
        protected VariableCollection(VariableTree variableTree, VariableTreeNode node, object extraObject)
            : base(variableTree, node, extraObject)
        {
        }

        public override ContextMenuStrip GetContextMenuStrip()
        {
            var contextMenuStrip = base.GetContextMenuStrip();
            

            var addMenuItem = new ToolStripMenuItem("Add");
            addMenuItem.Click += GetMenuItemListener();
            contextMenuStrip.Items.Add(addMenuItem);

            var pasteMenuItem = new ToolStripMenuItem("Paste");
            pasteMenuItem.Click += variableTree.PasteVariable;
            contextMenuStrip.Items.Add(pasteMenuItem);
            pasteMenuItem.Visible = variableTree.HasPasteElements;

            return contextMenuStrip;
        }

        protected abstract EventHandler GetMenuItemListener();
    }
}