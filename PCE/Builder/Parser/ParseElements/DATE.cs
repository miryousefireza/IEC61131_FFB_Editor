using System.Collections.Generic;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.ElementaryValues;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class DATE : ANY_DATE
    {
        private readonly DateValue _DATEValue;

        
        public DATE(float pYear,
                    float pMonth,
                    float pDay, Verifier pVerifier)
            : base(pVerifier)
        {
            _DATEValue = new DateValue(pYear, pMonth, pDay);
            Year = pYear;
            Month = pMonth;
            Day = pDay;
        }

        
        public DateValue Value
        {
            get { return _DATEValue; }
        }

        
        public float Year
        {
            get { return _DATEValue.Year; }
            set { _DATEValue.Year = value; }
        }

        
        public float Month
        {
            get { return _DATEValue.Month; }
            set { _DATEValue.Month = value; }
        }

        
        public float Day
        {
            get { return _DATEValue.Day; }
            set { _DATEValue.Day = value; }
        }

        
        public override DataType Type
        {
            get { return TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.DATE]; }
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
            return "Date1::makeDate(" + Year + "," + Month + "," + Day + ")";
        }


        public override bool Verify()
        {
            return ((Year >= 0) &&
                    (Month >= 1 && Month <= 12) &&
                    (Day >= 1 && Day <= 31));
        }

        
        //public override Value toValue
        //{
        //    get { return FValue; }
        //}
        public override Value toValue
        {

            get { return new DateValue(Year, Month, Day); }
        }
    }
}