using System;
using System.Collections.ObjectModel;

namespace DXS.PCE.FFB.FBD
{
    [Serializable]
    public class GoElementCollection : Collection<GoFbdElement>
    {
        public void Add(GoElementCollection elementCollection)
        {
            foreach (GoFbdElement elem in elementCollection)
                Add(elem);
        }
    }
}