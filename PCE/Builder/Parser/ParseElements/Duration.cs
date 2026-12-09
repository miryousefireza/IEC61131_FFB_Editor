using System.Collections.Generic;
using DXS.PCE.Builder.Parser.ParseElements.Literals;
using DXS.PCE.DataTypes;
using DXS.PCE.DataTypes.ElementaryValues;
using DXS.PCE.HSENetwork;

namespace DXS.PCE.Builder.Parser.ParseElements
{
    public class Duration : ANY_ELEMENTARYLiteral // Similar to "Time" elementary type
    {
        private readonly TIMEValue timeValue;

        public Duration(Verifier pVerifier)
            : base(pVerifier)
        {
            timeValue = new TIMEValue();
        }

        public Duration(int pDays,
                        int pHours,
                        int pMinute,
                        int pSec,
                        int pMilliSec, Verifier pVerifier)
            : base(pVerifier)
        {
            timeValue = new TIMEValue();
            Day = pDays;
            Hour = pHours;
            Minutes = pMinute;
            Seconds = pSec;
            MilliSeconds = pMilliSec;
        }    
        public float DayFloat
        {
            set
            {
                Day = (int)value;
                float dayFloatPart = value- (int)value;

                HourFloat = dayFloatPart * 24;                
            }
        }
        public float HourFloat
        {
            set
            {
                float hourFloat =value;
                Hour = (int)(hourFloat);

                MinFloat = (hourFloat - (int)hourFloat) * 60;                
            }
        }

        public float MinFloat
        {
            set
            {
                float minFloat = value;
                Minutes = (int)minFloat;

                SecFloat = (minFloat - Minutes) * 60;                
            }
        }
        public float SecFloat
        {
            set
            {
                float secondFloat = value;
                Seconds = (int)secondFloat;

                MilliSeconds = (int)((secondFloat - Seconds) * 1000);               
            }
        }


        public Duration(int pHours,
                        int pMinute,
                        int pSec,
                        int pMilliSec, Verifier pVerifier)
            : this(pVerifier)
        {
            Hour = pHours;
            Minutes = pMinute;
            Seconds = pSec;
            MilliSeconds = pMilliSec;
        }
        public Duration(float pDays, 
                        float pHours,
                        float pMinute,
                        float pSec,
                        float pMilliSec, Verifier pVerifier)
            : this(pVerifier)
        {
            if(pDays!=0)
                DayFloat = pHours;
            else if(pHours!=0)
                HourFloat = pHours;
            else if(pMinute!=0)
                MinFloat = pMinute;
            else if(pSec !=0 )
                SecFloat = pSec;
            else if(pMinute!=0)
                MilliSeconds = (int) pMilliSec;
        }

        public Duration(int pMinute,
                        int pSec,
                        int pMilliSec, Verifier pVerifier)
            : base(pVerifier)
        {
            timeValue = new TIMEValue();
            Minutes = pMinute;
            Seconds = pSec;
            MilliSeconds = pMilliSec;
        }

        public TIMEValue Value
        {
            get
            {
                return timeValue;
            }
        }
        public Duration(int pSec,
                        int pMilliSec, Verifier pVerifier)
            : base(pVerifier)
        {
            timeValue = new TIMEValue();
            Seconds = pSec;
            MilliSeconds = pMilliSec;
        }

        public Duration(int pMilliSec, Verifier pVerifier)
            : base(pVerifier)
        {
            timeValue = new TIMEValue();
            MilliSeconds = pMilliSec;
        }

        public int Day
        {
            get { return timeValue.Day; }
            set
            {
                timeValue.Day = value;
            }
        }

        public int Hour
        {
            get { return timeValue.Hour; }
            set
            {
                timeValue.Hour = value;
            }
        }

        public int Minutes
        {
            get { return timeValue.Minutes; }
            set
            {
                timeValue.Minutes = value;
            }
        }

        public int Seconds
        {
            get { return timeValue.Sec; }
            set
            {
                timeValue.Sec = value;
            }
        }

        public int MilliSeconds
        {
            get { return timeValue.MilliSec; }
            set
            {
                timeValue.MilliSec = value;
            }
        }

        public override DataType Type
        {
            get
            {
                var result = TypeManager.Instance.ElementaryBasicTypes[ElementaryTypesEnum.TIME];
                return result;
            }
        }

        public override Value toValue
        {
            get { return timeValue; }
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
            return StaticNums.isCSharp
                       ? string.Format("new TimeSpan({0},{1},{2},{3} )", Day, Hour, Seconds, MilliSeconds)
                       : timeValue.GetCode();
        }

        //private void RefreshFValue()
        //{
        //    FValue = timeValue.ToString();
        //}

        public override bool Verify()
        {
            return ((Day >= 0) &&
                    (Hour >= 0 && Hour <= 23) &&
                    (Minutes >= 0 && Minutes <= 59) &&
                    (Seconds >= 0 && Seconds <= 59) &&
                    (MilliSeconds >= 0 && MilliSeconds <= 999));
        }

        public uint TotalMilliseconds
        {
            get
            {
                uint res =(uint) MilliSeconds;
                res +=  (uint)(1000 *( Seconds +  60 *( Minutes +  60 * (Hour + Day *24))));
                return res;
            }
        }
    }
}
