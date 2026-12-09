using System;
using System.Collections;
using System.Collections.Generic;
using System.Windows.Forms;
using DXS.PCE.DataTypes;
using DXS.PCE.Main;
using DXS.PCE.ProjectExplorer.ExcelImportExport;

namespace DXS.PCE.ControlLibrary.CommonForms
{
    public partial class ExcelExportParameterSelectionFrom : Form
    {
        private static readonly Hashtable selectedVarNames = new Hashtable();

        private static ExcelExportParameterSelectionFrom instance;
        private static PouBase relatedPou;
        private static string filePath;

        private ExcelExportParameterSelectionFrom(PouBase pou)
        {
            InitializeComponent();
            relatedPou = pou;
            filePath = DXS.PCE.Main.Configs.ResourcesPath + "\\ExportData.xml";
        }

        public static ExcelExportParameterSelectionFrom GetInstance(PouBase pou)
        {
            if (instance == null)
                instance = new ExcelExportParameterSelectionFrom(pou);
            else
            {
                relatedPou = pou;
                filePath = DXS.PCE.Main.Configs.ResourcesPath + "\\ExportData.xml";
            }

            selectedVarNames.Clear();
            return instance;
        }

        public void ShowForm()
        {
            ExportSelectionForm_Load(null, null);
            ShowDialog();
        }

        private void okBut_Click(object sender, EventArgs e)
        {
            WriteExportVars();
            Dispose();
        }

        private static void WriteExportVars()
        {
            var tool = new VarToXmlTool(relatedPou.Name, selectedVarNames, filePath);
            tool.WriteExportVars();
        }

        private void cancelBut_Click(object sender, EventArgs e)
        {
            Dispose();
        }

        private void varTreeView_AfterCheck(object sender, TreeViewEventArgs e)
        {
            TreeNode node = e.Node;
            string nodeTag = (node.Parent == null) ? "" : node.Tag.ToString();
            if (node.Nodes.Count == 0)
            {
                string[] path = nodeTag.Split('.');
                if (path.Length >= 2)
                {
                    var relatedList = ((List<string>) selectedVarNames[path[0]]);
                    if (!relatedList.Contains(nodeTag) && node.Checked)
                        relatedList.Add(nodeTag);
                    else if (!node.Checked)
                        relatedList.Remove(nodeTag);
                }
            }
            else
            {
                foreach (TreeNode child in node.Nodes)
                    child.Checked = node.Checked;
            }
            varTreeView.Refresh();
        }

        private void ExportSelectionForm_Load(object sender, EventArgs e)
        {
            varTreeView.Nodes[0].Nodes.Clear();
            TreeNode inputNode = varTreeView.Nodes[0].Nodes.Add("Input");
            inputNode.Tag = "input";
            AddNodeFrom(inputNode, relatedPou.VariableManager.InputVars);
            TreeNode outputNode = varTreeView.Nodes[0].Nodes.Add("Output");
            outputNode.Tag = "output";
            AddNodeFrom(outputNode, relatedPou.VariableManager.OutputVars);
            TreeNode inoutNode = varTreeView.Nodes[0].Nodes.Add("Inout");
            inoutNode.Tag = "inout";
            AddNodeFrom(inoutNode, relatedPou.VariableManager.InOutVars);
            TreeNode localNode = varTreeView.Nodes[0].Nodes.Add("Local");
            localNode.Tag = "local";
            AddNodeFrom(localNode, relatedPou.VariableManager.LocalVars);
            if (!selectedVarNames.ContainsKey(inputNode.Tag))
                selectedVarNames.Add(inputNode.Tag, new List<string>());
            else
                selectedVarNames[inputNode.Tag] = new List<string>();

            if (!selectedVarNames.ContainsKey(outputNode.Tag))
                selectedVarNames.Add(outputNode.Tag, new List<string>());
            else
                selectedVarNames[outputNode.Tag] = new List<string>();

            if (!selectedVarNames.ContainsKey(inoutNode.Tag))
                selectedVarNames.Add(inoutNode.Tag, new List<string>());
            else
                selectedVarNames[inoutNode.Tag] = new List<string>();

            if (!selectedVarNames.ContainsKey(localNode.Tag))
                selectedVarNames.Add(localNode.Tag, new List<string>());
            else
                selectedVarNames[localNode.Tag] = new List<string>();
            new VarToXmlTool(relatedPou.Name, filePath).ReloadChecks(varTreeView.Nodes[0]);
            varTreeView.Nodes[0].ExpandAll();
            varTreeView.Nodes[0].EnsureVisible();
        }

        private static void AddNodeFrom(TreeNode destNode, VarCollection dataSource)
        {
            if (dataSource.Count == 0)
                destNode.Remove();
            if (dataSource.Count == 1 && dataSource.MultiVar != null)
            {
                for (int i = 1; i <= dataSource.MultiVar.Multiplicity; i++)
                {
                    foreach (VariableBase var in dataSource)
                    {
                        var name = dataSource.PureMultiVarName + i;
                        AddNodeFrom(destNode, var, name);
                    }
                }
            }

            else
                foreach (VariableBase var in dataSource)
                {
                    AddNodeFrom(destNode, var, var.Name);
                }
        }

        private static void AddNodeFrom(TreeNode destNode, VariableBase var, string name)
        {
            var childNode = new TreeNode {Tag = destNode.Tag + "." + name, Text = name};
            destNode.Nodes.Add(childNode);
            if (var.Type.SourceDT.BaseType is Struct)
            {
                var fields = var.Type.SourceDT.BaseType as Struct;
                foreach (VariableBase field in fields.Fields)
                {
                    var grandChildNode = new TreeNode
                                             {
                                                 Tag = (destNode.Tag + "." + name + "." + field.Name),
                                                 Text = field.Name
                                             };
                    childNode.Nodes.Add(grandChildNode);
                }
            }
        }
    }
}