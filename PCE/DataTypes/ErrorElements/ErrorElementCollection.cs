using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace DXS.PCE.DataTypes.ErrorElements
{
    public class ErrorElementCollection : Collection<ErrorElementBase>
    {
        private int AfterInsertedErrorCount;
        private readonly List<ChangeItem> afterInsertErrorHandlers = new List<ChangeItem>();
        public event ChangeItem AfterInsertedError
        {
            add { 
                AfterInsertedErrorCount++;
                afterInsertErrorHandlers.Add(value);
            }
            remove
            {
                if (afterInsertErrorHandlers.IndexOf(value) < 0)
                    return;
                AfterInsertedErrorCount--;
                afterInsertErrorHandlers.Remove(value);
            }
        }
            /// <summary>
        /// Adds an object to the end of the ErrorElementCollection.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public new void Add(ErrorElementBase value)
        {
            Items.Add(value);
            //if (AfterInsertedError != null)
                foreach (ChangeItem item in afterInsertErrorHandlers)
                {
                    item(this, value);                    
                }
        }

        /// <summary>
        /// Adds an ErrorManager to the end of the ErrorElementCollection.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public void Add(ErrorElementCollection value)
        {
            foreach (ErrorElementBase ec in value)
            {
                Items.Add(ec);
                //if (AfterInsertedError != null)
                foreach (ChangeItem item in afterInsertErrorHandlers)
                {
                    System.Windows.Forms.Application.DoEvents();
                    item(this, ec);
                }
            }
        }

        /// <summary>
        /// Inserts an element into the ErrorElementCollection at the 
        /// specified index
        /// </summary>
        /// <param name="index"></param>
        /// <param name="value"></param>
        public new void Insert(int index, ErrorElementBase value)
        {
            Items.Insert(index, value);
            foreach (ChangeItem item in afterInsertErrorHandlers)
            {
                item(this, value);
            }
        }
        //public override event DataChangedHandler DataChanged
        //{
        //    add
        //    {

        //        // Step 1 in subscription
        //        _Events.AddHandler(DataChangedEventKey,value);
        //        /* DataChangedEventCount ++;*/
        //        if(_Events[DataChangedEventKey]==null)
        //            DataChangedEventCount = 0;
        //        else if (_Events[DataChangedEventKey].GetInvocationList()==null)
        //            DataChangedEventCount = 0;
        //        else
        //            DataChangedEventCoun    
        //    }
        //    remove 
        //    {}
        //}
    }
}