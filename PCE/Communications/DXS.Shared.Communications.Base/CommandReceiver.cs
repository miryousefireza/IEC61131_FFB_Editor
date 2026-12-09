using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using DXS.Shared.Communications.Base.API;

namespace DXS.Shared.Communications.Base
{
    /// <summary>
    /// 
    /// </summary>
    /// <remarks>The derived class of <see cref="CommandReceiver"/> should 
    /// override <see cref="CommandReceiver"/>.<c>SetApplicationPath</c> and 
    /// <see cref="CommandReceiver"/>.<c>SetWindowName</c> methods.</remarks>
    public partial class CommandReceiver : Form , ICommandReceiver
    {
        protected CommandReceiver()
        {
            InitializeComponent();
        }

        #region Implementation of ICommandReceiver

        public event CommandReceiveHandler CommandReceived;

        public virtual bool SetApplicationPath()
        {
            throw new NotImplementedException(
                "this method should be implemented in parent form");
        }

        public virtual bool SetWindowName(string name)
        {
            
            throw new NotImplementedException(
                "this method should be implemented in parent form");
        }

        protected override void WndProc(ref Message m)
        {
            switch (m.Msg)
            {
                case Win32.WM_COPYDATA:
                    var st = (Win32.CopyDataStruct)Marshal.PtrToStructure(m.LParam, typeof(Win32.CopyDataStruct));
                    string command = Marshal.PtrToStringUni(st.lpData);
                    if (CommandReceived != null) CommandReceived(this,command);
                    break;
                default:
                    // let the base class deal with it
                    base.WndProc(ref m);
                    break;
            }
        }
        public void UpdateWindowName()
        {
            if (!this.DesignMode) SetWindowName(base.Text);

        }
        public override string Text
        {
            get
            {
                return base.Text;
            }
            set
            {
                base.Text = value;
            }
        }

        #endregion

        private void CommandReceiverLoad(object sender, EventArgs e)
        {
            if (!this.DesignMode) SetApplicationPath();
        }
    }
}
