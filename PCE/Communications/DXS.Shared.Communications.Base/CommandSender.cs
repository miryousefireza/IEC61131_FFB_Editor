using System;
using System.Diagnostics;
using DXS.Shared.Communications.Base.API;

namespace DXS.Shared.Communications.Base
{
    public abstract class  CommandSender : ICommandSender
    {
        #region Implementation of ICommandSender

        public virtual bool OpenReceiver(params string[] args)
        {
            if (!IsReceiverRunning)
            {
                string arguments = "";
                if (args != null)
                    foreach (string argument in args)
                        arguments += argument + " ";

                Process.Start(GetApplicationPathReceiver(), arguments);
            }
            return true;
        }

        public virtual bool Send(string command)
        {
            //Get a handle for the Calculator Application main window
            int hwnd = Win32.FindWindow(null, GetWindowNameReceiver());
            if (hwnd != 0)
            {
                Win32.SendArgs((IntPtr) hwnd, command);
                return true;
            }

            return false;
        }

        public virtual bool CloseReceiver()
        {
            //Get a handle for the Calculator Application main window
            int hwnd = Win32.FindWindow(null, GetWindowNameReceiver());

            //send WM_CLOSE system message
            if (hwnd != 0)
            {
                Win32.SendMessage(hwnd, Win32.WM_CLOSE, 0, IntPtr.Zero);
                return true;
            }
            
            return false;
        }

        public abstract string GetApplicationPathReceiver();
        public abstract string GetWindowNameReceiver();

        public bool IsReceiverRunning
        {
            get
            {
                var windowsName = GetWindowNameReceiver();
                if (string.IsNullOrEmpty(windowsName)) return false;
                return Win32.FindWindow(null, GetWindowNameReceiver()) > 0;
            }
        }

        #endregion
    }
}
