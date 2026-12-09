using System;
using System.Collections;

namespace DXS.PCE.FFB.SFC.Compiler
{
    public class TActionRList : CollectionBase
    {
        public ActionR getItems(int Index)
        {
            ActionR result = null;
            // Unsupported property or method: 'List'
            result = (ActionR) this[Index];
            return result;
        }

        public ActionR this[int index]
        {
            get { return (ActionR) List[index]; }
            set { List[index] = value; }
        }

        public int IndexOf(string AName)
        {
            int result = 0;
            int i = 0;
            result = -1;
            for (i = 0; i <= this.Count - 1; i ++)
            {
                if (getItems(i).Name == AName)
                {
                    result = i;
                    break;
                }
            }
            return result;
        }

        public void setItems(int Index, ActionR Value)
        {
            this[Index] = Value;
        }

        public void Add(ActionR elem)
        {
            List.Add(elem);
        }
    } // end TActionList
}