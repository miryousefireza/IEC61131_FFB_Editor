using System;
using System.Collections.Generic;
using System.Threading;

namespace DXS.PCE.Debugging.Actions
{
    public class QueueActions : IDisposable
    {
        #region [ Variables ]

        private readonly EventWaitHandle wh;
        private readonly Thread worker;
        private readonly object locker;
        private readonly Queue<UserRequestAction> actions;
        private object disposing ;
        #endregion

        #region [ Constructor ]
        public QueueActions()
        {
            wh = new AutoResetEvent(false);
            locker = new object();
            actions = new Queue<UserRequestAction>();
            disposing = false;
            worker = new Thread(QuantumActionExecutor);
            worker.Start();
        } 
        #endregion

        #region [ Properties ]
        public bool Disposing
        {
            get { return (bool)disposing; }
        } 
        #endregion

        public int NonAckedActionsCount
        {
            get { lock (locker) return actions.Count; }
        }
        private void QuantumActionExecutor()
        {
            while (true)
            {
                UserRequestAction action = null;
                lock (locker)
                    if (actions.Count > 0)
                    {
                        action = actions.Peek();
                        if (action == null) return;
                    }
                if (action != null)
                    action.Execute();

                wh.WaitOne();         // No more actions - wait for a signal
            }
        }
        private void EnqueueAction(UserRequestAction actionRequest)
        {
            lock (locker)
            {
                if (actionRequest == null) actions.Clear();
                actions.Enqueue(actionRequest);
            }
            if (NonAckedActionsCount - 1 == 0)
                wh.Set();
        }

        public void AcknowledgeAction()
        {
            if (NonAckedActionsCount != 0)
            {
                actions.Dequeue();
                wh.Set();
            }
        }
        public void PerformAction(UserRequestAction actionRequest)
        {
            EnqueueAction(actionRequest);
        }
        public void Dispose()
        {
            lock (disposing)
            {
                if (!(bool)disposing)
                {
                    disposing = true;
                    EnqueueAction(null); // Signal the consumer to exit.
                    worker.Join(); // Wait for the consumer's thread to finish.
                    wh.Close(); // Release any OS resources.
                }
            }
        }
        public void Clear()
        {
            lock (locker)
            {
                actions.Clear();
            }
        }
    }
}
