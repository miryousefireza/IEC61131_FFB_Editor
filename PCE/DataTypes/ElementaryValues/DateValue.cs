using System;
using DXS.PCE.Builder.Parser;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.DataTypes.ElementaryValues
{
    /// <summary>
    /// DateValue represents a value of type "Date"
    /// </summary>
    [Serializable]
    public class DateValue : SimpleValue
    {
        private float day;
        private float month;
        private float year;

        public DateValue(float pYear,
                         float pMonth,
                         float pDay)
        {
            day = pDay;
            month = pMonth;
            year = pYear;
        }

        public DateValue(int pYear, int pMonth, int pDay)
            : this((float) pYear, pMonth, pDay)
        {
        }

        public DateValue(DateTime dt)
            : this(dt.Year, dt.Month, dt.Day)
        {
        }

        public override string GetCode()
        {
            return "Date1::makeDate(" + (int)year + "," + (int)month + "," + (int)day + ")";
        }

        public override string ToString()
        {
            return "D#" + year + '-' + month + '-' + day;
        }

        public override string FValue
        {
            get { return ToString(); }
            set {  }
        }

        public override void Import(Value source)
        {
            year = ((DateValue) source).year;
            month = ((DateValue) source).month;
            day = ((DateValue) source).day;
        }

        public override Value Clone()
        {
            var clone = new DateValue(year, month, day);
            clone.Import(this);
            return clone;
        }

        public static DateValue FromString(string value)
        {
            bool parsed;           
            var e = MainManager.ExpressionParser.ParseExpression(null, value, out parsed);

            return ((DATE) e).Value;
        }

        public float Day
        {
            get { return day; }
            set { day = value; }
        }

        public float Month
        {
            get { return month; }
            set { month = value; }
        }

        public float Year
        {
            get { return year; }
            set { year = value; }
        }
    }
}