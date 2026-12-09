using System.Collections.Generic;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.ElementaryValues;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class TIME_OF_DAY : ANY_DATE
    {
        private readonly TimeOfDayValue _TIMEOFDAYValue;
                
        public TIME_OF_DAY(int pDayHour,
                           int pDayMin,
                           float pDaySecond, Verifier pVerifier)
            : base(pVerifier)
        {
            _TIMEOFDAYValue = new TimeOfDayValue(pDayHour, pDayMin, pDaySecond);
        }

        
        public TimeOfDayValue Value
        {
            get { return _TIMEOFDAYValue; }
        }


        public int DayHour
        {
            get { return _TIMEOFDAYValue.DayHour; }
            set { _TIMEOFDAYValue.DayHour = value; }
        }

        
        public int DayMin
        {
            get { return _TIMEOFDAYValue.DayMin; }
            set { _TIMEOFDAYValue.DayMin = value; }
        }


        public float DaySecondFloat
        {
            get { return _TIMEOFDAYValue.DaySecond; }
            set { _TIMEOFDAYValue.DaySecond = value; }
        }

        public int DaySecond
        {
            get { return (int)_TIMEOFDAYValue.DaySecond; }
        }        
        public override DataType Type
        {
            get
            {
                DataType result = TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.TIME_OF_DAY];
                //result.Add(base.Type); 
                return result;
            }
        }

        
        public override bool Verify()
        {
            return ((DayHour >= 0 && DayHour <= 23) &&
                    (DayMin >= 0 && DayMin <= 59) &&
                    (DaySecond >= 0 && DaySecond <= 59));
        }

        
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();
            return getSimpleCode();
        }

        protected override string getSimpleCode()
        {
            return "TimeOfDay1::makeTimeOfDay(" + DayHour + ", " + DayMin + ", " + (int)DaySecondFloat + ", " + ((DaySecondFloat - (int)(DaySecondFloat)) * 1000) + ")";
        }


        public override Value toValue
        {
            get
            {
                return new TimeOfDayValue(DayHour, DayMin, DaySecond); 
            }
        }

        //public override Value toValue
        //{
        //    get { return FValue; }
        //}
    }
}