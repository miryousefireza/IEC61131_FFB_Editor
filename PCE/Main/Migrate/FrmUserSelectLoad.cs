using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Properties;

namespace DXS.PCE.Main.Migrate
{
    public partial class FrmUserSelectLoad : Form
    {
        private TreeNode _selectedChangeCheck; 

        private readonly List<string> _skipNodeNames = new List<string>();

        public List<string> SkipNodeNames
        {
            get { return _skipNodeNames; }
        }

        private readonly List<string> _skipSchedules = new List<string>();

        public List<string> SkipSchedules
        {
            get { return _skipSchedules; }
        }

        public int TotalNodesCount { get; set; }

        public int TotalZoneCount { get; set; }


        public FrmUserSelectLoad()
        {
            InitializeComponent();
        }

        public void FillTreeViewLoadList()
        {
            try
            {
                var node = XmlTreeView.Instance.Nodes[0] as TreeNode;
                foreach (TreeNode treeNode in node.Nodes)
                {
                    if (treeNode.Text == "Control Strategies" || treeNode.Text == "Schedules")
                    {
                        var cloneNode = CopyTreeNode(treeNode);
                        treeViewLoadList.Nodes.Add(cloneNode);
                        cloneNode.Expand();

                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void FillTreeViewLoadZone(XmlNode nodes)
        {
            try
            {
                TotalZoneCount = 0;
                var zoneType = Resources.PCE_ProjectExplorer_NodeTypes_Zone;
                foreach (XmlElement treeNode in nodes.ChildNodes[0])
                {
                    var caption = treeNode.GetAttribute("caption");
                    if (caption == "Control Strategies" || caption == "Schedules")
                    {
                        foreach (XmlElement child in treeNode.ChildNodes)
                        {
                            var childCaption = child.GetAttribute("caption");
                            var type = child.GetAttribute("type");
                            if (type == zoneType)
                            {
                                TotalZoneCount++;
                                var zone = treeViewLoadList.Nodes.Add(childCaption);
                                var dependentDevices = child.GetAttribute("DependentDevices").Split('@');
                                foreach (var dependentDevice in dependentDevices)
                                {
                                    var dep = zone.Nodes.Add(dependentDevice);                                    
                                }
                            }    
                        }
                        
                    }                  
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }

        public void FillTreeViewLoadList(XmlNode nodes)
        {
            try
            {
                TotalNodesCount = 0;
                foreach (XmlElement treeNode in nodes.ChildNodes[0])
                {
                    var caption = treeNode.GetAttribute("caption");
                    if (caption == "Control Strategies" || caption == "Schedules")
                    {
                        var cloneNode = CopyTreeNode(treeNode);
                        treeViewLoadList.Nodes.Add(cloneNode);
                        cloneNode.Expand();

                    }
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }


        private TreeNode CopyTreeNode(TreeNode treeNode)
        {
            TreeNode res = new TreeNode(treeNode.Text);
            res.Checked = true;
            TotalNodesCount++;
            foreach (TreeNode node in treeNode.Nodes)
            {
                var tempRes = CopyTreeNode(node);
                res.Nodes.Add(tempRes);
            }
            return res;
        }

        private TreeNode CopyTreeNode(XmlElement treeNode)
        {
            TotalNodesCount++;
            var caption = treeNode.GetAttribute("caption");
            TreeNode res = new TreeNode(caption);
            res.Checked = true;
            foreach (XmlElement node in treeNode.ChildNodes)
            {
                var tempRes = CopyTreeNode(node);
                res.Nodes.Add(tempRes);
            }
            return res;
        }

        private void SetCheckBox(TreeNode treeNode)
        {
            treeNode.Checked = true;
            foreach (TreeNode node in treeNode.Nodes)
                SetCheckBox(node);
        }

        private void FillSkipZones(TreeNode treeNode)
        {
            if (!treeNode.Checked)
                SkipNodeNames.Add(treeNode.FullPath);
            if (!treeNode.Checked)
            {
                foreach (TreeNode node in treeNode.Nodes)
                {
                    SkipSchedules.Add(node.Text);
                }
            }
        }

        private void FillSkipNames(TreeNode treeNode)
        {
            if(!treeNode.Checked)
                SkipNodeNames.Add(treeNode.FullPath);
            foreach (TreeNode node in treeNode.Nodes)
                FillSkipNames(node);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                var mustCheckedNodes = GetMustCheckNodes();
                if(mustCheckedNodes.Count> 0)
                {
                    var zones = new List<string>();
                    foreach (TreeNode mustCheckedNode in mustCheckedNodes)
                    {
                        zones.Add(mustCheckedNode.Text);
                    }
                    var msg = string.Format(
                        "Zone(s) '{0}' are dependent to your selected zone(s). Do you want system select them automatically?", string.Join(", ", zones));
                    if (DialogManager.ShowQuestion(msg, "Dependent Devices in Zones") == DialogResult.Yes)
                    {
                        foreach (TreeNode mustCheckedNode in mustCheckedNodes)
                            mustCheckedNode.Checked = true;
                    }
                    return;
                }
                SkipNodeNames.Clear();
                SkipSchedules.Clear();
                foreach (TreeNode treeNode in treeViewLoadList.Nodes)
                {
                    FillSkipZones(treeNode);
                }
               
                Close();
            }
            catch (Exception exception)
            {
                MainManager.WriteError(exception);
            }
        }

        private List<TreeNode> GetMustCheckNodes()
        {
            //key is deviceFarineType Tag,
            var checkedNodes = new Dictionary<string, List<TreeNode>>();
            var unCheckedNodes = new Dictionary<string, List<TreeNode>>();
            var res = new List<TreeNode>();
            foreach (TreeNode node in treeViewLoadList.Nodes)
            {
                if(node.Checked)
                {
                    foreach (TreeNode child in node.Nodes)
                    {
                        if(!checkedNodes.ContainsKey(child.Text))
                            checkedNodes.Add(child.Text, new List<TreeNode>());
                        checkedNodes[child.Text].Add(node);
                    }
                }
                else
                {
                    foreach (TreeNode child in node.Nodes)
                    {
                        if (!unCheckedNodes.ContainsKey(child.Text))
                            unCheckedNodes.Add(child.Text, new List<TreeNode>());
                        unCheckedNodes[child.Text].Add(node);
                    }
                }
            }
            foreach (var checkedNode in checkedNodes)
            {
                if(unCheckedNodes.ContainsKey(checkedNode.Key))
                    res.AddRange(unCheckedNodes[checkedNode.Key]);
            }
            return res;
        }


        private void treeViewLoadList_AfterCheck(object sender, TreeViewEventArgs e)
        {            
            if (_selectedChangeCheck == null)
            {
                _selectedChangeCheck = e.Node;
                ChangeTreeNodeCheck(e.Node, e.Node.Checked);
                _selectedChangeCheck = null;
            }
        }

        private void ChangeTreeNodeCheck(TreeNode treeNode, bool isCheck)
        {
            treeNode.Checked = isCheck;
            foreach (TreeNode node in treeNode.Nodes)
                ChangeTreeNodeCheck(node, isCheck);
        }

        private void treeViewLoadList_BeforeCheck(object sender, TreeViewCancelEventArgs e)
        {
            if (e.Node.Parent != null && !e.Node.Checked)
            {
                if (!e.Node.Parent.Checked)
                    e.Cancel = true;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            MainManager.ShouldCancelLoad = true;
           // MainManager.DoCancelLoad();
        }

        
    }
}
