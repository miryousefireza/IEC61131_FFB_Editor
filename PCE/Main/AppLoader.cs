using System;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;
using DXS.DAL;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.Main
{
    public class AppLoader
    {
        [STAThread]
        private static void Main()
        {
//          
            DoStartup();
        }

        private static void DoStartup()
        {
            // Modify this version, whenever changes are made such that the persisted state cannot be loaded anymore.
            string curVersion = "1.0";
            Configs.ValidatePersistedStateVersion(curVersion);
            Configs.StoreVersionInfo(curVersion);

            var mainForm = (MainFormNew) MainManager.MainPage;
            Application.ThreadException += Application_TheardException;

            // TODO: Detect if currently the application is running by correcting below
            bool bRunning = false;
            foreach (Process p in Process.GetProcesses(Environment.MachineName))
            {
                if (p.MainWindowHandle != IntPtr.Zero)
                {
                    // Process name gets truncated!
                    if (p.ProcessName == "TabbedMDI")
                    {
                        bRunning = true;
                        MessageBox.Show("Activating the already open instance of TabbedMDI.exe.");
                        MainFormNew.SetForegroundWindow(p.MainWindowHandle);
                        break;
                    }
                }
            }  


            if (!bRunning)
            {
                try
                {
                    Application.Run(mainForm);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e);
                }
            }
        }
        
        private static void Application_TheardException(object sender, ThreadExceptionEventArgs e)
        {
            MainManager.WriteInfo(e.Exception.Message);
        }
        
    }
}
