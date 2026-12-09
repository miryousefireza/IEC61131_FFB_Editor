using System.Windows.Forms;
using XmlTreeView = DXS.PCE.ControlLibrary.XmlTreeView.XmlTreeView;

namespace DXS.PCE.ProjectExplorer
{
    partial class ProjectExplorer
    {
       
        private System.ComponentModel.IContainer components = null;

       
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.ImageList iconsImageList;
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProjectExplorer));
            DXS.PCE.Naming.ProjectTreeNameManager projectTreeNameManager1 = new DXS.PCE.Naming.ProjectTreeNameManager();
            DXS.PCE.UndoRedo.ProjectTreeUndoRedoStack projectTreeUndoRedoStack1 = new DXS.PCE.UndoRedo.ProjectTreeUndoRedoStack();
            this.toolBar1 = new System.Windows.Forms.ToolBar();
            this.RefreshButton = new System.Windows.Forms.ToolBarButton();
            this.ShowAllFileButton = new System.Windows.Forms.ToolBarButton();
            this.btnStartRecording = new System.Windows.Forms.ToolBarButton();
            this.btnStopRecording = new System.Windows.Forms.ToolBarButton();
            this.btnLoad = new System.Windows.Forms.ToolBarButton();
            this.TopToolBarImages = new System.Windows.Forms.ImageList(this.components);
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.xmlTreeView = new DXS.PCE.ControlLibrary.XmlTreeView.XmlTreeView();
            iconsImageList = new System.Windows.Forms.ImageList(this.components);
            this.SuspendLayout();
            // 
            // iconsImageList
            // 
            iconsImageList.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("iconsImageList.ImageStream")));
            iconsImageList.TransparentColor = System.Drawing.Color.White;
            iconsImageList.Images.SetKeyName(0, "block_fb.ico");
            iconsImageList.Images.SetKeyName(1, "Block_Function_1.ico");
            iconsImageList.Images.SetKeyName(2, "Block_Function_2.ico");
            iconsImageList.Images.SetKeyName(3, "block_rb.ico");
            iconsImageList.Images.SetKeyName(4, "Block_Resource_1.ico");
            iconsImageList.Images.SetKeyName(5, "__Icon11.ico");
            iconsImageList.Images.SetKeyName(6, "Block_Resource_2.ico");
            iconsImageList.Images.SetKeyName(7, "block_tb.ico");
            iconsImageList.Images.SetKeyName(8, "Block_Transducer_1.ico");
            iconsImageList.Images.SetKeyName(9, "Block_Transducer_2.ico");
            iconsImageList.Images.SetKeyName(10, "card-bad.ico");
            iconsImageList.Images.SetKeyName(11, "Collection.ico");
            iconsImageList.Images.SetKeyName(12, "ControlStrategies.ico");
            iconsImageList.Images.SetKeyName(13, "fb.ico");
            iconsImageList.Images.SetKeyName(14, "FBAP.ico");
            iconsImageList.Images.SetKeyName(15, "FBDPOU.ico");
            iconsImageList.Images.SetKeyName(16, "FBNetwork.ico");
            iconsImageList.Images.SetKeyName(17, "Folder.ico");
            iconsImageList.Images.SetKeyName(18, "global-library.ico");
            iconsImageList.Images.SetKeyName(19, "Hardware.ico");
            iconsImageList.Images.SetKeyName(20, "HardwareNetwork.ico");
            iconsImageList.Images.SetKeyName(21, "Icon11.ico");
            iconsImageList.Images.SetKeyName(22, "IL.ico");
            iconsImageList.Images.SetKeyName(23, "Ladder.ico");
            iconsImageList.Images.SetKeyName(24, "LAS.ico");
            iconsImageList.Images.SetKeyName(25, "LASTimer.ico");
            iconsImageList.Images.SetKeyName(26, "Link_H1.ico");
            iconsImageList.Images.SetKeyName(27, "Link_HSE.ico");
            iconsImageList.Images.SetKeyName(28, "livelist-ENET.ico");
            iconsImageList.Images.SetKeyName(29, "livelist-HSELD.ico");
            iconsImageList.Images.SetKeyName(30, "livelist-ISA.ico");
            iconsImageList.Images.SetKeyName(31, "livelist-link.ico");
            iconsImageList.Images.SetKeyName(32, "livelist-offline.ico");
            iconsImageList.Images.SetKeyName(33, "livelist-pci.ico");
            iconsImageList.Images.SetKeyName(34, "livelist-PCMCIA.ico");
            iconsImageList.Images.SetKeyName(35, "MIB_SM.ico");
            iconsImageList.Images.SetKeyName(36, "Param_Contained_1.ico");
            iconsImageList.Images.SetKeyName(37, "Param_Contained_2.ico");
            iconsImageList.Images.SetKeyName(38, "Param_Contained_3.ico");
            iconsImageList.Images.SetKeyName(39, "Param_Contained_4.ico");
            iconsImageList.Images.SetKeyName(40, "Param_Contained_5.ico");
            iconsImageList.Images.SetKeyName(41, "Param_Input.ico");
            iconsImageList.Images.SetKeyName(42, "Param_Output.ico");
            iconsImageList.Images.SetKeyName(43, "Project Explorer.ico");
            iconsImageList.Images.SetKeyName(44, "Rack.ico");
            iconsImageList.Images.SetKeyName(45, "Schedules.ico");
            iconsImageList.Images.SetKeyName(46, "Session_1.ico");
            iconsImageList.Images.SetKeyName(47, "Session_2.ico");
            iconsImageList.Images.SetKeyName(48, "SFC.ico");
            iconsImageList.Images.SetKeyName(49, "");
            iconsImageList.Images.SetKeyName(50, "Type_Integer8.ico");
            iconsImageList.Images.SetKeyName(51, "Type_Integer16.ico");
            iconsImageList.Images.SetKeyName(52, "Type_Integer32.ico");
            iconsImageList.Images.SetKeyName(53, "Type_Unsigned8.ico");
            iconsImageList.Images.SetKeyName(54, "Type_Unsigned16.ico");
            iconsImageList.Images.SetKeyName(55, "Type_Unsigned32.ico");
            iconsImageList.Images.SetKeyName(56, "offline-device.ico");
            iconsImageList.Images.SetKeyName(57, "Untitled.ico");
            iconsImageList.Images.SetKeyName(58, "Vfd1.ico");
            iconsImageList.Images.SetKeyName(59, "Vfd.ico");
            iconsImageList.Images.SetKeyName(60, "Vfd_FBAP.ico");
            iconsImageList.Images.SetKeyName(61, "Vfd_MIB.ico");
            iconsImageList.Images.SetKeyName(62, "ShadedFile.ico");
            iconsImageList.Images.SetKeyName(63, "ShadedFolder.ico");
            iconsImageList.Images.SetKeyName(64, "ST.ico");
            iconsImageList.Images.SetKeyName(65, "MonitoringActive.ico");
            iconsImageList.Images.SetKeyName(66, "Library.ico");
            iconsImageList.Images.SetKeyName(67, "Device_HSE_BasicX86.ico");
            iconsImageList.Images.SetKeyName(68, "Device_HSE_BasicPPC.ico");
            iconsImageList.Images.SetKeyName(69, "FFB.ico");
            iconsImageList.Images.SetKeyName(70, "Device.ico");
            iconsImageList.Images.SetKeyName(71, "Device_HSE_LD.ico");
            iconsImageList.Images.SetKeyName(72, "CorruptedFile.bmp");
            iconsImageList.Images.SetKeyName(73, "Rack-Confilct.ico");
            iconsImageList.Images.SetKeyName(74, "livelist-ISA-Warning.ico");
            iconsImageList.Images.SetKeyName(75, "Device_HSE_BasicPPC_Not_Responsing.ico");
            iconsImageList.Images.SetKeyName(76, "Device_HSE_BasicX86_Not_Responsing.ico");
            iconsImageList.Images.SetKeyName(77, "livelist-ISA-Warning.ico");
            iconsImageList.Images.SetKeyName(78, "Rack-Confilct.ico");
            iconsImageList.Images.SetKeyName(79, "ShowAllFiles.ico");
            iconsImageList.Images.SetKeyName(80, "RunRefresh.ico");
            iconsImageList.Images.SetKeyName(81, "livelist-ISA-Error.ico");
            iconsImageList.Images.SetKeyName(82, "Building.ico");
            iconsImageList.Images.SetKeyName(83, "Home.ico");
            iconsImageList.Images.SetKeyName(84, "Room.ico");
            iconsImageList.Images.SetKeyName(85, "IOT_Actuator.ico");
            iconsImageList.Images.SetKeyName(86, "IOT_Sensor.ico");
            iconsImageList.Images.SetKeyName(87, "Room_Online.ico");
            iconsImageList.Images.SetKeyName(88, "External_Source_Lib.png");
            iconsImageList.Images.SetKeyName(89, "ExternnalSource.ico");
            iconsImageList.Images.SetKeyName(90, "ExternalFFBBase.jpg");
            iconsImageList.Images.SetKeyName(91, "ZBee.ico");
            // 
            // toolBar1
            // 
            this.toolBar1.Appearance = System.Windows.Forms.ToolBarAppearance.Flat;
            this.toolBar1.Buttons.AddRange(new System.Windows.Forms.ToolBarButton[] {
            this.RefreshButton,
            this.ShowAllFileButton,
            this.btnStartRecording,
            this.btnStopRecording,
            this.btnLoad});
            this.toolBar1.DropDownArrows = true;
            this.toolBar1.ImageList = this.TopToolBarImages;
            this.toolBar1.Location = new System.Drawing.Point(0, 0);
            this.toolBar1.Name = "toolBar1";
            this.toolBar1.ShowToolTips = true;
            this.toolBar1.Size = new System.Drawing.Size(221, 28);
            this.toolBar1.TabIndex = 1;
            this.toolBar1.ButtonClick += new System.Windows.Forms.ToolBarButtonClickEventHandler(this.toolBar1_ButtonClick);
            // 
            // RefreshButton
            // 
            this.RefreshButton.ImageIndex = 0;
            this.RefreshButton.Name = "RefreshButton";
            this.RefreshButton.ToolTipText = "Synchronizes the project folder and the project tree";
            // 
            // ShowAllFileButton
            // 
            this.ShowAllFileButton.ImageIndex = 1;
            this.ShowAllFileButton.Name = "ShowAllFileButton";
            this.ShowAllFileButton.Style = System.Windows.Forms.ToolBarButtonStyle.ToggleButton;
            this.ShowAllFileButton.ToolTipText = "Show/Hide excluded nodes";
            // 
            // btnStartRecording
            // 
            this.btnStartRecording.ImageIndex = 2;
            this.btnStartRecording.Name = "btnStartRecording";
            this.btnStartRecording.ToolTipText = "Start Recording";
            this.btnStartRecording.Visible = false;
            // 
            // btnStopRecording
            // 
            this.btnStopRecording.ImageIndex = 3;
            this.btnStopRecording.Name = "btnStopRecording";
            this.btnStopRecording.ToolTipText = "Stop Recording";
            this.btnStopRecording.Visible = false;
            // 
            // btnLoad
            // 
            this.btnLoad.ImageIndex = 4;
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.ToolTipText = "Load Script";
            this.btnLoad.Visible = false;
            // 
            // TopToolBarImages
            // 
            this.TopToolBarImages.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("TopToolBarImages.ImageStream")));
            this.TopToolBarImages.TransparentColor = System.Drawing.Color.Transparent;
            this.TopToolBarImages.Images.SetKeyName(0, "RunRefresh.ico");
            this.TopToolBarImages.Images.SetKeyName(1, "ShowAllFiles.ico");
            this.TopToolBarImages.Images.SetKeyName(2, "Record.png");
            this.TopToolBarImages.Images.SetKeyName(3, "Stop.png");
            this.TopToolBarImages.Images.SetKeyName(4, "load.png");
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "null.bmp");
            this.imageList1.Images.SetKeyName(1, "chbother.bmp");
            this.imageList1.Images.SetKeyName(2, "lock.bmp");
            this.imageList1.Images.SetKeyName(3, "new.bmp");
            this.imageList1.Images.SetKeyName(4, "checkout.bmp");
            this.imageList1.Images.SetKeyName(5, "Rack-Confilct.ico");
            this.imageList1.Images.SetKeyName(6, "livelist-ISA-Warning.ico");
            // 
            // xmlTreeView
            // 
            this.xmlTreeView.Active = true;
            this.xmlTreeView.AllowDrop = true;
            this.xmlTreeView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.xmlTreeView.ExcludedNodes = ((System.Collections.ArrayList)(resources.GetObject("xmlTreeView.ExcludedNodes")));
            this.xmlTreeView.ImageIndex = 0;
            this.xmlTreeView.Indent = 15;
            this.xmlTreeView.LabelEdit = true;
            this.xmlTreeView.LastRenamedNode = null;
            this.xmlTreeView.Location = new System.Drawing.Point(0, 28);
            this.xmlTreeView.Name = "xmlTreeView";
            this.xmlTreeView.NameManager = projectTreeNameManager1;
            this.xmlTreeView.NodesFileName = null;
            this.xmlTreeView.PrimaryImageList = iconsImageList;
            this.xmlTreeView.SecondaryImageList = this.imageList1;
            this.xmlTreeView.SelectedImageIndex = 0;
            this.xmlTreeView.SelectedNode = null;
            this.xmlTreeView.Size = new System.Drawing.Size(221, 216);
            this.xmlTreeView.TabIndex = 2;
            this.xmlTreeView.TreeEnabled = true;
            this.xmlTreeView.TypesFileName = "Configuration\\ProjectExplorer\\ProjectExplorerTypes.xml";
            projectTreeUndoRedoStack1.Active = true;
            projectTreeUndoRedoStack1.Enable = true;
            projectTreeUndoRedoStack1.OwnerName = "projectTree";
            this.xmlTreeView.UndoManager = projectTreeUndoRedoStack1;
            this.xmlTreeView.NodeMouseHover += new System.Windows.Forms.TreeNodeMouseHoverEventHandler(this.xmlTreeView_NodeMouseHover);
            this.xmlTreeView.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.TreeViewEventHandler);
            this.xmlTreeView.DragOver += new System.Windows.Forms.DragEventHandler(this.ProjectExplorer_DragOver);
            this.xmlTreeView.DoubleClick += new System.EventHandler(this.xmlTreeView_DoubleClick);
            this.xmlTreeView.KeyDown += new System.Windows.Forms.KeyEventHandler(this.xmlTreeView_KeyDown);
            // 
            // ProjectExplorer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.xmlTreeView);
            this.Controls.Add(this.toolBar1);
            this.Name = "ProjectExplorer";
            this.Size = new System.Drawing.Size(221, 244);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolBar toolBar1;
        private XmlTreeView xmlTreeView;
        private System.Windows.Forms.ImageList TopToolBarImages;
        private System.Windows.Forms.ImageList imageList1;

        private System.Windows.Forms.ToolBarButton ShowAllFileButton;
        private System.Windows.Forms.ToolBarButton RefreshButton;
        private ToolBarButton btnStartRecording;
        private ToolBarButton btnLoad;
        private ToolBarButton btnStopRecording;
        
    }
}

