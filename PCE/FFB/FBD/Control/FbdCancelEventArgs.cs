using System.ComponentModel;

namespace DXS.PCE.FFB.FBD.Control
{
    public class FbdCancelEventArgs : CancelEventArgs
    {
        private bool currentStatus;

        public FbdCancelEventArgs(bool cancel, bool currentStatus) : base(cancel)
        {
            this.currentStatus = currentStatus;
        }

        public bool CurrentStatus
        {
            get { return currentStatus; }
        }
    }
}
