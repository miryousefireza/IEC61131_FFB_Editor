using System.Collections;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Var_specification_enumerated : Var_specification
    {
        public string enumerated_TypeName;
        private ArrayList EnumValues;

        public Var_specification_enumerated(Verifier pVerifier)
            : base(pVerifier)
        {
            EnumValues = new ArrayList(0);
        }

        public string getEnumVal(int index)
        {
            if ((index > 0) && (index < EnumValues.Count))
                return (string)EnumValues[index];
            else
                return "";
        }

        public string AddEnumVal(int index)
        {
            return (string)EnumValues[index];
        }

        public void Add(string Val)
        {
            EnumValues.Add(Val);
        }

        public int Count
        {
            get { return EnumValues.Count; }
        }

        public void Add(Var_specification_enumerated var_specification_enumerated)
        {
            for (int i = 0; i <= var_specification_enumerated.Count; i++)
                EnumValues.Add(EnumValues[i]);
        }

        public void Remove(int index)
        {
            EnumValues.Remove(index);
        }

        public string this[int index]
        {
            get { return getEnumVal(index); }
        }

        public override bool VerifyInitialization(Var_initialization var_initialization)
        {
            if (var_initialization == null)
                return false;
            if (!(var_initialization is Var_Initialization_EnumeratedValue))
                return false;
            if (this.EnumValues.IndexOf(((Var_Initialization_EnumeratedValue)var_initialization).Value) < 0)
                return false;
            return true;
        }
    }

}