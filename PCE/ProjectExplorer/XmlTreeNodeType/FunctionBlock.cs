using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.XPath;
using DXS.DAL;
using DXS.PCE.ControlLibrary.CommonForms;
using DXS.PCE.ControlLibrary.XmlTreeView;
using DXS.PCE.DataTypes.Depository;
using DXS.PCE.FFB.FBD.Control;

using DXS.PCE.Main;
using DXS.PCE.Main.Dialog;
using DXS.PCE.Main.Migrate;
using DXS.PCE.DataTypes;
using System.Xml;
using DXS.PCE.Main.Find;
using DXS.PCE.ProjectExplorer.Searcher;
using DXS.PCE.Versioning;

namespace DXS.PCE.ProjectExplorer.XmlTreeNodeType
{
    public enum FunctionBlockType
    {
        Normal,
        ExternalPOU,
    }
    public class FunctionBlock : FarinehType
    {
        #region Constructors

        public FunctionBlock(XmlTreeNode node, object extraObject, XmlTreeView treeView)
            : base(node, extraObject, treeView)
        {
            fbFactory = (FBFactory)extraObject;
        }

        #endregion

        #region Fields

        private FBFactory fbFactory;
        private bool defaultSmartLoaded = false;

        #endregion

        #region Properties

        public FBFactory FbFactory
        {
            get { return fbFactory; }
            set { fbFactory = value; }
        }


        [Browsable(false)]
        public PouBase PouBase
        {
            get
            {
                    return null;
                
            }
        }

        public FunctionBlockType FBType
        {
            get;set;
        }
       
        public string ExternalPOUPath { get; set; }
        #endregion

        #region Methods

        public override List<FindOption> FindOptions
        {
            get
            {
                return GetEmptyList();
            }
        }

        public GeneralHseDevice ParentHseDevice
        {
            get
            {
              
                return null;
            }
        }

        public DeviceFarinehType ParentDevice
        {
            get
            {
                if (ParentFarinehType != null && ParentFarinehType.ParentFarinehType is DeviceFarinehType)
                {
                    var parentDevice = (DeviceFarinehType)this.ParentFarinehType.ParentFarinehType;
                    return parentDevice;
                }
                return null;
            }
        }


        public string ManIDDevId
        {
            get {
                
                return "";
            }
            }
        
        public override string GetTooltip()
        {
            if (MainManager.Loading)
                return "";
            var res = "Block = " + Node.Text + "\n";
            if(FbFactory!=null)
                res += "DDItemID = " + FbFactory.DdItemId + " (0x" + FbFactory.DdItemId.ToString("X") + ")";
            return res;
        }

                

        private void CopyAll(DirectoryInfo source, DirectoryInfo target)
        {
            // Check if the target directory exists, if not, create it.
            if (Directory.Exists(target.FullName) == false)
            {
                Directory.CreateDirectory(target.FullName);
            }

            // Copy each file into it’s new directory.
            bool alreadyExisted = false;
            foreach (FileInfo fi in source.GetFiles())
            {

                foreach (FileInfo fiInTarget in target.GetFiles())
                {
                    if (fiInTarget.Name == fi.Name)
                    {
                        alreadyExisted = true;
                        continue;
                    }
                }
                if (alreadyExisted)
                {
                    alreadyExisted = false;
                    continue;
                }
                fi.CopyTo(Path.Combine(target.ToString(), fi.Name), true);
            }

            // Copy each subdirectory using recursion.
            foreach (DirectoryInfo diSourceSubDir in source.GetDirectories())
            {
                DirectoryInfo nextTargetSubDir =
                    target.CreateSubdirectory(diSourceSubDir.Name);
                CopyAll(diSourceSubDir, nextTargetSubDir);
            }
        }

        public string FBID
        {
            get
            {
                try
                {
                    if (string.IsNullOrEmpty(ManIDDevId) || ManIDDevId.Length < 6 )
                        return "";

                    string manId = ManIDDevId.Substring(0, 6);
                    string deviceId = ManIDDevId.Substring(6);
                    if (string.IsNullOrEmpty(deviceId))
                        return "";
                    return manId.ToUpper() + "." + deviceId.ToUpper() + "." + FbFactory.DdItemId;
                }
                catch (Exception e)
                {
                    MainManager.WriteError(e);
                }
                return "";
            }
        }


        private void CopySmartFiles(DirectoryInfo sourceDirectory)
        {
           
        }


        private void HandleUpdateSmart(object sender, EventArgs e)
        {
           
           
           
        }

      

        private void HandleDeleteSmartObject(object sender, EventArgs e)
        {
           
        }

        private void HandleSelectSmartObject(object sender, EventArgs e)
        {

            
        }

        private void HandleSetExportDataandEventStatus(object sender, EventArgs e)
        {
           
        }



        protected void FindUsageItem_Click(object sender, EventArgs e)
        {
            var result = ProjectSearcher.Search(SearchArg.Tag, null, "", PouBase.DisplayName, "");
            SearchResultControl.showResults(result, 0);
        }

        #endregion

        #region Overrided Methods/Handlers
     
        public override void DoAfterAdd(XmlTreeViewAfterDoAction args)
        {
            base.DoAfterAdd(args);
            try
            {
                if (args.ActionType == XmlTreeViewActionType.AddXml)
                {
                    //uint dditemId = BlockDepository.Instance.FunctionBlockDepository[node.Text].DDItemID;
                    //           string deviceinfo1 = DeviceInfo;
                    //if (DeviceInfo != null)
                    //{

                    //string manIdDeviceID = DeviceInfo.ManIdDevType.ToUpper();

                    //if (manIdDeviceID != null && manIdDeviceID.Trim() != "")
                    //{
                    //    string devId = manIdDeviceID.Substring(6).ToUpper();
                    //    string manId = manIdDeviceID.Substring(0, 6).ToUpper();
                    //    PouBase pouBase = BlockDepository.Instance.FunctionBlockDepository.GetFunctionBlock(manId + devId, UInt32.Parse(dditemId.ToString()));
                    //    fbFactory = new FBFactory(-1, dditemId);
                    //    //pouBase.o
                    //    pouBase.SmartGuidOnDal = args.XmlElement.GetAttribute("smart-guid-on-dal");
                    //}
                    //}
                    //if (args.XmlElement.Attributes.GetNamedItem("defaultSmartLoaded") != null)
                    //    DefaultSmartLoaded = bool.Parse(args.XmlElement.GetAttribute("defaultSmartLoaded"));
                }
            }
            catch (Exception e)
            {
                MainManager.WriteError(e);
            }
        }
     
        public override void DoAfterSave( XmlTreeViewAfterDoAction args)
        {
            base.DoAfterSave( args);
            // PouBase pouBase = BlockDepository.Instance.FunctionBlockDepository.GetFunctionBlock(manId + deviceId, UInt32.Parse(ddItemId));

            try
            {
                //String manIdDeviceID = DeviceInfo.ManIdDevType.ToUpper();
                //if (manIdDeviceID != null && manIdDeviceID.Trim() != "")
                //{
                //    string devId = manIdDeviceID.Substring(6).ToUpper();
                //    string manId = manIdDeviceID.Substring(0, 6).ToUpper();
                //    uint dditemId = BlockDepository.Instance.FunctionBlockDepository[node.Text].DDItemID;
                //    PouBase pouBase = BlockDepository.Instance.FunctionBlockDepository.GetFunctionBlock(manId + devId, UInt32.Parse(dditemId.ToString()));

                //    if (pouBase.SmartGuidOnDal != null && pouBase.SmartGuidOnDal.Trim() != "")
                //    {
                //        args.XmlElement.SetAttribute("smart-guid-on-dal", pouBase.SmartGuidOnDal);
                //    }
                //}
                //args.XmlElement.SetAttribute("defaultSmartLoaded ", DefaultSmartLoaded.ToString());

            }
            catch (Exception e)
            {
                Console.WriteLine(e);
            }
        }

        public override ContextMenuStrip GetContextMenuStrip()
        {
            var menuStrip = base.GetContextMenuStrip();
           
            return menuStrip;
		}
		
        private void HandleSelectVarForExport(object sender, EventArgs e)
        {
            if (PouBase == null)
                return;

            ExcelExportParameterSelectionFrom selectionForm = ExcelExportParameterSelectionFrom.GetInstance(PouBase);
            selectionForm.ShowForm();
        }

        public override void ClearOnClose()
        {
        }

        #endregion
    }


}
