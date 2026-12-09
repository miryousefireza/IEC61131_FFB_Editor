using System;
using System.Collections.ObjectModel;

namespace DXS.PCE.FFB.FBD
{
    [Serializable]
    public class GoFBPinCollection : Collection<GoFbdPin>
    {
        public GoFbdPin this[string name]
        {
            get
            {
                foreach (GoFbdPin pin in this)
                    if (pin.Name.ToUpper() == name.ToUpper())
                        return pin;
                return null;
            }
        }

        public float MaxWidth
        {
            get
            {
                float result = 0;
                foreach (GoFbdPin pin in this)
                {
                    Math.Max(pin.Width, result);
                }
                return result;
            }
        }

        public void Remove(string pinName)
        {
            int index = 0;
            foreach (GoFbdPin pin in this)
            {
                if (pin.FbdPin.Name.ToUpper() == pinName.ToUpper())
                {
                    RemoveAt(index);
                    break;
                }
                index++;
            }
        }
    }
}