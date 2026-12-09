using System;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;
using DXS.DAL;

namespace DXS.PCE.Main.Migrate
{
    class MigrateFormLoader
    {
        [STAThread]

        public static void Main(string[] args)
        {
            //System.Diagnostics.Debugger.Break();

            string curVersion = "1.0";
            Configs.ValidatePersistedStateVersion(curVersion);
            Configs.StoreVersionInfo(curVersion);

            var page = MainFormNew.Instance;// MainManager.MainPage;//LogicalAddressEditor();//
            Application.ThreadException += Application_TheardException;
            Application.ApplicationExit += Application_ApplicationExit;
            page.Disposed += Application_Disposed;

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
            //if (args.Length == 2)
                MainManager.StartupArgs = args;
            if (!bRunning)
            {   
                        Application.Run(page);
            }
        }
        private static void Application_TheardException(object sender, ThreadExceptionEventArgs e)
        {
            MainManager.WriteInfo(e.Exception.Message);
        }


        private static void Application_ApplicationExit(object sender, EventArgs e)
        {
            MainManager.DoSaveEventLogger();
        }

        private static void Application_Disposed(object sender, EventArgs e)
        {
            MainManager.DoSaveEventLogger();
            
        }
    }
}
