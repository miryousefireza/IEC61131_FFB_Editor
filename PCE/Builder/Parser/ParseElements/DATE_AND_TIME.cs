using System.Collections.Generic;
using DXS.PCE.Builder.Parser.ParseElements.Literals;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.ElementaryValues;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class DATE_AND_TIME : ANY_ELEMENTARYLiteral
    {
        
        public DATE date;

        
        public TIME_OF_DAY time_of_day;

        
        public DATE_AND_TIME(DATE pDate, TIME_OF_DAY pTime_of_day, Verifier pVerifier)
            : base(pVerifier)
        {
            date = pDate;
            time_of_day = pTime_of_day;
        }

        
        public override Value toValue
        {
            get { return new DateTimeValue(date.Value, time_of_day.Value); }
        }

        
        public override DataType Type
        {
            get
            {
                var result = (TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.DATE_AND_TIME]);
                //result.Add(base.Type); 
                return result;
            }
        }

        
        public override string GetCode(out string initializationCode, out Dictionary<string, string> generatedCode,
                                       List<Mapping> mapping, ref Position generatedCodePosition, int identation)
        {
            initializationCode = "";
            generatedCode = new Dictionary<string, string>();

            return getSimpleCode();
        }

        public override bool Verify()
        {
            return date.Verify() && time_of_day.Verify();
        }

        protected override string getSimpleCode()
        {
            return "DateTime::makeDateTime(" + date.Year + "," + date.Month + "," + date.Day
                   + "," + time_of_day.DayHour + "," + time_of_day.DayMin + "," + time_of_day.DaySecond + ", 0" +
                   ")";
        }

        public override DataType NonCastResultType
        {
            get { return Type; }
        }
    }

}