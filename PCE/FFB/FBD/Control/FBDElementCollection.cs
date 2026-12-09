using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.ErrorElements;

namespace DXS.PCE.FFB.FBD.Control
{
    [Serializable]
    public class FbdElementCollection : CollectionBase
    {
        public FbdElement this[int index]
        {
            get { return ((FbdElement) List[index]); }
            set { List[index] = value; }
        }

        public void AddRange(FbdElementCollection elems)
        {
            foreach (FbdElement elem in elems)
                Add(elem);
        }
        public int Add(FbdElement FBDElement)
        {
            if (IndexOf(FBDElement) >= 0)
                return -1;
            try
            {
                if (FBDElement is FbdFunctionBlock)
                {
                    //ke880721 var fb = (FBDElement as FbdFunctionBlock);
                    //if ( /*FBDElement.ParentFBD.*/
                    //    BlockTagExists(fb.BlockTag, null) && FBDElement.ParentFbd != null)
                    //    fb.BlockTag =
                    //        FBDElement.ParentFbd.GetNewBlockTag(/*fb.ManIdDevId, */fb.DisplayTypeName,fb);
                }
                int current_exe_ord = FBDElement.ExecutionOrderId;   //add Miryousefi
                if (current_exe_ord <= List.Count && current_exe_ord >= 0 && !Main.Migrate.MainManager.Loading)
                {
                    foreach (FbdElement fbdElem in this)
                    {
                        if (fbdElem.ExecutionOrderId >= current_exe_ord)
                            fbdElem.ExecutionOrderId++;
                        if (fbdElem.GoFbdElement != null)
                            fbdElem.GoFbdElement.Refresh();
                    }
                }
            }
            catch (Exception e)
            {
                Main.Migrate.MainManager.WriteError(e);
            }//            OnElementAdded(this, new EventArgs());
            return (List.Add(FBDElement));
        }

        public int Add(FbdElementCollection FBDElementlist)
        {
            foreach (FbdElement e in FBDElementlist)
                Add(e);
            return 1;
        }

        public int Add(List<FbdElement> FBDElementlist)
        {
            foreach (FbdElement e in FBDElementlist)
                Add(e);

            return 1;
        }

        public int IndexOf(FbdElement FBDElement)
        {
            return (List.IndexOf(FBDElement));
        }

        public List<ProgrammingToolsElement> ElementsBase // This list should not be manipulated
        {
            get
            {
                List<ProgrammingToolsElement> res = new List<ProgrammingToolsElement>();
                foreach (ProgrammingToolsElement pte in List)
                {
                 res.Add(pte);   
                }               

                return res;
            }
        }
        public void Insert(int index, FbdElement FBDElement)
        {
            List.Insert(index, FBDElement);
//            OnElementAdded(this, new EventArgs());
        }

        public void Remove(FbdElement FBDElement)
        {
            if (List.Contains(FBDElement))
            {
                int current_exe_ord = FBDElement.ExecutionOrderId;   //add Miryousefi
                foreach (FbdElement fbdElem in this)
                {
                    if (fbdElem.ExecutionOrderId > current_exe_ord)
                        fbdElem.ExecutionOrderId--;                                        
                }
                List.Remove(FBDElement);
                //  foreach (FbdElement fbdElem in this)
               //    if (fbdElem.GoFbdElement != null)
                  //  fbdElem.GoFbdElement.Refresh(); ;
                //                OnElementRemoved(this, new EventArgs());
            }
        }


        public bool Contains(FbdElement FBDElement)
        {
            // If value is not of type Value, this will return false.
            return (List.Contains(FBDElement));
        }

        public override string ToString()
        {
            string res = "";
            foreach (FbdElement item in this)
                if (res == "")
                    res = item.ToString();
                else
                    res += ", " + item;
            return res;
        }

        public bool IsDependentTo(FbdElement pElem)
        {
            foreach (FbdElement elem in this)
                if (elem.IsDependentTo(pElem))
                    return true;
            return false;
        }

        public bool IsSubsetOf(FbdElementCollection pElemCollection)
        {
            foreach (FbdElement elem in this)
                if (pElemCollection.IndexOf(elem) < 0)
                    return false;
            return true;
        }

        internal bool BlockTagExists(string pFBInstanceName, FbdElement ByPassElem)
        {
            if(Main.Migrate.MainManager.Loading)
                return false;
            foreach (FbdElement elem in this)
                if (elem is FbdFunctionBlock)
                    try
                    {
                        if (elem != ByPassElem)
                        {
                            var FB = (FbdFunctionBlock)elem;
                            if (FB.BlockTag == null || pFBInstanceName == null)
                                return true;
                            if (FB.BlockTag.ToUpper() == pFBInstanceName.ToUpper())
                                return true;
                        }
                    }
                    catch (Exception e)
                    {
                        Main.Migrate.MainManager.WriteError(e);
                    }
            return false;
        }
    }
}