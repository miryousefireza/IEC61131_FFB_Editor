using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using DXS.PCE.Main.Dialog;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.ControlLibrary.XmlTreeView;
using System.Collections;
using DXS.PCE.DataTypes;
using DXS.PCE.ProjectExplorer;

namespace DXS.PCE.ControlLibrary.ImportFFB
{
    public partial class ImportFFBForm : Form
    {
        private DXS.PCE.ControlLibrary.XmlTreeView.XmlTreeNode node;
        private ExternalUnit externalUnit;
        private string outputDirectory;
        
        public ImportFFBForm(DXS.PCE.ControlLibrary.XmlTreeView.XmlTreeNode xmlNode)
        {
            InitializeComponent();
            this.node = xmlNode;
            TreeNode node = this.varTreeView.Nodes[0];
            externalUnit = null;
            outputDirectory = string.Empty;
        }

        private bool CheckZipFile()
        {
            if (!File.Exists(FFBPath.Text))
            {
                //TODO: add name error checking!!!!!!
                return false;
            }

            return true;
        }

        //open file 
        private void button1_Click(object sender, EventArgs e)
        {
            outputDirectory = string.Empty;
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.CheckFileExists = true;
            //openFile.Container = this.Parent;
            openFile.Filter = "zipped file|*.zip";
            openFile.InitialDirectory = DXS.PCE.Main.Migrate.MainManager.InitDirectory;
            openFile.Multiselect = false;
            openFile.Title = "Select file...";
            openFile.ShowDialog();
            FFBPath.Text = openFile.FileName;
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            //TODO: !!!!!important: adding file removal!!!!
            UndoOperation();
            this.Close();
        }

        private void Import_Click(object sender, EventArgs e)
        {
            string headerFileAddress = string.Empty;
            string ffbName;
            FfbImportUtil util = new FfbImportUtil();
      
                //creating new External unit
                try
                {
                    if (CheckZipFile())
                    {
                        ffbName = Path.GetFileName(FFBPath.Text).Substring(0, Path.GetFileName(FFBPath.Text).IndexOf('.'));
                        if (!util.UnzipDirectory(FFBPath.Text))
                        {
                            DialogManager.ShowError("error in unzipping file");
                            return;
                        }
                        outputDirectory = util.ManageFilesForPCE(ffbName);


                        DXS.PCE.ControlLibrary.XmlTreeView.XmlTreeView treeView = (DXS.PCE.ControlLibrary.XmlTreeView.XmlTreeView)node.TreeView;


                        externalUnit = node.Tag as ExternalUnit;

                        externalUnit.NodeName = ffbName + "_Sim";
                        externalUnit.Pou.Name = ffbName+"_Sim";

                        PopulateTree(util.VariableReader(Path.Combine(outputDirectory, ffbName + "_Sim.h")));
                        this.groupBox2.Enabled = true;
                        this.Finalize.Enabled = true;
                    }
                    else
                        DialogManager.ShowInfo("File does not exists");
                }
                catch (Exception ex)
                {
                    DialogManager.ShowError("Unable to import the function block \r\n" + ex.Message);
                    UndoOperation();
                    return;
                }
            
        }
        
        public void UndoOperation()
        {
            //hazf az tree
            //hazfe file ha
        }
        
        private void PopulateTree(Hashtable variables)
        {

            ArrayList local = (ArrayList)variables["Locals"];
            ArrayList input = (ArrayList)variables["Inputs"];
            ArrayList output = (ArrayList)variables["Outputs"];
            try
            {
                varTreeView.Nodes[0].Nodes.Clear();
                
                if (input != null && input.Count > 0)
                {
                    varTreeView.Nodes[0].Nodes.Add("Input", "Input");
                    foreach (string var in input)
                        if (!var.Contains("Param_Array")) //to temporary omit arrays
                            varTreeView.Nodes[0].Nodes["Input"].Nodes.Add(var);
                }

                if (output != null && output.Count > 0)
                {
                    varTreeView.Nodes[0].Nodes.Add("Output", "Output");
                    foreach (string var in output)
                        if (!var.Contains("Param_Array")) //to temporary omit arrays
                            varTreeView.Nodes[0].Nodes["Output"].Nodes.Add(var);
                }

                if (local != null && local.Count > 0)
                {
                    varTreeView.Nodes[0].Nodes.Add("Local", "Local");
                    if (local.Count > 7)
                        for (int counter = 7; counter < local.Count; counter++)
                            if (!((string)local[counter]).Contains("Param_Array")) //to temporary omit arrays
                                varTreeView.Nodes[0].Nodes["Local"].Nodes.Add((string)local[counter]);
                }
            }
            catch (Exception www)
            { }
        }
        /// <summary>
        /// reading variables from the tree and adding them to the Pou
        /// </summary>
        private void Finalize_Click(object sender, EventArgs e)
        {
            ArrayList locals = new ArrayList();
            ArrayList inputs = new ArrayList();
            ArrayList outputs = new ArrayList();

            try
            {
            foreach (TreeNode node in varTreeView.Nodes[0].Nodes["Local"].Nodes)
                if (node.Checked)
                    externalUnit.Pou.VariableManager.LocalVars.AddVariable(node.Text.Split(' ')[1],node.Text.Split(' ')[0]);
            foreach (TreeNode node in varTreeView.Nodes[0].Nodes["Input"].Nodes)
                if (node.Checked)
                    externalUnit.Pou.VariableManager.InputVars.AddVariable(node.Text.Split(' ')[1],node.Text.Split(' ')[0]);
            foreach (TreeNode node in varTreeView.Nodes[0].Nodes["Output"].Nodes)
                if (node.Checked)
                    externalUnit.Pou.VariableManager.OutputVars.AddVariable(node.Text.Split(' ')[1],node.Text.Split(' ')[0]);
            
            }
            catch
            {}

            Main.Migrate.MainManager.WriteInfo("Importing new block was successful");
            this.Close();
        }
        
        private void varTreeView_AfterCheck(object sender, TreeViewEventArgs e)
        {
            foreach (TreeNode node in e.Node.Nodes)
                node.Checked = e.Node.Checked;
        }
    }
}
