using System.Collections;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class ExpandedCaseValues : CollectionBase
    {
        public object this[int index]
        {
            set
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    List[index] = value;
            }
            get
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    return List[index];
                return null;
            }
        }

        public bool Add(object expandedCaseValue)
        {
            if (List.IndexOf(expandedCaseValue) >= 0)
                return false; // element already exists

            List.Add(expandedCaseValue);
            return true;
        }

        public void Remove(int index)
        {
            List.RemoveAt(index);
        }
    }
}