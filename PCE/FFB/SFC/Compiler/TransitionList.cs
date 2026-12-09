using System;
using System.Collections;

namespace DXS.PCE.FFB.SFC.Compiler
{
    public class TransitionList : ArrayList
    {
/*		new public TTransitionR this[int index]
		{
			get
			{
				return getItem(index);
			}
			set
			{
				setItem(index,value);
			}
		}*/

        public TransitionR getItem(int Index)
        {
            TransitionR result = null;
            result = (TransitionR) base[Index];
            return result;
        }

        public void setItem(int Index, TransitionR Value)
        {
            this[Index] = Value;
        }
    } // end TTransitionList
}