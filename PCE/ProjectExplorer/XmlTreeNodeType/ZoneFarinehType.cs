using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Docking;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.Save;
//using DXS.PCE.ProjectExplorer.VersionControl;
using DXS.PCE.UndoRedo;
using DXS.PCE.UndoRedo.Tree;
using DXS.PCE.Versioning;
using DXS.PCE.HSENetwork.BrowsableDynamicProps;
using DXS.PCE.DataTypes;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    [Serializable]
    public class ZoneFarinehType : FarinehType, ILREnabledElement
    {
        #region Constructors
        public ZoneFarinehType(XmlTreeNode node, object extraObject, XmlTreeView treeView)
            : base(node, extraObject, treeView)
        {            
            if (node != null)
            {
                //folderVCItem = new FolderVCItem(this);
            }
        }
        #endregion

        #region Properties

        [Browsable(false)]
        public string ZoneName { get; set; }

        private uint _LRSettingIp = Utils.Bytes2IPAddress(new List<byte>() { 224, 0, 0, 34 });



        private uint _LRSettingDiagMsgInterval = 1500;
        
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


        [Browsable(true)]
        [Logical]
        [DisplayName("LanRedundancyEnabled")]
        public bool LanRedundancyEnabledForPropertyGrid
        {
            get { return LanRedundancyEnabled; }
            set { LanRedundancyEnabled = value; }
        }

        private bool lanRedundancyEnabled;

        [Browsable(false)]
        public bool LanRedundancyEnabled
        {
            get
            {
                return lanRedundancyEnabled;
            }
            set { lanRedundancyEnabled = value; }
        }

        #endregion

#region Methods/Events
        public override void DoAfterAdd(XmlTreeViewAfterDoAction args)
        {
            base.DoAfterAdd(args);
            try
            {
                if (args.ActionType == XmlTreeViewActionType.AddXml)
                {
                    var LREnabledAtr = args.XmlElement.Attributes.GetNamedItem("lanRedundancyEnabled");//CPU Card already has been loaded
                    if (LREnabledAtr != null)
                        LanRedundancyEnabled = bool.Parse(LREnabledAtr.Value);

                    var LanRedundancyAttr = args.XmlElement.Attributes.GetNamedItem("LanRedundancyEnabled");
                    var b =Main.Migrate.MainManager.Instance.ProjectExplorerTree.HSENetwork.PCELANRedundancyEnabled;
                    if (LanRedundancyAttr != null)
                        bool.TryParse(LanRedundancyAttr.Value, out b);
                    this.LanRedundancyEnabled = b;
                    
                    //XmlHandling.XmlHandler.AddAttribute(args.Document, args.XmlElement, "LanRedundancyEnabled",
                      //                            PCELANRedundancyEnabled.ToString());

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
                else if (args.ActionType == XmlTreeViewActionType.AddInteractive)
                {
                    if (node.Text == "Nothing" || Name == "Nothing")
                    {
                        NameAndNodeText = treeView.NewNodeName("NewZone", node.Parent, false);
                    }
                    //if (MainManager.FileAccessor != null)
                    //{
                    //    folderVCItem.SetAsAdded();
                    //}

                    //Alireza
                    string projectFullPath = MainManager.CurrentProject.FullPath;
                    string temp = projectFullPath.Replace(MainManager.CurrentProject.Name + "\\", "");
                    string relativePath = "";
                    
                    var addFolderSaveAction = new AddZoneSaveAction("");

                    MainManager.Instance.ProjectExplorerTree.SaveActionQueue.AddAction(addFolderSaveAction);
                }
                else if (args.ActionType == XmlTreeViewActionType.AddDragDropMove)
                {
                    string from = ((DiskFarinehType)args.ParentBeforeDrag.Tag).NodePath + "\\" + NodeName;
                    //var moveFolderSaveAction = new MoveFolderSaveAction(from, NodePath);
                    //        MainManager.Instance.ProjectExplorerTree.SaveActionQueue.AddAction(moveFolderSaveAction);
                }
                else if (args.ActionType == XmlTreeViewActionType.AddDragDropCopy)
                {
                    var addFolderSaveAction = new AddZoneSaveAction(ZoneName);
                    MainManager.Instance.ProjectExplorerTree.SaveActionQueue.AddAction(addFolderSaveAction);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }
        public override void DoAfterSave(XmlTreeViewAfterDoAction args)
        {
            base.DoAfterSave(args);
            XmlHandling.XmlHandler.AddAttribute(args.Document, args.XmlElement, "lanRedundancyEnabled",
                                    LanRedundancyEnabled.ToString());

            XmlHandling.XmlHandler.AddAttribute(args.Document, args.XmlElement, "LRSettingIP",
                                                          LRSettingIp.ToString());


            XmlHandling.XmlHandler.AddAttribute(args.Document, args.XmlElement, "LRSettingAgingTime",
                LRSetting_AgingTime.ToString());
            XmlHandling.XmlHandler.AddAttribute(args.Document, args.XmlElement, "LRSettingDiagMsgInterval",
                LRSettingDiagMsgInterval.ToString());
        }


        public override void DoBeforeRename(XmlTreeViewBeforeDoAction args)
        {
             base.DoBeforeRename(args);
            try
            {
                if (args.Cancel)
                {
                    return;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public override void DoAfterRename(XmlTreeViewAfterDoAction args)
        {         
            base.DoAfterRename(args);
            try
            {             
                var renameFolderSaveAction = new RenameFolderSaveAction(ZoneName, args.PreviousLabel);
                MainManager.Instance.ProjectExplorerTree.SaveActionQueue.AddAction(renameFolderSaveAction);
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public override void DoBeforeDelete(XmlTreeViewBeforeDoAction args)
        {
            base.DoBeforeDelete(args);
            try
            {
                if (args.Cancel)
                {
                    return;
                }            
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }
  
        public override void DoAfterDelete(XmlTreeViewAfterDoAction args)
        {
            try
            {
                string pathBeforeDelete = ((DiskFarinehType) args.ParentBeforeDelete.Tag).NodePath + "\\" + NodeName;
                if (args.ActionType != XmlTreeViewActionType.Exclude)
                {
                    var deleteFolderSaveAction = new DeleteFolderSaveAction(pathBeforeDelete);
                    MainManager.Instance.ProjectExplorerTree.SaveActionQueue.AddAction(deleteFolderSaveAction);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public override bool DoAfterPropertyChanged()
        {
            return true;
        }

        public override ContextMenuStrip GetContextMenuStrip()
        {
            var menuStrip = base.GetContextMenuStrip();
           
            if(!MainManager.TreeEditEnabled)
                return menuStrip;
            if ((!( this is FfbRoot  || this is GlobalFfbLibrary || this is FunctionBlockFolder)) && Directory.Exists(ZoneName))
            {
                var exculde = new ToolStripMenuItem("Exclude From Project");
                menuStrip.Items.Add(new ToolStripSeparator());
                menuStrip.Items.Add(exculde);
        //        exculde.Click += ExcludeClicked;
            }
            {
                var forceSaveAllMenu = new ToolStripMenuItem("Force Save All...");
                menuStrip.Items.Add(forceSaveAllMenu);
                forceSaveAllMenu.Click += ForceSaveAllClicked;               
            }
            return menuStrip;
        }
        private void ForceSaveAllClicked(object sender, EventArgs e)
        {
            ForceSaveAllChildren();
        }

        private void ImportAllNonSmartExportedNodesFromDalClicked(object sender, EventArgs e)
        {
        }

        public void ForceSaveAllChildren()
        {
            foreach (PouFarinehType pouFarinehType in this.SubPouFarinehTypes)
            {
                pouFarinehType.AddForceSaveAction();
                Application.DoEvents();
            }
            MainManager.SaveProject(false);
        }

        public void ImortAllChildrenNonSmartHMIExprotedFromDal()
        {
           
        }

        
        protected string GetInnerFolderType(string folderPath)
        {
            return Name;
        }
      
        [Browsable(false)]
        public List<PouFarinehType> SubPouFarinehTypes
        {
            get
            {
                var res = new List<PouFarinehType>();
                if (Node != null)
                    foreach (XmlTreeNode xmlTreeNode in Node.Nodes)
                    {
                        if (xmlTreeNode.Tag is PouFarinehType)
                            res.Add(xmlTreeNode.Tag as PouFarinehType);
                        if (xmlTreeNode.Tag is FolderFarinehType)
                        {
                            var folder = xmlTreeNode.Tag as FolderFarinehType;
                            if (folder != null)
                                res.AddRange(folder.SubPouFarinehTypes);
                        }
                    }
                return res;
            }
        }
        [Browsable(false)]
        public List<PouFarinehType> UnloadedPous
        {
            get
            {
                var res = new List<PouFarinehType>();
                foreach (PouFarinehType subPouFarinehType in SubPouFarinehTypes)
                {
                    if (!subPouFarinehType.PouLoaded && res.IndexOf(subPouFarinehType) < 0)
                        res.Add(subPouFarinehType);
                }
                return res;
            }
        }
        public override void ClearOnClose()
        {
        }
        protected string GetInnerFileType(string filePath)
        {
            return this.Name;
            //PouBase pou =
            //    PouBase.LoadPouFrom(Path.GetFileNameWithoutExtension(filePath), filePath,
            //                        /*BlockStandardTypeEnum.Standard1131, */null);
            //return Standard1131PouFarinehType.GetStandard1131PouTypeName(pou.Body.BodyType);
        }
        #endregion
    }
}
