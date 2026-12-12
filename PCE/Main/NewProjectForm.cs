using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using DXS.PCE.DataTypes;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Naming.Tools;

namespace DXS.PCE.Main
{
    /// <summary>
    /// 
    /// </summary>
    public class NewProjectForm : Form
    {
        private Button btnBrowser;
        private Button btnCancel;
        private Button btnOk;
        private CheckBox chkBoxLargeIcon;
        private IContainer components;
        private bool editStarted = false;
        private FolderBrowserDialog folderBrowserDialog1;
        private GroupBox grProjectType;
        private ImageList imageListLarge;
        private ImageList imageListSmall;
        private Label lblProjectDirectory;
        private Label lblProjectName;
        private ListView lstProjectType;
        private string newProjectName;
        private string newProjectParentDirectory = "";
        private string pageNameSelected = "";
        private TextBox txtProjectDirectory;
        private TextBox txtProjectName;

        public NewProjectForm()
        {
            //
            // Required for Windows Form Designer support
            //
            InitializeComponent();
            ConfigurePouTypeIcons();
        }

        public ProjectType SelectedProjectType { get; set; }

        /// <summary>
        /// Tree node type of the first POU created with a new project.
        /// </summary>
        public string SelectedPouType { get; private set; }
        /// <summary>
        /// Gets or sets page name.
        /// </summary>
        public string NewProjectName
        {
            get { return newProjectName; }
            set
            {
                    newProjectName = value;
                    if (txtProjectName != null)
                        txtProjectName.Text = value;
            }
        }

        /// <summary>
        /// Gets or sets file path of project.
        /// </summary>
        public string NewProjectParentDirectory
        {
            get
            {
                if (newProjectParentDirectory == "" ||
                    newProjectParentDirectory.Length == 0 ||
                    newProjectParentDirectory.Substring(newProjectParentDirectory.Length - 1) == @"\")
                    return newProjectParentDirectory;
                else return newProjectParentDirectory + @"\";
            }
            set
            {
                newProjectParentDirectory = value;
                if (txtProjectDirectory != null)
                    txtProjectDirectory.Text = value;
            }
        }

        public string NewProjectFullPath
        {
            get
            {
                string result = NewProjectParentDirectory + NewProjectName;
                if (result == "" || result.Substring(result.Length - 1, 1) == @"\")
                    return result;
                result = result + @"\";
                return result;
            }
        }

        public string NewProjectFileName
        {
            get { return NewProjectName + Types.ProjectFileExtension; }
        }

        public string NewProjectFullFileName
        {
            get { return NewProjectFullPath + NewProjectFileName; }
        }

        /// <summary>
        /// Gets page name that it is selected.
        /// </summary>
        public string PageNameSelected
        {
            get { return pageNameSelected; }

            set { pageNameSelected = value; }
        }

        //public BlockStandardTypeEnum StandardType
        //{
        //    get
        //    {
        //        if (PageNameSelected.ToUpper() == "IEC 1131")
        //            return BlockStandardTypeEnum.Standard1131;
        //        else if (PageNameSelected.ToUpper() == "IEC 1499")
        //            return BlockStandardTypeEnum.Standard1499;
        //        else
        //            return BlockStandardTypeEnum.StandardFF;
        //    }
        //}

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }


        public bool NewProject(string pDefDirectory)
        {
            newProjectParentDirectory = pDefDirectory;
            SelectedProjectType = ProjectType.Library;
            SelectedPouType = "SFC-unit";
            grProjectType.Visible = true;

            txtProjectDirectory.Text = newProjectParentDirectory;

            string newProjectName = Project.Project.GetNewProjectName(NewProjectParentDirectory,SelectedProjectType);

            lstProjectType.Items[0].Selected = true;
            lstProjectType.MultiSelect = false;
            txtProjectName.Text = newProjectName;
            editStarted = true;

            if (ShowDialog() == DialogResult.OK)
            {
                var path = System.IO.Path.GetDirectoryName(NewProjectFullPath);

                if (path.Contains(" ") ||
                           path.Contains(".") ||
                           path.Contains("(") || path.Contains(")"))
                {
                    var genError = "Project Name contains invalid character: ['(' , ') ','  ',' , '.' ] , Please remove invalid character(s)  from the project path and try again";
                    MessageBox.Show(genError);
                    return false;
                }


               Directory.CreateDirectory(NewProjectFullPath);

                //copy dtd to project directory

                return true;
            }
            return false;
        }

        private void ConfigurePouTypeIcons()
        {
            imageListLarge.Images.Clear();
            imageListLarge.ImageSize = new Size(56, 56);
            imageListLarge.ColorDepth = ColorDepth.Depth32Bit;
            imageListLarge.TransparentColor = Color.Transparent;
            imageListLarge.Images.Add("SFC", CreatePouIcon("SFC", Color.FromArgb(36, 132, 190)));
            imageListLarge.Images.Add("FBD", CreatePouIcon("FBD", Color.FromArgb(39, 154, 112)));
            imageListLarge.Images.Add("ST", CreatePouIcon("ST", Color.FromArgb(132, 92, 177)));
            imageListLarge.Images.Add("Ladder", CreatePouIcon("Ladder", Color.FromArgb(213, 139, 43)));
            lstProjectType.LargeImageList = imageListLarge;
            lstProjectType.SmallImageList = null;
            lstProjectType.View = View.LargeIcon;
            lstProjectType.Alignment = ListViewAlignment.Left;
            lstProjectType.LabelWrap = true;
        }

        private static Bitmap CreatePouIcon(string type, Color accent)
        {
            var bitmap = new Bitmap(56, 56);
            using (Graphics graphics = Graphics.FromImage(bitmap))
            using (var background = new SolidBrush(Color.White))
            using (var accentBrush = new SolidBrush(accent))
            using (var linePen = new Pen(accent, 3f))
            using (var whitePen = new Pen(Color.White, 2.5f))
            using (var textFont = new Font("Segoe UI", 9f, FontStyle.Bold, GraphicsUnit.Pixel))
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                graphics.Clear(Color.Transparent);
                using (var path = new GraphicsPath())
                {
                    path.AddArc(2, 2, 12, 12, 180, 90); path.AddArc(42, 2, 12, 12, 270, 90);
                    path.AddArc(42, 42, 12, 12, 0, 90); path.AddArc(2, 42, 12, 12, 90, 90); path.CloseFigure();
                    graphics.FillPath(background, path);
                }
                using (var path = new GraphicsPath())
                {
                    path.AddArc(5, 5, 12, 12, 180, 90); path.AddArc(39, 5, 12, 12, 270, 90);
                    path.AddArc(39, 39, 12, 12, 0, 90); path.AddArc(5, 39, 12, 12, 90, 90); path.CloseFigure();
                    graphics.FillPath(accentBrush, path);
                }

                if (type == "SFC")
                {
                    graphics.DrawLine(whitePen, 28, 12, 28, 44);
                    graphics.DrawRectangle(whitePen, 18, 10, 20, 9);
                    graphics.DrawRectangle(whitePen, 18, 23, 20, 9);
                    graphics.DrawEllipse(whitePen, 22, 38, 12, 8);
                }
                else if (type == "FBD")
                {
                    graphics.DrawRectangle(whitePen, 9, 17, 18, 22);
                    graphics.DrawRectangle(whitePen, 31, 17, 16, 22);
                    graphics.DrawLine(whitePen, 4, 22, 9, 22);
                    graphics.DrawLine(whitePen, 4, 34, 9, 34);
                    graphics.DrawLine(whitePen, 27, 28, 31, 28);
                    graphics.DrawLine(whitePen, 47, 28, 52, 28);
                }
                else if (type == "ST")
                {
                    graphics.DrawString("{ }", textFont, Brushes.White, new PointF(10, 17));
                    graphics.DrawLine(whitePen, 13, 39, 43, 39);
                }
                else
                {
                    graphics.DrawLine(whitePen, 12, 11, 12, 45);
                    graphics.DrawLine(whitePen, 44, 11, 44, 45);
                    for (int y = 16; y <= 40; y += 12)
                    {
                        graphics.DrawLine(whitePen, 12, y, 44, y);
                        graphics.FillEllipse(background, 24, y - 3, 6, 6);
                    }
                }
            }
            return bitmap;
        }

        private void NewProjectForm_Load(object sender, EventArgs e)
        {
        }

        private void btnOk_Click(object sender, EventArgs e)
        {
            if (!Directory.Exists(NewProjectParentDirectory))
            {
                DialogManager.ShowError("Path \"" + NewProjectParentDirectory + "\" is not valid");
                DialogResult = DialogResult.None;
                return;
            }
            if (Directory.Exists(NewProjectFullPath))
            {
                DialogManager.ShowError("Directory \"" + NewProjectFullPath + "\" already exists");
                DialogResult = DialogResult.None;
                return;
            }
            if (File.Exists(NewProjectFullFileName))
            {
                DialogManager.ShowError("Project \"" + NewProjectFullFileName + "\" already exists");
                DialogResult = DialogResult.None;
                return;
            }
            string additionalInfo="";
            if (!NameValidityChecker.IsValidUnreservedName(NewProjectName, null, StructureType.General,out additionalInfo))
            {
                DialogManager.ShowError("Selected Project Name is not valid, please select another!");
                DialogResult = DialogResult.None;
                return;
            }
            if (string.IsNullOrEmpty(SelectedPouType) && lstProjectType.SelectedItems.Count > 0)
                SelectedPouType = lstProjectType.SelectedItems[0].Tag as string;
            if (string.IsNullOrEmpty(SelectedPouType))
            {
                DialogManager.ShowError("Please select the initial POU type.");
                DialogResult = DialogResult.None;
                return;
            }
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        public string ProjectTypeString
        {
            get
            {
                return SelectedProjectType.ToString();
            }
        }
        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstProjectType.SelectedItems != null && lstProjectType.SelectedItems.Count > 0)
            {
                btnOk.Enabled = true;
                SelectedPouType = lstProjectType.SelectedItems[0].Tag as string;
                SelectedProjectType = ProjectType.Library;
                txtProjectName.Text = Project.Project.GetNewProjectName(txtProjectDirectory.Text, SelectedProjectType);
               
            }
            else
                btnOk.Enabled = false;
        }

        //private void txtName_TextChanged(object sender, EventArgs e)
        //{
        //    PageName = txtName.Text;
        //    if ( txtName.Text == "")
        //        btnOk.Enabled = false;
        //    else 
        //        btnOk.Enabled = true;
        //}

        private void txtProjectName_TextChanged(object sender, EventArgs e)
        {
            //   UpdateBtnOkEnabled();
            NewProjectName = txtProjectName.Text;
        }

        private void txtProjectDirectory_TextChanged(object sender, EventArgs e)
        {
            NewProjectParentDirectory = txtProjectDirectory.Text;
        }

        private void btnBrowser_Click_1(object sender, EventArgs e)
        {
            folderBrowserDialog1.SelectedPath = NewProjectParentDirectory;
            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK
                /*&&
                (!Directory.Exists(folderBrowserDialog1.SelectedPath))*/)
            {
                newProjectParentDirectory = folderBrowserDialog1.SelectedPath;
                txtProjectDirectory.Text = newProjectParentDirectory;
            }
        }

        private void txtProjectDirectory_Leave(object sender, EventArgs e)
        {
            UpdateBtnOkEnabled();
        }

        private void UpdateBtnOkEnabled()
        {
            if (!editStarted)
                return;
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NewProjectForm));
            System.Windows.Forms.ListViewItem listViewItem1 = new System.Windows.Forms.ListViewItem("SFC");
            System.Windows.Forms.ListViewItem listViewItem2 = new System.Windows.Forms.ListViewItem("FBD");
            System.Windows.Forms.ListViewItem listViewItem3 = new System.Windows.Forms.ListViewItem("ST");
            System.Windows.Forms.ListViewItem listViewItem4 = new System.Windows.Forms.ListViewItem("Ladder");
            listViewItem1.Tag = "SFC-unit"; listViewItem1.ImageKey = "SFC";
            listViewItem2.Tag = "FBD-unit"; listViewItem2.ImageKey = "FBD";
            listViewItem3.Tag = "ST-unit"; listViewItem3.ImageKey = "ST";
            listViewItem4.Tag = "Ladder-unit"; listViewItem4.ImageKey = "Ladder";
            this.imageListLarge = new System.Windows.Forms.ImageList(this.components);
            this.imageListSmall = new System.Windows.Forms.ImageList(this.components);
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.grProjectType = new System.Windows.Forms.GroupBox();
            this.lblProjectName = new System.Windows.Forms.Label();
            this.txtProjectName = new System.Windows.Forms.TextBox();
            this.txtProjectDirectory = new System.Windows.Forms.TextBox();
            this.btnBrowser = new System.Windows.Forms.Button();
            this.lblProjectDirectory = new System.Windows.Forms.Label();
            this.chkBoxLargeIcon = new System.Windows.Forms.CheckBox();
            this.lstProjectType = new System.Windows.Forms.ListView();
            this.grProjectType.SuspendLayout();
            this.SuspendLayout();
            // 
            // imageListLarge
            // 
            this.imageListLarge.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageListLarge.ImageStream")));
            this.imageListLarge.TransparentColor = System.Drawing.Color.Transparent;
            this.imageListLarge.Images.SetKeyName(0, "");
            this.imageListLarge.Images.SetKeyName(1, "");
            this.imageListLarge.Images.SetKeyName(2, "");
            this.imageListLarge.Images.SetKeyName(3, "");
            this.imageListLarge.Images.SetKeyName(4, "");
            this.imageListLarge.Images.SetKeyName(5, "Building.jpg");
            // 
            // imageListSmall
            // 
            this.imageListSmall.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageListSmall.ImageStream")));
            this.imageListSmall.TransparentColor = System.Drawing.Color.Transparent;
            this.imageListSmall.Images.SetKeyName(0, "");
            this.imageListSmall.Images.SetKeyName(1, "");
            this.imageListSmall.Images.SetKeyName(2, "");
            this.imageListSmall.Images.SetKeyName(3, "");
            this.imageListSmall.Images.SetKeyName(4, "");
            this.imageListSmall.Images.SetKeyName(5, "Building.ico");
            // 
            // btnOk
            // 
            this.btnOk.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnOk.Location = new System.Drawing.Point(386, 326);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(77, 22);
            this.btnOk.TabIndex = 3;
            this.btnOk.Text = "&Ok";
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnCancel.Location = new System.Drawing.Point(469, 326);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(77, 22);
            this.btnCancel.TabIndex = 4;
            this.btnCancel.Text = "&Cancel";
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // grProjectType
            // 
            this.grProjectType.Controls.Add(this.lblProjectName);
            this.grProjectType.Controls.Add(this.txtProjectName);
            this.grProjectType.Controls.Add(this.txtProjectDirectory);
            this.grProjectType.Controls.Add(this.btnBrowser);
            this.grProjectType.Controls.Add(this.lblProjectDirectory);
            this.grProjectType.Controls.Add(this.chkBoxLargeIcon);
            this.grProjectType.Controls.Add(this.lstProjectType);
            this.grProjectType.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grProjectType.Location = new System.Drawing.Point(12, 12);
            this.grProjectType.Name = "grProjectType";
            this.grProjectType.Size = new System.Drawing.Size(530, 300);
            this.grProjectType.TabIndex = 22;
            this.grProjectType.TabStop = false;
            this.grProjectType.Text = "Select type of page";
            // 
            // lblProjectName
            // 
            this.lblProjectName.Location = new System.Drawing.Point(12, 222);
            this.lblProjectName.Name = "lblProjectName";
            this.lblProjectName.Size = new System.Drawing.Size(49, 16);
            this.lblProjectName.TabIndex = 39;
            this.lblProjectName.Text = "&Name:";
            // 
            // txtProjectName
            // 
            this.txtProjectName.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtProjectName.Location = new System.Drawing.Point(92, 219);
            this.txtProjectName.Name = "txtProjectName";
            this.txtProjectName.Size = new System.Drawing.Size(420, 23);
            this.txtProjectName.TabIndex = 0;
            this.txtProjectName.TextChanged += new System.EventHandler(this.txtProjectName_TextChanged);
            this.txtProjectName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtProjectName_KeyDown);
            // 
            // txtProjectDirectory
            // 
            this.txtProjectDirectory.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.txtProjectDirectory.Location = new System.Drawing.Point(92, 255);
            this.txtProjectDirectory.Name = "txtProjectDirectory";
            this.txtProjectDirectory.Size = new System.Drawing.Size(390, 23);
            this.txtProjectDirectory.TabIndex = 1;
            this.txtProjectDirectory.Text = "D:\\EWS Projects";
            this.txtProjectDirectory.TextChanged += new System.EventHandler(this.txtProjectDirectory_TextChanged);
            this.txtProjectDirectory.Leave += new System.EventHandler(this.txtProjectDirectory_Leave);
            // 
            // btnBrowser
            // 
            this.btnBrowser.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.btnBrowser.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnBrowser.Location = new System.Drawing.Point(490, 255);
            this.btnBrowser.Name = "btnBrowser";
            this.btnBrowser.Size = new System.Drawing.Size(24, 20);
            this.btnBrowser.TabIndex = 2;
            this.btnBrowser.TabStop = false;
            this.btnBrowser.Text = "...";
            this.btnBrowser.Click += new System.EventHandler(this.btnBrowser_Click_1);
            // 
            // lblProjectDirectory
            // 
            this.lblProjectDirectory.Location = new System.Drawing.Point(12, 258);
            this.lblProjectDirectory.Name = "lblProjectDirectory";
            this.lblProjectDirectory.Size = new System.Drawing.Size(103, 16);
            this.lblProjectDirectory.TabIndex = 31;
            this.lblProjectDirectory.Text = "&Location:";
            // 
            // chkBoxLargeIcon
            // 
            this.chkBoxLargeIcon.Checked = true;
            this.chkBoxLargeIcon.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkBoxLargeIcon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.chkBoxLargeIcon.Visible = false;
            this.chkBoxLargeIcon.Location = new System.Drawing.Point(430, 9);
            this.chkBoxLargeIcon.Name = "chkBoxLargeIcon";
            this.chkBoxLargeIcon.Size = new System.Drawing.Size(80, 16);
            this.chkBoxLargeIcon.TabIndex = 12;
            this.chkBoxLargeIcon.Text = "Large Icon";
            this.chkBoxLargeIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lstProjectType
            // 
            this.lstProjectType.Alignment = System.Windows.Forms.ListViewAlignment.Default;
            this.lstProjectType.HideSelection = false;
            this.lstProjectType.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem1,
            listViewItem2,
            listViewItem3,
            listViewItem4});
            this.lstProjectType.LargeImageList = this.imageListLarge;
            this.lstProjectType.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.lstProjectType.Location = new System.Drawing.Point(12, 30);
            this.lstProjectType.MultiSelect = false;
            this.lstProjectType.Name = "lstProjectType";
            this.lstProjectType.Size = new System.Drawing.Size(505, 175);
            this.lstProjectType.SmallImageList = this.imageListSmall;
            this.lstProjectType.TabIndex = 2;
            this.lstProjectType.UseCompatibleStateImageBehavior = false;
            this.lstProjectType.View = System.Windows.Forms.View.LargeIcon;
            this.lstProjectType.SelectedIndexChanged += new System.EventHandler(this.listView1_SelectedIndexChanged);
            this.lstProjectType.DoubleClick += new System.EventHandler(this.btnOk_Click);
            // 
            // NewProjectForm
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(554, 366);
            this.Controls.Add(this.grProjectType);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOk);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(570, 405);
            this.MinimizeBox = false;
            this.Name = "NewProjectForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "New Project";
            this.Load += new System.EventHandler(this.NewProjectForm_Load);
            this.grProjectType.ResumeLayout(false);
            this.grProjectType.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private void txtProjectName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnOk.Focus();
        }
    }
}