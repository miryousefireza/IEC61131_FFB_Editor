namespace DXS.PCE.Builder.Parser.ParseElements
{
    //	/// <summary>
    //	/// Parse element representing base class for "TypeRefrence"
    //	/// </summary>
    //	public class TypeRefrence:ParseElement
    //	{
    //		private DataType FValue;
    //		public DataType Value
    //		{
    //			get{return FValue;}
    //			set{ FValue = value;}
    //		}
    //		public TypeRefrence(string elementaryTypeName,Verifier pVerifier):base(pVerifier)//'BOOL' | 'BYTE' | 'WORD' | 'DWORD' | 'LWORD'
    //		{
    //			ElementaryTypesEnum elementaryEnum = (ElementaryTypesEnum)Enum.Parse(typeof(ElementaryTypesEnum),elementaryTypeName);
    //			Value = TypeManager.Instance.ElementaryBasicTypes[elementaryEnum];
    //		}
    //		public TypeRefrence(DataType pValue,Verifier pVerifier):base(pVerifier)
    //		{Value = pValue;}
    //	}

    public class Structure_element_initialization : ParseElement //it is sequential
    {
        public Structure_element_initialization(Verifier pVerifier)
            : base(pVerifier)
        {
        }

        public string FieldName;
        private Var_initialization FValue;

        public Var_initialization Value
        {
            get { return FValue; }
            set { FValue = value; }
        }
    }
}