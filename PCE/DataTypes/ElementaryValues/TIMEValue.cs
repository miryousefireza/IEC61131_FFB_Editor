using System;
using DXS.PCE.Builder.Parser.ParseElements;
using DXS.PCE.Builder.Parser.ParseElements.Literals;
using DXS.PCE.Main.Migrate;

namespace DXS.PCE.DataTypes.ElementaryValues
{
    /// <summary>
    /// Summary description for TIME.
    /// </summary>
    [Serializable]
    public class TIMEValue : SimpleValue //Equal to Duration
    {
        public float TotalValueInSec //TotalValue in sec
        {
            get
            {
                return timeValue;
            }
        }
        public float timeValue // in Seconds
        {
            get
            {
                return ((((Day*24) + Hour)*60 + Minutes)*60 + Sec) + (float)MilliSec / 1000;
            }
        }

        public ulong FFTicksTill1970
        {
            get
            {
                return Constants.MakeDateTime(0, 0, 0, Hour, Minutes, Sec, MilliSec);
            }
        }
        public TIMEValue()
        {
        }

        public TIMEValue(int day, int hour, int minutes, int sec, int milliSec)
        {
            var ts = new TimeSpan(day, hour, minutes, sec, milliSec);
            SetTimeSpan(ts);
        }

        public TIMEValue(int hour, int milliSec, int minutes, int sec):this(0, hour, minutes, sec, milliSec)
        {
        }

        public TIMEValue(int milliSec, int minutes, int sec)
            : this(0, 0, minutes, sec, milliSec)
        {
        }

        public TIMEValue(int milliSec, int sec)
            : this(0, 0, 0, sec, milliSec)
        {
        }

        private void SetTimeSpan(TimeSpan ts)
        {
            this.Day = ts.Days;
            this.Hour = ts.Hours;
            this.Minutes = ts.Minutes;
            this.Sec = ts.Seconds;
            this.MilliSec = ts.Milliseconds;
        }

        public TIMEValue(int milliSec)
            : this(0, 0, 0, 0, milliSec)
        {
        }


        public TIMEValue(DateTime val) : this(val.Day, val.Hour, val.Minute, val.Second, val.Millisecond)
        {
        }

        public TIMEValue(float timevalue)
        {
            
            Day = (int) (timevalue/(24*3600));
            Hour = (int)(timevalue/(3600))%24;
            Minutes = (int) (timevalue/60)%60;
            Sec = (int) (timevalue%60);
            MilliSec = (int)((timevalue - (int)timevalue) * 1000);

        }

        public int Day { get; set; }

        public int Hour { get; set; }

        public int Minutes { get; set; }

        public int Sec { get; set; }

        public int MilliSec { get; set; }

        public override string GetCode()
        {
      //      if (MainManager.CurrentProject is Project.ProjectHybrid)
                return "DateTimeUtil::MakeTime(" + Day + "," + Hour + "," + Minutes + "," + Sec + "," + MilliSec + ")";
  //          else 
    //            return "T#" + Day + "d_" + Hour + "h_" + Minutes + "m_" + Sec + "s_" + MilliSec + "ms";
   
        }

        public override string ToString()
        {
   //         return "DateTimeUtil::MakeTime(" + Day + "," + Hour + "," + Minutes + "," + Sec + "," + MilliSec + ")";
            return "T#" + Day + "d_" + Hour + "h_" + Minutes + "m_" + Sec + "s_" + MilliSec + "ms";
        }

        public double Ticks
        {
            get
            {
                return TotalValueInSec * 32000;
            }
        }

        public override string FValue
        {
            get { return ToString(); }
            set { FromString(value); }
        }

        public override void Import(Value source)
        {
            Day = ((TIMEValue) source).Day;
            Hour = ((TIMEValue) source).Hour;
            Minutes = ((TIMEValue) source).Minutes;
            Sec = ((TIMEValue) source).Sec;
            MilliSec = ((TIMEValue) source).MilliSec;
        }

        public override Value Clone()
        {
            var clone = new TIMEValue();
            clone.Import(this);
            return clone;
        }

        public static TIMEValue FromString(string value)
        {
            bool parsed;
            var e = MainManager.ExpressionParser.ParseExpression(null, value, out parsed);

            if (e is Duration)
                return (TIMEValue) ((Duration) e).toValue;
            if (e is DayTime)
                return ((DayTime) e).toValue is TIMEValue ? ((DayTime) e).toValue as TIMEValue : null;
            return e is ANY_INTLiteral ? new TIMEValue((int)((ANY_INTLiteral)e).ANYINT_Value) : new TIMEValue(0, 0, 0);
        }

        public TimeSpan TimeSpan
        {
            get
            {
                var timeSpan = new TimeSpan(Day,Hour,Minutes,Sec,MilliSec);
                return timeSpan;
            }
        }

#if !HIST
        public FieldBus.Foundation.TimeOfDay TimeOfDay
        {
            get
            {
                var res = new FieldBus.Foundation.TimeOfDay();
                var timeSpan = new TimeSpan(0,Hour,Minutes,Sec,MilliSec);
                res.Day = Day;
                res.Millisecond = (uint) timeSpan.TotalMilliseconds;
                return res;
            }
        }
#endif
    }
}