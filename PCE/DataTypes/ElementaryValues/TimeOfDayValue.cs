using System;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.DataTypes.ElementaryValues
{
    [Serializable]
    public class TimeOfDayValue : SimpleValue
    {
        private int dayHour;
        private int dayMin;
        private float daySecond;

        public float HourFloat
        {
            set
            {
                float hourFloat = value;
                dayHour = (int)(hourFloat);

                MinFloat = (hourFloat - (int)hourFloat) * 60;
            }
        }

        public float MinFloat
        {
            set
            {
                float minFloat = value;
                DayMin = (int)minFloat;

                DaySecond = (minFloat - DayMin) * 60;
            }
        }


        public TimeOfDayValue(float dayHour, float dayMin, float daySecond)
        {
            HourFloat = dayHour;
            MinFloat = DayMin + dayMin;
            DaySecond = DaySecond + daySecond;

       }
        public static TimeOfDayValue FromString(string value)
        {
            bool parsed;
            var e = MainManager.ExpressionParser.ParseExpression(null, value, out parsed);
            return ((DayTime) e).toValue as TimeOfDayValue;
           
        }

        public TimeOfDayValue(int day, uint millisecond) : this((millisecond / 3600000) % 24, (millisecond / 60000) % 60, ((float)millisecond % 60000) / 1000) { }

        public int DayHour
        {
            get { return dayHour; }
            set { dayHour = value; }
        }

        public int DayMin
        {
            get { return dayMin; }
            set { dayMin = value; }
        }

        public float DaySecond
        {
            get { return daySecond; }
            set { daySecond = value; }
        }

        public override string ToString()
        {
            return "TOD#" + DayHour + ":" + DayMin + ":" + DaySecond;
        }

        public override Value Clone()
        {
            return new TimeOfDayValue(DayHour, DayMin, DaySecond);
        }

        public override string GetCode()
        {
            return
                " TimeOfDay1::makeTimeOfDay(" + dayHour + ", " + dayMin + ", " + (int)(daySecond) + ", " +
                (int) ((daySecond - (int) (daySecond))*1000) + ")";
        }

        public override string FValue
        {
            get { return ToString(); }
            set { throw new System.NotImplementedException(); }
        }

        public override void Import(Value source)
        {
            if (!(source is TimeOfDayValue))
                return;
            var src = (TimeOfDayValue) source;
            dayHour = src.DayHour;
            DayMin = src.DayMin;
            DaySecond = src.DaySecond;
        }
        public float TotalValueInMillisec
        {
            get
            {
                float res = (((DayHour*60 + DayMin)*60) + DaySecond)*1000;
                return res;
            }
        }
    }
}
