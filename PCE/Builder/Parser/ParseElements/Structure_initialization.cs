using System;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Structure_initialization : PositionableList // ArrayInitialization is a seri of ArrayCellInitialization
    {
        public Structure_initialization(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public Structure_element_initialization this[int index]
        {
            set
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    List[index] = value;
            }
            get
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    return (Structure_element_initialization)(List[index]);
                return null;
            }
        }

        public void Add(Structure_element_initialization structure_element_initialization)
        {
            List.Add(structure_element_initialization);
        }

        public void Remove(int index)
        {
            List.RemoveAt(index);
        }

        public Structure_element_initialization getFieldInit(string FieldName)
        {
            foreach (Structure_element_initialization structure_element_initialization in this)
            {
                if (structure_element_initialization.FieldName.ToUpper() == FieldName.ToUpper())
                    return structure_element_initialization;
            }
            return null;
        }

        public override bool Verify()
        {
            throw new Exception("The method or operation is not implemented.");
        }
    }
}