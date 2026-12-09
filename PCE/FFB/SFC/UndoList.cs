using System;
using System.Collections;

namespace DXS.PCE.FFB.SFC
{
    public class UndoList : ArrayList /*ke TObjectList ke*/
    {
        public bool Enabled
        {
            get { return FEnabled; }
            set { FEnabled = value; }
        }

        public UndoNode CurrentNode
        {
            get { return GetCurrentNode(); }
        }

        public int LastGroup
        {
            get { return GetLastGroup(); }
        }

        public int CurrentIndex = 0;
        public bool FEnabled = false;
        public bool FGrouped = false;
        public bool FFirstElement = false;

        public bool AddNode()
        {
            bool result = false;
            int i = 0;
            UndoNode tmpUndoNode = null;
            if (!Enabled)
            {
                result = false;
            }
            else
            {
                result = true;
                for (i = CurrentIndex + 1; i <= Count - 1; i ++)
                {
                    this[i] = null;
                }
                for (i = Count - 1; i >= CurrentIndex + 1; i--)
                {
                    this.Remove(i);
                }
                tmpUndoNode = new UndoNode();
                if (FGrouped)
                {
                    if (FFirstElement)
                    {
                        tmpUndoNode.Group = LastGroup + 1;
                        FFirstElement = false;
                    }
                    else
                    {
                        tmpUndoNode.Group = LastGroup;
                    }
                }
                else
                {
                    tmpUndoNode.Group = LastGroup + 1;
                }
                CurrentIndex = Add(tmpUndoNode);
            }
            return result;
        }

        public void BeginGroup()
        {
            FGrouped = true;
            FFirstElement = true;
        }

        public new void Clear()
        {
            int i = 0;
            for (i = 0; i <= Count - 1; i ++)
            {
                RemoveAt(i);
            }
        }

        //Constructor  Create()
        public UndoList()
        {
            CurrentIndex = -1;
            FEnabled = false;
//			OwnsObjects = false;
            FGrouped = false;
        }

        public void EndGroup()
        {
            FGrouped = false;
        }

        public UndoNode GetCurrentNode()
        {
            UndoNode result = null;
            if ((CurrentIndex < 0) || (CurrentIndex >= Count))
            {
                result = null;
            }
            else
            {
                result = (UndoNode) this[CurrentIndex];
            }
            return result;
        }

        public UndoNode getItems(int Index)
        {
            UndoNode result = null;
            result = ((UndoNode) (this[Index]));
            return result;
        }

        public int GetLastGroup()
        {
            int result = 0;
            if (CurrentIndex < 0)
            {
                result = 0;
            }
            else
            {
                result = CurrentNode.Group;
            }
            return result;
        }

        public int IndexOf(SFCElement ASFCElement)
        {
            int result = 0;
            int i = 0;
            result = -1;
            for (i = 0; i <= Count - 1; i ++)
            {
                if (getItems(i).ChangedElement == ASFCElement)
                {
                    result = i;
                    break;
                }
            }
            return result;
        }

        public void setItems(int Index, UndoNode Value)
        {
            this[Index] = Value;
        }
    } // end TUndoList
}