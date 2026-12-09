using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;
using DXS.PCE.ControlLibrary.CommonForms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes;
using DXS.PCE.HSENetwork.BrowsableDynamicProps;
using DXS.PCE.Main;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Find;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.ExcelImportExport;
using DXS.PCE.ProjectExplorer.Searcher;
using Antlr.StringTemplate;
using DXS.PCE.Versioning;
using ExcelImportExport;
using DXS.PCE.Project;
using System.Linq;
using System.Net;
using System.IO;
using System.Xml;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    public class HseNetwork : FarinehType,ICustomTypeDescriptor
    {
        private static HseNetwork instance;
        private static string searchedText = "";
        private static int lastSearchedDeviceIndex;

        public static HseNetwork Instance
        {
            get
            {
                var res = instance;
                if (res == null)
                    ;// instance = ProjectExplorer.Instance.get
                return res;
            }
        }

        public List<DeviceFarinehType> GetDevices(XmlTreeNode node)
        {
            var res = new List<DeviceFarinehType>();
            if (node.Tag is DeviceFarinehType)
            {
                res.Add((DeviceFarinehType)node.Tag);
            }
            foreach (XmlTreeNode child in node.Nodes)
            {
                res.AddRange(GetDevices(child).ToArray());
            }
            return res;
        }
        
        [Browsable(false)]
        public List<DeviceFarinehType> Devices
        {
            get
            {
                var res = new List<DeviceFarinehType>();
                    foreach (XmlTreeNode node in Node.Nodes)
                    {
                        var r = GetDevices(node);
                        res.AddRange(r);
                    }
                return res;
            }
        }
        
       
        private bool pceLanRedundancyEnabled = false;

     
        public void UpdateApplyPCELRSetting()
        {
            string currentLanguage;
            bool lrEnabled;
            bool tcpEnabled;
            uint diagMsgInterval;
            uint agingTime;
            string multiCastIpAddr;
            lrEnabled = pceLanRedundancyEnabled;
            multiCastIpAddr = Utils.IP2IPString(LRSettingIp);
            diagMsgInterval = LRSettingDiagMsgInterval;
            agingTime = LRSetting_AgingTime;
        }

        [DynamicReadonly("PCELRSettingEditDisabled")]
        [ToBeSaved]
        public bool PCELANRedundancyEnabled
        {
            get
            {
                return pceLanRedundancyEnabled;
            }
            set
            {
                pceLanRedundancyEnabled = value;
            }
        }


        private static XmlTreeNode staticNode;
        // private readonly HseNetworkVCItem hseNetworkVcItem;
        //private Guid guid;

        //public Guid Guid
        //{
        //    get { return guid; }
        //}

        //public HseNetworkVCItem HseNetworkVcItem
        //{
        //    get { return hseNetworkVcItem; }
        //}


        private uint _LRSettingDiagMsgInterval = 1500
;

        [Browsable(true)]
        [Logical]
        [DynamicReadonly("PCELRSettingEditDisabled")]
        public uint LRSettingDiagMsgInterval
        {
            get
            {
                return _LRSettingDiagMsgInterval;
            }
            set
            {
                _LRSettingDiagMsgInterval = value;
            }
        }
        private uint _LRSettingAgingTime = 7000;

        [Browsable(true)]
        [Logical]
        [DynamicReadonly("PCELRSettingEditDisabled")]
        public uint LRSetting_AgingTime
        {
            get
            {
                return _LRSettingAgingTime;
            }
            set
            {
                _LRSettingAgingTime = value;
            }
        }

        //5000 
        //        AgingTime 20000 
        //      LRSettingIp "224.0.0.34"

        private uint _LRSettingIp = Utils.Bytes2IPAddress(new List<byte>() { 224, 0, 0, 34 });

        [Browsable(false)]
        [Logical]
        public uint LRSettingIp
        {
            get { return _LRSettingIp; }
            set { _LRSettingIp = value; }
        }


        [Browsable(true)]
        [Logical]
        [DisplayName("LRSettingIp")]
        [DynamicReadonly("PCELRSettingEditDisabled")]
        public string LRSettingIpForPropertyGrid
        {
            get
            {
                string s = Utils.IP2IPString(LRSettingIp);

                return s;
            }
            set
            {
                var ipBytes = Utils.IPString2IPBytes(value);
                var ip = Utils.Bytes2IPAddress(ipBytes);
                LRSettingIp = ip; //uint.Parse(value, NumberStyles.HexNumber);
            }
        }

        [Browsable(false)]
        public override List<FarinehType> RecursiveProjectServerItems
        {
            get
            {
                var res = new List<FarinehType> { this };
                foreach (FarinehType farinehType in Children)
                {
                    res.AddRange(farinehType.RecursiveProjectServerItems);
                }
                return res;
            }
        }

        public override string GetTooltip()
        {
            return "Drag & drop HSE and H1 devices here";
        }

        //public override FarinehVCItem VCItem
        //{
        //    get { return HseNetworkVcItem; }
        //}

        public HseNetwork(XmlTreeNode node, object extraObject, XmlTreeView treeView)
            : base(node, extraObject, treeView)
        {
            if (node != null)
            {
                //hseNetworkVcItem = new HseNetworkVCItem(this);
            }
            instance = this;
        }

        public static DeviceFarinehType GetDeviceByGuid(Guid? pGuid)
        {

            var devices = MainManager.Instance.ProjectExplorerTree.Devices;
            var res = from device in devices where device.Guid == pGuid select device;
            return res.First();
        }   
        
        public override void DoAfterAdd(XmlTreeViewAfterDoAction args)
        {

            try
            {
                staticNode = node;
                Guid = new Guid(args.XmlElement.GetAttribute("guid"));
                if (args.ActionType == XmlTreeViewActionType.AddXml)
                {
                    var LanRedundancyAttr = args.XmlElement.Attributes.GetNamedItem("LanRedundancyEnabled");
                    var b = PCELANRedundancyEnabled;
                    if (LanRedundancyAttr != null)
                        bool.TryParse(LanRedundancyAttr.Value, out b);
                    PCELANRedundancyEnabled = b;
                }
                XmlHandling.XmlHandler.AddAttribute(args.Document, args.XmlElement, "LanRedundancyEnabled",
                                              PCELANRedundancyEnabled.ToString());

                var LRSettingIPAttr = args.XmlElement.Attributes.GetNamedItem("LRSettingIP");
                if (LRSettingIPAttr != null)

                    try
                    {
                        //if (LRSettingIPAttr.Value.IndexOf(".") >= 0)
                        //{
                        //    IPAddress ip;
                        //    IPAddress.TryParse(LRSettingIPAttr.Value, out ip);
                        //}
                        //else
                        //{
                        //    IPAddress ip = new IPAddress(BitConverter.GetBytes(uint.Parse(LRSettingIPAttr.Value)));
                        //    LRSettingIp = ip;
                        //}
                        LRSettingIp = uint.Parse(LRSettingIPAttr.Value);
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                var LRSettingAgingTimeAttr = args.XmlElement.Attributes.GetNamedItem("LRSettingAgingTime");
                if (LRSettingAgingTimeAttr != null)

                    try
                    {
                        LRSetting_AgingTime = uint.Parse(LRSettingAgingTimeAttr.Value);
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
                var LRSettingDiagMsgIntervalAttr = args.XmlElement.Attributes.GetNamedItem("LRSettingDiagMsgInterval");
                if (LRSettingDiagMsgIntervalAttr != null)

                    try
                    {
                        LRSettingDiagMsgInterval = uint.Parse(LRSettingDiagMsgIntervalAttr.Value);
                    }
                    catch (Exception e)
                    {
                        MainManager.WriteError(e);
                    }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
            base.DoAfterAdd(args);
        }

        public override void DoAfterSave(XmlTreeViewAfterDoAction args)
        {
            base.DoAfterSave(args);

            XmlHandling.XmlHandler.AddAttribute(args.Document, args.XmlElement,"LanRedundancyEnabled",
                                                PCELANRedundancyEnabled.ToString());

            args.XmlElement.SetAttribute("guid", Guid.ToString());

            XmlHandling.XmlHandler.AddAttribute(args.Document, args.XmlElement, "LRSettingIP",
                                                LRSettingIp.ToString());


            XmlHandling.XmlHandler.AddAttribute(args.Document, args.XmlElement, "LRSettingAgingTime",
                LRSetting_AgingTime.ToString());
            XmlHandling.XmlHandler.AddAttribute(args.Document, args.XmlElement, "LRSettingDiagMsgInterval",
                LRSettingDiagMsgInterval.ToString());
        }

        public TreeNode FindBlockByText(char appendee, TreeNode selectedNode)
        {
            string txt = searchedText + appendee;

            TreeNode result = FindBlock(txt, selectedNode, false);
            if (result == null)
            {
                txt = "" + appendee;
                result = FindBlock(txt, selectedNode, true);
            }
            searchedText = txt;
            return result;
        }

        private TreeNode FindBlock(string text, TreeNode selectedNode, bool findNext)
        {
           
            return null;
        }

        private void AdvanceDeviceCount()
        {
            lastSearchedDeviceIndex = (lastSearchedDeviceIndex + 1 >= Node.Nodes.Count)
                                          ? 0
                                          : lastSearchedDeviceIndex + 1;
        }

        [Browsable(false)]
        public override List<FindOption> FindOptions
        {
            get
            {
                var result = new List<FindOption>
                                 {
                                     new FindOption(TreeSearchItems.Channel.ToString(), new[] { "" }),
                                     new FindOption(TreeSearchItems.Device.ToString(), new[]
                                                                                           {
                                                                                               "general-HSE-device-ppc",
                                                                                               "general-HSE-device-x86"
                                                                                               ,
                                                                                               "general-linking-device",
                                                                                               "online-device",
                                                                                               "H1-device",
                                                                                               "not-commissioned-devices"
                                                                                           })
                                 };
                return result;
            }
        }
        public static XmlNode GetNodeByFullPath(XmlDocument doc, string subNodeAddress)
        {
            foreach (XmlNode node in doc.ChildNodes)
            {
                var subNode = GetNodeByFullPath(node, subNodeAddress);
                if (subNode != null)
                    return subNode;
            }
            return null;
        }
        public static XmlNode GetNodeByFullPath(XmlNode node, string subNodeAddress)
        {
            var subNodeNames = subNodeAddress.Split('\\');
            var strlist = new List<string>(subNodeNames.Length);
            return GetNodeByFullPath(node, strlist);
        }
        public static XmlNode GetNodeByFullPath(XmlNode node, List<string> subNodeAddress)
        {
            List<string> remainingLevels =  new List<string>(subNodeAddress.Count - 1);
            int w = 0;

            var levelnode = GetSubnode(node, remainingLevels.First());
            if (levelnode == null)
                return null;
            foreach (string token in subNodeAddress)
            {
                if (w == 0)
                    continue;
                remainingLevels.Add(token);
                w++;
            }
            return (GetNodeByFullPath(levelnode, remainingLevels));
        }

        public static XmlNode GetSubnode(XmlDocument node, string subNodeName)
        {
            foreach(XmlNode cnode in node.ChildNodes)
            {
                var res = GetSubnode(cnode, subNodeName);
                if (res != null)
                    return res;
            }
            return null;
        }
        public static XmlNode GetSubnode(XmlNode node, string subNodeName)
        {
            foreach(XmlNode childNode in node.ChildNodes)
            {
                if (string.Equals(childNode.Name.ToUpper(), subNodeName, StringComparison.CurrentCultureIgnoreCase))
                    return childNode;
            }
            return null;
        }
        public override ContextMenuStrip GetContextMenuStrip()
        {
            ContextMenuStrip menuStrip = base.GetContextMenuStrip();
            menuStrip.Items.Add(new ToolStripSeparator());
            if ( MainManager.TreeEditEnabled)
            {
                var mnuExport = new ToolStripMenuItem("Export To Excel") {};
                var mnuImport = new ToolStripMenuItem("Import From Excel") {};

                mnuExport.Click += DoExportToExcelClicked;
                mnuImport.Click += DoImportFromClicked;
                menuStrip.Items.Add(mnuExport);
                menuStrip.Items.Add(mnuImport);
            }
 
#if Debug
            var openDevice = new ToolStripMenuItem("Open Device And All Blocks");
            openDevice.Click += OpenDeviceAndAllBlocks_Click;
            menuStrip.Items.Add(openDevice);

            var closeDevice = new ToolStripMenuItem("Close Device And All Blocks");
            closeDevice.Click += CloseDeviceAndAllBlocks_Click;
            menuStrip.Items.Add(closeDevice);

#endif

            return menuStrip;
        }


        private void CloseDeviceAndAllBlocks_Click(object sender, EventArgs e)
        {
            foreach (var deviceFarinehType in Devices)
            {
                deviceFarinehType.CloseDeviceAndAllBlocks();
            }
        }

        private void OpenDeviceAndAllBlocks_Click(object sender, EventArgs e)
        {
            foreach (var deviceFarinehType in Devices)
            {
                deviceFarinehType.OpenDeviceAndAllBlocks();
            }
        }

      


        private void DoResertDeviceOnlineDevices(object sender, EventArgs args)
        {
            var msg = "Clear Configuration has been added for Test Objectives and in not recommended for Real Projects, Please use \"Low Level Reset\" in Real Projects, Continue clear Configuration all online devices anyway?";
            var confirm = DialogManager.ShowQuestion3Button(msg /*"Are you sure you want to \"Restart All Online Devices\"?"*/,
                                          "Restart All Devices Confirmation");
            if (confirm != DialogResult.Yes)
                return;
#if TestScript
EditorScriptManager.Instance.AddScriptObject(new ProjectLevelScriptObject(ProjectLevelActionType.ResetAllDevices));
#endif
            //       MainManager.WriteInfo("\"Restarting All Devices\" Finished with some errors.");
        }





        private void DoImportFromClicked(object sender, EventArgs e)
        {
            if (!Util.ExcelIsInstalled())
            {
                MainManager.WriteError("Excel is not installed on this machine");
                return;
            }
            if (node.Nodes.Count > 0)
            {
                var dlgRes = DialogManager.ShowQuestion3Button(
                    "Are you sure you want to earase current HseNetwork and Import from file?",
                    "Import Devices Confirmation");
                if (dlgRes != DialogResult.Yes)
                    return;
            }
            try
            {
                ProjectImportExport.ExcelProgressManager.SetMainProgress(4);
                ProjectImportExport.ExcelProgressManager.MainTaskName = "Check Excel...";
            
                var importer = new DevicesImportFromExcel();
                var check = importer.ReadFileAndCheckIt();
                if (!check)
                    return;
                ProjectImportExport.ExcelProgressManager.MainValue++;
                if (ProjectImportExport.ExcelProgressManager.Cancel)
                {
                    ProjectImportExport.SetProgressManagerToNull();
                    return;
                }
                
                //here just deleting data
                var children = new List<TreeNode>();
                foreach (TreeNode child in node.Nodes)
                {
                    children.Add(child);
                }
                foreach (XmlTreeNode treeNode in children)
                {
                    treeView.DeleteNonInteractive(treeNode, true);
                }
                treeView.SelectedNode = node;

                if (node.Nodes.Count != 0)
                {
                    MainManager.WriteError("Unable to import HSE Network");
                    return;
                }

                importer.DoImportFromExcel();
            }
            catch (Exception exception)
            {
                MainManager.WriteError(exception);
            }
            finally
            {
                ProjectImportExport.SetProgressManagerToNull();
            }

           
        }

        private void DoExportToExcelClicked(object sender, EventArgs e)
        {

            if (!Util.ExcelIsInstalled())
            {
                MainManager.WriteError("Excel is not installed on this machine");
                return;
            }

            try
            {
                ProjectImportExport.ExcelProgressManager.SetMainProgress(1);
                ProjectImportExport.ExcelProgressManager.MainTaskName = "Export HseNetwork to excel";
                var exporter = new DevicesExportToExcel();
                var deviceList = new List<DeviceFarinehType> ();
                foreach (var generalHseDevice in Devices)
                {
                    deviceList.Add(generalHseDevice);
                }
                exporter.GetDataIntoSheets(deviceList);
                ProjectImportExport.ExcelProgressManager.MainValue++;
                if (ProjectImportExport.ExcelProgressManager.Cancel)
                {
                    ProjectImportExport.SetProgressManagerToNull();
                    return;
                }
                ProjectImportExport.SetProgressManagerToNull();
                var exportRes = exporter.WriteDataToExcel("HseNetwork_" + MainManager.CurrentProject.Name);
                if (exportRes)
                    MainManager.WriteInfo("Export HseNetwork to excel done.");
            }
            catch (Exception exception)
            {
                MainManager.WriteError(exception);
            }

            //HSENetworkExport exporter = new HSENetworkExport();

            //foreach (TreeNode childNode in node.Nodes)
            //    exporter.GetDataIntoSheets(((GeneralHseDevice)childNode.Tag).DeviceInfo.ManIdDevType,
            //        ((GeneralHseDevice)childNode.Tag).DeviceTag, ((GeneralHseDevice)childNode.Tag).DeviceID,
            //        ((GeneralHseDevice)childNode.Tag).RackConfigurations);

            //exporter.WriteDataToExcel("HseNetwork");
        }

        public override void SetInstanceToNull()
        {
            instance = null;
        }

        public override void ClearOnClose()
        {
            staticNode = null;
        }
#region ICustomTypeDescriptor Members

        public TypeConverter GetConverter()
        {
            return TypeDescriptor.GetConverter(this, true);
        }

        public EventDescriptorCollection GetEvents(Attribute[] attributes)
        {
            return TypeDescriptor.GetEvents(this, attributes, true);
        }

        public EventDescriptorCollection GetEvents()
        {
            return TypeDescriptor.GetEvents(this, true);
        }

        public string GetComponentName()
        {
            return TypeDescriptor.GetComponentName(this, true);
        }

        public object GetPropertyOwner(PropertyDescriptor pd)
        {
            return this;
        }

        public AttributeCollection GetAttributes()
        {
            return TypeDescriptor.GetAttributes(this, true);
        }

        public PropertyDescriptorCollection GetProperties(Attribute[] attributes)
        {
            return GetProperties();
        }
        // public PropertyDescriptorCollection PropertiesCache
        public PropertyDescriptorCollection GetProperties()
        {
            // use new implemented class to get properties
            return DynamicTypeDescriptor.GetProperties(this);
        }

        public object GetEditor(Type editorBaseType)
        {
            return TypeDescriptor.GetEditor(this, editorBaseType, true);
        }

        public PropertyDescriptor GetDefaultProperty()
        {
            return TypeDescriptor.GetDefaultProperty(this, true);
        }

        public EventDescriptor GetDefaultEvent()
        {
            return TypeDescriptor.GetDefaultEvent(this, true);
        }

        public string GetClassName()
        {
            return TypeDescriptor.GetClassName(this, true);
        }

#endregion

    }
}
