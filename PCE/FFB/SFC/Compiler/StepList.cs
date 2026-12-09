using System;
using System.Collections;

namespace DXS.PCE.FFB.SFC.Compiler
{
    public class StepList : ArrayList
    {
/*		public new TStepR this[int index]
		{
			get
			{
				return getItems(index);
			}
			set
			{
				setItems(index,value);
			}
		}*/

        public StepR getItems(int Index)
        {
            StepR result = null;
            result = (StepR) base[Index];

            return result;
        }

        public void setItems(int Index, StepR Value)
        {
            this[Index] = Value;
        }
    } // end TStepList
}