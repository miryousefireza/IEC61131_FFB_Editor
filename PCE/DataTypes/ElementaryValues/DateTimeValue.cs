using System;
using DXS.PCE.HSENetwork;

namespace DXS.PCE.DataTypes.ElementaryValues
{
    /// <summary>
    /// DateTimeValue.
    /// </summary>
    [Serializable]
    public class DateTimeValue : SimpleValue
    {
        private DateValue date;
        private TimeOfDayValue time_of_day;

        public DateValue Date
        {
            get { return date; }
            set { date = value; }
        }

        public TimeOfDayValue Time_of_day
        {
            get { return time_of_day; }
            set { time_of_day = value; }
        }

        public DateTimeValue(DateValue date, TimeOfDayValue time_of_day)
        {
            this.date = date;
            this.time_of_day = time_of_day;
        }

        private DateTimeValue()
        {            
        }

        //Hack: the strValue may not be DT here we supposed thet is DT for sure
        public static DateTimeValue FromString(string strValue)
        {
            var res = new DateTimeValue();
                new DateTimeValue();
            ImportFromString(res,strValue);
            return res;
        }
        public static void ImportFromString( DateTimeValue dateTimeValue, string strValue)
        {
            if (strValue.Contains("#"))
                strValue = strValue.Substring(strValue.IndexOf("#") + 1);
            string[] tokens = strValue.Split(new char[] { '-', ':' });
            
            dateTimeValue.date = new DateValue(float.Parse(tokens[0]), float.Parse(tokens[1]), float.Parse(tokens[2]));
            dateTimeValue.Time_of_day = new TimeOfDayValue(float.Parse(tokens[3]), float.Parse(tokens[4]), float.Parse(tokens[5]));
        }
        public override string ToString()
        {
            return
                "DT#" + date.Year + "-" + date.Month + "-" + date.Day + "-" + time_of_day.DayHour + ":" +
                time_of_day.DayMin + ":" + time_of_day.DaySecond;
        }

        public override Value Clone()
        {
            return new DateTimeValue((DateValue) date.Clone(), (TimeOfDayValue) time_of_day.Clone());
        }

        public override string GetCode()
        {
            if (StaticNums.isCSharp)
                return date + "/" + time_of_day;
            else
                return
                    " DateTime::makeDateTime(" + date.Year + ", " + date.Month + ", " + date.Day + ", " +
                    time_of_day.DayHour + ", " + time_of_day.DayMin + ", " +
                    (int) (time_of_day.DaySecond) + ", " +
                    (int) ((time_of_day.DaySecond - (int) (time_of_day.DaySecond))*1000) + ")";
        }

        public override string FValue
        {
            get { return ToString(); }
            set { FromString(value); }
        }

        public override void Import(Value source)
        {
            throw new NotImplementedException();
        }
    }   
}