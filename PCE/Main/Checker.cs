using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using DXS.PCE.DataTypes;
using DXS.PCE.FFB.FBD;
using DXS.PCE.FFB.FBD.Control;
using DXS.PCE.FFD;
using DXS.PCE.Main.Error;
using DXS.PCE.Main.Migrate;
using DXS.PCE.ProjectExplorer.XmlTreeNodeType;
using DXS.PCE.VariableManagement;
#if !HIST
using DXS.PCE.HSENetwork;
#endif


namespace DXS.PCE.Main
{
    internal class Checker
    {
        //this is single-ton class that perform check for errors and report
        //them in ErrorManager
        private static Checker checker;

        public static Checker Instance()
        {
            if (checker == null)
                checker = new Checker();
            return checker;
        }

       
        

        /*look in all control strategies and check if each FFB update or not
         * it means doesn't conflict in Pins or Variable*/

        public void checkPinsOfFFBs()
        {
         

            return; // "No Device Has Pin Conflict";
        }


        /*check all control strategies and find FbdFunctionBlock that deployed on Farinedevice
         but the Channel of FBD is not set, or has Channel with invalid rack number or slot number */

       
        /*this method use in "checkChannels" method, and check that 
         * Type of 'Card' who installed in special 'Rack' on special 'Slot' is consistent
         * with 'Block' that set to this location*/


        public void checkMultiOutputDeviceOnOneChannel()
        {
            
        }


        /*check that each FbdFunctionBlock has deployed on device or not*/

        public void checkDeviceAssignToFunctionBlock()
        {
           
        }


        /*in online mode, check that Device who assigned to each FbdFunctionBlock is online
         or not, if it isn't online show error!*/

        

        /*iterate on all control strategies and for each device find links of it,
         if this number bigger than acceptable NumberOfLinks report error!*/

        public void checkNumberOfLinksOnDevice()
        {
            
            
        }

        public void checkNumberOfBlocksOnDevice()
        {
            
        }

        private void SetError(FbdFunctionFunctionBlockBase item, string error)
        {
            item.Color1 = Color.DarkRed;
            var errItem = new IntegrityErrorItem
                              {
                                  Type = ErrorListType.Error,
                                  Item = item.DisplayTypeName,
                                  Description = error,
                                  Owner = this
                              };
            var fbdDeviceBlock = item as FbdDeviceBlock;
            if (fbdDeviceBlock != null && fbdDeviceBlock.DeployedOnDevice != null)
                errItem.Device = fbdDeviceBlock.DeployedOnDevice.DeviceTag;
            MainManager.ErrorManager.Add(errItem);
        }

        private void SetError2(FbdFunctionBlock b1, FbdFunctionBlock b2, string errMsg)
        {
            b1.Color1 = b2.Color1 = Color.DarkRed;
            var errItem = new ErrorListItem
                              {
                                  Type = ErrorListType.Error,
                                  Source = (b1.FBName + " and " + b2.FBName),
                                  Item = "Channel",
                                  Description = errMsg,
                                  Owner = this
                              };
            if (b1.DeployedOnDevice != null)
                errItem.Device = b1.DeployedOnDevice.DeviceTag;

            MainManager.ErrorManager.Add(errItem);
        }

        private void SetError3(TreeNode d1, TreeNode d2, string errMsg)
        {
            var errItem = new AdrConflictErrorItem
                              {
                                  Src1 = d1,
                                  Src2 = d2,
                                  Type = ErrorListType.Error,
                                  Source = (((DeviceFarinehType) d1.Tag).DeviceName + " and " +
                                            ((DeviceFarinehType) d2.Tag).DeviceName),
                                  Item = "NodeAddress",
                                  Description = errMsg,
                                  Owner = this
                              };
            MainManager.ErrorManager.Add(errItem);
        }

        private void SetError4(DeviceFarinehType d, string errMsg)
        {
            var errItem = new ErrorListItem
                              {
                                  Type = ErrorListType.Error,
                                  Source = d.DeviceName,
                                  Item = "too many link on device",
                                  Description = errMsg,
                                  Owner = this
                              };
            errItem.Device = d.DeviceTag;
            MainManager.ErrorManager.Add(errItem);
        }

        private void SetError5(DeviceFarinehType d, string errMsg)
        {
            var errItem = new ErrorListItem
                              {
                                  Type = ErrorListType.Error,
                                  Source = d.DeviceName,
                                  Item = "too many blocks on device",
                                  Description = errMsg,
                                  Owner = this
                              };
            errItem.Device = d.DeviceTag;
            MainManager.ErrorManager.Add(errItem);
        }
    } // end Checker class
}