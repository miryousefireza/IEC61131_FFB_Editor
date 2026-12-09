using System;
using System.Windows.Forms;
using DXS.Shared.Communications.Base;

namespace DXS.Shared.Communications.PCE
{
    public partial class PCECommandReciver : CommandReceiver
    {

        //public delegate void OpenProject(object sender, string projectFullName);
        //public delegate void 
        public PCECommandReciver()
        {
            InitializeComponent();
        }
        #region Overrides of CommandReceiver

        public override bool SetApplicationPath()
        {
            try
            {
                Environment.SetEnvironmentVariable(
                    SharedInfo.PCE_ApplicationPath_RegistryName,
                    Application.ExecutablePath,
                    EnvironmentVariableTarget.User);
                return true;
            }
            catch (Exception)
            {
                //TODO kambiz
                return false;
            }

        }

        public override bool SetWindowName(string name)
        {
            try
            {
                var oldVal = Environment.GetEnvironmentVariable(
                    SharedInfo.PCE_WindowName_RegistryName,
                    EnvironmentVariableTarget.User);
                if (!string.Equals(name,oldVal,StringComparison.CurrentCultureIgnoreCase))
                    Environment.SetEnvironmentVariable(
                        SharedInfo.PCE_WindowName_RegistryName,
                        name,
                        EnvironmentVariableTarget.User);
                return true;
            }
            catch (Exception)
            {
                //TODO Kambiz
                return false;
            }
        }

        #endregion
    }
}
