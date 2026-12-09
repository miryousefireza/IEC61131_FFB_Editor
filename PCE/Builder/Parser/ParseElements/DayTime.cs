using DXS.PCE.DataTypes;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class DayTime : TIME_OF_DAY // its a stereotype for DayTime
    {
        
        public DayTime(int pDayHour,
                       int pDayMin,
                       float pDaySecond, Verifier pVerifier)
            : base(pDayHour,
                   pDayMin,
                   pDaySecond, pVerifier)
        {
        }

        
        public override DataType Type
        {
            get
            {
                //DataType result = new DataType ();
                var result = TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.TIME_OF_DAY];
                //result.Add(base.Type); 
                return result;
            }
        }
    }

}