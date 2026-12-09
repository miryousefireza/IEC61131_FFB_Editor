using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using DXS.Shared.Communications.Base;

namespace DXS.Shared.Communications.PCE
{
    public class PCECommandSender : CommandSender
    {
        private readonly string _projectFileName;
        public PCECommandSender(string projectFileName)
        {
            _projectFileName = projectFileName;
        }

        public PCECommandSender()
        {
            string hmiProjectPath = Hmi.Settings.GeneralSettings.DcsProjectPath;
            string pceProjectPath = hmiProjectPath + @"\PCE\";
            if (!Directory.Exists(pceProjectPath)) 
                Directory.CreateDirectory(pceProjectPath);
            var files = Directory.GetFiles(pceProjectPath, "*.prj",
                SearchOption.AllDirectories);
            _projectFileName = (files.Length > 0 ? files[0] : pceProjectPath);
        }

        #region [ Overrides of CommandSender ]

        public override string GetApplicationPathReceiver()
        {
            var pceAppBin = Environment.GetEnvironmentVariable(
                SharedInfo.PCE_ApplicationPath_RegistryName,
                EnvironmentVariableTarget.User);
            
            if (String.IsNullOrEmpty(pceAppBin))
            {
                var openDialog = new OpenFileDialog
                                     {
                                         Filter = "PCE Application (*.exe)|*.exe"
                                     };
                if (openDialog.ShowDialog() == DialogResult.OK)
                    pceAppBin = openDialog.FileName;
            }
            return pceAppBin;
        }

        public override string GetWindowNameReceiver()
        {
            return Environment.GetEnvironmentVariable(
                SharedInfo.PCE_WindowName_RegistryName,
                EnvironmentVariableTarget.User);
        }

        #endregion
        
        public bool ShowFunctionBlock(string command)
        {
            if (base.IsReceiverRunning)
            {
                return base.Send(_projectFileName + ";" + command);
            }
            
            return base.OpenReceiver(
                "\"" + _projectFileName + "\""  ,
                 "\"" + command + "\"");
        }
        
    }
}
