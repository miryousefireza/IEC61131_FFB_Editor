namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class IL_ParamElements : PositionableList
    {
        public IL_ParamElements(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public IL_ParamElement this[int index]
        {
            set
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    List[index] = value;
            }
            get
            {
                if ((index >= 0) && (index <= List.Count - 1))
                    return (IL_ParamElement)(List[index]);
                return null;
            }
        }

        public void Add(IL_ParamElement iL_ParamElement)
        {
            List.Add(iL_ParamElement);
        }

        public void Add(IL_ParamElements il_ParamElements)
        {
            foreach (IL_ParamElement il_ParamElement in il_ParamElements)
                Add(il_ParamElement);
        }

        public void Remove(int index)
        {
            List.RemoveAt(index);
        }

        
        public override bool Verify()
        {
            bool result = true;
            foreach (IL_ParamElement il_ParamElement in this)
            {
                if (!il_ParamElement.Verify())
                    result = false;
            }
            return result;
        }
    }
}