using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;
using DXS.PCE.Naming.Tools;

namespace DXS.PCE.Naming
{
    public class ProjectTreeNameManager: NameManagerBase
    {
        private readonly ManagedNameList nodeNames;

        public ProjectTreeNameManager()
        {
            nodeNames = new ManagedNameList(1, StructureType.TreeNode);
        }

        public override object GetElement(string elemName)
        {
            return nodeNames[elemName];
        }

        public override string GetNewName(NamingElementType type, string baseName, List<string> externalList)
        {
            if (type == NamingElementType.TreeNode)
                return nodeNames.GetNextAvailableNewName(baseName, externalList, true);
            return null;
        }

        public override bool AddElement(object element)
        {
            try
            {
                if (element is XmlTreeNode)
                {
                    var theNode = ((XmlTreeNode) element);
                    if(!theNode.Text.Equals("nothing", StringComparison.InvariantCultureIgnoreCase))
                    {
                        var key = theNode.Text.Split(new[] { '.' })[0];
                        return nodeNames.Add(key, element);
                    }
                }
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }
            return false;
        }

        public override bool RemoveElement(object element)
        {
            if (element is XmlTreeNode)
                return nodeNames.Remove(((XmlTreeNode)element).Text);
            return false;
        }

        public override bool RenameElement(NamingElementType type, string oldName, string newName, object value)
        {
            if (type != NamingElementType.TreeNode)
                return false;

            return nodeNames.Rename(oldName, newName,value);
        }

        public override bool ElementNameExists(NamingElementType type, string name, object bypassElement)
        {
            if(string.IsNullOrEmpty(name))
                return false;
            name = name.Split(new[] {'.'})[0];
            var available = nodeNames.IsAvailable(name);
            return bypassElement == null ? !available : !available && !bypassElement.Equals(nodeNames[name]);
        }

        public bool ElementNameExists(string name, TreeNode parent)
        {
            if (string.IsNullOrEmpty(name))
                return false;
            name = name.Split(new[] { '.' })[0];
            var found = GetElement(name);
            if (found == null)
                return false;
            var node = ((TreeNode) found);
            return node.Parent != null && node.Parent.Equals(parent);
        }

        public override void ClearAll()
        {
            try
            {
                if (MainManager.LogOnClose)
                {
                    MainManager.WriteInfo("Starting ProjectTreeNameManager.ClearAll: ");
                    MainManager.WriteInfo("\tnodeNames.Names.Count: " + nodeNames.Names.Count);
                }
                nodeNames.Clear();
                if (MainManager.LogOnClose)
                {
                    MainManager.WriteInfo("\tnodeNames.Names.Count: " + nodeNames.Names.Count);
                    MainManager.WriteInfo("ProjectTreeNameManager.ClearAll Done: ");
                    if (nodeNames.Names.Count != 0)
                        DialogManager.ShowError(
                            string.Format(
                                "ERROR: nodeNames.Names.Count={0}", nodeNames.Names.Count),
                            "Error on Clear project");
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public List<string> NodeNamesList
        {
            get 
            {
                return nodeNames.NamesList;
            }
        }
    }
}
